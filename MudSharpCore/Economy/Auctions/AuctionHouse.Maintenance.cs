#nullable enable

using System.Data;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using MudSharp.Community;
using MudSharp.Database;
using MudSharp.Economy.Lending;
using Db = MudSharp.Models;

namespace MudSharp.Economy.Auctions;

public partial class AuctionHouse
{
	private const int ResultsPerPass = 100;
	private readonly record struct Evidence(long Estate, long Asset, string Type);
	private readonly Dictionary<Evidence, bool> _estateEvidence = new();
	private byte[] _definitionFingerprint = [];

	private static byte[] Fingerprint(string xml) => SHA256.HashData(MemoryMarshal.AsBytes(xml.AsSpan()));

	private static Evidence EvidenceKey(long estate, long asset, string type) =>
		new(estate, asset, type.ToUpperInvariant());

	public bool HasExpiredEstateResult(long estateId, IFrameworkItem asset, bool unsoldOnly) =>
		_estateEvidence.TryGetValue(EvidenceKey(estateId, asset.Id, asset.FrameworkItemType), out var unsold) &&
		(!unsoldOnly || unsold);

	// The single first-observation stamp avoids expanding or rewriting old mixed XML at startup.
	// A later ordinary save will carry the same stamp on each surviving pre-upgrade result.
	internal static void StampLegacyResults(FuturemudDatabaseContext db, DateTime now)
	{
		if (now.Kind != DateTimeKind.Utc) throw new ArgumentException("Expected UTC.", nameof(now));
		db.AuctionHouses.Where(x => x.LegacyResultsRecordedUtc == null)
			.ExecuteUpdate(s => s.SetProperty(x => x.LegacyResultsRecordedUtc, now));
	}

	internal static DateTime? RecordedAt(XElement result, DateTime? baseline)
	{
		if (result.Attribute("recordedutc") is not { } field)
			return baseline is { } time ? DateTime.SpecifyKind(time, DateTimeKind.Utc) : null;
		return DateTime.TryParseExact(field.Value, "O", CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind,
			out var stamp) && stamp.Kind == DateTimeKind.Utc ? stamp : null;
	}

	private static (long Id, string Type) Payee(AuctionResult result) =>
		result.PayoutTargetId is { } id ? (id, result.PayoutTargetType ?? "") : (result.SellerId, result.SellerType);

	private void MarkDeferredPaymentSettled((long Id, string Type) target, decimal amount)
	{
		// Old results can have paid=false with no evidence that they were in this
		// particular payment. Only discharge proceeds recorded at queue time.
		var pending = new List<int>();
		for (var i = 0; i < _auctionResults.Count; i++)
		{
			var row = _auctionResults[i];
			if (row is not { Sold: true, PaidOutAtTime: false, DeferredPaymentSettled: false,
				    QueuedProceeds: > 0 } || Payee(row) != target) continue;
			if (row.QueuedProceeds.Value > amount) return;
			amount -= row.QueuedProceeds.Value;
			pending.Add(i);
		}

		foreach (var i in pending)
			_auctionResults[i] = _auctionResults[i] with { DeferredPaymentSettled = true, QueuedProceeds = null };
	}

