#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using MudSharp.Accounts;
using MudSharp.Character;
using MudSharp.Community;
using MudSharp.Database;
using MudSharp.Economy.Civil;
using MudSharp.Economy.Banking;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Lending;
using MudSharp.GameItems;

namespace MudSharp.Economy.Estates;

public partial class Estate
{
	internal static CivilProbateOffice? OfficeForDeath(ICharacter character)
	{
		if (character.IsGuest || !character.IsPrimaryInstance || character.Location is null)
		{
			return null;
		}

		var world = character.Gameworld;
		var physicalZone = character.Location.Zone.Id;
		var economicZone = DetermineZone(world, character.Location);
		return CivilRegistry.For(world).All<CivilProbateOffice>("ProbateOffice")
			.Where(x => world.EconomicZones.Get(x.ZoneId)?.EstatesEnabled == true)
			.Where(x => world.Races.Get(x.HumanRaceId) is { } race && character.Race.SameRace(race))
			.OrderByDescending(x => economicZone?.Id == x.ZoneId)
			.FirstOrDefault(x => economicZone?.Id == x.ZoneId ||
			                     economicZone?.EstatesEnabled != true && x.FallbackZoneIds.Contains(physicalZone));
	}

	internal static CivilProbateOffice? OfficeForZone(IEconomicZone zone)
	{
		return CivilRegistry.For(zone.Gameworld)
			.Get<CivilProbateOffice>(zone.Id, "ProbateOffice", zone.Id.ToString(CultureInfo.InvariantCulture));
	}

	private static bool CivilZoneForCharacter(IEconomicZone zone, ICharacter character) =>
		zone.EstatesEnabled && OfficeForZone(zone) is { } office &&
		character.Gameworld.Races.Get(office.HumanRaceId) is { } race && character.Race.SameRace(race);

	private static bool HasCivilOwnedAssets(ICharacter character)
	{
		if (character.IsGuest || !character.IsPrimaryInstance)
		{
			return false;
		}

		var world = character.Gameworld;
		return CivilRegistry.For(world).All<CivilProbateOffice>("ProbateOffice").Any(office =>
			world.EconomicZones.Get(office.ZoneId) is { } zone && CivilZoneForCharacter(zone, character) &&
			(world.Properties.Any(property => property.EconomicZone == zone && property.PropertyOwners.Any(owner =>
				 owner.Owner is ICharacter person && CharacterInstanceIdentityComparer.SameIdentity(person, character))) ||
			 world.BankAccounts.Any(account => account.Bank.EconomicZone == zone && account.IsAccountOwner(character))));
	}

	internal static CivilDeathCase? CivilCase(IEstate estate)
	{
		return CivilRegistry.For(estate.Gameworld)
			.Get<CivilDeathCase>(estate.EconomicZone.Id, "DeathCase", estate.Id.ToString(CultureInfo.InvariantCulture));
	}

	internal static void SaveCivilCase(IEstate estate, CivilDeathCase record)
	{
		CivilRegistry.For(estate.Gameworld).Put(estate.EconomicZone.Id, "DeathCase",
			estate.Id.ToString(CultureInfo.InvariantCulture), record);
	}

	private static void LinkDeath(IEstate estate, ICharacter character, long corpseId)
	{
		SaveCivilCase(estate, new CivilDeathCase
		{
			ZoneId = estate.EconomicZone.Id,
			CharacterId = CharacterInstanceIdentityComparer.IdentityId(character),
			CorpseId = corpseId,
			EstateId = estate.Id
		});
	}

	internal static void NotifyCivilParty(IEstate estate, ICharacter recipient, string message)
	{
		if (LoanService.GuardingSettlement)
		{
			LoanService.AfterCommit(() => NotifyCivilParty(estate, recipient, message));
			return;
		}

		if (!recipient.IsPlayerCharacter || recipient.IsGuest || recipient.Account == null)
		{
			return;
		}

		using (new FMDB())
		{
			FMDB.Context.AccountNotes.Add(new Models.AccountNote
			{
				AccountId = recipient.Account.Id,
				AuthorId = null,
				CharacterId = CharacterInstanceIdentityComparer.IdentityId(recipient),
				Subject = $"Probate notice #{estate.Id}",
				Text = message,
				TimeStamp = DateTime.UtcNow,
				InGameTimeStamp = estate.EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime.GetDateTimeString(),
				IsJournalEntry = true
			});
			FMDB.Context.SaveChanges();
		}
	}

