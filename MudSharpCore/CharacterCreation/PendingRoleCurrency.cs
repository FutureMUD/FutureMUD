#nullable enable
using Microsoft.EntityFrameworkCore;
using MudSharp.CharacterCreation.Roles;
using MudSharp.Database;
using MudSharp.Economy;
using MudSharp.Economy.Analytics;
using MudSharp.Economy.Currency;
using MudSharp.Effects;
using NativeBody = MudSharp.Body.Implementations.Body;

namespace MudSharp.CharacterCreation;

internal sealed class PendingRoleCurrency : Effect
{
	private readonly Dictionary<long, decimal> _amounts;
	private bool _available;
	private bool _collecting;
	private PendingRoleCurrency(ICharacter owner, Dictionary<long, decimal> amounts) : base(owner)
	{
		_amounts = amounts;
	}

	private PendingRoleCurrency(XElement xml, IPerceivable owner) : base(xml, owner)
	{
		var data = xml.Element("Effect")!;
		_amounts = data.Elements("RoleCurrencyGrant").ToDictionary(x => (long)x.Attribute("currency")!, x => (decimal)x);
		_available = (bool?)data.Attribute("available") ?? false;
	}

	public static void InitialiseEffectType() => RegisterFactory(nameof(PendingRoleCurrency), (xml, owner) => new PendingRoleCurrency(xml, owner));
	protected override string SpecificEffectType => nameof(PendingRoleCurrency);
	public override bool SavingEffect => true;
	protected override XElement SaveDefinition() => new("Effect", new XAttribute("available", _available),
		_amounts.Select(x => new XElement("RoleCurrencyGrant", new XAttribute("currency", x.Key), x.Value)));
	public override string Describe(IPerceiver voyeur) => "Has an outstanding starting allowance.";

	internal static Dictionary<long, decimal> Grants(IEnumerable<IChargenRole> roles) =>
		roles.DistinctBy(r => r.Id).SelectMany(r => r.StartingCurrency).Where(x => x.Value > 0)
			.GroupBy(x => x.Key.Id).ToDictionary(g => g.Key, g => g.Sum(x => x.Value));

	internal static Dictionary<long, decimal> CombinedGrants(IEnumerable<IChargenRole> roles, IEnumerable<ChargenBenefit> benefits)
	{
		var amounts = Grants(roles);
		foreach (var grant in benefits.Where(x => x.Type == ChargenBenefitType.Currency))
			amounts[grant.Target] = amounts.GetValueOrDefault(grant.Target) + grant.Amount;
		return amounts;
	}

	internal static void RegisterAtApproval(ICharacter character, IEnumerable<ChargenBenefit>? benefits = null)
	{
		var amounts = CombinedGrants(character.Roles, benefits ?? []);
		if (amounts.Count == 0) return;
		character.AddEffect(new PendingRoleCurrency(character, amounts));
		// CommitApproval saves this snapshot with the approved application.
		FMDB.Context.Characters.Find(character.Id)!.EffectData = character.SaveEffects().ToString();
	}

	internal static void OnEntry(ICharacter character)
	{
		if (character.EffectsOfType<PendingRoleCurrency>().FirstOrDefault() is not { } pending) return;
		if (!pending._available)
		{
			pending._available = true;
			character.EffectsChanged = true;
		}
		pending.Collect(character);
	}

	internal static void Claim(ICharacter character)
	{
		if (character.EffectsOfType<PendingRoleCurrency>().FirstOrDefault() is not { _available: true } pending)
		{
			character.OutputHandler.Send("You have no starting allowance available to collect.");
			return;
		}
		pending.Collect(character);
	}