	internal static MaintenanceResult PruneResults(IFuturemud world, long cursor, DateTime cutoff, bool apply)
	{
		var houses = world.AuctionHouses.OfType<AuctionHouse>()
			.Where(x => x.Id > cursor && (x._auctionResults.Count > 0 || x._estateEvidence.Count > 0))
			.OrderBy(x => x.Id).Take(2).ToArray();
		if (houses.Length == 0) return new("No more houses with auction history. End of scan.");
		var house = houses[0];
		var next = houses.Length > 1 ? house.Id : 0;
		if (house.Changed || house._pendingAuctionItemLoads.Count != 0 || LoanService.GuardingSettlement)
			return new($"House #{house.Id} retained. A save, load or settlement is pending.", next);

		using var scope = FMDB.BeginIndependentScope(requireWrites: apply);
		using var handle = new FMDB();
		var db = FMDB.Context;
		using var transaction = apply ? db.Database.BeginTransaction(IsolationLevel.Serializable) : null;
		var stored = db.AuctionHouses.Single(x => x.Id == house.Id);
		if (!Fingerprint(stored.Definition).SequenceEqual(house._definitionFingerprint))
			return new($"House #{house.Id} retained. Stored and live definitions have diverged. Review before retrying.", next);

		var root = XElement.Parse(stored.Definition);
		var rows = root.Elements("Result").ToArray();
		if (root.Name != "Definition" || rows.Length != house._auctionResults.Count ||
		    !ResultClaims.TryRead(root, out var claims))
			return new($"House #{house.Id} retained. Inconsistent results or unresolved claim data.", next);

		var expired = new List<int>();
		var held = 0;
		for (var i = 0; i < rows.Length && expired.Count < ResultsPerPass; i++)
		{
			var result = house._auctionResults[i];
			if (result.RecordedUtc >= cutoff) continue;
			if (result.RecordedUtc is null || result.RecordedUtc != RecordedAt(rows[i], stored.LegacyResultsRecordedUtc) ||
			    !claims.CanExpire(result, rows[i]))
			{
				held++;
				continue;
			}
			expired.Add(i);
		}

		var count = expired.Count;
		var stale = db.EstateAuctionEvidence.Where(x => x.AuctionHouseId == house.Id &&
				(x.Estate.EstateStatus == (int)EstateStatus.Finalised || x.Estate.EstateStatus == (int)EstateStatus.Cancelled))
			.OrderBy(x => x.EstateId).ThenBy(x => x.AssetId).ThenBy(x => x.AssetType).Take(ResultsPerPass).ToArray();
		var moreInHouse = count == ResultsPerPass || stale.Length == ResultsPerPass;
		var summary = $"House #{house.Id}, {stored.Definition.Length:N0} XML characters, {rows.Length:N0} {"result".Pluralise(rows.Length != 1)}. " +
			$"Before {cutoff:u}, {count:N0} {"result".Pluralise(count != 1)} and " +
			$"{stale.Length:N0} obsolete estate {"marker".Pluralise(stale.Length != 1)} " +
			$"{(apply ? "removed" : "eligible")}. {held:N0} held in this pass." +
			(moreInHouse ? " More may remain in this house." : "");
		var resultPage = new MaintenanceResult(summary, next, MoreWork: moreInHouse,
			BacklogCursor: moreInHouse ? cursor : null);
		if (!apply || count == 0 && stale.Length == 0) return resultPage;

		var selected = expired.Select(i => house._auctionResults[i]).ToArray();
		var evidence = house.StageEstateEvidence(db, selected);
		db.EstateAuctionEvidence.RemoveRange(stale);
		ServerMaintenanceJobs.PreserveAttribution(db, selected.SelectMany(AttributedCharacters));
		if (count > 0)
		{
			// Remove by ordinal. Two duplicate sale records need not be the same age.
			foreach (var index in expired) rows[index].Remove();
			stored.Definition = root.ToString(SaveOptions.DisableFormatting);
		}
		db.SaveChanges();
		transaction!.Commit();

		foreach (var row in stale) house._estateEvidence.Remove(EvidenceKey(row.EstateId, row.AssetId, row.AssetType));
		foreach (var (key, unsold) in evidence) house._estateEvidence[key] = unsold;
		for (var i = expired.Count - 1; i >= 0; i--) house._auctionResults.RemoveAt(expired[i]);
		house._definitionFingerprint = Fingerprint(stored.Definition);
		return resultPage;
	}

	private static IEnumerable<long> AttributedCharacters(AuctionResult result)
	{
		if (result.SellerType.EqualTo("Character")) yield return result.SellerId;
		if (result.PayoutTargetId is { } id && result.PayoutTargetType!.EqualTo("Character")) yield return id;
		if (result.SoldToId > 0) yield return result.SoldToId;
	}