	public static IEstate? ForCharacterDeath(ICharacter character, IEconomicZone zone, long corpseId)
	{
		var identity = CharacterInstanceIdentityComparer.IdentityId(character);
		var cases = CivilRegistry.For(character.Gameworld).All<CivilDeathCase>("DeathCase")
			.Where(x => x.CharacterId == identity && x.ZoneId == zone.Id)
			.Where(x => !x.RevivalRecorded &&
			(corpseId == 0 ? !x.HeldForRevival : x.CorpseId == corpseId || x.CorpseId == 0 && !x.HeldForRevival))
			.OrderByDescending(x => x.CorpseId == corpseId)
			.ThenByDescending(x => x.EstateId)
			.ToList();
		foreach (var record in cases)
		{
			var estate = character.Gameworld.Estates.Get(record.EstateId);
			if (estate is null || estate.EstateStatus == EstateStatus.EstateWill)
			{
				continue;
			}

			if (corpseId > 0 && record.CorpseId == 0)
			{
				record.CorpseId = corpseId;
				SaveCivilCase(estate, record);
			}

			return estate;
		}

		// Existing worlds can still use the original zone-local probate system.
		if (OfficeForZone(zone) is null)
		{
			return character.Gameworld.Estates
				.Where(x => x.EconomicZone == zone && CharacterInstanceIdentityComparer.SameIdentity(x.Character, character))
				.Where(x => x.EstateStatus != EstateStatus.EstateWill && x.EstateStatus != EstateStatus.Cancelled &&
				            x.EstateStatus != EstateStatus.Finalised)
				.OrderByDescending(x => x.Id)
				.FirstOrDefault();
		}

		return null;
	}

	public static bool IsCivilHold(IEstate estate)
	{
		return CivilCase(estate)?.HeldForRevival == true;
	}

	public static void HoldForRevival(ICharacter character)
	{
		var identity = CharacterInstanceIdentityComparer.IdentityId(character);
		foreach (var record in CivilRegistry.For(character.Gameworld).All<CivilDeathCase>("DeathCase")
			         .Where(x => x.CharacterId == identity).ToList())
		{
			var estate = character.Gameworld.Estates.Get(record.EstateId);
			if (estate is null || record.RevivalRecorded)
			{
				continue;
			}

			// Even a settled case must be distinguished from a later death without a corpse.
			record.RevivalRecorded = true;
			if (estate.EstateStatus is EstateStatus.Finalised or EstateStatus.Cancelled)
			{
				AppendRuling(record, null, "Revival recorded", "The settled case remains historical.");
				SaveCivilCase(estate, record);
				continue;
			}

			record.HeldForRevival = true;
			record.AllowShortfall = false;
			AppendRuling(record, null, "Revival hold", "Held following the character's revival.");
			SaveCivilCase(estate, record);
			foreach (var house in character.Gameworld.AuctionHouses)
			{
				foreach (var lot in house.ActiveAuctionItems.Where(x => x.IsSeller(estate)).ToList())
				{
					house.CancelItem(lot);
				}
			}
		}
	}

	private bool CivilReviewBlocked()
	{
		return CivilCase(this) is not { Initialised: true } || IsCivilHold(this) ||
		       Claims.Any(x => x.Status == ClaimStatus.NotAssessed) ||
		       Claims.Where(x => x.Status == ClaimStatus.Approved)
			       .Any(x => x.Claimant == null || ClaimTransfersSpecificAsset(x) && x.Claimant is ICharacter person &&
				       (person.State.HasFlag(CharacterState.Dead) || CharacterInstanceIdentityComparer.SameIdentity(person, Character))) ||
		       CivilHasMissingClaimTarget() || CourtService.AwaitingCourtDisposition(this) || LoanService.HasPendingCivilCollateral(this);
	}

	private bool CivilHasMissingClaimTarget()
	{
		var ids = Claims.Where(x => x.Status == ClaimStatus.Approved && x.TargetItem == null)
			.Select(x => x.Id).ToList();
		if (ids.Count == 0)
		{
			return false;
		}

		// A missing target must not turn a specific award into a cash claim.
		using (new FMDB())
		{
			return FMDB.Context.EstateClaims.Any(x => ids.Contains(x.Id) && x.TargetId != null);
		}
	}

	private void RefreshCivilCollateral()
	{
		if (CivilCase(this) is { Initialised: true } && !IsCivilHold(this) && LoanService.HasPendingCivilCollateral(this))
		{
			CivilTransaction(() =>
			{
				LoanService.CreateEstateClaims(Character, _ => this, EconomicZone.Id);
				return true;
			});
		}
	}

	// The receipt is written in the same transaction as the estate, bank and auction changes.
	// It also lets the caller resolve a lost COMMIT reply without paying or selling twice.
	private T CivilTransaction<T>(Func<T> action)
	{
		if (LoanService.GuardingSettlement)
		{
			return action();
		}

		var receipt = Guid.NewGuid().ToString("N");
		try
		{
			return LoanService.GuardedTransaction(Gameworld, () =>
			{
				LoanService.OnRollback(CaptureCivilRollback());
				var result = action();
				var record = CivilCase(this) ?? throw new InvalidOperationException("The civil estate record is missing.");
				record.TransactionReceipt = receipt;
				SaveCivilCase(this, record);
				return result;
			}, _ =>
			{
				using var independent = FMDB.BeginIndependentScope(requireWrites: true);
				using var handle = new FMDB();
				return CivilRegistry.For(Gameworld)
					.GetFresh<CivilDeathCase>(EconomicZone.Id, "DeathCase", Id.ToString(CultureInfo.InvariantCulture))
					?.TransactionReceipt == receipt;
			});
		}
		catch (Exception failure) when (LoanService.IsDatabaseFailure(failure))
		{
			return default!;
		}
	}

