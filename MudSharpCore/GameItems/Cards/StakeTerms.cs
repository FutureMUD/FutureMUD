#nullable enable

using MudSharp.Economy.Currency;

namespace MudSharp.GameItems.Cards;

/// <summary>Freeze the payee and the shift. A new tenant or a replacement keeper cannot inherit an offer.</summary>
internal sealed record HouseCharge(long Site, int Version, long Shift, string OwnerType, long OwnerId, decimal Fee)
{
	internal bool Valid => Site > 0 && Version > 0 && OwnerId > 0 && OwnerType.Length is > 0 and <= 50 && Fee > 0;

	internal XElement Save() => new("House", new XAttribute("site", Site), new XAttribute("version", Version),
		new XAttribute("shift", Shift), new XAttribute("ownerType", OwnerType),
		new XAttribute("owner", OwnerId), new XAttribute("fee", Fee));

	internal static HouseCharge Load(XElement xml) => new((long)xml.Attribute("site")!,
		(int)xml.Attribute("version")!, (long)xml.Attribute("shift")!, (string)xml.Attribute("ownerType")!,
		(long)xml.Attribute("owner")!, (decimal)xml.Attribute("fee")!);
}

internal sealed record UnlicensedOffer(long Operation, int Version, long KeeperId, int Seat, long Law,
	HouseCharge? House = null)
{
	internal bool Valid => Operation > 0 && Version > 0 && KeeperId > 0 && Law > 0 &&
		(House is null ? Seat > 0 : Seat == 0 && House.Valid);

	internal XElement Save() => new("Unlicensed", new XAttribute("operation", Operation),
		new XAttribute("version", Version), new XAttribute("keeper", KeeperId),
		new XAttribute("seat", Seat), new XAttribute("law", Law), House?.Save());

	internal static UnlicensedOffer Load(XElement xml) => new((long)xml.Attribute("operation")!,
		(int)xml.Attribute("version")!, (long)xml.Attribute("keeper")!, (int)xml.Attribute("seat")!,
		(long)xml.Attribute("law")!, xml.Elements("House").SingleOrDefault() is { } h ? HouseCharge.Load(h) : null);
}

/// <summary>Immutable quotation for one hand. Only the last confirmation can turn it into a funded round.</summary>
internal sealed record StakeTerms(long? Licence, long Currency, decimal Unit, decimal Quantum, string Keeper,
	UnlicensedOffer? Unlicensed = null)
{
	internal bool Licensed => Licence is > 0 && Unlicensed is null;
	internal bool Illicit => Licence is null && Unlicensed is { Valid: true };
	internal bool Professional => Illicit && Unlicensed!.House is not null;
	internal decimal Fee => Unlicensed?.House?.Fee ?? 0;

	internal bool Valid(int maximumCounters) =>
		(Licensed || Illicit) && Currency > 0 && Keeper.Length is > 0 and <= 200 &&
		ValidAmount(Unit, Quantum, maximumCounters) && Fee <= decimal.MaxValue - Unit &&
		ValidAmount(Unit + Fee, Quantum, maximumCounters);

	internal static bool ValidAmount(decimal unit, decimal quantum, int maximumCounters) =>
		unit > 0 && quantum > 0 && maximumCounters > 0 && unit <= decimal.MaxValue / maximumCounters &&
		unit % quantum == 0 && (quantum >= 1 ? unit / quantum <= int.MaxValue / maximumCounters :
			unit <= quantum * (int.MaxValue / maximumCounters));

	internal decimal Maximum(PracticeGame game) => game.Rules.Allowance * Unit + Fee;

	internal decimal Earned(PracticeGame game) =>
		game.Phase == PracticePhase.Finished && game.Result is not (PracticeResult.Cancelled or PracticeResult.Miss)
			? Fee * game.Players.Count
			: 0;

	internal string Money(IFuturemud world, decimal amount) =>
		world.Currencies.Get(Currency)?.Describe(amount, CurrencyDescriptionPatternType.ShortDecimal)
		?? $"currency #{Currency} ({amount})";

	internal XElement Save() => new("Stake", Licence.HasValue ? new XAttribute("licence", Licence) : null,
		new XAttribute("currency", Currency), new XAttribute("unit", Unit), new XAttribute("quantum", Quantum),
		new XAttribute("keeper", Keeper), Unlicensed?.Save());

	internal static StakeTerms Load(XElement xml) => new((long?)xml.Attribute("licence"),
		(long)xml.Attribute("currency")!, (decimal)xml.Attribute("unit")!,
		(decimal)xml.Attribute("quantum")!, (string)xml.Attribute("keeper")!,
		xml.Elements("Unlicensed").SingleOrDefault() is { } entry ? UnlicensedOffer.Load(entry) : null);

	// Split only the contested pot. A player's unused reserve and any unmatched bet belong to that player alone.
	internal Dictionary<int, decimal> Awards(PracticeGame game)
	{
		if (game.Phase != PracticePhase.Finished || game.Stake != this ||
		    !Valid(game.Rules.MaximumPlayers * game.Rules.Allowance))
		{
			throw new InvalidOperationException("A funded result is required.");
		}

		if (game.Result is PracticeResult.Cancelled or PracticeResult.Miss)
		{
			return game.Players.ToDictionary(p => p.Number, _ => Maximum(game));
		}

		var winners = game.Players.Where(p => p.Winner).Select(p => p.Number).ToHashSet();
		var units = (game.Pot - game.Unmatched) * Unit / Quantum;
		var share = decimal.Floor(units / winners.Count);
		var extra = units % winners.Count;
		var awards = game.Players.ToDictionary(p => p.Number, p => (p.AddedBet ? game.Unmatched : game.Rules.Bet) * Unit);
		var order = PracticeGame.Order(game.Players.Select(p => p.Number).ToList(), game.Lead, game.Rules.Clockwise);
		foreach (var number in order.Where(winners.Contains))
		{
			awards[number] += (share + (extra-- > 0 ? 1 : 0)) * Quantum;
		}

		if (awards.Values.Sum() + Earned(game) != Maximum(game) * game.Players.Count)
		{
			throw new InvalidOperationException("The game did not account for all reserved money.");
		}

		return awards;
	}
}
