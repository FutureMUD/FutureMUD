#nullable enable

using MudSharp.GameItems;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Time;

namespace MudSharp.Effects.Concrete;

/// <summary>Native effects pause on logout. Bound the remaining time by the original
/// calendar as well, so logging out cannot keep yesterday's meal eligible.</summary>
public abstract class MealEffect : Effect
{
	private string? _start;
	private double _gameSeconds;

	private protected MealEffect(ICharacter owner) : base(owner) { }

	private protected MealEffect(XElement xml, IPerceivable owner) : base(xml, owner)
	{
		_start = (string?)xml.Element("MealTime")?.Attribute("start");
		_gameSeconds = (double?)xml.Element("MealTime")?.Attribute("seconds") ?? 0;
	}

	internal void Begin(ICharacter diner, IClock clock, TimeSpan duration)
	{
		var calendar = diner.Location.Calendars.FirstOrDefault(x => x.FeedClock == clock);
		_start = calendar?.CurrentDateTime.GetDateTimeString();
		_gameSeconds = duration.TotalSeconds * clock.InGameSecondsPerRealSecond;
	}

	protected override XElement SaveDefinition() => new("MealTime",
		_start is null ? null : new XAttribute("start", _start), new XAttribute("seconds", _gameSeconds));

	public override void Login()
	{
		base.Login();
		// Worlds without a calendar still use the normal scheduled duration.
		if (_start is null) return;
		if (!MudDateTime.TryParseStored(_start, Gameworld, out var start, out _) || start?.Calendar is null)
		{
			Owner.RemoveEffect(this);
			return;
		}

		var now = start.Calendar.CurrentDateTime;
		var clock = start.Clock;
		double Seconds(MudDateTime moment) =>
			(moment.Time.Hours * (double)clock.MinutesPerHour + moment.Time.Minutes) * clock.SecondsPerMinute +
			moment.Time.Seconds;
		var elapsed = now.Date.SignedDaysDifference(start.Date) * (double)clock.HoursPerDay *
		              clock.MinutesPerHour * clock.SecondsPerMinute + Seconds(now) - Seconds(start);
		var left = (_gameSeconds - elapsed) / clock.InGameSecondsPerRealSecond;
		if (!double.IsFinite(left) || left < 0.001)
			Owner.RemoveEffect(this);
		else if (left < Gameworld.EffectScheduler.RemainingDuration(this).TotalSeconds)
			Owner.Reschedule(this, TimeSpan.FromSeconds(left));
	}
}

/// <summary>Each portion has its own saved timer. A nibble never renews an older contribution.</summary>
public sealed class MealPortion : MealEffect
{
	internal double Amount { get; }
	internal ItemQuality Grade { get; }

	internal MealPortion(ICharacter owner, double amount, ItemQuality grade) : base(owner)
	{
		Amount = amount;
		Grade = grade;
	}

	private MealPortion(XElement xml, IPerceivable owner) : base(xml, owner)
	{
		var portion = xml.Element("MealTime")!.Element("Portion")!;
		Amount = (double)portion.Attribute("amount")!;
		Grade = (ItemQuality)(int)portion.Attribute("grade")!;
	}

	public static void InitialiseEffectType() =>
		RegisterFactory("MealPortion", (xml, owner) => new MealPortion(xml, owner));

	protected override string SpecificEffectType => "MealPortion";
	public override bool SavingEffect => true;
	protected override XElement SaveDefinition()
	{
		var xml = base.SaveDefinition();
		xml.Add(new XElement("Portion", new XAttribute("amount", Amount), new XAttribute("grade", (int)Grade)));
		return xml;
	}

	public override string Describe(IPerceiver voyeur) =>
		$"Recent meal of {Amount.ToString("N2", voyeur)} satiation at {Grade.Describe()} quality.";
}

public sealed class WellFed : MealEffect, IStaminaRegenerationRateEffect, IScoreAddendumEffect
{
	internal WellFed(ICharacter owner) : base(owner) { }
	private WellFed(XElement xml, IPerceivable owner) : base(xml, owner) { }

	public static void InitialiseEffectType() =>
		RegisterFactory("WellFed", (xml, owner) => new WellFed(xml, owner));