	private Action CaptureCivilRollback()
	{
		var restoreEstate = CaptureLendingRollback();
		var inheritor = _inheritor;
		var inheritorReference = _inheritorReference;
		var start = EstateStartTime;
		return () =>
		{
			restoreEstate();
			_inheritor = inheritor;
			_inheritorReference = inheritorReference;
			EstateStartTime = start;
		};
	}

	/// <summary>Revalidate a listed asset immediately before an auction can settle it.</summary>
	internal bool CivilSaleAllowed(IFrameworkItem item)
	{
		if (CivilCase(this) == null)
		{
			return true;
		}

		var asset = FindAsset(item);
		return EstateStatus == EstateStatus.Liquidating && !CivilReviewBlocked() &&
		       asset != null && CivilCanList(asset);
	}

	internal decimal CivilAssetValue(IEstateAsset asset)
	{
		var record = CivilCase(this);
		return record?.AssetValuations.TryGetValue(asset.Id, out var value) == true ? value : asset.AssumedValue;
	}

	private bool CivilCanHandleItem(IGameItem item)
	{
		if (CivilProtection.IsCourtHeld(item) || item.HasOwner &&
		    !item.Owner.FrameworkItemEquals(Id, FrameworkItemType) &&
		    !item.Owner.FrameworkItemEquals(CharacterInstanceIdentityComparer.IdentityId(Character), Character.FrameworkItemType))
		{
			return false;
		}

		if (CivilProtection.CanReleaseForEstate(this, item))
		{
			return true;
		}

		// An item in somebody else's possession cannot be collected remotely.
		return !CivilProtection.IsHeld(item) && item.Owner == this &&
		       item.ContainedIn == null && item.InInventoryOf == null && item.Location == null;
	}

	private static bool HasForeignContents(IGameItem item)
	{
		// A container is valued and sold on its own. Its contents require separate receipts.
		return item.GetItemType<IContainer>()?.Contents.Any() == true;
	}

	private decimal CivilRealisedCash() => Assets
		.Where(x => x.IsLiquidated)
		.Sum(x => x.LiquidatedValue ?? 0M) + Wages.WageService.Realised(this);

	private decimal CivilCashRequired() => Claims
		.Where(x => x.Status == ClaimStatus.Approved && !ClaimTransfersSpecificAsset(x))
		.Sum(x => Math.Max(0M, x.Amount));

	private bool CivilSecuredTarget(IEstateAsset asset) => Claims.Any(x =>
		x.Status == ClaimStatus.Approved && x.IsSecured && x.TargetItem != null &&
		x.TargetItem.FrameworkItemEquals(asset.Asset.Id, asset.Asset.FrameworkItemType) &&
		LoanService.IsSecuredEstateLoanClaim(x));

	private bool CivilProtectedBequest(IEstateAsset asset) => Claims.Any(x =>
		x.Status == ClaimStatus.Approved && ClaimTransfersSpecificAsset(x) &&
		x.TargetItem.FrameworkItemEquals(asset.Asset.Id, asset.Asset.FrameworkItemType));

	private bool CivilCanList(IEstateAsset asset)
	{
		if (asset.IsTransferred || asset.IsLiquidated || CivilAssetValue(asset) <= 0M ||
		    CivilProtectedBequest(asset))
		{
			return false;
		}

		if (!CivilSecuredTarget(asset) && CivilRealisedCash() >= CivilCashRequired())
		{
			return false;
		}

		return asset.Asset switch
		{
			IGameItem item => CivilCanHandleItem(item) && !HasForeignContents(item) &&
			                  !item.DeepItems.Any(part => CourtService.IsRestrictedArticle(part,
				                  CourtService.Office(Gameworld, EconomicZone.Id))) &&
			                  (CivilSecuredTarget(asset) || !LoanService.SecuresOutstandingLoan(item)),
			Property.IProperty => asset.OwnershipShare >= 1M,
			_ => false
		};
	}

