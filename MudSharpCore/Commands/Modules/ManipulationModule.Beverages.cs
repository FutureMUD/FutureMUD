#nullable enable

using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Form.Material;

namespace MudSharp.Commands.Modules;

internal partial class ManipulationModule
{
	private const string DrinkSenseHelp = @"Examine a drink in an open vessel within reach. You may add #3on <table>#0 after the vessel.

	#3smell <vessel>#0 - smell the contents without taking a sip
	#3assess <vessel>#0 - judge strength, possible dilution and freshness by smell
	#3taste <vessel>#0 - swallow a small sample of up to five millilitres

#1Tasting exposes you to alcohol, drugs and other effects just like drinking.#0 An apparently ordinary smell or flavour never proves that a drink is safe.";

	[PlayerCommand("Smell", "smell")]
	[RequiredCharacterState(CharacterState.Able)]
	[DelayBlock("general", "You must first stop {0} before you can do that.")]
	[NoCombatCommand]
	[HelpInfo("smell", DrinkSenseHelp, AutoHelp.HelpArgOrNoArg)]
	protected static void Smell(ICharacter actor, string input) => ExamineDrink(actor, input, BeverageAction.Smell);

	[PlayerCommand("Taste", "taste")]
	[RequiredCharacterState(CharacterState.Able)]
	[DelayBlock("general", "You must first stop {0} before you can do that.")]
	[NoCombatCommand]
	[HelpInfo("taste", DrinkSenseHelp, AutoHelp.HelpArgOrNoArg)]
	protected static void Taste(ICharacter actor, string input) => ExamineDrink(actor, input, BeverageAction.Taste);

	[PlayerCommand("Assess", "assess")]
	[RequiredCharacterState(CharacterState.Able)]
	[DelayBlock("general", "You must first stop {0} before you can do that.")]
	[NoCombatCommand]
	[HelpInfo("assess", DrinkSenseHelp, AutoHelp.HelpArgOrNoArg)]
	protected static void Assess(ICharacter actor, string input) => ExamineDrink(actor, input, BeverageAction.Assess);

	private static void ExamineDrink(ICharacter actor, string command, BeverageAction action)
	{
		if (!TryParseDrinkCommand(command.RemoveFirstWord(), _ => false, out var parsed) ||
		    !string.IsNullOrEmpty(parsed.Amount) || !string.IsNullOrEmpty(parsed.Emote))
		{
			actor.Send(DrinkSenseHelp.SubstituteANSIColour());
			return;
		}
		if (!TryFindDrink(actor, parsed, out var vessel, out var table)) return;
		var (reachable, why) = actor.CanReachItem(vessel.Parent);
		if (!reachable)
		{
			actor.Send(why);
			return;
		}
		if (!vessel.IsOpen)
		{
			actor.Send("You must open it first.");
			return;
		}

		var taste = action == BeverageAction.Taste;
		if (taste ? (actor.GetPerception(actor.NaturalPerceptionTypes) & PerceptionTypes.Taste) == 0
		          : !actor.CanSmell(vessel.Parent))
		{
			actor.Send(taste ? "You cannot taste anything." : "You cannot smell anything.");
			return;
		}

		vessel.ResolveLiquidFreshness(DateTime.UtcNow);
		if (vessel.LiquidMixture is not { TotalVolume: > 0 } mixture || !double.IsFinite(mixture.TotalVolume))
		{
			actor.Send("There is nothing in it.");
			return;
		}

		// Keep a sensory snapshot even if the last sip empties the vessel. No information is
		// reported unless the ordinary drinking path accepts and actually consumes that sip.
		var sample = mixture.Instances.Select(x => x.Copy()).ToList();
		var target = vessel.Parent;
		if (taste)
		{
			var amount = Math.Min(mixture.TotalVolume, 0.005 / actor.Gameworld.UnitManager.BaseFluidToLitres);
			if (!double.IsFinite(amount) || amount <= 0 || !actor.Drink(vessel, table, amount, null)) return;
		}
		else
		{
			actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ lean|leans close to smell the contents of $0.",
				actor, target), flags: OutputFlags.SuppressObscured));
		}

		var outcome = BeverageAssessment.Check(actor, target, action);
		actor.Send(BeverageAssessment.Describe(sample, action, outcome).Colour(Telnet.Yellow));
		actor.AddEffect(new CommandDelay(actor, action.ToString(), "Give your senses a moment to recover."),
			TimeSpan.FromSeconds(10));
	}
}