	protected override string SpecificEffectType => "WellFed";
	public override bool SavingEffect => true;
	public bool ShowInScore => true;
	public bool ShowInHealth => true;
	public string ScoreAddendum => "You feel well fed. You recover stamina faster outside combat.".Colour(Telnet.BoldGreen);

	public override string Describe(IPerceiver voyeur) => "Well fed, recovering stamina faster outside combat.";

	private static double Bonus(IFuturemud world)
	{
		var bonus = world.GetStaticDouble("WellFedStaminaBonus");
		return double.IsFinite(bonus) && bonus > 0 ? bonus : 0;
	}

	public double Multiplier => Owner is ICharacter { Combat: null } &&
		Gameworld.GetStaticDouble("WellFedMinimumSatiation") > 0 ? 1.0 + Bonus(Gameworld) : 1.0;

	public override void ExpireEffect()
	{
		base.ExpireEffect();
		Owner.OutputHandler.Send("You no longer feel well fed.");
	}

	// A higher tier requires an entire meal of at least that quality.
	internal static ItemQuality MealGrade(IEnumerable<MealPortion> portions, double amount, ItemQuality grade,
		double minimum)
	{
		var great = grade >= ItemQuality.Great ? amount : 0;
		var veryGood = grade >= ItemQuality.VeryGood ? amount : 0;
		var good = grade >= ItemQuality.Good ? amount : 0;
		foreach (var portion in portions)
		{
			if (portion.Grade >= ItemQuality.Great) great += portion.Amount;
			if (portion.Grade >= ItemQuality.VeryGood) veryGood += portion.Amount;
			if (portion.Grade >= ItemQuality.Good) good += portion.Amount;
		}

		// Account for roundoff when a meal is taken one bite at a time.
		var threshold = minimum * (1.0 - 1e-10);
		if (great >= threshold) return ItemQuality.Great;
		if (veryGood >= threshold) return ItemQuality.VeryGood;
		return good >= threshold ? ItemQuality.Good : ItemQuality.Standard;
	}

	internal static void Record(ICharacter diner, IEdible food, double credited)
	{
		if (!double.IsFinite(credited) || credited <= 0 ||
		    food is not IPreparedFood { Parent.Quality: >= ItemQuality.Good } prepared) return;

		var world = diner.Gameworld;
		var minimum = world.GetStaticDouble("WellFedMinimumSatiation");
		if (!double.IsFinite(minimum) || minimum <= 0 || Bonus(world) <= 0 ||
		    prepared.Freshness != FoodFreshness.Fresh) return;

		var clock = diner.Location?.Clocks.FirstOrDefault();
		if (clock is null) return;
		var secondsPerHour = clock.SecondsPerMinute * (double)clock.MinutesPerHour / clock.InGameSecondsPerRealSecond;
		var portions = diner.EffectsOfType<MealPortion>().ToArray();
		var grade = MealGrade(portions, credited, prepared.Parent.Quality, minimum);
		var setting = grade switch
		{
			ItemQuality.Great => "WellFedGreatHours",
			ItemQuality.VeryGood => "WellFedVeryGoodHours",
			ItemQuality.Good => "WellFedGoodHours",
			_ => "WellFedMealHours"
		};
		var seconds = world.GetStaticDouble(setting) * secondsPerHour;
		if (!double.IsFinite(seconds) || seconds < 0.001 || seconds >= TimeSpan.MaxValue.TotalSeconds) return;
		var duration = TimeSpan.FromSeconds(seconds);
		if (grade < ItemQuality.Good)
		{
			var portion = new MealPortion(diner, credited, prepared.Parent.Quality);
			portion.Begin(diner, clock, duration);
			diner.AddEffect(portion, duration);
			return;
		}

		foreach (var portion in portions) diner.RemoveEffect(portion);
		if (diner.EffectsOfType<WellFed>().FirstOrDefault() is { } existing)
		{
			if (world.EffectScheduler?.RemainingDuration(existing) < duration)
				existing.Begin(diner, clock, duration);
			diner.RescheduleIfLonger(existing, duration);
			return;
		}

		var effect = new WellFed(diner);
		effect.Begin(diner, clock, duration);
		diner.AddEffect(effect, duration);
		diner.OutputHandler.Send(effect.ScoreAddendum);
	}
}