	private void AdvanceCivilLiquidation()
	{
		if (CivilReviewBlocked())
		{
			return;
		}

		if (!LoanService.GuardingSettlement)
		{
			CivilTransaction(() =>
			{
				AdvanceCivilLiquidation();
				return true;
			});
			return;
		}

		// Use liquid funds first. A specific bequest is never converted to cash here.
		foreach (var asset in Assets.Where(x => !x.IsTransferred && !x.IsLiquidated).ToList())
		{
			if (CivilRealisedCash() >= CivilCashRequired() || CivilProtectedBequest(asset) ||
			    asset.Asset is not IBankAccount account || account.Currency != EconomicZone.Currency)
			{
				continue;
			}

			var value = Math.Max(0M, account.CurrentBalance);
			if (value <= 0M || !account.IsAccountOwner(Character))
			{
				continue;
			}

			account.WithdrawFromTransaction(value, $"Estate liquidation for character {Character.Id}");
			LoanService.AdjustReserves(account.Bank, account.Currency, -value);
			account.SetStatus(BankAccountStatus.Closed);
			asset.IsLiquidated = true;
			asset.LiquidatedValue = value;
		}

		if (EconomicZone.EstateAuctionHouse is not { } auctionHouse || HasPendingLiquidationLots ||
		    Gameworld.AuctionHouses.Any(x => x.OwesSeller(this)))
		{
			return;
		}

		var candidate = Assets.Where(CivilCanList)
			.Where(x => AssetNeedsAuctionListing(x))
			.OrderByDescending(CivilSecuredTarget)
			.ThenBy(CivilAssetValue)
			.ThenBy(x => x.Id)
			.FirstOrDefault();
		if (candidate != null)
		{
			TryCreateAuctionListing(auctionHouse, candidate, CivilAssetValue(candidate), null);
		}
	}

	private bool CivilLiquidationReady()
	{
		if (HasPendingLiquidationLots || Gameworld.AuctionHouses.Any(x => x.OwesSeller(this)))
		{
			return false;
		}

		if (CivilRealisedCash() >= CivilCashRequired() &&
		    !Assets.Any(x => !x.IsTransferred && !x.IsLiquidated && CivilSecuredTarget(x)))
		{
			return true;
		}

		// Unpriced, inaccessible or unsold goods need a recorded ruling before a shortfall is accepted.
		return CivilCase(this)?.AllowShortfall == true;
	}

	private bool CivilCanTransferAll()
	{
		return Assets.Where(x => !x.IsTransferred && !x.IsLiquidated).All(x => x.Asset switch
		{
			IGameItem item => CivilCanHandleItem(item),
			IBankAccount account => account.IsAccountOwner(Character),
			Property.IProperty property => property.PropertyOwners.Any(y =>
				y.Owner.FrameworkItemEquals(CharacterInstanceIdentityComparer.IdentityId(Character), Character.FrameworkItemType) ||
				y.Owner.FrameworkItemEquals(Id, FrameworkItemType)),
			_ => false
		});
	}

	/// <summary>Close a reversed death only while the original title can still be restored.</summary>
	internal bool ReconcileRevival(ICharacter actor, string reason)
	{
		if (!actor.IsAdministrator() || string.IsNullOrWhiteSpace(reason) ||
		    CharacterInstanceIdentityComparer.SameIdentity(Character, actor))
		{
			return false;
		}

		return CivilTransaction(() =>
		{
			var record = CivilCase(this);
			if (record is not { Initialised: true, RevivalRecorded: true, RevivalReconciled: false } ||
			    Character.Status != CharacterStatus.Active || Character.State.HasFlag(CharacterState.Dead) ||
			    !Character.IsPrimaryInstance || CharacterInstanceIdentityComparer.IdentityId(Character) != record.CharacterId ||
			    EstateStatus is EstateStatus.EstateWill or EstateStatus.Cancelled ||
			    HasPendingLiquidationLots || Gameworld.AuctionHouses.Any(x => x.OwesSeller(this)) ||
			    Claims.Any(x => CivilOfficerInterested(actor, x)))
			{
				return false;
			}

			if (EstateStatus == EstateStatus.Finalised && !Wages.WageService.ReconcileRevival(this))
			{
				return false;
			}

			if (EstateStatus != EstateStatus.Finalised)
			{
				// An executed payment, disputed title or lender's claim needs separate
				// resolution. Never reverse money, convey land or extinguish a debt here.
				if (!record.HeldForRevival || Payouts.Any() || CourtService.AwaitingCourtDisposition(this) ||
				    Claims.Any(x => x.IsSecured || x.Status == ClaimStatus.NotAssessed) ||
				    Assets.Any(x => x.IsTransferred || x.IsLiquidated || x.Asset == null ||
					    x.Asset is Property.IProperty property && property.PropertyOwners.Any(o => o.Owner == this) ||
					    x.Asset is IGameItem item && (item.Deleted || item.Destroyed || CivilProtection.IsCourtHeld(item) ||
						    item.HasOwner && !item.IsOwnedBy(this) && !item.IsOwnedBy(Character))))
				{
					return false;
				}

				using var handle = new FMDB();
				if (FMDB.Context.LendingContracts.Any(x => x.EstateId == Id) || !Wages.WageService.ReconcileRevival(this)) return false;
				foreach (var item in Assets.Select(x => x.Asset).OfType<IGameItem>().Where(x => x.IsOwnedBy(this)))
				{
					item.SetOwner(Character);
				}

				EstateStatus = EstateStatus.Cancelled;
				FinalisationDate = EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime;
				Changed = true;
				foreach (var claimant in Claims.Select(x => x.Claimant).OfType<ICharacter>().Distinct())
				{
					NotifyCivilParty(this, claimant, $"Probate case #{Id} closed following a revival. No payment was made on your claim.");
				}
			}

			record.HeldForRevival = false;
			record.RevivalReconciled = true;
			AppendRuling(record, actor, "Revival confirmed", reason);
			SaveCivilCase(this, record);
			MortuaryService.ReviewRevival(this, actor, true, reason);
			return true;
		});
	}