	private void Collect(ICharacter actor)
	{
		if (_collecting || !actor.IsPrimaryInstance || actor.Body is not NativeBody body) return;
		_collecting = true;
		try
		{
			foreach (var (id, amount) in _amounts.ToArray())
			{
				var currency = actor.Gameworld.Currencies.Get(id);
				if (currency is null)
				{
					actor.OutputHandler.Send("A starting currency is unavailable. Your allowance is pending. Please contact staff.");
					continue;
				}
				var label = currency.Describe(amount, CurrencyDescriptionPatternType.ShortDecimal);
				if (CoinsForGrant(currency, amount) is not { } coins)
				{
					actor.OutputHandler.Send($"Your allowance of {label} cannot be issued in the available denominations. Please contact staff.");
					continue;
				}
				if (body.PrepareStartingCurrency(currency, coins) is not { } placement)
				{
					actor.OutputHandler.Send($"Your allowance of {label} is pending. Open a bag with room, lighten your load or free a hand, then type {"claimallowance".ColourCommand()}.");
					continue;
				}
				if (Deliver(actor, currency, amount, placement))
					actor.OutputHandler.Send($"Your starting allowance of {label} is {placement.Destination}.");
			}
		}
		finally { _collecting = false; }
	}

	internal static Dictionary<ICoin, int>? CoinsForGrant(ICurrency currency, decimal amount)
	{
		try
		{
			var coins = currency.FindCoinsForAmount(amount, out var exact);
			return exact && coins.Count > 0 ? coins : null;
		}
		catch (ArithmeticException)
		{
			// An oversized award or invalid zero denomination must remain pending.
			return null;
		}
	}

	private bool Deliver(ICharacter actor, ICurrency currency, decimal amount, NativeBody.StartingCurrencyPlacement placement)
	{
		var world = actor.Gameworld;
		world.SaveManager.Flush();
		using var scope = new FMDB();
		var relational = FMDB.Context.Database.IsRelational();
		var commitSent = false;
		var applied = false;
		try
		{
			using var independent = relational ? FMDB.BeginIndependentScope(requireWrites: true) : null;
			using var database = new FMDB();
			var db = FMDB.Context;
			using var transaction = relational ? db.Database.BeginTransaction(System.Data.IsolationLevel.Serializable) : null;
			var row = db.Characters.Single(x => x.Id == actor.Id);
			if (!ContainsGrant(row.EffectData, currency.Id))
			{
				// An older in-memory copy cannot reissue a settled entitlement.
				FinishCurrency(actor, currency.Id);
				return false;
			}
			applied = true;
			placement.Apply();
			FinishCurrency(actor, currency.Id);
			row.EffectData = actor.SaveEffects().ToString();
			EconomicActivityAttribution.RecordCurrencyCreated(world, EconomicActivityType.StartingRoleCurrency,
				currency, amount, actor.Id, actor.FrameworkItemType, actor.Id, "Character",
				EconomicActivityAttribution.ResolveEconomicZoneId(world, actor));
			world.SaveManager.Flush();
			db.SaveChanges();
			commitSent = transaction is not null;
			transaction?.Commit();
		}
		catch
		{
			if (!applied) throw;
			// Release the original transaction before checking its receipt on a new connection.
			if (!commitSent || StillOwed(actor.Id, currency.Id))
			{
				placement.Undo();
				if (_amounts.Count == 0 && !actor.EffectsOfType<PendingRoleCurrency>().Contains(this)) actor.AddEffect(this);
				_amounts[currency.Id] = amount;
				actor.EffectsChanged = true;
				throw;
			}
		}
		placement.Notify();
		return true;
	}

	private void FinishCurrency(ICharacter actor, long currencyId)
	{
		_amounts.Remove(currencyId);
		if (_amounts.Count == 0) actor.RemoveEffect(this);
		actor.EffectsChanged = true;
	}

	private static bool StillOwed(long characterId, long currencyId)
	{
		using var independent = FMDB.BeginIndependentScope(requireWrites: true);
		using var scope = new FMDB();
		var xml = FMDB.Context.Characters.AsNoTracking().Where(x => x.Id == characterId).Select(x => x.EffectData).Single();
		return ContainsGrant(xml, currencyId);
	}

	private static bool ContainsGrant(string xml, long currencyId) =>
		XElement.Parse(xml).Descendants("RoleCurrencyGrant").Any(x => (long)x.Attribute("currency")! == currencyId);
}