	private Dictionary<Evidence, bool> StageEstateEvidence(FuturemudDatabaseContext db, AuctionResult[] selected)
	{
		var entries = selected.Where(x => x.SellerType.EqualTo("Estate")).ToArray();
		if (entries.Length == 0) return [];
		var ids = entries.Select(x => x.SellerId).Distinct().ToArray();
		var live = db.Estates.Where(x => ids.Contains(x.Id) &&
				x.EstateStatus != (int)EstateStatus.Finalised && x.EstateStatus != (int)EstateStatus.Cancelled)
			.Select(x => x.Id).ToHashSet();
		var assets = entries.Select(x => x.AssetId).Distinct().ToArray();
		var existing = db.EstateAuctionEvidence
			.Where(x => x.AuctionHouseId == Id && ids.Contains(x.EstateId) && assets.Contains(x.AssetId))
			.ToDictionary(x => EvidenceKey(x.EstateId, x.AssetId, x.AssetType));
		var changes = new Dictionary<Evidence, bool>();
		foreach (var group in entries.Where(x => live.Contains(x.SellerId))
			         .GroupBy(x => EvidenceKey(x.SellerId, x.AssetId, x.AssetType)))
		{
			if (!existing.TryGetValue(group.Key, out var row))
			{
				row = new Db.EstateAuctionEvidence
				{
					AuctionHouseId = Id, EstateId = group.Key.Estate, AssetId = group.Key.Asset, AssetType = group.Key.Type
				};
				db.EstateAuctionEvidence.Add(row);
			}
			row.HadUnsold |= group.Any(x => !x.Sold);
			changes[group.Key] = row.HadUnsold;
		}
		return changes;
	}

	// Read the actual saved claims as well as waiting for the native owner's queue to drain.
	// Unresolvable lots may have been skipped during startup. They must still protect the asset.
	internal sealed class ResultClaims
	{
		private readonly HashSet<(long Id, string Type)> _assets = new();
		private readonly HashSet<(long Id, string Type)> _payments = new();
		private readonly HashSet<long> _refunds = new();

		internal static bool TryRead(XElement root, out ResultClaims claims)
		{
			claims = new();
			try { return claims.Read(root); }
			catch (Exception error) when (error is FormatException or OverflowException) { return false; }
		}

		private bool Read(XElement root)
		{
			var unclaimed = root.Elements("Unclaimed").ToArray();
			if (unclaimed.Any(x => x.Elements("ActiveItem").Count() != 1)) return false;
			foreach (var lot in root.Elements("ActiveItem").Concat(unclaimed.Elements("ActiveItem")))
			{
				var type = ((string?)lot.Attribute("assettype") ?? "GameItem").ToUpperInvariant();
				var id = (long?)lot.Attribute("assetid") ?? (long?)lot.Attribute("item");
				if (id is null or <= 0 || type is not ("GAMEITEM" or "PROPERTY")) return false;
				_assets.Add((id.Value, type));
			}
			foreach (var payment in root.Elements("SellerPayment"))
			{
				if ((long?)payment.Attribute("targetid") is not { } id || id <= 0 ||
				    (string?)payment.Attribute("targettype") is not { Length: > 0 } type ||
				    (decimal?)payment.Attribute("amount") is not { } amount) return false;
				if (amount != 0) _payments.Add((id, type.ToUpperInvariant()));
			}
			foreach (var refund in root.Elements("Refund"))
			{
				if ((long?)refund.Attribute("character") is not { } id || id <= 0 ||
				    (decimal?)refund.Attribute("amount") is not { } amount) return false;
				if (amount != 0) _refunds.Add(id);
			}
			return true;
		}

		internal bool CanExpire(AuctionResult result, XElement saved)
		{
			var type = result.AssetType.ToUpperInvariant();
			var payee = Payee(result);
			if (saved.Attribute("character") is { } legacy &&
			    (!long.TryParse(legacy.Value, NumberStyles.None, CultureInfo.InvariantCulture, out var seller) ||
			     seller > 0 && (result.SellerId != seller || !result.SellerType.EqualTo("Character")))) return false;
			if (type is not ("GAMEITEM" or "PROPERTY") || result.AssetId <= 0 || result.SellerId <= 0 ||
			    result.SellerType.EqualTo("None") || string.IsNullOrWhiteSpace(result.SellerType) ||
			    payee.Id <= 0 || payee.Type.EqualTo("None") || string.IsNullOrWhiteSpace(payee.Type) ||
			    result.QueuedProceeds is not null || !result.PaidOutAtTime && !(result.Sold && result.DeferredPaymentSettled) ||
			    (result.Sold ? result.SoldToId <= 0 || result.SalePrice <= 0 : result.SoldToId != 0 || result.SalePrice != 0)) return false;

			return !_assets.Contains((result.AssetId, type)) &&
			       !_payments.Contains((payee.Id, payee.Type.ToUpperInvariant())) &&
			       !_refunds.Contains(result.SoldToId) &&
			       !(result.SellerType.EqualTo("Character") && _refunds.Contains(result.SellerId)) &&
			       !(payee.Type.EqualTo("Character") && _refunds.Contains(payee.Id));
		}
	}
}