	internal bool RecordCivilRuling(ICharacter actor, string reason, bool releaseHold, bool allowShortfall)
	{
		return CivilTransaction(() => RecordCivilRulingCore(actor, reason, releaseHold, allowShortfall));
	}

	private bool RecordCivilRulingCore(ICharacter actor, string reason, bool releaseHold, bool allowShortfall)
	{
		var record = CivilCase(this);
		if (record == null || !record.Initialised && !releaseHold || string.IsNullOrWhiteSpace(reason) ||
		    EstateStatus is EstateStatus.Finalised or EstateStatus.Cancelled)
		{
			return false;
		}

		if (releaseHold && (!record.HeldForRevival || !Character.State.HasFlag(CharacterState.Dead) ||
		    record.CorpseId <= 0 || Character.Corpse?.Parent.Id != record.CorpseId))
		{
			return false;
		}

		if (allowShortfall && (EstateStatus != EstateStatus.Liquidating || record.HeldForRevival ||
		    HasPendingLiquidationLots || Gameworld.AuctionHouses.Any(x => x.OwesSeller(this)) ||
		    Claims.Any(x => x.Status == ClaimStatus.NotAssessed) ||
		    EconomicZone.EstateAuctionHouse != null && Assets.Any(x => CivilCanList(x) && AssetNeedsAuctionListing(x))))
		{
			return false;
		}

		record.HeldForRevival = releaseHold ? false : record.HeldForRevival;
		if (releaseHold)
		{
			record.RevivalRecorded = false;
			MortuaryService.ReviewRevival(this, actor, false, reason);
		}
		record.AllowShortfall = allowShortfall || record.AllowShortfall;
		AppendRuling(record, actor, releaseHold ? "Release hold" : "Accept shortfall", reason);
		SaveCivilCase(this, record);
		return true;
	}

	internal bool SetCivilValuation(IEstateAsset asset, decimal value, ICharacter actor, string reason)
	{
		return CivilTransaction(() => SetCivilValuationCore(asset, value, actor, reason));
	}

	private bool SetCivilValuationCore(IEstateAsset asset, decimal value, ICharacter actor, string reason)
	{
		var record = CivilCase(this);
		if (record is not { Initialised: true } || !Assets.Contains(asset) || value <= 0M || string.IsNullOrWhiteSpace(reason) ||
		    EstateStatus is EstateStatus.EstateWill or EstateStatus.Finalised or EstateStatus.Cancelled ||
		    asset.IsTransferred || asset.IsLiquidated || record.HeldForRevival)
		{
			return false;
		}

		record.AssetValuations[asset.Id] = value;
		record.AllowShortfall = false;
		AppendRuling(record, actor, "Valuation", $"Asset #{asset.Id} at {value}: {reason}");
		SaveCivilCase(this, record);
		return true;
	}

	internal bool SetCivilInheritor(IFrameworkItem inheritor, ICharacter actor, string reason)
	{
		return CivilTransaction(() => SetCivilInheritorCore(inheritor, actor, reason));
	}

	private bool SetCivilInheritorCore(IFrameworkItem inheritor, ICharacter actor, string reason)
	{
		var record = CivilCase(this);
		if (record is not { Initialised: true } || record.HeldForRevival || string.IsNullOrWhiteSpace(reason) ||
		    inheritor is not (ICharacter or IClan) ||
		    EstateStatus is EstateStatus.Finalised or EstateStatus.Cancelled ||
		    inheritor is ICharacter character &&
		    (character.IsGuest || !character.IsPrimaryInstance || character.State.HasFlag(CharacterState.Dead) ||
		     CharacterInstanceIdentityComparer.SameIdentity(character, Character)))
		{
			return false;
		}

		SetInheritor(inheritor);
		Changed = true;
		if (inheritor is ICharacter heir)
		{
			NotifyCivilParty(this, heir, $"A probate ruling names you as heir of estate #{Id}. Visit the probate office for information.");
		}
		AppendRuling(record, actor, "Inheritor", $"{inheritor.FrameworkItemType} #{inheritor.Id}: {reason}");
		SaveCivilCase(this, record);
		return true;
	}

	private bool CivilInheritorValid()
	{
		if (_inheritorReference != null && Inheritor == null)
		{
			return false;
		}

		if (Inheritor is ICharacter character &&
		    (character.State.HasFlag(CharacterState.Dead) || CharacterInstanceIdentityComparer.SameIdentity(character, Character)))
		{
			return false;
		}

		return Inheritor != null || ResolveInheritor() != null;
	}

	private static void AppendRuling(CivilDeathCase record, ICharacter? actor, string action, string reason)
	{
		var at = DateTime.UtcNow;
		long? actorId = actor == null ? null : CharacterInstanceIdentityComparer.IdentityId(actor);
		record.LastRuling = reason;
		record.LastRulingBy = actorId;
		record.LastRulingUtc = at;
		record.Rulings.Add(new CivilEstateRuling { Utc = at, ActorId = actorId, Action = action, Reason = reason });
	}

	internal bool SubmitCivilClaim(ICharacter actor, decimal amount, string reason, IEstateAsset? asset, bool evidence)
	{
		return CivilTransaction(() =>
		{
			var record = CivilCase(this);
			if (actor.IsGuest || !actor.IsPrimaryInstance || record is not { Initialised: true } || record.HeldForRevival ||
			    EstateStatus != EstateStatus.ClaimPhase || string.IsNullOrWhiteSpace(reason) ||
			    FinalisationDate != null && EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime >= FinalisationDate ||
			    asset != null && (!Assets.Contains(asset) || asset.IsTransferred || asset.IsLiquidated) ||
			    !evidence && amount < 0M)
			{
				return false;
			}

			if (evidence && Claims.Any(x => record.EvidenceClaimIds.Contains(x.Id) &&
			    x.Status == ClaimStatus.NotAssessed && x.Claimant is ICharacter claimant &&
			    CharacterInstanceIdentityComparer.SameIdentity(claimant, actor) && x.Reason.EqualTo(reason)))
			{
				return false;
			}

			var claim = new EstateClaim(this, actor, amount, reason, ClaimStatus.NotAssessed, false, asset?.Asset);
			AddClaim(claim);
			if (evidence)
			{
				record.EvidenceClaimIds.Add(claim.Id);
				SaveCivilCase(this, record);
			}
			return true;
		});
	}

	private static bool CivilOfficerInterested(ICharacter actor, IEstateClaim claim) =>
		claim.Claimant is ICharacter person && CharacterInstanceIdentityComparer.SameIdentity(person, actor) ||
		claim.Claimant is IClan clan && actor.ClanMemberships.Any(x => !x.IsArchivedMembership && x.Clan == clan);

	internal bool LinkCivilEvidence(ICharacter actor, long claimId, IEstateAsset asset, string reason)
	{
		return CivilTransaction(() =>
		{
			var record = CivilCase(this);
			var claim = Claims.FirstOrDefault(x => x.Id == claimId);
			if (record is not { Initialised: true } || record.HeldForRevival ||
			    EstateStatus is not (EstateStatus.ClaimPhase or EstateStatus.Liquidating) ||
			    !record.EvidenceClaimIds.Contains(claimId) || record.EvidenceClaimLinks.ContainsKey(claimId) ||
			    claim == null || claim.Status != ClaimStatus.NotAssessed || claim.Claimant == null ||
			    CivilOfficerInterested(actor, claim) || !Assets.Contains(asset) || asset.IsTransferred || asset.IsLiquidated || string.IsNullOrWhiteSpace(reason))
			{
				return false;
			}

			var linked = new EstateClaim(this, claim.Claimant, Math.Max(0M, CivilAssetValue(asset)),
				claim.Reason, ClaimStatus.NotAssessed, false, asset.Asset);
			AddClaim(linked);
			claim.Status = ClaimStatus.Rejected;
			claim.StatusReason = $"Linked to claim #{linked.Id}. {reason}";
			UpdateClaim(claim);
			record.EvidenceClaimLinks[claimId] = linked.Id;
			record.AllowShortfall = false;
			AppendRuling(record, actor, "Link evidence", $"Claim #{claimId} linked to claim #{linked.Id} for asset #{asset.Id}: {reason}");
			SaveCivilCase(this, record);
			NotifyClaimantIfCharacter(claim);
			return true;
		});
	}

	internal bool AssessCivilClaim(ICharacter actor, IEstateClaim claim, bool approve, string reason)
	{
		return CivilTransaction(() =>
		{
			var record = CivilCase(this);
			if (record is not { Initialised: true } || record.HeldForRevival ||
			    EstateStatus is not (EstateStatus.ClaimPhase or EstateStatus.Liquidating) ||
			    string.IsNullOrWhiteSpace(reason) || !_claims.Contains(claim) || LoanService.IsEstateLoanClaim(claim) ||
			    CivilOfficerInterested(actor, claim) || approve && claim.Claimant == null)
			{
				return false;
			}

			if (approve && record.EvidenceClaimIds.Contains(claim.Id))
			{
				return false; // Evidence must be linked to a verified estate asset before approval.
			}

			if (approve && claim.TargetItem == null)
			{
				using var handle = new FMDB();
				if (FMDB.Context.EstateClaims.Any(x => x.Id == claim.Id && x.TargetId != null))
				{
					return false;
				}
			}

			if (approve && claim.TargetItem != null && claim.Claimant is ICharacter recipient &&
			    (recipient.State.HasFlag(CharacterState.Dead) || CharacterInstanceIdentityComparer.SameIdentity(recipient, Character)))
			{
				return false;
			}

			if (approve && claim.TargetItem != null)
			{
				var asset = FindAsset(claim.TargetItem);
				if (asset == null || asset.IsTransferred || asset.IsLiquidated ||
				    Claims.Any(x => x.Id != claim.Id && x.Status == ClaimStatus.Approved &&
				        x.TargetItem != null && x.TargetItem.FrameworkItemEquals(
				            claim.TargetItem.Id, claim.TargetItem.FrameworkItemType)))
				{
					return false;
				}
			}

			claim.Status = approve ? ClaimStatus.Approved : ClaimStatus.Rejected;
			claim.StatusReason = reason;
			UpdateClaim(claim);
			record.AllowShortfall = false;
			AppendRuling(record, actor, $"Claim #{claim.Id} {claim.Status}", reason);
			SaveCivilCase(this, record);
			NotifyClaimantIfCharacter(claim);
			return true;
		});
	}

	/// <summary>Complete a legacy interrupted intake after an officer reconciles the inventory.</summary>
	internal bool RecoverCivilIntake(ICharacter actor, string reason)
	{
		return CivilTransaction(() =>
		{
			var record = CivilCase(this);
			if (record is not { Initialised: false } || record.HeldForRevival ||
			    string.IsNullOrWhiteSpace(reason) ||
			    EstateStatus is EstateStatus.EstateWill or EstateStatus.Finalised or EstateStatus.Cancelled ||
			    Assets.Any(x => x.IsTransferred || x.IsLiquidated) ||
			    HasPendingLiquidationLots || Gameworld.AuctionHouses.Any(x => x.OwesSeller(this)))
			{
				return false;
			}

			// Inventory is reconciled with declare/exclude before the officer attests to it.
			// Match existing debts by stable references, regardless of the recorded amount.
			foreach (var account in Gameworld.BankAccounts.Where(x =>
			         x.Bank.EconomicZone == EconomicZone && x.IsAccountOwner(Character)))
			{
				var amount = Math.Max(0M, account.CurrentMonthFees + Math.Max(0M, -account.CurrentBalance));
				if (amount > 0M && !Claims.Any(x => x.IsSecured && x.TargetItem != null &&
				    x.TargetItem.FrameworkItemEquals(account.Id, account.FrameworkItemType)))
				{
					AddClaim(new EstateClaim(this, account.Bank, amount,
						$"Secured bank debt for account {account.AccountReference}", ClaimStatus.NotAssessed, true, account));
				}
			}

			var locationZone = Character.Location == null ? null : DetermineZone(Gameworld, Character.Location);
			var debtZone = locationZone?.EstatesEnabled == true ? locationZone : OfficeForZone(EconomicZone) != null ? EconomicZone : null;
			if (debtZone == EconomicZone)
			{
				foreach (var loc in Gameworld.LineOfCreditAccounts.Where(x => x.IsAccountOwner(Character)))
				{
					if (loc.OutstandingBalance > 0M && !Claims.Any(x => x.IsSecured && x.TargetItem == null &&
					    x.Claimant?.FrameworkItemEquals(loc.Id, loc.FrameworkItemType) == true))
					{
						AddClaim(new EstateClaim(this, loc, loc.OutstandingBalance,
							$"Outstanding line of credit debt for {loc.AccountName}", ClaimStatus.NotAssessed, true));
					}
				}
			}

			LoanService.CreateEstateClaims(Character, _ => this, EconomicZone.Id);
			LoanService.RecordDeath(Character, true);
			if (EstateStatus == EstateStatus.Liquidating ||
			    EstateStatus == EstateStatus.ClaimPhase && FinalisationDate != null &&
			    EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime >= FinalisationDate)
			{
				EstateStatus = EstateStatus.ClaimPhase;
				FinalisationDate = EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime + EconomicZone.EstateClaimPeriodLength;
				Changed = true;
			}

			record.Initialised = true;
			record.AllowShortfall = false;
			AppendRuling(record, actor, "Recover intake", reason);
			SaveCivilCase(this, record);
			return true;
		});
	}

	internal bool CollectCivilPayout(ICharacter actor, IReadOnlyList<IEstatePayout> payouts,
		Dictionary<ICoin, int> coins)
	{
		if (CivilCase(this) is not { Initialised: true } || payouts.Count == 0 ||
		    payouts.Any(x => x.Estate.Id != Id || x.IsCollected) ||
		    payouts.Any(x => !x.Recipient.FrameworkItemEquals(payouts[0].Recipient.Id, payouts[0].Recipient.FrameworkItemType)))
		{
			return false;
		}

		var recipient = payouts[0].Recipient;
		var authorised = recipient is ICharacter person && CharacterInstanceIdentityComparer.SameIdentity(person, actor) ||
		                 recipient is IClan clan && actor.ClanMemberships.Any(x => !x.IsArchivedMembership && x.Clan == clan &&
			                 (x.NetPrivileges.HasFlag(ClanPrivilegeType.CanManageBankAccounts) ||
			                  x.NetPrivileges.HasFlag(ClanPrivilegeType.CanManageEstates)));
		if (!authorised)
		{
			return false;
		}

		return CivilTransaction(() =>
		{
			var now = EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime;
			foreach (var payout in payouts)
			{
				payout.CollectedDate = now;
				if (CivilCase(this) is { } record)
				{
					AppendRuling(record, actor, "Payout collected", $"Payout #{payout.Id} for {recipient.FrameworkItemType} #{recipient.Id}.");
					SaveCivilCase(this, record);
				}
			}

			var payment = LoanService.PrepareCashPayment(actor, EconomicZone.Currency, coins,
				"Your probate payment is on the ground at the office.");
			payment.SetOwner(recipient);
			return true;
		});
	}

	internal bool DeclareCivilItem(IGameItem item, ICharacter actor, string reason)
	{
		return CivilTransaction(() => DeclareCivilItemCore(item, actor, reason));
	}

	/// <summary>Receive a cleared exhibit directly into the deceased's sealed effects. The clerk never takes title.</summary>
	internal void AcceptCourtReturn(ICharacter actor, IGameItem item, long receipt)
	{
		if (!LoanService.GuardingSettlement || EstateStatus is not (EstateStatus.Undiscovered or EstateStatus.ClaimPhase) ||
		    CivilCase(this) is not { Initialised: true, HeldForRevival: false, RevivalRecorded: false })
			throw new InvalidOperationException("This estate cannot receive an exhibit.");

		LoanService.OnRollback(CaptureCivilRollback());
		var pieces = item.DeepItems.Distinct().ToList();
		foreach (var part in pieces.Where(x => !x.HasOwner || x.IsOwnedBy(Character)))
		{
			if (!DeclareCivilItemCore(part, actor, $"Court receipt #{receipt}.", true))
				throw new InvalidOperationException("There is a conflict of title on the exhibit.");
		}

		MortuaryService.ReceiveCourtReturn(this, actor, item, receipt);
	}

	private bool DeclareCivilItemCore(IGameItem item, ICharacter actor, string reason, bool courtReturn = false)
	{
		var record = CivilCase(this);
		if (record == null || record.HeldForRevival ||
		    !courtReturn && EstateStatus != EstateStatus.ClaimPhase && (record.Initialised || EstateStatus is not (EstateStatus.Undiscovered or EstateStatus.Liquidating)) ||
		    string.IsNullOrWhiteSpace(reason) || CivilProtection.IsCourtHeld(item) ||
		    item.HasOwner && !item.Owner.FrameworkItemEquals(
			    CharacterInstanceIdentityComparer.IdentityId(Character), Character.FrameworkItemType) ||
		    FindAsset(item) != null ||
		    Gameworld.Estates.Where(x => x.Id != Id && x.EstateStatus is not (EstateStatus.Finalised or EstateStatus.Cancelled or EstateStatus.EstateWill))
			    .Any(x => x.Assets.Any(a => !a.IsTransferred && !a.IsLiquidated &&
				    a.Asset.FrameworkItemEquals(item.Id, item.FrameworkItemType))))
		{
			return false;
		}

		AddAsset(new EstateAsset(this, item, !item.HasOwner));
		AppendRuling(record, actor, "Declare asset", $"Item #{item.Id}: {reason}");
		SaveCivilCase(this, record);
		return true;
	}

	internal bool ExcludeCivilAsset(IEstateAsset asset, ICharacter actor, string reason)
	{
		return CivilTransaction(() => ExcludeCivilAssetCore(asset, actor, reason));
	}

	private bool ExcludeCivilAssetCore(IEstateAsset asset, ICharacter actor, string reason)
	{
		var record = CivilCase(this);
		if (record == null || record.HeldForRevival || !Assets.Contains(asset) || string.IsNullOrWhiteSpace(reason) ||
		    EstateStatus is EstateStatus.Finalised or EstateStatus.Cancelled || asset.IsTransferred || asset.IsLiquidated ||
		    asset.Asset is IGameItem item && item.Owner == this ||
		    asset.Asset is Property.IProperty property && property.PropertyOwners.Any(x => x.Owner == this))
		{
			return false;
		}

		foreach (var claim in Claims.Where(x => x.TargetItem != null &&
			         x.TargetItem.FrameworkItemEquals(asset.Asset.Id, asset.Asset.FrameworkItemType)))
		{
			claim.Status = ClaimStatus.Rejected;
			claim.StatusReason = $"Asset excluded from this estate. {reason}";
			NotifyClaimantIfCharacter(claim);
		}

		RemoveAsset(asset);
		if (asset is EstateAsset native)
		{
			native.Delete();
		}

		record.AllowShortfall = false;
		AppendRuling(record, actor, "Exclude asset", $"Asset #{asset.Id}: {reason}");
		SaveCivilCase(this, record);
		return true;
	}

	private void NotifyClaimantIfCharacter(IEstateClaim claim)
	{
		if (claim.Claimant is ICharacter claimant)
		{
			NotifyCivilParty(this, claimant, $"Your claim #{claim.Id} on estate #{Id} has been reviewed. Visit the probate office for the ruling.");
		}
	}
}
