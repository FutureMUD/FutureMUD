using MudSharp.Events;
﻿using JetBrains.Annotations;
using MudSharp.Accounts;
using MudSharp.Body;
using MudSharp.Character.Heritage;
using MudSharp.Combat;
using MudSharp.Combat.Moves;
using MudSharp.Commands.Trees;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.Form.Characteristics;
using MudSharp.Form.Material;
using MudSharp.Framework.Units;
using MudSharp.Health;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Prototypes;
using MudSharp.PerceptionEngine.Lists;
using MudSharp.RPG.Checks;
using MudSharp.RPG.Law;
using MudSharp.Traps;
using MudSharp.Vehicles;
using System.Globalization;
using System.Text.RegularExpressions;
using static MudSharp.Effects.Concrete.Dragging;

#nullable enable annotations

namespace MudSharp.Commands.Modules;

internal partial class ManipulationModule : Module<ICharacter>
{
    private static readonly Regex EatRegex =
        new(
            @"^(?:(?:(?<all>all)|(?<bites>\d+))\s+)*(?<yield>yield\s+)*(?<food>[a-z0-9.]+)(?: from (?<container>[a-z0-9.]+))*(?: on (?<table>[a-z0-9.]+))*(?: \((?<emote>.+)\))*$",
            RegexOptions.IgnoreCase);

	public const string FillGasHelpText =
			"The #3fillgas#0 command allows you transfer gas from one container to another.\n\n" +
			"#3fillgas <vessel> <from vessel>#0 - fills as much gas as possible from one container to another\n" +
			"#3fillgas <vessel> <from vessel> <amount>#0 - fills a specific amount of gas";

	private static readonly Regex SpillCommandRegex =
		new(
			@"^(?<vessel>(?:[0-9]+\.)?[a-z.-]+)\s+" +
			@"(?:(?<self>self)(?=\s*(?:[0-9+.,(-]|$))|" +
			@"(?:(?<owner>\w*[a-zA-Z.-]+)\s+)?(?<target>(?:[0-9]+\.)?[a-z.@-]+)(?:\s+(?<subtarget>(?:[0-9]+\.)?[a-z.-]+))?)" +
			@"\s*(?<amount>[^(]+?)?\s*(?<emote>\(.*\))?$",
            RegexOptions.IgnoreCase);

	private static readonly Regex ArgumentsAndEmoteRegex =
		new("^(?<arguments>[^(]+)*\\s*(?:\\((?<emote>.+)\\))*$");

	private readonly record struct DrinkCommandArguments(string Target, string Amount, string Table, string Emote);

	private readonly record struct FillCommandArguments(string Target, string Owner, string From, string Amount, string Emote);

	private readonly record struct PourCommandArguments(string From, string Into, string Amount, string Emote);

	private readonly record struct WeaponPoisonOptions(bool CountSpecified, bool AllCount, int Count, double? Volume, PlayerEmote Emote);

	private ManipulationModule()
		: base("Manipulation")
	{
		IsNecessary = true;
	}

	public override int CommandsDisplayOrder => 5;

	public static ManipulationModule Instance { get; } = new();
	private static readonly IVehicleOperationalReadinessService VehicleReadinessService = new VehicleOperationalReadinessService();

	private static string JoinArguments(IEnumerable<string> arguments)
	{
		return string.Join(" ", arguments).Trim();
	}

	private static bool TryPopArgumentsAndEmote(string text, out List<string> arguments, out string emote)
	{
		arguments = new List<string>();
		emote = string.Empty;
		var ss = new StringStack(text);
		while (!ss.IsFinished)
		{
			var emoteText = ss.PopParentheses();
			if (!string.IsNullOrEmpty(emoteText))
			{
				emote = emoteText;
				return ss.IsFinished;
			}

			var argument = ss.PopSpeech();
			if (string.IsNullOrWhiteSpace(argument))
			{
				return false;
			}

			arguments.Add(argument);
		}

		return arguments.Any();
	}

	private static bool TryParseDrinkCommand(string text, Func<string, bool> isAmount,
		out DrinkCommandArguments arguments)
	{
		arguments = default;
		if (!TryPopArgumentsAndEmote(text, out var tokens, out var emote))
		{
			return false;
		}

		var table = string.Empty;
		var tableIndex = tokens.FindLastIndex(x => x.EqualTo("on"));
		if (tableIndex >= 0)
		{
			if (tableIndex != tokens.Count - 2)
			{
				return false;
			}

			table = tokens[tableIndex + 1];
			tokens = tokens.Take(tableIndex).ToList();
		}

		if (!tokens.Any())
		{
			return false;
		}

		string target;
		var amount = string.Empty;
		if (tokens.Count == 1)
		{
			target = tokens[0];
		}
		else
		{
			var leadingAmount = JoinArguments(tokens.Take(tokens.Count - 1));
			if (isAmount(leadingAmount))
			{
				amount = leadingAmount;
				target = tokens[^1];
			}
			else
			{
				target = tokens[0];
				amount = JoinArguments(tokens.Skip(1));
			}
		}

		arguments = new DrinkCommandArguments(target, amount, table, emote);
		return true;
	}

	private static bool TryParseFillCommand(string text, Func<string, bool> isAmount, bool allowOwner,
		out FillCommandArguments arguments)
	{
		arguments = default;
		if (!TryPopArgumentsAndEmote(text, out var tokens, out var emote) || tokens.Count < 2)
		{
			return false;
		}

		var target = tokens[0];
		var owner = string.Empty;
		var from = tokens[1];
		var amount = string.Empty;
		if (tokens.Count > 2)
		{
			var directAmount = JoinArguments(tokens.Skip(2));
			if (isAmount(directAmount) || !allowOwner)
			{
				amount = directAmount;
			}
			else
			{
				owner = tokens[1];
				from = tokens[2];
				amount = JoinArguments(tokens.Skip(3));
			}
		}

		arguments = new FillCommandArguments(target, owner, from, amount, emote);
		return true;
	}

	private static bool TryParsePourCommand(string text, out PourCommandArguments arguments)
	{
		arguments = default;
		if (!TryPopArgumentsAndEmote(text, out var tokens, out var emote))
		{
			return false;
		}

		var intoIndex = tokens.FindIndex(x => x.EqualTo("into"));
		if (intoIndex < 1 || intoIndex != tokens.Count - 2)
		{
			return false;
		}

		var amount = intoIndex > 1 ? JoinArguments(tokens.Take(intoIndex - 1)) : string.Empty;
		arguments = new PourCommandArguments(tokens[intoIndex - 1], tokens[intoIndex + 1], amount, emote);
		return true;
	}

	private static bool TryParseDrinkAmount(ICharacter character, string text, out double amount)
	{
		if (double.TryParse(text, out var multiplier) && multiplier > 0.0)
		{
			amount = character.Gameworld.GetStaticDouble("DefaultSipAmount") * multiplier;
			return true;
		}

		amount = character.Gameworld.UnitManager.GetBaseUnits(text.Trim(), UnitType.FluidVolume, out var success);
		return success && amount > 0.0;
	}

	private static bool IsFluidVolumeAmount(ICharacter character, string text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}

		var amount = character.Gameworld.UnitManager.GetBaseUnits(text.Trim(), UnitType.FluidVolume, out var success);
		return success && amount > 0.0;
	}

	private static string DescribeMeasurement(ICharacter actor, MeasurementResult result)
	{
		return actor.Gameworld.UnitManager.DescribeExact(result.ReportedValue, result.UnitType, actor).ColourValue();
	}

	private static bool TryParseCalibrationBias(ICharacter actor, IMeasuringInstrument instrument, string text,
		out double bias, out bool percentageBias)
	{
		if (text.Contains('%') || text.EndsWith("percent", StringComparison.InvariantCultureIgnoreCase) ||
		    text.EndsWith("percentage", StringComparison.InvariantCultureIgnoreCase))
		{
			percentageBias = true;
			return text.TryParsePercentage(actor.Account.Culture, out bias);
		}

		percentageBias = false;
		if (actor.Gameworld.UnitManager.TryGetBaseUnits(text, instrument.UnitType, actor, out bias))
		{
			return true;
		}

		return double.TryParse(text, actor, out bias);
	}

	[PlayerCommand("Seal", "seal")]
	[RequiredCharacterState(CharacterState.Able)]
	[DelayBlock("general", "You must first stop {0} before you can do that.")]
	[NoCombatCommand]
	[NoMovementCommand]
	[HelpInfo("seal",
		@"The #3seal#0 command is used to apply a seal stamp to an item with a sealable component.

The syntax is #3seal <target> with <stamp> [using <medium>]#0.", AutoHelp.HelpArgOrNoArg)]
	protected static void Seal(ICharacter actor, string command)
	{
		var ss = new StringStack(command.RemoveFirstWord());
		if (ss.IsFinished)
		{
			actor.OutputHandler.Send($"The syntax is {"seal <target> with <stamp> [using <medium>]".ColourCommand()}.");
			return;
		}

		var targetText = ss.PopSpeech();
		if (ss.IsFinished || !ss.PopSpeech().EqualTo("with"))
		{
			actor.OutputHandler.Send($"The syntax is {"seal <target> with <stamp> [using <medium>]".ColourCommand()}.");
			return;
		}

		var stampText = ss.PopSpeech();
		if (string.IsNullOrWhiteSpace(stampText))
		{
			actor.OutputHandler.Send("Which stamp do you want to use?");
			return;
		}

		string mediumText = string.Empty;
		if (!ss.IsFinished)
		{
			if (!ss.PopSpeech().EqualTo("using") || ss.IsFinished)
			{
				actor.OutputHandler.Send($"The syntax is {"seal <target> with <stamp> [using <medium>]".ColourCommand()}.");
				return;
			}

			mediumText = ss.SafeRemainingArgument;
		}

		var target = actor.TargetItem(targetText);
		if (target is null)
		{
			actor.OutputHandler.Send("You don't see anything like that to seal.");
			return;
		}

		var stampItem = actor.TargetItem(stampText);
		if (stampItem is null)
		{
			actor.OutputHandler.Send("You don't see any seal stamp like that.");
			return;
		}

		IGameItem? medium = null;
		if (!string.IsNullOrWhiteSpace(mediumText))
		{
			medium = actor.TargetItem(mediumText);
			if (medium is null)
			{
				actor.OutputHandler.Send("You don't see any sealing medium like that.");
				return;
			}
		}

		var sealable = target.GetItemType<ISealable>();
		if (sealable is null)
		{
			actor.OutputHandler.Send($"{target.HowSeen(actor, true)} is not something that can be sealed.");
			return;
		}

		var stamp = stampItem.GetItemType<ISealStamp>();
		if (stamp is null)
		{
			actor.OutputHandler.Send($"{stampItem.HowSeen(actor, true)} is not a seal stamp.");
			return;
		}

		var (truth, error) = actor.CanManipulateItem(target);
		if (!truth)
		{
			actor.OutputHandler.Send(error);
			return;
		}

		(truth, error) = actor.CanManipulateItem(stampItem);
		if (!truth)
		{
			actor.OutputHandler.Send(error);
			return;
		}

		if (medium is not null)
		{
			(truth, error) = actor.CanManipulateItem(medium);
			if (!truth)
			{
				actor.OutputHandler.Send(error);
				return;
			}
		}

		if (!sealable.CanSeal(actor, stamp, medium, out error))
		{
			actor.OutputHandler.Send(error);
			return;
		}

		sealable.Seal(actor, stamp, medium);
		actor.OutputHandler.Handle(medium is null
			? new EmoteOutput(new Emote("@ seal|seals $0 with $1.", actor, target, stampItem))
			: new EmoteOutput(new Emote("@ seal|seals $0 with $1 using $2.", actor, target, stampItem, medium)));
	}

	[PlayerCommand("Break", "break")]
	[RequiredCharacterState(CharacterState.Able)]
	[DelayBlock("general", "You must first stop {0} before you can do that.")]
	[NoCombatCommand]
	[NoMovementCommand]
	[HelpInfo("break seal", @"The #3break seal#0 command breaks an item's seal without otherwise opening, reading or altering it. This may leave evidence through the item's seal state.

	The syntax is:

	#3break seal <sealed item>#0", AutoHelp.HelpArgOrNoArg)]
	protected static void Break(ICharacter actor, string command)
	{
		var ss = new StringStack(command.RemoveFirstWord());
		if (ss.IsFinished || !ss.PopSpeech().EqualTo("seal"))
		{
			actor.OutputHandler.Send($"The syntax is {"break seal <target>".ColourCommand()}.");
			return;
		}

		if (ss.IsFinished)
		{
			actor.OutputHandler.Send("Which sealed item do you want to break the seal on?");
			return;
		}

		var target = actor.TargetItem(ss.SafeRemainingArgument);
		if (target is null)
		{
			actor.OutputHandler.Send("You don't see anything like that to break a seal on.");
			return;
		}

		var sealable = target.GetItemType<ISealable>();
		if (sealable is null)
		{
			actor.OutputHandler.Send($"{target.HowSeen(actor, true)} is not something that can be sealed.");
			return;
		}

		var (truth, error) = actor.CanManipulateItem(target);
		if (!truth)
		{
			actor.OutputHandler.Send(error);
			return;
		}

		if (!sealable.BreakSeal(actor, "manually broken"))
		{
			actor.OutputHandler.Send($"{target.HowSeen(actor, true)} is not currently sealed.");
		}
	}

	[PlayerCommand("Inspect", "inspect")]
	[HelpInfo("inspect",
		@"The #3inspect#0 command supports focused item inspections.

	#3inspect seal <target>#0 - inspects seal state and impression metadata
	#3inspect calibration <instrument>#0 - inspects measuring-instrument calibration
	#3inspect toxin [character]#0 - with Sense Toxin, inspects active and latent drug poison", AutoHelp.HelpArgOrNoArg)]
	protected static void Inspect(ICharacter actor, string command)
	{
		var ss = new StringStack(command.RemoveFirstWord());
		switch (ss.PopForSwitch())
		{
			case "seal":
				InspectSeal(actor, ss);
				return;
			case "calibration":
			case "calibrate":
			case "cal":
				InspectCalibration(actor, ss);
				return;
			case "toxin":
				InspectToxin(actor, ss);
				return;
			default:
				actor.OutputHandler.Send($"The syntax is {"inspect seal <target>".ColourCommand()}, {"inspect calibration <instrument>".ColourCommand()}, or {"inspect toxin [character]".ColourCommand()}.");
				return;
		}
	}

	private static void InspectToxin(ICharacter actor, StringStack ss)
	{
		if (!actor.EffectsOfType<ISensePoisonEffect>().Any(x => x.Applies()))
		{
			actor.OutputHandler.Send("You have no magical sense for hidden toxins.");
			return;
		}

		var target = ss.IsFinished ? actor : actor.TargetActor(ss.SafeRemainingArgument);
		if (target is null)
		{
			actor.OutputHandler.Send("You do not see that character here.");
			return;
		}

		actor.OutputHandler.Send(DrugDosageDescriber.DescribeActiveAndLatentDrugDosages(target, actor, includeEmptyMessage: true));
	}

	private static void InspectSeal(ICharacter actor, StringStack ss)
	{
		if (ss.IsFinished)
		{
			actor.OutputHandler.Send("Which item do you want to inspect the seal on?");
			return;
		}

		var target = actor.TargetItem(ss.SafeRemainingArgument);
		if (target is null)
		{
			actor.OutputHandler.Send("You don't see anything like that to inspect a seal on.");
			return;
		}

		var sealable = target.GetItemType<ISealable>();
		if (sealable is null)
		{
			actor.OutputHandler.Send($"{target.HowSeen(actor, true)} is not something that can be sealed.");
			return;
		}

		actor.OutputHandler.Send(sealable.InspectSeal(actor));
	}

	private static void InspectCalibration(ICharacter actor, StringStack ss)
	{
		if (ss.IsFinished)
		{
			actor.OutputHandler.Send("Which measuring instrument do you want to inspect?");
			return;
		}

		var target = actor.TargetItem(ss.SafeRemainingArgument);
		if (target is null)
		{
			actor.OutputHandler.Send("You don't see any measuring instrument like that.");
			return;
		}

		var instrument = target.GetItemType<IMeasuringInstrument>();
		if (instrument is null)
		{
			actor.OutputHandler.Send($"{target.HowSeen(actor, true)} is not a measuring instrument.");
			return;
		}

		actor.OutputHandler.Send(instrument.InspectCalibration(actor));
	}

	[PlayerCommand("Compare", "compare")]
	[HelpInfo("compare", @"The #3compare seal#0 command compares a sealed item's impression with a seal stamp or another sealed item to determine whether they match.

	The syntax is:

	#3compare seal <sealed item> with <stamp|sealed item>#0", AutoHelp.HelpArgOrNoArg)]
	protected static void Compare(ICharacter actor, string command)
	{
		var ss = new StringStack(command.RemoveFirstWord());
		if (ss.IsFinished || !ss.PopSpeech().EqualTo("seal"))
		{
			actor.OutputHandler.Send($"The syntax is {"compare seal <sealed item> with <stamp|sealed item>".ColourCommand()}.");
			return;
		}

		if (ss.IsFinished)
		{
			actor.OutputHandler.Send("Which sealed item do you want to compare?");
			return;
		}

		var sealedText = ss.PopSpeech();
		if (ss.IsFinished || !ss.PopSpeech().EqualTo("with") || ss.IsFinished)
		{
			actor.OutputHandler.Send($"The syntax is {"compare seal <sealed item> with <stamp|sealed item>".ColourCommand()}.");
			return;
		}

		var comparisonText = ss.SafeRemainingArgument;
		var sealedItem = actor.TargetItem(sealedText);
		if (sealedItem is null)
		{
			actor.OutputHandler.Send("You don't see any sealed item like that.");
			return;
		}

		var sealable = sealedItem.GetItemType<ISealable>();
		if (sealable?.CurrentSeal is null)
		{
			actor.OutputHandler.Send($"{sealedItem.HowSeen(actor, true)} does not have any seal impression to compare.");
			return;
		}

		var comparisonItem = actor.TargetItem(comparisonText);
		if (comparisonItem is null)
		{
			actor.OutputHandler.Send("You don't see anything like that to compare against.");
			return;
		}

		var stamp = comparisonItem.GetItemType<ISealStamp>();
		var otherSealable = comparisonItem.GetItemType<ISealable>();
		var matches = stamp is not null
			? sealable.SealMatches(stamp)
			: otherSealable is not null && sealable.SealMatches(otherSealable);
		if (stamp is null && otherSealable is null)
		{
			actor.OutputHandler.Send($"{comparisonItem.HowSeen(actor, true)} is neither a seal stamp nor an item with a seal impression.");
			return;
		}

		actor.OutputHandler.Send(matches
			? $"{sealedItem.HowSeen(actor, true)} appears to match {comparisonItem.HowSeen(actor)}."
			: $"{sealedItem.HowSeen(actor, true)} does not appear to match {comparisonItem.HowSeen(actor)}.");
	}

	[PlayerCommand("Weigh", "weigh")]
	[RequiredCharacterState(CharacterState.Able)]
	[DelayBlock("general", "You must first stop {0} before you can do that.")]
	[NoCombatCommand]
	[NoMovementCommand]
	[HelpInfo("weigh", @"The #3weigh#0 command weighs an item using a suitable measuring instrument that you can manipulate.

	The syntax is:

	#3weigh <item> on <instrument>#0", AutoHelp.HelpArgOrNoArg)]
	protected static void Weigh(ICharacter actor, string command)
	{
		var ss = new StringStack(command.RemoveFirstWord());
		if (ss.IsFinished)
		{
			actor.OutputHandler.Send($"The syntax is {"weigh <item> on <instrument>".ColourCommand()}.");
			return;
		}

		var targetText = ss.PopSpeech();
		if (ss.IsFinished || !ss.PopSpeech().EqualTo("on") || ss.IsFinished)
		{
			actor.OutputHandler.Send($"The syntax is {"weigh <item> on <instrument>".ColourCommand()}.");
			return;
		}

		var target = actor.TargetItem(targetText);
		if (target is null)
		{
			actor.OutputHandler.Send("You don't see anything like that to weigh.");
			return;
		}

		var instrumentItem = actor.TargetItem(ss.SafeRemainingArgument);
		if (instrumentItem is null)
		{
			actor.OutputHandler.Send("You don't see any weighing instrument like that.");
			return;
		}

		var instrument = instrumentItem.GetItemType<IMeasuringInstrument>();
		if (instrument is null || instrument.Mode != MeasuringInstrumentMode.Weight)
		{
			actor.OutputHandler.Send($"{instrumentItem.HowSeen(actor, true)} is not a weighing instrument.");
			return;
		}

		var (truth, error) = actor.CanManipulateItem(instrumentItem);
		if (!truth)
		{
			actor.OutputHandler.Send(error);
			return;
		}

		if (!instrument.CanMeasure(actor, target, out error))
		{
			actor.OutputHandler.Send(error);
			return;
		}

		var result = instrument.Measure(actor, target);
		actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ weigh|weighs $0 on $1.", actor, target, instrumentItem)));
		actor.OutputHandler.Send($"{target.HowSeen(actor, true)} weighs {DescribeMeasurement(actor, result)} according to {instrumentItem.HowSeen(actor)}.");
	}

	[PlayerCommand("Measure", "measure")]
	[RequiredCharacterState(CharacterState.Able)]
	[DelayBlock("general", "You must first stop {0} before you can do that.")]
	[NoCombatCommand]
	[NoMovementCommand]
	[HelpInfo("measure", @"The #3measure#0 command measures an item with a compatible instrument. Current instruments can report weight or fluid volume; length measurement is not available.

	The syntax is:

	#3measure <target> with <instrument>#0", AutoHelp.HelpArgOrNoArg)]
	protected static void Measure(ICharacter actor, string command)
	{
		var ss = new StringStack(command.RemoveFirstWord());
		if (ss.IsFinished)
		{
			actor.OutputHandler.Send($"The syntax is {"measure <target> with <instrument>".ColourCommand()}.");
			return;
		}

		var targetText = ss.PopSpeech();
		if (ss.IsFinished || !ss.PopSpeech().EqualTo("with") || ss.IsFinished)
		{
			actor.OutputHandler.Send($"The syntax is {"measure <target> with <instrument>".ColourCommand()}.");
			return;
		}

		var target = actor.TargetItem(targetText);
		if (target is null)
		{
			actor.OutputHandler.Send("You don't see anything like that to measure.");
			return;
		}

		var instrumentItem = actor.TargetItem(ss.SafeRemainingArgument);
		if (instrumentItem is null)
		{
			actor.OutputHandler.Send("You don't see any measuring instrument like that.");
			return;
		}

		var instrument = instrumentItem.GetItemType<IMeasuringInstrument>();
		if (instrument is null)
		{
			actor.OutputHandler.Send($"{instrumentItem.HowSeen(actor, true)} is not a measuring instrument.");
			return;
		}

		var (truth, error) = actor.CanManipulateItem(instrumentItem);
		if (!truth)
		{
			actor.OutputHandler.Send(error);
			return;
		}

		if (!instrument.CanMeasure(actor, target, out error))
		{
			actor.OutputHandler.Send(error);
			return;
		}

		var result = instrument.Measure(actor, target);
		actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ measure|measures $0 with $1.", actor, target, instrumentItem)));
		var verb = result.Mode == MeasuringInstrumentMode.FluidVolume ? "contains" : "measures";
		actor.OutputHandler.Send($"{target.HowSeen(actor, true)} {verb} {DescribeMeasurement(actor, result)} according to {instrumentItem.HowSeen(actor)}.");
	}

	[PlayerCommand("Calibrate", "calibrate")]
	[RequiredCharacterState(CharacterState.Able)]
	[DelayBlock("general", "You must first stop {0} before you can do that.")]
	[NoCombatCommand]
	[NoMovementCommand]
	[HelpInfo("calibrate",
		@"The #3calibrate#0 command honestly calibrates a measuring instrument or deliberately calibrates it wrong.

	#3calibrate <instrument>#0
	#3calibrate <instrument> wrong <+/-amount|+/-percent>#0", AutoHelp.HelpArgOrNoArg)]
	protected static void Calibrate(ICharacter actor, string command)
	{
		var ss = new StringStack(command.RemoveFirstWord());
		if (ss.IsFinished)
		{
			actor.OutputHandler.Send($"The syntax is {"calibrate <instrument>".ColourCommand()} or {"calibrate <instrument> wrong <+/-amount|+/-percent>".ColourCommand()}.");
			return;
		}

		var instrumentItem = actor.TargetItem(ss.PopSpeech());
		if (instrumentItem is null)
		{
			actor.OutputHandler.Send("You don't see any measuring instrument like that.");
			return;
		}

		var instrument = instrumentItem.GetItemType<IMeasuringInstrument>();
		if (instrument is null)
		{
			actor.OutputHandler.Send($"{instrumentItem.HowSeen(actor, true)} is not a measuring instrument.");
			return;
		}

		var (truth, error) = actor.CanManipulateItem(instrumentItem);
		if (!truth)
		{
			actor.OutputHandler.Send(error);
			return;
		}

		if (ss.IsFinished)
		{
			instrument.Calibrate(actor);
			actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ calibrate|calibrates $0.", actor, instrumentItem)));
			return;
		}

		if (!ss.PopSpeech().EqualTo("wrong") || ss.IsFinished)
		{
			actor.OutputHandler.Send($"The syntax is {"calibrate <instrument>".ColourCommand()} or {"calibrate <instrument> wrong <+/-amount|+/-percent>".ColourCommand()}.");
			return;
		}

		if (!TryParseCalibrationBias(actor, instrument, ss.SafeRemainingArgument, out var bias, out var percentageBias))
		{
			actor.OutputHandler.Send($"The bias must be a percentage or a {instrument.UnitType.DescribeEnum().ToLowerInvariant()} amount.");
			return;
		}

		if (!instrument.CalibrateWrong(actor, bias, percentageBias, out error))
		{
			actor.OutputHandler.Send(error);
			return;
		}

		actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ calibrate|calibrates $0 with a bad measure.", actor, instrumentItem)));
		actor.OutputHandler.Send(percentageBias
			? $"{instrumentItem.HowSeen(actor, true)} is now deliberately biased by {bias.ToString("P2", actor).ColourValue()}."
			: $"{instrumentItem.HowSeen(actor, true)} is now deliberately biased by {actor.Gameworld.UnitManager.DescribeExact(bias, instrument.UnitType, actor).ColourValue()}.");
	}

	private static bool CheckItemMovementPermission(ICharacter actor, IGameItem item)
	{
		if (Dragging.AllowsItemMovement(actor, item)) return true;
		actor.Send("You are not permitted to move that item.");
		return false;
	}

	[PlayerCommand("Haul", "haul")]
    [RequiredCharacterState(CharacterState.Able)]
    [DelayBlock("general", "drag", "You must first stop {0} before you can do that.")]
    [NoCombatCommand]
    [NoHideCommand]
    [NoMovementCommand]
    [HelpInfo("haul",
        @"This command is used to move something on the ground in your location to a container also in your location, for example if something is too heavy for you to lift. You must still be able to drag the item to do this; if you are currently dragging the item, your helpers will count towards this. The syntax is #3haul <item> <container>#0.

You can also use this command to remove similarly large items from containers. In this case the syntax is #3haul out <item> <container>#0.",
        AutoHelp.HelpArgOrNoArg)]
    protected static void Haul(ICharacter actor, string command)
    {
        if (!actor.CanPerformManualAction(out var manualReason))
        {
            actor.Send(manualReason);
            return;
        }

        StringStack ss = new(command.RemoveFirstWord());

        if (ss.PeekSpeech().EqualTo("out"))
        {
            HaulOut(actor, ss);
            return;
        }

        IGameItem targetItem = actor.TargetLocalItem(ss.PopSpeech());
        if (targetItem == null)
        {
            actor.Send("You don't see anything like that to haul anywhere.");
            return;
        }

        if (ss.IsFinished)
        {
            actor.Send("Which container do you want to haul that into?");
            return;
        }

        IGameItem targetContainer = actor.TargetLocalItem(ss.PopSpeech());
        if (targetContainer == null)
        {
            actor.Send("You don't see any container like that to haul anything into.");
            return;
        }

        IContainer container = targetContainer.GetItemType<IContainer>();
        if (container == null)
        {
            actor.Send($"{targetContainer.HowSeen(actor, true)} is not a container.");
            return;
        }

        if (!actor.Location.CanGet(targetItem, actor))
        {
            actor.Send(actor.Location.WhyCannotGet(targetItem, actor));
            return;
        }

        if (!actor.Location.CanGet(targetContainer, actor))
        {
            actor.Send(actor.Location.WhyCannotGet(targetContainer, actor));
            return;
        }

        if (!container.CanPut(targetItem))
        {
            switch (container.WhyCannotPut(targetItem))
            {
                case WhyCannotPutReason.NotContainer:
                    actor.Send($"{targetContainer.HowSeen(actor, true)} is not a container.");
                    return;
                case WhyCannotPutReason.ContainerClosed:
                    actor.Send($"{targetContainer.HowSeen(actor, true)} is closed.");
                    return;
                case WhyCannotPutReason.ContainerFull:
                    actor.Send($"{targetItem.HowSeen(actor, true)} will not fit in {targetContainer.HowSeen(actor)}.");
                    return;
                case WhyCannotPutReason.ItemTooLarge:
                    actor.Send(
                        $"{targetItem.HowSeen(actor, true)} is too large to fit in {targetContainer.HowSeen(actor)}.");
                    return;
                case WhyCannotPutReason.NotCorrectItemType:
                    actor.Send(
                        $"{targetItem.HowSeen(actor, true)} is not the right item type to go into {targetContainer.HowSeen(actor)}.");
                    return;
                case WhyCannotPutReason.CantPutContainerInItself:
                    actor.Send("You cannot put a container inside itself.");
                    return;
                case WhyCannotPutReason.ContainerFullButCouldAcceptLesserQuantity:
                    actor.Send($"{targetItem.HowSeen(actor, true)} will not fit in {targetContainer.HowSeen(actor)}, but could fit a lesser quantity of that item.");
                    return;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        var vehicle = targetItem.GetItemType<IVehicleExterior>()?.Vehicle;
        if (vehicle?.Occupants.Any() == true)
        {
            actor.Send($"You cannot haul {targetItem.HowSeen(actor)} into {targetContainer.HowSeen(actor)} while it is occupied.");
            return;
        }

		if (!CheckItemMovementPermission(actor, targetItem)) return;
        DragTarget dragging = targetItem.EffectsOfType<DragTarget>().FirstOrDefault();
        if (dragging?.TheDrag.CharacterDraggers.Contains(actor) == true)
        {
            double dragCapacity = dragging.TheDrag.Draggers.Sum(x =>
                (x.Character.MaximumDragWeight - x.Character.Body.ExternalItems.Sum(y => y.Weight)) *
                (x.Aid?.EffortMultiplier ?? 1.0));
            if (dragCapacity < targetItem.Weight)
            {
                actor.Send(
                    $"{(dragging.Drag.Draggers.Count() > 1 ? "You and your helpers" : "You")} are unable to drag {targetItem.HowSeen(actor)} into {targetContainer.HowSeen(actor)}.");
                return;
            }
        }
        else if (!actor.Body.CanGet(targetItem, 0))
        {
            actor.Send(actor.Body.WhyCannotGet(targetItem, 0));
            return;
        }

        actor.OutputHandler.Handle(new EmoteOutput(
            new Emote(
                $"@{((dragging?.Drag.Draggers.Count() ?? 0) > 1 ? " and &0's helpers" : "")} {((dragging?.Drag.Draggers.Count() ?? 0) > 1 ? "haul" : "haul|hauls")} $1 into $2.",
                actor, actor, targetItem, targetContainer), flags: OutputFlags.InnerWrap));
		if (!CheckItemMovementPermission(actor, targetItem)) return;
        container.Put(actor, targetItem);
        targetItem.Get(null);
    }

    private static void HaulOut(ICharacter actor, StringStack ss)
    {
        if (!actor.CanPerformManualAction(out var manualReason))
        {
            actor.Send(manualReason);
            return;
        }

        ss.PopSpeech();
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which item do you want to haul out from somewhere?");
            return;
        }

        string targetItemText = ss.PopSpeech();
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("What container do you want to haul that out of?");
            return;
        }

        IGameItem targetContainer = actor.TargetLocalItem(ss.PopSpeech());
        if (targetContainer == null)
        {
            actor.OutputHandler.Send("You don't see anything like that here to haul things out of.");
            return;
        }

        IContainer targetAsContainer = targetContainer.GetItemType<IContainer>();
        if (targetAsContainer == null)
        {
            actor.OutputHandler.Send($"{targetContainer.HowSeen(actor, true)} is not a container.");
            return;
        }

        if (!actor.Location.CanGetAccess(targetContainer, actor))
        {
            actor.OutputHandler.Send(actor.Location.WhyCannotGetAccess(targetContainer, actor));
            return;
        }

        if (targetContainer.GetItemType<IOpenable>()?.IsOpen == false)
        {
            actor.OutputHandler.Send(
                $"You can't haul anything out of {targetContainer.HowSeen(actor)} because it is closed.");
            return;
        }

        IGameItem targetItem = targetAsContainer.Contents.GetFromItemListByKeyword(targetItemText, actor);
        if (targetItem == null)
        {
            actor.OutputHandler.Send($"You don't see anything like that in {targetContainer.HowSeen(actor)}.");
            return;
        }

        if (!ItemManipulationGuard.CanManipulate(actor, out var reachReason, targetContainer, targetItem))
        {
            actor.Send(reachReason);
            return;
        }

		if (!CheckItemMovementPermission(actor, targetItem)) return;
        if (!targetAsContainer.CanTake(actor, targetItem, 0))
        {
            actor.Send(actor.Body.WhyCannotGet(targetItem, targetContainer, 0));
            return;
        }

        actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ haul|hauls $1 out of $2.", actor, actor, targetItem,
            targetContainer)));
		if (!CheckItemMovementPermission(actor, targetItem)) return;
        targetAsContainer.Take(targetItem);
        targetItem.RoomLayer = actor.RoomLayer;
        targetItem.InsertAtSource(actor, true);
    }

    [PlayerCommand("Style", "style")]
    [RequiredCharacterState(CharacterState.Able)]
    [DelayBlock("general", "You must first stop {0} before you can do that.")]
    [NoCombatCommand]
    [NoHideCommand]
    [NoMovementCommand]
    [HelpInfo("style", @"The #3style#0 command is used to change a characteristic of yourself or someone else, typically a hairstyle.

The options that you will have available to you will be limited by your relevant skill - you may need to have a higher skill to do certain options. Your target will also need to consider you an ally or consent to you changing their style. You may additionally need specific tools like scissors, combs, or more specialised equipment to do certain kinds of styles.

You should support the use of this command with roleplay showing how you go about doing the change.

The syntax is as follows:

	#3style <person>#0 - see what characteristics that person has available to style
	#3style <person> <characteristic>#0 - see the options for styling them
	#3style <person> <characteristic> <new value>#0 - style the person's characteristic.", AutoHelp.HelpArg)]
    protected static void Style(ICharacter actor, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());
        if (ss.IsFinished || ss.Peek().EqualTo("?") || ss.Peek().EqualTo("help"))
        {
            actor.Send($"The correct syntax is {"style <person> <characteristic> <value>".Colour(Telnet.Yellow)}.");
            return;
        }

        ICharacter target = actor.TargetActor(ss.PopSpeech());
        if (target == null)
        {
            actor.Send("You don't see anyone like that.");
            return;
        }

        if (ss.IsFinished)
        {
            actor.Send(
                $"Which characteristic of theirs did you want to style? Available options are: {target.CharacteristicDefinitions.Where(x => x.Type == CharacteristicType.Growable).Select(x => $"{x.Name.Colour(Telnet.Green)} ({x.Pattern})").ListToString()}.");
            return;
        }

        string text = ss.PopSpeech();
        ICharacteristicDefinition definition = target.CharacteristicDefinitions.Where(x => x.Type == CharacteristicType.Growable)
                               .FirstOrDefault(x => x.MatchesPattern(text) || x.Name.Equals(text));
        if (definition == null)
        {
            actor.Send("There is no characteristic like that possessed by them that can be styled.");
            return;
        }

        List<IGrowableCharacteristicValue> possibleStyles = target.PossibleStyles(definition).ToList();
        if (ss.IsFinished)
        {
            if (!possibleStyles.Any())
            {
                actor.Send(
                    $"{target.HowSeen(actor, true)} doesn't have any possible styles for {definition.Name.Colour(Telnet.Yellow)}.");
                return;
            }

            IGrowableCharacteristicValue current = target.Body.GetCharacteristic(definition, null) as IGrowableCharacteristicValue;
            ITag universal = actor.Gameworld.Tags.Get(actor.Gameworld.GetStaticLong("UniversalStyleToolTagId"));
            ITag different = actor.Gameworld.Tags.Get(actor.Gameworld.GetStaticLong("DifferentGrowthStyleToolTagId"));
            StringBuilder sb = new(
                $"{target.HowSeen(actor, true)} could have the following possible styles for {definition.Name.Colour(Telnet.Yellow)}:");
            sb.AppendLine();
            sb.Append(
                StringUtilities.GetTextTable(
                    from pstyle in possibleStyles
                    orderby pstyle.GrowthStage, pstyle.Name
                    let tool = pstyle.StyleToolTag ?? universal
                    let dtool = current.GrowthStage != pstyle.GrowthStage ? different : null
                    select new[]
                    {
                        pstyle.Name,
                        pstyle.GetBasicValue,
                        pstyle.StyleDifficulty.Describe(),
                        tool == null && dtool == null
                            ? "None"
                            : new[] { tool, dtool }.SelectNotNull(x => x?.Name.A_An_RespectPlurals(true).TitleCase())
                                                   .ListToString(),
                        pstyle.GrowthStage.ToString("N0", actor)
                    },
                    new[]
                    {
                        "Name",
                        "Basic",
                        "Difficulty",
                        "Tools",
                        "Length"
                    },
                    actor.LineFormatLength,
                    colour: Telnet.Green,
                    unicodeTable: actor.Account.UseUnicode
                )
            );
            actor.Send(sb.ToString());
            return;
        }

        text = ss.SafeRemainingArgument;
        IGrowableCharacteristicValue style = possibleStyles.FirstOrDefault(x => x.GetValue.EqualTo(text));
        if (style == null)
        {
            actor.Send(
                $"That is not a valid style. {"style <person> <characteristic>".Colour(Telnet.Yellow)} to see a list of possible styles.");
            return;
        }

        actor.Style(target, definition, style);
    }

    internal static bool ShouldCheckAbduction(ICharacter actor, ICharacter target, bool ally)
    {
        if (ally || target.CombinedEffectsOfType<InCustodyOfEnforcer>().Any(x => x.Enforcer == actor))
        {
            return false;
        }

        // Moving an unconscious, unrestrained casualty is ambiguous. Leave intent to a witnessed charge.
        return !target.State.HasFlag(CharacterState.Unconscious) ||
               target.Body.EffectsOfType<IRestraintEffect>().Any(x => x.Applies());
    }

    [PlayerCommand("Drag", "drag")]
    [RequiredCharacterState(CharacterState.Able)]
    [DelayBlock("general", "You must first stop {0} before you can do that.")]
    [NoHideCommand]
    [NoMovementCommand]
    [HelpInfo("drag", @"The #3drag#0 command is used to move an item that is too heavy for you to lift, or to move a person (either consenting or unable to resist).

The syntax is as follows:

	#3drag <target>#0 - start to drag a person or thing
	#3drag <target> by <lodged, worn or attached item>#0 - drag with the help of a drag aid
	#3drag help <who>#0 - begin helping someone else drag, combining your strength with theirs

Note - you can use the #3stop#0 command to stop dragging someone", AutoHelp.HelpArgOrNoArg)]
    protected static void Drag(ICharacter actor, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());
        if (ss.IsFinished || ss.Peek().EqualTo("?"))
        {
            actor.Send(
                $"The drag command is used to either begin dragging someone or something, or help another to drag. The syntax is:\n\t{"drag <thing> [by <aid>]".Colour(Telnet.Yellow)} - start to drag something, optionally specifying an attached dragging aid.\n{"drag help <dragger> [by <aid>]".Colour(Telnet.Yellow)} - help someone to drag something.");
            return;
        }

        IDragAid aid = null;
        ICharacter tChar = null;

        if (ss.Peek().EqualTo("aid") || ss.Peek().EqualTo("help"))
        {
            ss.PopSpeech();
            if (ss.IsFinished)
            {
                actor.Send("Who would you like to help to drag something?");
                return;
            }

            ICharacter help = actor.TargetActor(ss.PopSpeech());
            if (help == null)
            {
                actor.Send("There is nobody like that here who you can help to drag something.");
                return;
            }

			if (!actor.ColocatedWith(help))
			{
				actor.Send($"{help.HowSeen(actor, true)} is too far away for you to help with the drag.");
				return;
			}

            if (CharacterInstanceIdentityComparer.SamePhysicalInstance(help, actor))
            {
                actor.Send("You cannot help yourself to drag something.");
                return;
            }

            if (!help.EffectsOfType<Dragging>().Any() && !help.EffectsOfType<DragHelper>().Any())
            {
                actor.Send($"{help.HowSeen(actor, true)} is not dragging anything.");
                return;
            }

            IDragging drag = help.EffectsOfType<Dragging>().FirstOrDefault() ?? help.EffectsOfType<DragHelper>().First().Drag;

            if (ss.Peek().EqualTo("by"))
            {
                ss.PopSpeech();
                if (ss.IsFinished)
                {
                    actor.Send($"Help {help.HowSeen(actor)} to drag {drag.Target.HowSeen(actor)} by what?");
                    return;
                }

                tChar = drag.Target as ICharacter;
                if (tChar != null)
                {
                    IGameItem item = tChar.Body.WornItems.Concat(tChar.Body.Wounds.Select(x => x.Lodged))
                                    .GetFromItemListByKeyword(ss.PopSpeech(), actor);
                    if (item == null)
                    {
                        actor.Send(
                            $"{tChar.HowSeen(actor, true)} is not wearing anything like that for you to drag them by.");
                        return;
                    }

                    aid = item.GetItemType<IDragAid>();
                    if (aid == null)
                    {
                        actor.Send(
                            $"{item.HowSeen(actor, true)} is not something that can be used to drag {tChar.HowSeen(actor)}.");
                        return;
                    }

                    if (drag.Draggers.Count(x => x.Aid == aid) >= aid.MaximumUsers)
                    {
                        actor.Send(
                            $"There is no space left on {item.HowSeen(actor)} for you to use as an aid. Use something else, or nothing.");
                        return;
                    }
                }
                else
                {
                    IGameItem tItem = drag.Target as IGameItem;
                    IGameItem item = tItem.AttachedAndConnectedItems.GetFromItemListByKeyword(ss.PopSpeech(), actor);
                    if (item == null)
                    {
                        actor.Send(
                            $"{tItem.HowSeen(actor, true)} doesn't have anything attached or connected like that for you to drag it by.");
                        return;
                    }

                    aid = item.GetItemType<IDragAid>();
                    if (aid == null)
                    {
                        actor.Send(
                            $"{item.HowSeen(actor, true)} is not something that can be used to drag {tItem.HowSeen(actor)}.");
                        return;
                    }

                    if (drag.Draggers.Count(x => x.Aid == aid) >= aid.MaximumUsers)
                    {
                        actor.Send(
                            $"There is no space left on {item.HowSeen(actor)} for you to use as an aid. Use something else, or nothing.");
                        return;
                    }
                }
            }

			if (drag.Target is IGameItem helpedItem && !CheckItemMovementPermission(actor, helpedItem)) return;
            drag.AddHelper(actor, aid);
            actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ begin|begins to help $1 to drag $2$?3| by $3||$",
                actor, actor, help, drag.Target, aid?.Parent)));
            return;
        }

        IPerceivable target = actor.TargetLocal(ss.PopSpeech());
        if (target == null)
        {
            actor.Send("You don't see anything or anyone like that to drag.");
            return;
        }

		if (!actor.ColocatedWith(target))
		{
			actor.Send($"{target.HowSeen(actor, true)} is too far away for you to drag.");
			return;
		}

        if (CharacterInstanceIdentityComparer.SamePhysicalInstanceOrBody(actor, target))
        {
            actor.Send("You cannot drag yourself.");
            return;
        }

        if (target.AffectedBy<DragTarget>())
        {
            actor.Send($"{target.HowSeen(actor, true)} is already being dragged.");
            return;
        }

        if (ss.Peek().EqualTo("by"))
        {
            ss.PopSpeech();
            if (ss.IsFinished)
            {
                actor.Send($"Drag {target.HowSeen(actor)} by what?");
                return;
            }

            tChar = target as ICharacter;
            if (tChar != null)
            {
                IGameItem item = tChar.Body.WornItems.Concat(tChar.Body.Wounds.Select(x => x.Lodged))
                                .GetFromItemListByKeyword(ss.PopSpeech(), actor);
                if (item == null)
                {
                    actor.Send(
                        $"{tChar.HowSeen(actor, true)} is not wearing anything like that for you to drag them by.");
                    return;
                }

                aid = item.GetItemType<IDragAid>();
                if (aid == null)
                {
                    actor.Send(
                        $"{item.HowSeen(actor, true)} is not something that can be used to drag {tChar.HowSeen(actor)}.");
                    return;
                }
            }
            else
            {
                IGameItem tItem = target as IGameItem;
                IGameItem item = tItem.AttachedAndConnectedItems.GetFromItemListByKeyword(ss.PopSpeech(), actor);
                if (item == null)
                {
                    actor.Send(
                        $"{tItem.HowSeen(actor, true)} doesn't have anything attached or connected like that for you to drag it by.");
                    return;
                }

                aid = item.GetItemType<IDragAid>();
                if (aid == null)
                {
                    actor.Send(
                        $"{item.HowSeen(actor, true)} is not something that can be used to drag {tItem.HowSeen(actor)}.");
                    return;
                }
            }
        }

        if (target is IGameItem targetItem)
        {
			if (!CheckItemMovementPermission(actor, targetItem)) return;
            if (!targetItem.IsItemType<IHoldable>())
            {
                actor.Send($"{target.HowSeen(actor, true)} is not the kind of thing that can be moved about.");
                return;
            }

            if (!targetItem.GetItemType<IHoldable>().IsHoldable)
            {
                actor.Send($"{target.HowSeen(actor, true)} is not currently able to be moved about.");
                return;
            }

            actor.AddEffect(new Dragging(actor, aid, target));
            actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ begin|begins to drag $1$?2| by $2||$", actor, actor,
                    target, aid?.Parent)));
            return;
        }

        tChar = target as ICharacter;
        bool ally = tChar.IsAlly(actor);
        if (CharacterState.Able.HasFlag(tChar.State) && !ally && !tChar.IsHelpless)
        {
            actor.Send("You cannot drag someone who is conscious and unwilling."); // TODO - accept affect?
            return;
        }

        if (tChar.Effects.Any(x => x.Applies() && x.IsBlockingEffect("general")))
        {
            actor.Send(
                $"You cannot drag someone while they are {tChar.Effects.First(x => x.Applies() && x.IsBlockingEffect("general")).BlockingDescription("general", actor)}.");
            return;
        }

        if (tChar.Combat != null && tChar.MeleeRange)
        {
            actor.Send($"You cannot drag someone who is in melee combat.");
            return;
        }

        var checkAbduction = ShouldCheckAbduction(actor, tChar, ally);
        if (checkAbduction && actor.Account?.ActLawfully == true && !actor.IsAdministrator() &&
            CrimeTypes.Kidnapping.CheckWouldBeACrime(actor, tChar))
        {
            actor.OutputHandler.Send($"That action would be a crime.\n{CrimeExtensions.StandardDisableIllegalFlagText}");
            return;
        }

        actor.AddEffect(new Dragging(actor, aid, target));
        actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ begin|begins to drag $1$?2| by $2||$", actor, actor,
                target, aid?.Parent)));
        if (checkAbduction)
        {
            CrimeExtensions.CheckPossibleCrimeAllAuthorities(actor, CrimeTypes.Kidnapping, tChar, null, "");
        }

        if (CharacterState.Sleeping.HasFlag(tChar.State) && !CharacterState.Unconscious.HasFlag(tChar.State))
        {
            tChar.State = tChar.State & ~CharacterState.Sleeping;
            tChar.OutputHandler.Handle(new EmoteOutput(new Emote("@ wake|wakes up due to the disturbance.", tChar)));
        }
    }

    [PlayerCommand("Struggle", "struggle")]
    [RequiredCharacterState(CharacterState.Able)]
    [HelpInfo("struggle", @"The #3struggle#0 command is used when you want to try to break free of a grapple or being dragged.

The syntax is simply #3struggle#0, which can be used on a short delay and costs you stamina to attempt.", AutoHelp.HelpArg)]
    protected static void Struggle(ICharacter actor, string command)
    {
        if (!actor.CombinedEffectsOfType<IBeingGrappled>().Any() && !actor.EffectsOfType<DragTarget>().Any())
        {
            actor.Send("You are not being dragged or grappled, and so have no reason to struggle free.");
            return;
        }

        IDragging drag = actor.EffectsOfType<DragTarget>().FirstOrDefault()?.Drag;
        if (drag?.CharacterOwner.IsAlly(actor) == true)
        {
            actor.OutputHandler.Handle(new EmoteOutput(
                new Emote(
                    $"@ struggle|struggles free from $1{(drag.Helpers.Any() ? " and &1's helpers" : "")}, and #1 %1|let|lets &0 go without a fight.",
                    actor, actor, drag.Owner), flags: OutputFlags.InnerWrap));
            drag.RemovalEffect();
            return;
        }

        if (drag != null && !actor.CanSpendStamina(actor.Gameworld.GetStaticDouble("StruggleFreeFromDragStaminaCost")))
        {
            actor.Send("You don't have the stamina to struggle free from your captors.");
            return;
		}

		IBeingGrappled grapple = actor.CombinedEffectsOfType<IBeingGrappled>().FirstOrDefault();
		if (grapple is not null &&
			!actor.CanSpendStamina(actor.Gameworld.GetStaticDouble("StruggleFreeFromGrappleStaminaCost")))
		{
			actor.OutputHandler.Send(
				$"You don't have the stamina to struggle free from {grapple.Grappling.CharacterOwner.HowSeen(actor)}.");
			return;
        }

        StruggleMove move = new() { Assailant = actor };
        if (actor.Combat == null)
        {
            move.ResolveMove(null);
        }
        else
        {
            if (actor.TakeOrQueueCombatAction(SelectedCombatAction.GetEffectStruggle(actor)) &&
                actor.Gameworld.GetStaticBool("EchoQueuedActions"))
            {
                actor.Send($"{"[Queued Action]: ".ColourBold(Telnet.Yellow)}Struggling free from your impairments.");
            }
        }
    }

    [PlayerCommand("Breakout", "breakout")]
    [RequiredCharacterState(CharacterState.Able)]
    [HelpInfo("breakout", @"The #3breakout#0 command is used, typically in combat, to manually direct your combat strategy to try to break free of a grapple when it might not otherwise want to (like if you yourself were grappling your opponent).

The syntax is simply #3breakout#0. In combat it takes a turn. If the hold ends before your turn, the attempt is cancelled without spending stamina.", AutoHelp.HelpArg)]
    protected static void Breakout(ICharacter actor, string command)
    {
        if (!actor.CombinedEffectsOfType<IBeingGrappled>().Any())
        {
            actor.Send("You are not being grappled, and so have no reason to breakout from any grapples.");
            return;
        }

        if (!actor.CanSpendStamina(actor.Gameworld.GetStaticDouble("BreakoutFromGrappleStaminaCost")))
        {
            actor.OutputHandler.Send($"You don't have the stamina to breakout of your grapples.");
            return;
        }

        if (actor.Combat == null)
        {
            new BreakoutMove(actor).ResolveMove(null);
        }
        else
        {
            if (actor.TakeOrQueueCombatAction(SelectedCombatAction.GetEffectBreakout(actor)) &&
                actor.Gameworld.GetStaticBool("EchoQueuedActions"))
            {
                actor.Send($"{"[Queued Action]: ".ColourBold(Telnet.Yellow)}Breaking out from your grapples.");
            }
        }
    }

    [PlayerCommand("Flip", "flip")]
    [RequiredCharacterState(CharacterState.Able)]
    [DelayBlock("general", "You must first stop {0} before you can do that.")]
    [NoMeleeCombatCommand]
    [HelpInfo("flip", @"The #3flip#0 command has two uses; one is to flip something over that can be interacted with in that way, such as furniture that can be flipped over to provide cover. The other use is to flip a coin.

The syntax is #3flip <item>#0 or #3flip coin#0. You must be holding a single coin to use the flip coin version of the command.", AutoHelp.HelpArg)]
    protected static void Flip(ICharacter actor, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());
        if (ss.IsFinished)
        {
            actor.Send("Flip what?");
            return;
        }

        if (ss.Peek().EqualTo("coin"))
        {
            ss.PopSpeech();
            ICurrencyPile currency = actor.Body.HeldOrWieldedItems
                                .SelectNotNull(x => x.GetItemType<ICurrencyPile>())
                                .FirstOrDefault(x => x.Coins.Count() == 1 && x.Coins.First().Item2 == 1 && x.Coins.First().Item1.GeneralForm.EqualTo("coin")) ??
                           actor.Body.HeldOrWieldedItems
                                .SelectNotNull(x => x.GetItemType<ICurrencyPile>())
                                .FirstOrDefault();
            if (currency is null)
            {
                actor.OutputHandler.Send("You must be holding a single coin on its own in order to flip a coin.");
                return;
            }

            if (currency.Coins.Count() != 1 || currency.Coins.First().Item2 != 1 && !currency.Coins.First().Item1.GeneralForm.EqualTo("coin"))
            {
                actor.OutputHandler.Send($"You must be holding a single coin on its own in order to flip a coin, and {currency.Parent.HowSeen(actor)} does not qualify for that.");
                return;
            }

            bool cheat = false;
            bool wantsHeads = false;
            if (!ss.IsFinished)
            {
                switch (ss.PopForSwitch())
                {
                    case "heads":
                    case "obverse":
                    case "front":
                        cheat = true;
                        wantsHeads = true;
                        break;
                    case "tails":
                    case "reverse":
                    case "back":
                        cheat = true;
                        break;
                }
            }

            bool heads;
            Dictionary<Difficulty, CheckOutcome> result = [];
            if (cheat)
            {
                ICheck check = actor.Gameworld.GetCheck(CheckType.CheatAtCoinFlip);
                result = check.CheckAgainstAllDifficulties(actor, Difficulty.Normal, null);
                if (result[Difficulty.Normal].IsPass())
                {
                    heads = wantsHeads;
                }
                else
                {
                    heads = Dice.Roll(1, 2) == 1;
                }
            }
            else
            {
                heads = Dice.Roll(1, 2) == 1;
            }

            actor.OutputHandler.Handle(new EmoteOutput(new Emote($"@ flip|flips $1. It lands on the {(heads ? "obverse (front/heads)" : "reverse (back/tails)")} side.", actor, actor, currency.Parent), flags: OutputFlags.PurelyVisual));
            ICheck noticeCheck = actor.Gameworld.GetCheck(CheckType.NoticeCheck);
            if (cheat)
            {
                foreach (ICharacter tch in actor.Location.CharactersInImmediateVicinity(actor).Except([actor]))
                {
                    OpposedOutcome outcome = new(result, noticeCheck.CheckAgainstAllDifficulties(tch, Difficulty.Hard, null), Difficulty.Normal, Difficulty.Hard);
                    if (outcome.Outcome == OpposedOutcomeDirection.Opponent)
                    {
                        tch.OutputHandler.Send($"You are pretty sure that {actor.HowSeen(tch)} was cheating at the coin flip.");
                    }
                }
            }
            return;
        }

        IGameItem target = actor.TargetLocalItem(ss.PopSpeech());
        if (target == null)
        {
            actor.Send("You don't see anything like that to flip.");
            return;
        }

        IFlip flippable = target.GetItemType<IFlip>();
        if (flippable == null)
        {
            actor.Send("{0} is not something that can be flipped.", target.HowSeen(actor, true));
            return;
        }

        if (!actor.Location.CanGet(target, actor))
        {
            actor.Send(actor.Location.WhyCannotGet(target, actor));
            return;
        }

        IProvideCover cover = target.GetItemType<IProvideCover>();
        if (flippable.Flipped && cover?.Cover != null && cover.IsProvidingCover &&
            (actor.Location.CharactersInImmediateVicinity(target).Any(x => x.Cover?.Cover == cover.Cover) ||
             actor.Combat != null))
        {
            actor.Send(
                "You cannot flip back over something that is providing cover while it is being used or while you are in combat.");
            return;
        }

        PlayerEmote emote = null;
        string text = ss.PopParentheses();
        if (!string.IsNullOrWhiteSpace(text))
        {
            emote = new PlayerEmote(text, actor);
            if (!emote.Valid)
            {
                actor.Send(emote.ErrorMessage);
                return;
            }
        }

        flippable.Flip(actor, emote);
    }

    [PlayerCommand("Tear", "tear")]
    [RequiredCharacterState(CharacterState.Able)]
    [DelayBlock("general", "You must first stop {0} before you can do that.")]
    [HelpInfo("tear", @"The #3tear#0 command is used to tear things or tera things out of other things. For example, tearing a page out of a book.

The syntax to use this command is #3tear <item>#0.", AutoHelp.HelpArgOrNoArg)]
    protected static void Tear(ICharacter actor, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());
        if (ss.IsFinished || ss.Peek().EqualToAny("help", "?"))
        {
            actor.Send(
                "This command can be used to tear things off or out of items that can be torn. The syntax is tear <item>.");
            return;
        }

        IGameItem target = actor.TargetItem(ss.PopSpeech());
        if (target == null)
        {
            actor.Send("There is nothing like that to tear.");
            return;
        }

        ITearable tearable = target.GetItemType<ITearable>();
        if (tearable == null)
        {
            actor.Send($"{target.HowSeen(actor, true)} is not the kind of thing that can be torn.");
            return;
        }

        (bool truth, string error) = actor.CanManipulateItem(target);
        if (!truth)
        {
            actor.OutputHandler.Send(error);
            return;
        }

        PlayerEmote emote = null;
        string emoteText = ss.PopParentheses();
        if (!string.IsNullOrWhiteSpace(emoteText))
        {
            emote = new PlayerEmote(emoteText, actor);
            if (!emote.Valid)
            {
                actor.Send(emote.ErrorMessage);
                return;
            }
        }

        IGameItem tornItem = tearable.Tear(actor, emote);
        if (tornItem != null)
        {
            if (actor.Body.CanGet(tornItem, 0))
            {
                actor.Body.Get(tornItem, silent: true);
            }
            else
            {
                actor.Send("Your hands are full, so you set it down on the ground.");
                tornItem.RoomLayer = actor.RoomLayer;
                tornItem.InsertAtSource(actor);
            }
        }
    }

    public const string TurnHelp = @"The turn command is used to turn things that can be turned. The turnable might be a book, a knob or dial, or some other thing. The specific page or setting to which the thing is being turned is called the 'extent'. 

There are a couple of ways you can use this command:

	#3turn#0 - turns the first turnable that you are holding by the default amount
	#3turn <turnable>#0 - turns a specific turnable being held or in the room by the default amount
	#3turn <turnable> <extent>#0 - turns the specified turnable to the specified extent
	#3turn <turnable> +<increment>#0 - turns the specified turnable by a certain amount from its current value
	#3turn <turnable> -<increment>#0 - turns the specified turnable back by a certain amount from its current value";

    [PlayerCommand("Turn", "turn")]
    [RequiredCharacterState(CharacterState.Able)]
    [DelayBlock("general", "You must first stop {0} before you can do that.")]
    [HelpInfo("turn", TurnHelp, AutoHelp.HelpArgOrNoArg)]
    protected static void Turn(ICharacter actor, string command)
    {
        ITurnable turnable = actor.Body.HeldOrWieldedItems.SelectNotNull(x => x.GetItemType<ITurnable>()).FirstOrDefault();
        StringStack ss = new(command.RemoveFirstWord());
        if (ss.IsFinished)
        {
            if (turnable == null)
            {
                actor.OutputHandler.Send(TurnHelp.SubstituteANSIColour());
                return;
            }

            turnable.Turn(actor, turnable.CurrentExtent + turnable.DefaultExtentIncrement, null);
            return;
        }

        IGameItem item = actor.TargetItem(ss.PopSpeech());
        if (item == null)
        {
            actor.Send("There is nothing like that for you to turn.");
            return;
        }

        turnable = item.GetItemType<ITurnable>();
        if (turnable == null)
        {
            actor.Send($"{item.HowSeen(actor, true)} is not something that can be turned.");
            return;
        }

        (bool truth, string error) = actor.CanManipulateItem(item);
        if (!truth)
        {
            actor.OutputHandler.Send(error);
            return;
        }

        PlayerEmote emote = null;
        string emoteText = ss.PopParentheses();
        if (!string.IsNullOrWhiteSpace(emoteText))
        {
            emote = new PlayerEmote(emoteText, actor);
            if (!emote.Valid)
            {
                actor.Send(emote.ErrorMessage);
                return;
            }
        }

        if (ss.IsFinished)
        {
            turnable.Turn(actor, turnable.CurrentExtent + turnable.DefaultExtentIncrement, emote);
            return;
        }

        string extent = ss.PopSpeech();
        emoteText = ss.PopParentheses();
        if (!string.IsNullOrWhiteSpace(emoteText))
        {
            emote = new PlayerEmote(emoteText, actor);
            if (!emote.Valid)
            {
                actor.Send(emote.ErrorMessage);
                return;
            }
        }

        if (extent[0] == '+')
        {
            extent = extent[1..];
            if (!double.TryParse(extent, out double value))
            {
                actor.Send("You must enter a valid amount to turn this item by.");
                return;
            }

            turnable.Turn(actor, turnable.CurrentExtent + value, emote);
            return;
        }

        if (extent[0] == '-')
        {
            extent = extent[1..];
            if (!double.TryParse(extent, out double value))
            {
                actor.Send("You must enter a valid amount to turn this item by.");
                return;
            }

            turnable.Turn(actor, turnable.CurrentExtent - value, emote);
            return;
        }

        if (!double.TryParse(extent, out double dvalue))
        {
            actor.Send($"You must enter a valid {turnable.ExtentDescriptor} to turn this item to.");
            return;
        }

        turnable.Turn(actor, dvalue, emote);
    }

    [PlayerCommand("Apply", "apply")]
    [RequiredCharacterState(CharacterState.Able)]
    [DelayBlock("general", "You must first stop {0} before you can do that.")]
    [HelpInfo("apply", @"The #3apply#0 command is used to apply creams or similar items to a target bodypart.

You must be holding a suitable item and the bodypart you're trying to apply it to must be accessible. The target must be helpless or consent to the application.

If you don't specify an amount, you will use the whole amount of the cream.

You can also apply a poisonous liquid from an open liquid container to a held melee weapon or held ammunition. This uses a skill check and a failed check can expose you to the poison.

The syntax is as follows:

	#3apply <source> <target> <bodypart> [amount]#0
	#3apply <source> to <weapon> [volume <amount>]#0
	#3apply <source> to <ammo> [count <number|all>] [volume <amount>]#0", AutoHelp.HelpArgOrNoArg)]
    protected static void Apply(ICharacter character, string command)
    {
        if (!character.CanPerformManualAction(out var manualReason))
        {
            character.Send(manualReason);
            return;
        }

        StringStack ss = new(command.RemoveFirstWord());
        if (ss.IsFinished)
        {
            character.Send("Who or what do you want to apply?");
            return;
        }

        IGameItem item = character.TargetHeldItem(ss.PopSpeech());
        if (item == null)
        {
            character.Send("You are not holding anything like that to apply.");
            return;
        }

        if (!ss.IsFinished && ss.PeekSpeech().EqualTo("to"))
        {
            ss.PopSpeech();
            ApplyPoisonToWeapon(character, item, ss);
            return;
        }

        IApply applicable = item.GetItemType<IApply>();
        if (applicable == null)
        {
            character.Send($"{item.HowSeen(character, true)} is not something that can be applied.");
            return;
        }

        ICharacter targetCharacter = character.TargetActor(ss.PopSpeech());
        if (targetCharacter == null)
        {
            character.Send($"There is nobody like that for you to apply {item.HowSeen(character)} to.");
            return;
        }

		if (!character.ColocatedWith(targetCharacter))
		{
			character.Send($"{targetCharacter.HowSeen(character, true)} is too far away for you to apply anything to.");
			return;
		}

        if (ss.IsFinished)
        {
            character.Send($"Which bodypart of {targetCharacter.HowSeen(character, type: DescriptionType.Possessive)} do you want to apply {item.HowSeen(character)} to?");
            return;
        }

        Body.IBodypart bodypart = targetCharacter.Body.GetTargetBodypart(ss.PopSpeech());
        if (bodypart == null)
        {
            character.Send($"{targetCharacter.HowSeen(character)} does not have any such bodypart for you to apply {item.HowSeen(character)} to.");
            return;
        }

        string emote = ss.PopParentheses();
        double amount = 0.0;
        if (!ss.IsFinished)
        {
            amount = character.Gameworld.UnitManager.GetBaseUnits(ss.SafeRemainingArgument, UnitType.Mass, out bool success);
            if (!success)
            {
                character.OutputHandler.Send("That is not a valid amount to apply.");
                return;
            }
            if (string.IsNullOrWhiteSpace(emote))
            {
                emote = ss.PopParentheses();
            }
        }

        PlayerEmote pemote = null;
        if (!string.IsNullOrWhiteSpace(emote))
        {
            pemote = new PlayerEmote(emote, character);
            if (!pemote.Valid)
            {
                character.Send(pemote.ErrorMessage);
                return;
            }
        }

        switch (applicable.CanApply(targetCharacter.Body, bodypart))
        {
            case WhyCannotApply.CannotApplyEmpty:
                character.Send($"You cannot apply {item.HowSeen(character)} because it is empty.");
                return;
            case WhyCannotApply.CannotApplyNoAccessToPart:
                character.Send($"You cannot apply {item.HowSeen(character)} to {targetCharacter.HowSeen(character, type: DescriptionType.Possessive)} {bodypart.FullDescription()} because the bodypart is obstructed by items.");
                return;
        }

        if (character != targetCharacter && !targetCharacter.WillingToPermitMedicalIntervention(character))
        {
            targetCharacter.AddEffect(new Accept(targetCharacter, new GenericProposal(
                    text =>
                    {
                        if (!targetCharacter.ColocatedWith(character))
                        {
                            targetCharacter.Send("You are no longer in the same location as the person who wanted to apply something to you.");
                            return;
                        }

                        if (targetCharacter.Combat != null && targetCharacter.MeleeRange)
                        {
                            targetCharacter.Send("You can't be willingly applied while you are in melee combat!");
                            return;
                        }

                        if (character.Combat != null && character.MeleeRange)
                        {
                            targetCharacter.Send($"{character.HowSeen(targetCharacter, true)} is no longer capable of applying that as they are in melee combat.");
                            return;
                        }

                        if (!CharacterState.Able.HasFlag(character.State))
                        {
                            targetCharacter.Send($"{character.HowSeen(targetCharacter, true)} is no longer capable of applying that as they are {character.State.Describe()}.");
                            return;
                        }

                        if (!targetCharacter.ColocatedWith(character))
                        {
                            targetCharacter.Send("You are no longer in the same location as the person who wanted to apply something to you.");
                            return;
                        }

                        if (!character.Body.HeldItems.Contains(item))
                        {
                            targetCharacter.Send($"{character.HowSeen(targetCharacter, true)} is no longer holding the item they wanted to apply to you.");
                            return;
                        }

                        if (applicable.CanApply(targetCharacter.Body, bodypart) != WhyCannotApply.CanApply)
                        {
                            targetCharacter.Send($"{character.HowSeen(targetCharacter, true)} is no longer capable of applying that item to you.");
                            return;
                        }

                        character.OutputHandler.Handle(CharacterInstanceIdentityComparer.SamePhysicalInstance(character, targetCharacter)
                                            ? new MixedEmoteOutput(new Emote($"@ apply|applies $1 to &0's {bodypart.FullDescription()}", character, character, item), flags: OutputFlags.SuppressObscured).Append(pemote)
                                            : new MixedEmoteOutput(new Emote($"@ apply|applies $1 to $2's {bodypart.FullDescription()}", character, character, item, targetCharacter), flags: OutputFlags.SuppressObscured).Append(pemote));
                        applicable.Apply(targetCharacter.Body, bodypart, amount, character);
                    },
                    text =>
                    {
                        targetCharacter.OutputHandler.Send(new EmoteOutput(new Emote("@ decline|declines to allow $1 to apply &0.", targetCharacter, targetCharacter, character)));
                    },
                    () =>
                    {
                        targetCharacter.OutputHandler.Send(new EmoteOutput(new Emote("@ decline|declines to allow $1 to apply &0.", targetCharacter, targetCharacter, character)));
                    },
                    "proposing to be applied", "apply")), TimeSpan.FromSeconds(120));
            character.OutputHandler.Handle(new EmoteOutput(new Emote($"@ are|is proposing to apply $1 to &0's {bodypart.FullDescription()}.", character, targetCharacter, item)));
            return;
        }

        character.OutputHandler.Handle(CharacterInstanceIdentityComparer.SamePhysicalInstance(character, targetCharacter)
                ? new MixedEmoteOutput(new Emote($"@ apply|applies $1 to &0's {bodypart.FullDescription()}", character, character, item), flags: OutputFlags.SuppressObscured).Append(pemote)
                : new MixedEmoteOutput(new Emote($"@ apply|applies $1 to $2's {bodypart.FullDescription()}", character, character, item, targetCharacter), flags: OutputFlags.SuppressObscured).Append(pemote));
        applicable.Apply(targetCharacter.Body, bodypart, amount, character);
    }

    public const string DipHelpText = @"The #3dip#0 command is used to submerge a held melee weapon or ammunition in a larger source of poisonous liquid.

Only liquid containers with a touched or injected drug liquid can envenom a weapon. Dipping is easier and fills more of the available coating capacity than #3apply#0, but it still uses a skill check and major failures can expose you to the poison.

The syntax is as follows:

	#3dip <weapon> in <source>#0
	#3dip <ammo> in <source> [count <number|all>]#0";

    [PlayerCommand("Dip", "dip")]
    [RequiredCharacterState(CharacterState.Able)]
    [DelayBlock("general", "You must first stop {0} before you can do that.")]
    [NoMovementCommand]
    [NoCombatCommand]
    [HelpInfo("dip", DipHelpText, AutoHelp.HelpArgOrNoArg)]
    protected static void Dip(ICharacter character, string command)
    {
        if (!character.CanPerformManualAction(out var manualReason))
        {
            character.Send(manualReason);
            return;
        }

        var ss = new StringStack(command.RemoveFirstWord());
        if (ss.IsFinished)
        {
            character.OutputHandler.Send(DipHelpText.SubstituteANSIColour());
            return;
        }

        var targetText = ss.PopSpeech();
        if (ss.IsFinished || !ss.PopSpeech().EqualTo("in") || ss.IsFinished)
        {
            character.OutputHandler.Send(DipHelpText.SubstituteANSIColour());
            return;
        }

        var sourceText = ss.PopSpeech();
        var source = character.TargetItem(sourceText);
        if (source is null)
        {
            character.OutputHandler.Send("You don't see anything like that to dip anything in.");
            return;
        }

        if (!TryParseWeaponPoisonOptions(character, ss.SafeRemainingArgument, true, out var options))
        {
            return;
        }

        DipPoisonWeapon(character, source, targetText, options);
    }

    private static void ApplyPoisonToWeapon(ICharacter character, IGameItem source, StringStack ss)
    {
        if (ss.IsFinished)
        {
            character.OutputHandler.Send($"What do you want to apply the liquid from {source.HowSeen(character)} to?");
            return;
        }

        var targetText = ss.PopSpeech();
        if (!TryParseWeaponPoisonOptions(character, ss.SafeRemainingArgument, true, out var options))
        {
            return;
        }

        if (!TryGetWeaponPoisonSource(character, source, false, out var sourceContainer))
        {
            return;
        }

        if (!TryResolveWeaponPoisonTarget(character, targetText, options, out var target, out var quantity))
        {
            return;
        }

        var capacity = WeaponPoisonCapacity(target, quantity);
        var remainingCapacity = Math.Max(0.0, capacity - ExistingWeaponPoisonVolume(target, quantity));
        var desiredAmount = options.Volume ??
                            Math.Min(remainingCapacity,
	                            capacity * WeaponPoisonDeliveryHelper.StaticDouble(character.Gameworld,
		                            WeaponPoisonDeliveryHelper.ApplyDefaultCapacityFraction));
        var amount = Math.Min(remainingCapacity, Math.Min(sourceContainer.LiquidVolume, desiredAmount));
        if (amount <= 0.0)
        {
            character.OutputHandler.Send($"{target.HowSeen(character, true)} cannot hold any more poison coating.");
            return;
        }

        if (!CanSplitPoisonTarget(character, target, quantity))
        {
            return;
        }

        var outcome = character.Gameworld.GetCheck(CheckType.ApplyPoisonToWeapon)
                               .Check(character, Difficulty.Normal, target);
        var liquidDescription = sourceContainer.LiquidMixture.ColouredLiquidDescription;
        var removedLiquid = sourceContainer.RemoveLiquidAmount(amount, character, "apply poison");
        if (outcome.IsFail())
        {
            character.OutputHandler.Handle(new MixedEmoteOutput(new Emote(
                $"@ slip|slips while applying {liquidDescription} from $1 to $2, wasting the dose.",
                character, character, source, target), style: OutputStyle.IgnoreLiquidsAndFlags).Append(options.Emote));
            HandleWeaponPoisonMishap(character, source, target, removedLiquid);
            return;
        }

        var finalTarget = SplitPoisonTargetIfRequired(character, target, quantity);
        WeaponPoisonDeliveryHelper.AddPoisonCoating(finalTarget, removedLiquid);
        character.OutputHandler.Handle(new MixedEmoteOutput(new Emote(
            $"@ carefully coat|coats $2 with {liquidDescription} from $1.",
            character, character, source, finalTarget), style: OutputStyle.IgnoreLiquidsAndFlags).Append(options.Emote));
    }

    private static void DipPoisonWeapon(ICharacter character, IGameItem source, string targetText, WeaponPoisonOptions options)
    {
        if (!TryGetWeaponPoisonSource(character, source, true, out var sourceContainer))
        {
            return;
        }

        if (!TryResolveWeaponPoisonTarget(character, targetText, options, out var target, out var quantity))
        {
            return;
        }

        var capacity = WeaponPoisonCapacity(target, quantity);
        var remainingCapacity = Math.Max(0.0,
            capacity * WeaponPoisonDeliveryHelper.StaticDouble(character.Gameworld,
                WeaponPoisonDeliveryHelper.DipCapacityFraction) -
            ExistingWeaponPoisonVolume(target, quantity));
        if (remainingCapacity <= 0.0)
        {
            character.OutputHandler.Send($"{target.HowSeen(character, true)} cannot hold any more poison coating.");
            return;
        }

        if (sourceContainer.LiquidVolume < remainingCapacity)
        {
            character.OutputHandler.Send(
                $"{source.HowSeen(character, true)} does not contain enough liquid to submerge {target.HowSeen(character)}.");
            return;
        }

        if (!CanSplitPoisonTarget(character, target, quantity))
        {
            return;
        }

        var outcome = character.Gameworld.GetCheck(CheckType.ApplyPoisonToWeapon)
                               .Check(character, WeaponPoisonDeliveryHelper.DipDifficulty(character.Gameworld, Difficulty.Normal),
                                   target);
        var liquidDescription = sourceContainer.LiquidMixture.ColouredLiquidDescription;
        var removedLiquid = sourceContainer.RemoveLiquidAmount(remainingCapacity, character, "dip poison");
        if (outcome.IsFail())
        {
            character.OutputHandler.Handle(new MixedEmoteOutput(new Emote(
                $"@ fail|fails to get {liquidDescription} from $1 to adhere properly to $2.",
                character, character, source, target), style: OutputStyle.IgnoreLiquidsAndFlags).Append(options.Emote));
            if (outcome.Outcome == Outcome.MajorFail)
            {
                HandleWeaponPoisonMishap(character, source, target, removedLiquid);
            }

            return;
        }

        var finalTarget = SplitPoisonTargetIfRequired(character, target, quantity);
        WeaponPoisonDeliveryHelper.AddPoisonCoating(finalTarget, removedLiquid);
        character.OutputHandler.Handle(new MixedEmoteOutput(new Emote(
            $"@ dip|dips $2 in {liquidDescription} from $1.",
            character, character, source, finalTarget), style: OutputStyle.IgnoreLiquidsAndFlags).Append(options.Emote));
    }

    private static bool TryParseWeaponPoisonOptions(ICharacter character, string text, bool allowCount,
        out WeaponPoisonOptions options)
    {
        options = new WeaponPoisonOptions(false, false, 1, null, null);
        if (string.IsNullOrWhiteSpace(text))
        {
            return true;
        }

        if (!TryPopArgumentsAndEmote(text, out var tokens, out var emoteText))
        {
            character.OutputHandler.Send("You must use valid poison application syntax.");
            return false;
        }

        PlayerEmote emote = null;
        if (!string.IsNullOrEmpty(emoteText))
        {
            emote = new PlayerEmote(emoteText, character);
            if (!emote.Valid)
            {
                character.OutputHandler.Send(emote.ErrorMessage);
                return false;
            }
        }

        var countSpecified = false;
        var allCount = false;
        var count = 1;
        double? volume = null;
        var i = 0;
        while (i < tokens.Count)
        {
            if (tokens[i].EqualTo("count"))
            {
                if (!allowCount || countSpecified || i + 1 >= tokens.Count)
                {
                    character.OutputHandler.Send("You must specify a poison count as #3count <number|all>#0.".SubstituteANSIColour());
                    return false;
                }

                countSpecified = true;
                if (tokens[i + 1].EqualTo("all"))
                {
                    allCount = true;
                }
                else if (!int.TryParse(tokens[i + 1], out count) || count <= 0)
                {
                    character.OutputHandler.Send("The poison count must be a positive whole number, or #3all#0.".SubstituteANSIColour());
                    return false;
                }

                i += 2;
                continue;
            }

            if (tokens[i].EqualTo("volume"))
            {
                if (volume is not null || i + 1 >= tokens.Count)
                {
                    character.OutputHandler.Send("You must specify poison volume as #3volume <amount>#0.".SubstituteANSIColour());
                    return false;
                }

                var amountText = JoinArguments(tokens.Skip(i + 1));
                var amount = character.Gameworld.UnitManager.GetBaseUnits(amountText, UnitType.FluidVolume, out var success);
                if (!success || amount <= 0.0)
                {
                    character.OutputHandler.Send("That is not a valid amount of liquid poison.");
                    return false;
                }

                volume = amount;
                i = tokens.Count;
                continue;
            }

            character.OutputHandler.Send("You must use #3count <number|all>#0 or #3volume <amount>#0 for poison options.".SubstituteANSIColour());
            return false;
        }

        options = new WeaponPoisonOptions(countSpecified, allCount, count, volume, emote);
        return true;
    }

    private static bool TryGetWeaponPoisonSource(ICharacter character, IGameItem source, bool requireManipulation,
        out ILiquidContainer sourceContainer)
    {
        sourceContainer = source.GetItemType<ILiquidContainer>();
        if (sourceContainer is null)
        {
            character.OutputHandler.Send($"{source.HowSeen(character, true)} is not a liquid container.");
            return false;
        }

        if (requireManipulation)
        {
            var (truth, error) = character.CanManipulateItem(source);
            if (!truth)
            {
                character.OutputHandler.Send(error);
                return false;
            }
        }

        if (!sourceContainer.IsOpen)
        {
            character.OutputHandler.Send($"{source.HowSeen(character, true)} is not open.");
            return false;
        }

        if (sourceContainer.LiquidMixture?.IsEmpty != false)
        {
            character.OutputHandler.Send($"{source.HowSeen(character, true)} is empty.");
            return false;
        }

        if (!WeaponPoisonDeliveryHelper.HasDeliverableDrug(sourceContainer.LiquidMixture))
        {
            character.OutputHandler.Send(
                $"The liquid in {source.HowSeen(character)} does not contain a touched or injected drug that can be used to poison weapons.");
            return false;
        }

        return true;
    }

    private static bool TryResolveWeaponPoisonTarget(ICharacter character, string targetText, WeaponPoisonOptions options,
        out IGameItem target, out int quantity)
    {
        target = character.TargetHeldItem(targetText);
        quantity = 1;
        if (target is null)
        {
            character.OutputHandler.Send("You must be holding the melee weapon or ammunition that you want to poison.");
            return false;
        }

        if (!WeaponPoisonDeliveryHelper.IsValidPoisonableItem(target))
        {
            character.OutputHandler.Send("Only held melee weapons and ammunition can be poisoned in this way.");
            return false;
        }

        var isAmmo = target.IsItemType<IAmmo>();
        if (!isAmmo)
        {
            if (options.CountSpecified)
            {
                character.OutputHandler.Send("The #3count#0 option is only valid when poisoning ammunition.".SubstituteANSIColour());
                return false;
            }

            quantity = target.Quantity;
            return true;
        }

        quantity = options.AllCount ? target.Quantity : options.CountSpecified ? options.Count : 1;
        if (quantity <= 0 || quantity > target.Quantity)
        {
            character.OutputHandler.Send(
                $"You only have {target.Quantity.ToString("N0", character).ColourValue()} of {target.HowSeen(character)} to poison.");
            return false;
        }

        if (quantity < target.Quantity && target.EffectsOfType<IWeaponPoisonCoatingEffect>().Any())
        {
            character.OutputHandler.Send(
                $"Split {target.HowSeen(character)} before recoating it; partial coating of an already-poisoned ammunition stack would make the dose unclear.");
            return false;
        }

        return true;
    }

    private static bool CanSplitPoisonTarget(ICharacter character, IGameItem target, int quantity)
    {
        if (!target.IsItemType<IAmmo>() || quantity >= target.Quantity)
        {
            return true;
        }

        if (target.GetItemType<IStackable>() is null)
        {
            character.OutputHandler.Send($"{target.HowSeen(character, true)} cannot be split into a separate poisoned stack.");
            return false;
        }

        if (!character.Body.FunctioningWieldingLocationsAvailableFor().Any())
        {
            character.OutputHandler.Send("You need a free hand to split off that ammunition before poisoning it.");
            return false;
        }

        return true;
    }

    private static IGameItem SplitPoisonTargetIfRequired(ICharacter character, IGameItem target, int quantity)
    {
        if (!target.IsItemType<IAmmo>() || quantity >= target.Quantity)
        {
            return target;
        }

        var split = target.GetItemType<IStackable>().Split(quantity);
        character.Body.Get(split, 0, null, true);
        return split;
    }

    private static double WeaponPoisonCapacity(IGameItem target, int quantity)
    {
        return target.LiquidAbsorbtionAmounts.Coating * Math.Max(1, quantity);
    }

    private static double ExistingWeaponPoisonVolume(IGameItem target, int quantity)
    {
        if (!target.IsItemType<IAmmo>() || quantity >= target.Quantity)
        {
            return WeaponPoisonDeliveryHelper.ExistingPoisonVolume(target);
        }

        return 0.0;
    }

    private static void HandleWeaponPoisonMishap(ICharacter character, IGameItem source, IGameItem target,
        LiquidMixture mixture)
    {
        if (mixture is null || mixture.IsEmpty)
        {
            return;
        }

        var handlingPart = character.Body.BodypartLocationOfInventoryItem(target) ??
                           character.Body.BodypartLocationOfInventoryItem(source);
        if (handlingPart is not null)
        {
            character.Body.ExposeToLiquid(mixture.Clone(), handlingPart, LiquidExposureDirection.FromOnTop);
        }

        WeaponPoisonDeliveryHelper.DoseContact(character.Body, mixture, source);
    }

    [PlayerCommand("Inject", "inject")]
    [RequiredCharacterState(CharacterState.Able)]
    [DelayBlock("general", "You must first stop {0} before you can do that.")]
    [HelpInfo("inject", @"The #3inject#0 command is used to inject liquids into a person or thing using a syringe or similar. 

You must be holding a syringe full of liquid and the bodypart you're trying to inject into must be accessible. The target must be helpless or consent to the injection.

If you don't specify an amount, you will inject the whole volume of the syringe.

The syntax is #3inject <item> <target> <bodypart> [<amount>]#0.", AutoHelp.HelpArgOrNoArg)]
    protected static void Inject(ICharacter character, string command)
    {
        if (!character.CanPerformManualAction(out var manualReason))
        {
            character.Send(manualReason);
            return;
        }

        StringStack ss = new(command.RemoveFirstWord());
        if (ss.IsFinished)
        {
            character.Send("Who or what do you want to inject?");
            return;
        }

        IGameItem target = character.TargetHeldItem(ss.PopSpeech());
        if (target == null)
        {
            character.Send("You are not holding anything like that to inject.");
            return;
        }

        IInject targetInjectable = target.GetItemType<IInject>();
        if (targetInjectable == null)
        {
            character.Send($"{target.HowSeen(character, true)} is not something that can be injected.");
            return;
        }

        ICharacter targetCharacter = character.TargetActor(ss.PopSpeech());
        if (targetCharacter == null)
        {
            character.Send($"There is nobody like that for you to inject with {target.HowSeen(character)}.");
            return;
        }

		if (!character.ColocatedWith(targetCharacter))
		{
			character.Send($"{targetCharacter.HowSeen(character, true)} is too far away for you to inject.");
			return;
		}

        if (ss.IsFinished)
        {
            character.Send(
                $"Which bodypart of {targetCharacter.HowSeen(character, type: DescriptionType.Possessive)} do you want to inject {target.HowSeen(character)} into?");
            return;
        }

        Body.IBodypart bodypart = targetCharacter.Body.GetTargetBodypart(ss.PopSpeech());
        if (bodypart == null)
        {
            character.Send(
                $"{targetCharacter.HowSeen(character)} does not have any such bodypart for you to inject {target.HowSeen(character)} into.");
            return;
        }

        string emote = ss.PopParentheses();

        double amount = 0.0;
        if (!ss.IsFinished)
        {
            amount = character.Gameworld.UnitManager.GetBaseUnits(ss.SafeRemainingArgument, UnitType.FluidVolume,
                out bool success);
            if (!success)
            {
                character.OutputHandler.Send("That is not a valid amount to inject.");
                return;
            }

            if (string.IsNullOrWhiteSpace(emote))
            {
                emote = ss.PopParentheses();
            }
        }

        PlayerEmote pemote = null;
        if (!string.IsNullOrWhiteSpace(emote))
        {
            pemote = new PlayerEmote(emote, character);
            if (!pemote.Valid)
            {
                character.Send(pemote.ErrorMessage);
                return;
            }
        }

        switch (targetInjectable.CanInject(targetCharacter.Body, bodypart))
        {
            case WhyCannotInject.CannotInjectEmpty:
                character.Send(
                    $"You cannot inject of  {target.HowSeen(character)} into {targetCharacter.HowSeen(character, type: DescriptionType.Possessive)} {bodypart.FullDescription()} because it is empty.");
                return;
            case WhyCannotInject.CannotInjectNoAccessToPart:
                character.Send(
                    $"You cannot inject of  {target.HowSeen(character)} into {targetCharacter.HowSeen(character, type: DescriptionType.Possessive)} {bodypart.FullDescription()} because the bodypart is obstructed by items.");
                return;
        }

        // If the target could potentially be unwilling, make them agree
        if (character != targetCharacter && !targetCharacter.WillingToPermitMedicalIntervention(character))
        {
            targetCharacter.AddEffect(new Accept(targetCharacter, new GenericProposal(
                text =>
                {
                    if (!targetCharacter.ColocatedWith(character))
                    {
                        targetCharacter.Send(
                            "You are no longer in the same location as the person who wanted to inject you.");
                        return;
                    }

                    if (targetCharacter.Combat != null && targetCharacter.MeleeRange)
                    {
                        targetCharacter.Send("You can't be willing injected while you are in melee combat!");
                        return;
                    }

                    if (character.Combat != null && character.MeleeRange)
                    {
                        targetCharacter.Send(
                            $"{character.HowSeen(targetCharacter, true)} is no longer capable of injecting you as they are in melee combat.");
                        return;
                    }

                    if (!CharacterState.Able.HasFlag(character.State))
                    {
                        targetCharacter.Send(
                            $"{character.HowSeen(targetCharacter, true)} is no longer capable of injecting you as they are {character.State.Describe()}.");
                        return;
                    }

                    if (!targetCharacter.ColocatedWith(character))
                    {
                        targetCharacter.Send(
                            "You are no longer in the same location as the person who wanted to inject you.");
                        return;
                    }

                    if (!character.Body.HeldItems.Contains(target))
                    {
                        targetCharacter.Send(
                            $"{character.HowSeen(targetCharacter, true)} is no longer holding the item they wanted to inject you with.");
                        return;
                    }

                    if (targetInjectable.CanInject(targetCharacter.Body, bodypart) != WhyCannotInject.CanInject)
                    {
                        targetCharacter.Send(
                            $"{character.HowSeen(targetCharacter, true)} is no longer capable of injecting you with the same item.");
                        return;
                    }

                    character.OutputHandler.Handle(
                        new MixedEmoteOutput(
                            new Emote($"@ inject|injects $1's {bodypart.FullDescription()} with $2", character,
                                character, targetCharacter, target), flags: OutputFlags.SuppressObscured).Append(
                            pemote));
                    targetInjectable.Inject(targetCharacter.Body, bodypart, amount, character);
                },
                text =>
                {
                    targetCharacter.OutputHandler.Send(
                        new EmoteOutput(new Emote("@ decline|declines to allow $1 to inject &0.", targetCharacter,
                            targetCharacter, character)));
                },
                () =>
                {
                    targetCharacter.OutputHandler.Send(
                        new EmoteOutput(new Emote("@ decline|declines to allow $1 to inject &0.", targetCharacter,
                            targetCharacter, character)));
                },
                "proposing to be injected", "inject")), TimeSpan.FromSeconds(120));
            character.OutputHandler.Handle(
                new EmoteOutput(
                    new Emote($"@ are|is proposing to inject $0 with $1 on &0's {bodypart.FullDescription()}.",
                        character, targetCharacter, target)));
            return;
        }

        character.OutputHandler.Handle(CharacterInstanceIdentityComparer.SamePhysicalInstance(character, targetCharacter)
            ? new MixedEmoteOutput(
                new Emote($"@ inject|injects &0's {bodypart.FullDescription()} with $1", character, character,
                    target), flags: OutputFlags.SuppressObscured).Append(pemote)
            : new MixedEmoteOutput(
                new Emote($"@ inject|injects $1's {bodypart.FullDescription()} with $2", character, character,
                    targetCharacter, target), flags: OutputFlags.SuppressObscured).Append(pemote));

        targetInjectable.Inject(targetCharacter.Body, bodypart, amount, character);
    }

    [PlayerCommand("Feed", "feed")]
    [RequiredCharacterState(CharacterState.Able)]
    [DelayBlock("general", "You must first stop {0} before you can do that.")]
    [NoMovementCommand]
    [NoMeleeCombatCommand]
    [NoHideCommand]
    [HelpInfo("feed", @"The #3feed#0 command is used to give food, drink or medicine to someone else (either willing or unable to object). 

If the target is able to object, they will have to accept your help. You must be holding the food, medicine or liquid container.

You can use the following syntaxes with this command:

	#3feed <target> <food/medicine>#0 - give food or medicine to a target
	#3feed <target> from <liquid container>#0 - give a drink to the target", AutoHelp.HelpArgOrNoArg)]
    protected static void Feed(ICharacter character, string command)
    {
        if (!character.CanPerformManualAction(out var manualReason))
        {
            character.Send(manualReason);
            return;
        }

        StringStack ss = new(command.RemoveFirstWord());

        ICharacter target = character.TargetActor(ss.PopSpeech());
        if (target == null)
        {
            character.Send("You don't see anyone like that to feed.");
            return;
        }

        if (CharacterInstanceIdentityComparer.SamePhysicalInstance(target, character))
        {
            character.Send("You can't feed yourself. Use the eat, drink and swallow commands instead.");
            return;
        }

		if (!character.ColocatedWith(target))
		{
			character.Send($"{target.HowSeen(character, true)} is too far away for you to feed.");
			return;
		}

        PlayerEmote emote = null;
        if (ss.PeekSpeech().EqualTo("from"))
        {
            ss.PopSpeech();
            if (ss.IsFinished)
            {
                character.Send("Force them to drink from what?");
                return;
            }

            IGameItem container = character.TargetHeldItem(ss.PopSpeech());
            if (container == null)
            {
                character.Send("You aren't holding anything like that to force someone to drink from.");
                return;
            }

            emote = new PlayerEmote(ss.PopParentheses(), character);
            if (!emote.Valid)
            {
                character.OutputHandler.Send(emote.ErrorMessage);
                return;
            }

            ILiquidContainer liquidContainer = container.GetItemType<ILiquidContainer>();
            if (liquidContainer == null)
            {
                character.Send($"{container.HowSeen(character, true)} is not a liquid container.");
                return;
            }

            if (container.GetItemType<IOpenable>()?.IsOpen == false)
            {
                character.Send($"{container.HowSeen(character, true)} is not open.");
                return;
            }

            if (liquidContainer.LiquidMixture?.IsEmpty != false)
            {
                character.Send($"{container.HowSeen(character, true)} is empty.");
                return;
            }

            void ExecuteForceLiquid()
            {
                if (!target.ColocatedWith(character))
                {
                    target.Send("You are no longer in the same location as the person who was going to feed you.");
                    return;
                }

                if (!character.Body.HeldOrWieldedItems.Contains(container))
                {
                    target.Send("Your feeder no longer has the item they were going to feed you from.");
                    return;
                }

                if (!liquidContainer.IsOpen)
                {
                    target.Send("The liquid container they were going to feed you from is no longer open.");
                    return;
                }

                if (liquidContainer.LiquidMixture?.IsEmpty != false)
                {
                    target.Send("The liquid container they were going to feed you from is bone dry.");
                    return;
                }

                if (target.State.HasFlag(CharacterState.Dead))
                {
                    character.OutputHandler.Send("Your target has died.");
                    return;
                }

                if (character.State.HasFlag(CharacterState.Dead))
                {
                    target.Send("Unfortunately the person who was going to feed you is dead.");
                    return;
                }

                character.OutputHandler.Handle(
                    new MixedEmoteOutput(new Emote("@ force|forces $0 to drink from $1", character, target,
                        container)).Append(emote));
                LiquidMixture liquid = liquidContainer.LiquidMixture;
                if (!target.SilentDrink(liquidContainer, Math.Min(0.03, liquidContainer.LiquidMixture.TotalVolume)))
                {
                    target.OutputHandler.Handle(
                        new EmoteOutput(
                            new Emote($"{liquid.LiquidDescription.Proper()} dribbles out of $0's mouth.", target,
                                target)));
                }
            }

            if (target.WillingToPermitMedicalIntervention(character))
            {
                ExecuteForceLiquid();
            }
            else
            {
                character.OutputHandler.Handle(
                    new EmoteOutput(new Emote("@ are|is proposing to give $0 a drink from $1.", character, target,
                        container)));
                target.Send(
                    $"Use the command {"accept".Colour(Telnet.Yellow)} to accept or {"decline".Colour(Telnet.Yellow)} to cancel.");
                target.AddEffect(new Accept(target, new GenericProposal
                {
                    DescriptionString = "being forcefed",
                    Keywords = new[] { "force", "feed" }.ToList(),
                    AcceptAction = text => { ExecuteForceLiquid(); },
                    RejectAction = text =>
                    {
                        target.OutputHandler.Handle(
                            new EmoteOutput(new Emote("@ decline|declines to be force fed.", target)));
                    },
                    ExpireAction = () =>
                    {
                        target.OutputHandler.Handle(
                            new EmoteOutput(new Emote("@ decline|declines to be force fed.", target)));
                    }
                }), TimeSpan.FromSeconds(120));
            }

            return;
        }

        if (ss.IsFinished)
        {
            character.Send("What do you want to feed to them?");
            return;
        }

        IGameItem item = character.TargetHeldItem(ss.PopSpeech());
        if (item == null)
        {
            character.Send("You don't have anything like that to feed to them.");
            return;
        }

        ISwallowable swallow = item.GetItemType<ISwallowable>();
        IEdible edible = item.GetItemType<IEdible>();
        if (swallow == null && edible == null)
        {
            character.Send($"{item.HowSeen(character, true)} is not something that can be fed to people.");
            return;
        }

        emote = new PlayerEmote(ss.PopParentheses(), character);
        if (!emote.Valid)
        {
            character.OutputHandler.Send(emote.ErrorMessage);
            return;
        }

        void ExecuteForceFeed()
        {
            if (!target.ColocatedWith(character))
            {
                target.Send("You are no longer in the same location as the person who was going to feed you.");
                return;
            }

            if (!character.Body.HeldOrWieldedItems.Contains(item))
            {
                target.Send("Your feeder no longer has the item they were going to feed you from.");
                return;
            }

            if (target.State.HasFlag(CharacterState.Dead))
            {
                character.OutputHandler.Send("Your target has died.");
                return;
            }

            if (character.State.HasFlag(CharacterState.Dead))
            {
                target.Send("Unfortunately the person who was going to feed you is dead.");
                return;
            }

            IGameItem newItem = item.DropsWhole(1) ? item : item.Get(target.Body, 1);
            swallow = newItem?.GetItemType<ISwallowable>();
            edible = newItem?.GetItemType<IEdible>();
            character.OutputHandler.Handle(
                new MixedEmoteOutput(new Emote($"@ force|forces $0 to {(swallow != null ? "swallow" : "eat")} $1",
                    character, target, newItem)).Append(emote));
            if (swallow != null)
            {
                if (!target.SilentSwallow(swallow))
                {
                    target.OutputHandler.Handle(
                        new EmoteOutput(new Emote($"$1 rolls out of $0's mouth.", target, target, newItem)));
                    newItem.RoomLayer = target.RoomLayer;
                    newItem.InsertAtSource(target);
                }
            }
            else
            {
                if (newItem != item)
                {
                    if (!character.Body.CanGet(newItem, 0))
                    {
                        newItem.RoomLayer = character.RoomLayer;
                        newItem.InsertAtSource(character);
                    }
                    else
                    {
                        character.Body.Get(newItem, silent: true);
                    }
                }

                if (target.SilentEat(edible, 1))
                {
                }
                else
                {
                    target.OutputHandler.Handle(
                        new EmoteOutput(new Emote($"$1 falls out of $0's mouth.", target, target, newItem)));
                    character.Body.Take(newItem);
                    newItem.RoomLayer = target.RoomLayer;
                    newItem.InsertAtSource(target);
                }
            }
        }

        if (target.WillingToPermitMedicalIntervention(character))
        {
            ExecuteForceFeed();
        }
        else
        {
            character.OutputHandler.Handle(
                new EmoteOutput(new Emote("@ are|is proposing to feed $0 $1.", character, target, item)));
            target.Send(
                $"Use the command {"accept".Colour(Telnet.Yellow)} to accept or {"decline".Colour(Telnet.Yellow)} to cancel.");
            target.AddEffect(new Accept(target, new GenericProposal
            {
                DescriptionString = "being forcefed",
                Keywords = new[] { "force", "feed" }.ToList(),
                AcceptAction = text => { ExecuteForceFeed(); },
                RejectAction = text =>
                {
                    target.OutputHandler.Handle(
                        new EmoteOutput(new Emote("@ decline|declines to be force fed.", target)));
                },
                ExpireAction = () =>
                {
                    target.OutputHandler.Handle(
                        new EmoteOutput(new Emote("@ decline|declines to be force fed.", target)));
                }
            }), TimeSpan.FromSeconds(120));
        }
    }

    [PlayerCommand("Swallow", "swallow")]
    [RequiredCharacterState(CharacterState.Able)]
    [DelayBlock("general", "You must first stop {0} before you can do that.")]
    [HelpInfo("swallow", @"The #3swallow#0 command is used to swallow a pill or other solid medicine.

You can swallow pills directly out of containers, including containers on tables.

The syntax is as follows:

	#3swallow <pill>#0 - swallow a pill that you are holding
	#3swallow <pill> from <container>#0 - swallow a pill from a container you're holding
	#3swallow <pill> on <table>#0 - swallow a pill that is sitting on a table
	#3swallow <pill> from <container> on <table>#0 - swallow a pill from a container on a table", AutoHelp.HelpArgOrNoArg)]
    protected static void Swallow(ICharacter character, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());
        if (ss.IsFinished)
        {
            character.Send("What is it that you want to swallow?");
            return;
        }

        Match match = EatRegex.Match(command.RemoveFirstWord());
        if (!match.Success)
        {
            character.Send("The correct syntax is {0}.",
                "swallow <pill> [from <container>] [on <table>]".Colour(Telnet.Yellow));
            return;
        }

        ITable table = null;
        if (!string.IsNullOrEmpty(match.Groups["table"].Value))
        {
            IGameItem tableItem = character.TargetLocalItem(match.Groups["table"].Value);
            if (tableItem == null)
            {
                character.Send("You do not see any tables like that to swallow anything from.");
                return;
            }

            if (!tableItem.IsItemType<ITable>())
            {
                character.Send("{0} is not a table, and so you may not swallow anything from it.",
                    tableItem.HowSeen(character, true));
                return;
            }

            if (!tableItem.IsItemType<IContainer>())
            {
                character.Send(
                    "Although {0} is a table, it is not a container and so does not have anything you can swallow.",
                    tableItem.HowSeen(character));
                return;
            }

            (bool truth, string error) = character.CanReachItem(tableItem);
            if (!truth)
            {
                character.Send(error);
                return;
            }

            table = tableItem.GetItemType<ITable>();
        }

        IContainer container = null;
        if (!string.IsNullOrEmpty(match.Groups["container"].Value))
        {
            IGameItem targetContainer = null;
            if (table == null)
            {
                targetContainer = character.TargetItem(match.Groups["container"].Value);
            }
            else
            {
                targetContainer =
                    table.Parent.GetItemType<IContainer>()
                         .Contents.GetFromItemListByKeyword(match.Groups["container"].Value, character);
            }

            if (targetContainer == null)
            {
                character.Send("You do not see anything like that to swallow anything from.");
                return;
            }

            if (!targetContainer.IsItemType<IContainer>())
            {
                character.Send("{0} is not a container, and so you cannot swallow anything from it.",
                    targetContainer.HowSeen(character, true));
                return;
            }

            (bool truth, string error) = character.CanReachItem(targetContainer);
            if (!truth)
            {
                character.Send(error);
                return;
            }

            container = targetContainer.GetItemType<IContainer>();
        }
        else if (table != null)
        {
            container = table.Parent.GetItemType<IContainer>();
            table = null;
        }

        if (container?.Parent.IsItemType<IOpenable>() == true && !container.Parent.GetItemType<IOpenable>().IsOpen)
        {
            character.Send("You cannot swallow anything from {0} if it is closed.",
                container.Parent.HowSeen(character));
            return;
        }

        IGameItem target = container == null
            ? character.TargetHeldItem(match.Groups["food"].Value)
            : container.Contents.GetFromItemListByKeyword(match.Groups["food"].Value, character);
        if (target == null)
        {
            if (container == null)
            {
                character.Send("You do not have anything like that to swallow.");
                return;
            }

            character.Send("There is nothing like that in {0} for you to swallow.",
                container.Parent.HowSeen(character));
            return;
        }

        ISwallowable targetAsSwallowable = target.GetItemType<ISwallowable>();
        if (targetAsSwallowable == null)
        {
            character.Send("{0} is not something that you can swallow.", target.HowSeen(character, true));
            return;
        }

        PlayerEmote emote = new(match.Groups["emote"].Value, character);
        if (!emote.Valid)
        {
            character.Send(emote.ErrorMessage);
            return;
        }

        character.Swallow(targetAsSwallowable, container, table, emote);
    }

    private static void EatYield(ICharacter character, StringStack input, double bites)
    {
        var yield = input.PopSpeech().Trim().ToLowerInvariant();
        var emoteText = input.PopParentheses();
        if (string.IsNullOrWhiteSpace(yield) || !input.IsFinished)
        {
            character.Send($"Use {"eat [all|<bites>] yield <type> [(emote)]".ColourCommand()}. Quote a yield name that contains spaces.");
            return;
        }

        PlayerEmote emote = new(emoteText, character);
        if (!emote.Valid)
        {
            character.Send(emote.ErrorMessage);
            return;
        }

        if (!character.Location.ForagableTypes.Any(x => x.EqualTo(yield)))
        {
            character.OutputHandler.Send(
                $"There is no foragable type {yield.Colour(Telnet.Green)} to eat at this location. You might need to look elsewhere.");
            return;
        }

        character.Eat(yield, bites, emote);
    }

    public const string EatHelpText = @"The #3eat#0 command is used to make your character eat food.

You can eat food directly from containers, including containers on tables (e.g. a dinner plate). Some characters might be able to eat ""yield"" directly from the room, like vegetation.

The core syntax for this command is as follows:

	#3eat <food>#0 - eat a bite of some food
	#3eat all <food>#0 - eat all bites of a particular food item
	#3eat <##bites> <food>#0 - eat a certain number of bites of a food item
	#3eat [all|<##bites>] <food> from <container>#0 - eats food (as above) from a container
	#3eat [all|<##bites>] <food> on <table>#0 - eats food (as above) from a table
	#3eat [all|<##bites>] <food> from <container> on <table>#0 - eats food (as above) from a container on a table

Additionally, if you can eat foragable yields, the syntax is as per below:

	#3eat yield <which>#0 - eats a bite of a yield directly from a room (if permitted)
	#3eat all yield <which>#0 - eats all bites of a yield directly from a room
	#3eat <##bites> yield <which>#0 - eats a certain number of bites of yield from a room

Quote a yield name that contains spaces.";

    [PlayerCommand("Eat", "eat")]
    [RequiredCharacterState(CharacterState.Able)]
    [DelayBlock("general", "You must first stop {0} before you can do that.")]
    [HelpInfo("eat", EatHelpText, AutoHelp.HelpArgOrNoArg)]
    protected static void Eat(ICharacter character, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());
        if (ss.IsFinished)
        {
            character.Send("What is it that you want to eat?");
            return;
        }

        var prefix = ss.PeekSpeech();
        var bitesOfYield = 1.0;
        if (prefix.EqualTo("all"))
        {
            bitesOfYield = 0.0;
            ss.PopSpeech();
        }
        else if (double.TryParse(prefix, NumberStyles.Float, character, out var requestedBites))
        {
            bitesOfYield = requestedBites;
            ss.PopSpeech();
        }

        if (ss.PopSpeech().EqualTo("yield"))
        {
            EatYield(character, ss, bitesOfYield);
            return;
        }

        Match match = EatRegex.Match(command.RemoveFirstWord());
        if (!match.Success || match.Groups["yield"].Length > 0)
        {
            character.OutputHandler.Send(EatHelpText.SubstituteANSIColour());
            return;
        }

        ITable table = null;
        if (!string.IsNullOrEmpty(match.Groups["table"].Value))
        {
            IGameItem tableItem = character.TargetLocalItem(match.Groups["table"].Value);
            if (tableItem == null)
            {
                character.Send("You do not see any tables like that to eat from.");
                return;
            }

            if (!tableItem.IsItemType<ITable>())
            {
                character.Send("{0} is not a table, and so you may not eat from it.",
                    tableItem.HowSeen(character, true));
                return;
            }

            if (!tableItem.IsItemType<IContainer>())
            {
                character.Send(
                    "Although {0} is a table, it is not a container and so does not have anything you can eat.",
                    tableItem.HowSeen(character));
                return;
            }

            (bool truth, string error) = character.CanReachItem(tableItem);
            if (!truth)
            {
                character.Send(error);
                return;
            }

            table = tableItem.GetItemType<ITable>();
        }

        IContainer container = null;
        if (!string.IsNullOrEmpty(match.Groups["container"].Value))
        {
            IGameItem targetContainer = null;
            if (table == null)
            {
                targetContainer = character.TargetItem(match.Groups["container"].Value);
            }
            else
            {
                targetContainer =
                    table.Parent.GetItemType<IContainer>()
                         .Contents.GetFromItemListByKeyword(match.Groups["container"].Value, character);
            }

            if (targetContainer == null)
            {
                character.Send("You do not see anything like that to eat from.");
                return;
            }

            if (!targetContainer.IsItemType<IContainer>())
            {
                character.Send("{0} is not a container, and so you cannot eat anything from it.",
                    targetContainer.HowSeen(character, true));
                return;
            }

            (bool truth, string error) = character.CanReachItem(targetContainer);
            if (!truth)
            {
                character.Send(error);
                return;
            }

            container = targetContainer.GetItemType<IContainer>();
        }
        else if (table != null)
        {
            container = table.Parent.GetItemType<IContainer>();
            table = null;
        }

        if (container?.Parent.IsItemType<IOpenable>() == true && !container.Parent.GetItemType<IOpenable>().IsOpen)
        {
            character.Send("You cannot eat anything from {0} if it is closed.",
                container.Parent.HowSeen(character));
            return;
        }

        IGameItem target = container == null
            ? character.TargetHeldItem(match.Groups["food"].Value)
            : container.Contents.GetFromItemListByKeyword(match.Groups["food"].Value, character);
        if (target == null)
        {
            if (container == null)
            {
                character.Send("You do not have anything like that to eat.");
                return;
            }

            character.Send("There is nothing like that in {0} for you to eat.", container.Parent.HowSeen(character));
            return;
        }

        IEdible targetAsFood = target.GetItemType<IEdible>();
        ICorpse targetAsCorpse = target.GetItemType<ICorpse>();
        ISeveredBodypart targetAsBodypart = target.GetItemType<ISeveredBodypart>();
        if (targetAsFood == null && targetAsCorpse == null && targetAsBodypart == null)
        {
            if (character.IsAdministrator())
            {
                character.OutputHandler.Handle(new EmoteOutput(new Emote("@ eat|eats $0.", character, target),
                    flags: OutputFlags.SuppressObscured));
                character.Body.Take(target);
                target.Delete();
                return;
            }

            character.Send("{0} is not something that you can eat.", target.HowSeen(character, true));
            return;
        }

        double bites = match.Groups["all"].Length > 0 ? 0 :
            match.Groups["bites"].Length > 0 ? double.Parse(match.Groups["bites"].Value) : 1;

        PlayerEmote emote = new(match.Groups["emote"].Value, character);
        if (!emote.Valid)
        {
            character.Send(emote.ErrorMessage);
            return;
        }

        if (targetAsBodypart != null)
        {
            character.Eat(targetAsBodypart, bites, emote);
        }
        else if (targetAsCorpse != null)
        {
            character.Eat(targetAsCorpse, bites, emote);
        }
        else
        {
            character.Eat(targetAsFood, container, table, bites, emote);
        }
    }

    public const string DrinkHelpText = @"The #3drink#0 command is used to make your character drink a liquid. You can drink directly from beverage containers that are on tables. If you don't specify a quantity to drink, you will drink approximately 30ml/1oz.

The core syntax for this command is as follows:

	#3drink <container>#0 - drink a sip from a liquid container
	#3drink <amount> <container>#0 - drink an amount from a liquid container
	#3drink <container> on <table>#0 - drink a sip from a liquid container on a table
	#3drink <amount> <container> on <table>#0 - drink an amount from a liquid container on a table

#6Note - for the amount, you can either use a quantity with units (e.g. 30ml/1oz) or if you use a number, it's a multiplier of the default sip amount.#0";

    [PlayerCommand("Drink", "drink")]
    [RequiredCharacterState(CharacterState.Able)]
    [DelayBlock("general", "You must first stop {0} before you can do that.")]
    [HelpInfo("drink", DrinkHelpText, AutoHelp.HelpArgOrNoArg)]
    protected static void Drink(ICharacter character, string command)
    {
        string text = command.RemoveFirstWord();
        if (string.IsNullOrEmpty(text))
        {
            character.Send("What is it that you want to drink?");
            return;
        }

		if (!TryParseDrinkCommand(text, amountText => TryParseDrinkAmount(character, amountText, out _),
			    out var parsed))
		{
			character.OutputHandler.Send(DrinkHelpText.SubstituteANSIColour());
			return;
		}

		IGameItem targetTable = null, target = null;
		if (!string.IsNullOrEmpty(parsed.Table))
		{
			targetTable = character.TargetLocalItem(parsed.Table);
			if (targetTable == null)
			{
				character.Send("You do not see any table like that to find drinks on.");
                return;
            }

            if (!targetTable.IsItemType<ITable>() || !targetTable.IsItemType<IContainer>())
            {
                character.Send("{0} is not something that you can find drinks on.",
                    targetTable.HowSeen(character, true));
                return;
            }

			target =
				targetTable.GetItemType<IContainer>()
						   .Contents.GetFromItemListByKeyword(parsed.Target, character);

			if (target == null)
			{
                character.Send("There is nothing like that on {0} that you can drink.",
                    targetTable.HowSeen(character));
                return;
            }

            (bool truth, string error) = character.CanReachItem(target);
            if (!truth)
            {
                character.Send(error);
                return;
            }
		}
		else
		{
			target = character.TargetItem(parsed.Target);
			if (target == null)
			{
				character.Send("You do not have anything like that to drink from.");
                return;
            }
        }

        ILiquidContainer targetAsDrink = target.GetItemType<ILiquidContainer>();
        if (targetAsDrink == null)
        {
            character.Send("That is not a liquid container.");
            return;
        }

        if (targetAsDrink.IsOpen && targetAsDrink.LiquidMixture?.IsEmpty != false)
        {
            character.Send("{0} is bone dry.", target.HowSeen(character, true));
            return;
		}

		double amount = character.Gameworld.GetStaticDouble("DefaultSipAmount");
		if (!string.IsNullOrEmpty(parsed.Amount))
		{
			if (!TryParseDrinkAmount(character, parsed.Amount, out amount))
			{
				character.Send($"The text {parsed.Amount.ColourCommand()} is not a valid amount to drink.");
				return;
			}
		}

        if (targetAsDrink.LiquidMixture is not null && amount > targetAsDrink.LiquidMixture.TotalVolume)
        {
            amount = targetAsDrink.LiquidMixture.TotalVolume;
        }

        if (amount > 0.5)
        {
            character.Send("You couldn't possibly drink so much at once.");
            return;
        }

		PlayerEmote emote = null;
		if (!string.IsNullOrEmpty(parsed.Emote))
		{
			emote = new PlayerEmote(parsed.Emote, character);
			if (!emote.Valid)
			{
                character.Send(emote.ErrorMessage);
                return;
            }
        }

        character.Drink(targetAsDrink, targetTable?.GetItemType<ITable>(), amount, emote);
    }

    public const string FillHelpText = @"The #3fill#0 command allows you fill up one liquid container from another, or some other source of liquid like a river or puddle.

The syntax to use this command is as follows:

	#3fill <vessel> <from vessel>#0 - fills as much liquid as possible into the vessel from another
	#3fill <vessel> <from vessel> <amount>#0 - fills a specific amount of liquid from one vessel to another
	#3fill <vessel> <character> <from vessel>#0 - fills as much liquid as possible into the vessel from another held by someone else
	#3fill <vessel> <character> <from vessel> <amount>#0 - fills a specific amount of liquid from one vessel held by someone else to another";

    [PlayerCommand("Fill", "fill")]
    [RequiredCharacterState(CharacterState.Able)]
    [DelayBlock("general", "You must first stop {0} before you can do that.")]
    [NoHideCommand]
    [NoCombatCommand]
    [HelpInfo("fill", FillHelpText, AutoHelp.HelpArgOrNoArg)]
    protected static void Fill(ICharacter character, string command)
    {
        string text = command.RemoveFirstWord();
        if (string.IsNullOrEmpty(text))
        {
            character.Send("What vessel do you want to fill?");
            return;
        }

		if (!TryParseFillCommand(text, amountText => IsFluidVolumeAmount(character, amountText), true,
			    out var parsed))
		{
			character.OutputHandler.Send(FillHelpText.SubstituteANSIColour());
			return;
		}

		IGameItem target = character.TargetHeldItem(parsed.Target);
		if (target == null)
		{
			character.Send("You do not have anything like that to fill.");
            return;
        }

        ILiquidContainer targetAsContainer = target.GetItemType<ILiquidContainer>();
        if (targetAsContainer == null)
        {
            character.Send("{0} is not a liquid container.", target.HowSeen(character, true));
            return;
        }

        if (targetAsContainer.LiquidMixture?.TotalVolume >= targetAsContainer.LiquidCapacity)
        {
            character.Send($"{target.HowSeen(character, true)} is already full.");
            return;
        }

		IGameItem container;
		ICharacter containerOwner = null;
		if (!string.IsNullOrEmpty(parsed.Owner))
		{
			containerOwner = character.TargetActorOrCorpse(parsed.Owner);
			if (containerOwner == null)
			{
				character.OutputHandler.Send(
                    "You don't see anyone like that whose containers you can fill liquid from.");
                return;
            }

            if (CharacterInstanceIdentityComparer.SamePhysicalInstance(containerOwner, character))
            {
                character.OutputHandler.Send(
                    "You cannot use the version of this command with a specified container owner with yourself as the target.");
                return;
            }

			if (!character.ColocatedWith(containerOwner))
			{
				character.OutputHandler.Send(
					$"{containerOwner.HowSeen(character, true)} is too far away for you to fill from one of {containerOwner.ApparentGender(character).Possessive()} containers.");
				return;
			}

            if (!containerOwner.WillingToPermitInventoryManipulation(character))
            {
                character.OutputHandler.Send(
                    $"{containerOwner.HowSeen(character, true)} will not permit you to interact with {containerOwner.ApparentGender(character).Possessive()} containers.");
                return;
            }

			container = containerOwner.Body.ExternalItemsForOtherActors.Where(x => character.CanSee(x))
									  .GetFromItemListByKeyword(parsed.From, character);
			if (container == null)
			{
				character.Send("{0} has nothing like that from which to fill {1}.",
                    containerOwner.HowSeen(character, true), target.HowSeen(character));
                return;
            }
		}
		else
		{
			container = character.TargetItem(parsed.From);
			if (container == null)
			{
				character.Send("There is nothing like from which to fill {0}.", target.HowSeen(character));
                return;
            }
        }

        ILiquidContainer containerAsContainer = container.GetItemType<ILiquidContainer>();
        if (containerAsContainer == null)
        {
            character.Send("{0} is not a liquid container.", container.HowSeen(character, true));
            return;
        }

        if (!targetAsContainer.IsOpen)
        {
            character.Send("{0} is not open.", target.HowSeen(character, true));
            return;
        }

        if (!containerAsContainer.IsOpen)
        {
            character.Send("{0} is not open.", container.HowSeen(character, true));
            return;
        }

        if (containerAsContainer.LiquidMixture?.IsEmpty != false)
        {
            character.Send("{0} is empty.", container.HowSeen(character, true));
            return;
        }

		PlayerEmote emote = null;
		if (!string.IsNullOrEmpty(parsed.Emote))
		{
			emote = new PlayerEmote(parsed.Emote, character);
			if (!emote.Valid)
			{
				character.Send(emote.ErrorMessage);
                return;
            }
        }

		double amount = Math.Min(targetAsContainer.LiquidCapacity - (targetAsContainer.LiquidMixture?.TotalVolume ?? 0.0),
			containerAsContainer.LiquidMixture.TotalVolume);
		if (!string.IsNullOrEmpty(parsed.Amount))
		{
			amount = character.Gameworld.UnitManager.GetBaseUnits(parsed.Amount, UnitType.FluidVolume,
				out bool success);
			if (!success)
			{
                character.Send("That is not a valid amount of liquid.");
                return;
            }
        }

        amount = Math.Min(targetAsContainer.LiquidCapacity - (targetAsContainer.LiquidMixture?.TotalVolume ?? 0.0),
            Math.Min(containerAsContainer.LiquidMixture.TotalVolume, amount));

        if (amount <= 0.0)
        {
            character.Send("That is not a valid amount of liquid.");
            return;
        }

        (bool truth, string error) = character.CanManipulateItem(target);
        if (!truth)
        {
            character.Send(error);
            return;
        }

		(truth, error) = character.CanManipulateItem(container);
		if (!truth)
		{
			character.Send(error);
			return;
		}

        FillVessel(character, targetAsContainer, containerAsContainer, amount, containerOwner, emote);
    }

    internal static void FillVessel(ICharacter character, ILiquidContainer targetAsContainer,
        ILiquidContainer containerAsContainer, double amount, ICharacter? containerOwner = null, PlayerEmote? emote = null,
        Func<bool>? stillAvailable = null)
    {
        var target = targetAsContainer.Parent;
        var container = containerAsContainer.Parent;
        if (containerOwner == null)
        {
            character.OutputHandler.Handle(new MixedEmoteOutput(new Emote(
                    $"@ fill|fills $0 from $1 with {containerAsContainer.LiquidMixture.ColouredLiquidDescription}",
                    character, target,
                    container), flags: OutputFlags.SuppressObscured, style: OutputStyle.IgnoreLiquidsAndFlags)
                .Append(emote));
        }
        else
        {
            character.OutputHandler.Handle(new MixedEmoteOutput(new Emote(
                    $"@ fill|fills $0 from $2's $1 with {containerAsContainer.LiquidMixture.ColouredLiquidDescription}",
                    character, target,
                    container, containerOwner), flags: OutputFlags.SuppressObscured,
                style: OutputStyle.IgnoreLiquidsAndFlags).Append(emote));
        }

		var freshnessNow = DateTime.UtcNow;
		containerAsContainer.ResolveLiquidFreshness(freshnessNow);
		targetAsContainer.ResolveLiquidFreshness(freshnessNow);
        if (stillAvailable?.Invoke() == false) return;
        targetAsContainer.MergeLiquid(containerAsContainer.RemoveLiquidAmount(amount, character, "fill"), character,
                "fill");
    }

    [PlayerCommand("FillGas", "fillgas")]
    [RequiredCharacterState(CharacterState.Able)]
    [DelayBlock("general", "You must first stop {0} before you can do that.")]
    [NoHideCommand]
    [NoCombatCommand]
    [HelpInfo("fillgas", FillGasHelpText, AutoHelp.HelpArgOrNoArg)]
    protected static void FillGas(ICharacter character, string command)
    {
        string text = command.RemoveFirstWord();
        if (string.IsNullOrEmpty(text))
        {
            character.Send("What vessel do you want to fill?");
            return;
        }

		if (!TryParseFillCommand(text, amountText => IsFluidVolumeAmount(character, amountText), false,
			    out var parsed))
		{
			character.OutputHandler.Send(FillGasHelpText.SubstituteANSIColour());
			return;
		}

		IGameItem target = character.TargetHeldItem(parsed.Target);
		if (target == null)
		{
			character.Send("You do not have anything like that to fill.");
            return;
        }

        IGasContainer targetContainer = target.GetItemType<IGasContainer>();
        if (targetContainer == null)
        {
            character.Send("{0} is not a gas container.", target.HowSeen(character, true));
            return;
        }

		IGameItem source = character.TargetItem(parsed.From);
		if (source == null)
		{
			character.Send("There is nothing like that from which to fill {0}.", target.HowSeen(character));
            return;
        }

        IGasContainer sourceContainer = source.GetItemType<IGasContainer>();
        if (sourceContainer == null)
        {
            character.Send("{0} is not a gas container.", source.HowSeen(character, true));
            return;
        }

        if (sourceContainer.Gas == null || sourceContainer.GasVolumeAtOneAtmosphere <= 0)
        {
            character.Send("{0} is empty.", source.HowSeen(character, true));
            return;
        }

        if (targetContainer.Gas != null && !targetContainer.Gas.GasCountAs(sourceContainer.Gas))
        {
            character.Send("{0} already contains a different gas.", target.HowSeen(character, true));
            return;
        }

		double amount = Math.Min(targetContainer.GasCapacityAtOneAtmosphere - targetContainer.GasVolumeAtOneAtmosphere,
				sourceContainer.GasVolumeAtOneAtmosphere);
		if (!string.IsNullOrEmpty(parsed.Amount))
		{
			amount = character.Gameworld.UnitManager.GetBaseUnits(parsed.Amount, UnitType.FluidVolume,
					out bool success);
			if (!success)
			{
                character.Send("That is not a valid amount of gas.");
                return;
            }

            amount = Math.Min(amount,
                    Math.Min(targetContainer.GasCapacityAtOneAtmosphere - targetContainer.GasVolumeAtOneAtmosphere,
                            sourceContainer.GasVolumeAtOneAtmosphere));
        }

        if (amount <= 0.0)
        {
            character.Send("There is not room for any gas to transfer.");
            return;
        }

        (bool truth, string error) = character.CanManipulateItem(target);
        if (!truth)
        {
            character.Send(error);
            return;
        }

        (truth, error) = character.CanManipulateItem(source);
        if (!truth)
        {
            character.Send(error);
            return;
        }

        if (targetContainer.Gas == null)
        {
            targetContainer.Gas = sourceContainer.Gas;
        }

        sourceContainer.GasVolumeAtOneAtmosphere -= amount;
        targetContainer.GasVolumeAtOneAtmosphere += amount;

        character.OutputHandler.Handle(new EmoteOutput(new Emote("@ fill|fills $0 from $1", character, target, source)));
    }

    [PlayerCommand("Empty", "empty")]
    [RequiredCharacterState(CharacterState.Able)]
    [DelayBlock("general", "You must first stop {0} before you can do that.")]
    [NoHideCommand]
    [HelpInfo("empty",
        @"The #3empty#0 command allows you to empty out the contents of a container, or pour liquid out of a liquid container. 

The syntax is as follows:

	#3empty <container> [<other container>]#0 - empty the contents of a container (optionally into another container or another person's container)
	#3empty <liquid container> [<amount>]#0 - tip liquid from a liquid container onto the ground.",
        AutoHelp.HelpArgOrNoArg)]
    protected static void Empty(ICharacter actor, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());
        IGameItem target = actor.TargetItem(ss.PopSpeech());
        if (target == null)
        {
            actor.Send("You do not see anything like that to empty.");
            return;
        }

        PlayerEmote emote = null;
        string emoteText = ss.PopParentheses();
        if (!string.IsNullOrEmpty(emoteText))
        {
            emote = new PlayerEmote(new StringStack(emoteText).PopParentheses(), actor);
            if (!emote.Valid)
            {
                actor.Send(emote.ErrorMessage);
                return;
            }
        }

        if (!actor.Location.CanGetAccess(target, actor))
        {
            actor.OutputHandler.Send(actor.Location.WhyCannotGetAccess(target, actor));
            return;
        }

        ILiquidContainer liquidContainer = target.GetItemType<ILiquidContainer>();
        if (liquidContainer != null)
        {
            if (!liquidContainer.IsOpen)
            {
                actor.Send("{0} is not open.", target.HowSeen(actor, true));
                return;
            }

            if (liquidContainer.LiquidMixture?.IsEmpty != false)
            {
                actor.Send("{0} is empty.", target.HowSeen(actor, true));
                return;
            }

			if (target.InInventoryOf == null && !liquidContainer.CanBeEmptiedWhenInRoom)
            {
                actor.OutputHandler.Send(
                    $"{target.HowSeen(actor, true)} cannot be emptied when it is on the ground.");
                return;
            }

            double amount = liquidContainer.LiquidMixture.TotalVolume;
            if (!ss.IsFinished)
            {
                amount = actor.Gameworld.UnitManager.GetBaseUnits(ss.PopSpeech(), UnitType.FluidVolume,
                    out bool success);
                if (!success)
                {
                    actor.OutputHandler.Send("That is not a valid amount of liquid.");
                    return;
                }

                emoteText = ss.PopParentheses();
                if (!string.IsNullOrEmpty(emoteText))
                {
                    emote = new PlayerEmote(new StringStack(emoteText).PopParentheses(), actor);
                    if (!emote.Valid)
                    {
                        actor.OutputHandler.Send(emote.ErrorMessage);
                        return;
                    }
                }
            }

            amount = Math.Min(liquidContainer.LiquidMixture.TotalVolume, amount);

            actor.OutputHandler.Handle(new MixedEmoteOutput(new Emote(
                    $"@ pour|pours {liquidContainer.LiquidMixture.ColouredLiquidDescription} out of $0", actor, target),
                flags: OutputFlags.SuppressObscured, style: OutputStyle.IgnoreLiquidsAndFlags).Append(emote));
            LiquidMixture mixture = new(liquidContainer.LiquidMixture);
            mixture.SetLiquidVolume(amount);
            PuddleGameItemComponentProto.TopUpOrCreateNewPuddle(mixture, actor.Location, actor.RoomLayer, actor);
            liquidContainer.ReduceLiquidQuantity(amount, actor, "empty");
            return;
        }

        IContainer container = target.GetItemType<IContainer>();
        if (container == null)
        {
            actor.OutputHandler.Send(
                $"{target.HowSeen(actor, true)} is not any kind of container, and so cannot be emptied.");
            return;
        }

        if (target.GetItemType<IOpenable>()?.IsOpen == false)
        {
            actor.OutputHandler.Send(
                $"{target.HowSeen(actor, true)} is not open.");
            return;
        }

        if (!container.Contents.Any())
        {
            actor.OutputHandler.Send($"{target.HowSeen(actor, true)} is already empty.");
            return;
        }

        if (!ss.IsFinished)
        {
            string secondTargetText = ss.PopSafe();
            IGameItem secondTarget = actor.TargetItem(secondTargetText);
            if (secondTarget == null)
            {
                actor.OutputHandler.Send($"You don't see anything like that to empty {target.HowSeen(actor)} into.");
                return;
            }

            (bool truth, string error) = actor.CanManipulateItem(secondTarget);
            if (!truth)
            {
                actor.OutputHandler.Send(error);
                return;
            }

            IContainer secondContainer = secondTarget.GetItemType<IContainer>();
            if (secondContainer == null)
            {
                actor.Send(
                    $"{secondTarget.HowSeen(actor, true)} is not a container, so you can't empty anything into it.");
                return;
            }

            if (secondTarget.GetItemType<IOpenable>()?.IsOpen == false)
            {
                actor.OutputHandler.Send(
                    $"{secondTarget.HowSeen(actor, true)} is not open.");
                return;
            }

            if (secondTarget == target)
            {
                actor.OutputHandler.Send($"You cannot empty a container into itself.");
                return;
            }

            container.Empty(actor, secondContainer, emote);
            return;
        }

        container.Empty(actor, null, emote);
    }

    [PlayerCommand("Pour", "pour")]
    [RequiredCharacterState(CharacterState.Able)]
    [DelayBlock("general", "You must first stop {0} before you can do that.")]
    [NoHideCommand]
    [HelpInfo("pour",
        @"The #3pour#0 command allows you to pour liquid from one vessel to another. You must be holding the container you want to pour from.

The syntax is as follows:

	#3pour [<amount>] <container> into <other>#0 - pour liquid from one container to another",
        AutoHelp.HelpArgOrNoArg)]
	protected static void Pour(ICharacter actor, string command)
	{
		if (!TryParsePourCommand(command.RemoveFirstWord(), out var parsed))
		{
			actor.OutputHandler.Send("The syntax is #3pour [<amount>] <container> into <other>#0.".SubstituteANSIColour());
			return;
		}

		IGameItem fromItem = actor.TargetPersonalItem(parsed.From);
		if (fromItem == null)
		{
			actor.OutputHandler.Send("You don't have anything like that to pour from.");
            return;
        }

        ILiquidContainer fromItemContainer = fromItem.GetItemType<ILiquidContainer>();
        if (fromItemContainer == null)
        {
            actor.OutputHandler.Send($"{fromItem.HowSeen(actor)} is not a liquid container.");
            return;
        }

        if (!fromItemContainer.IsOpen)
        {
            actor.OutputHandler.Send($"{fromItem.HowSeen(actor)} is not open.");
            return;
        }

        if (fromItemContainer.LiquidMixture?.IsEmpty != false)
        {
            actor.OutputHandler.Send($"{fromItem.HowSeen(actor)} is empty.");
			return;
		}

		double amount = fromItemContainer.LiquidVolume;
		if (!string.IsNullOrEmpty(parsed.Amount))
		{
			amount = actor.Gameworld.UnitManager.GetBaseUnits(parsed.Amount, UnitType.FluidVolume, out bool success);
			if (!success)
			{
				actor.OutputHandler.Send("That is not a valid amount of liquid to pour.");
				return;
			}
		}

		amount = Math.Min(amount, fromItemContainer.LiquidVolume);
		if (string.IsNullOrEmpty(parsed.Into))
		{
			actor.OutputHandler.Send($"What do you want to pour the liquid from {fromItem.HowSeen(actor)} into?");
			return;
		}

		IGameItem intoItem = actor.TargetItem(parsed.Into);
        if (intoItem == null)
        {
            actor.OutputHandler.Send(
                $"You don't see anything like that for you to pour the contents of {fromItem.HowSeen(actor)} into.");
            return;
        }

        (bool truth, string error) = actor.CanManipulateItem(intoItem);
        if (!truth)
        {
            actor.Send(error);
            return;
        }

        ILiquidContainer intoItemContainer = intoItem.GetItemType<ILiquidContainer>();
        if (intoItemContainer == null)
        {
            actor.OutputHandler.Send($"{intoItem.HowSeen(actor, true)} is not a liquid container.");
            return;
        }

        if (!intoItemContainer.IsOpen)
        {
            actor.OutputHandler.Send($"{intoItem.HowSeen(actor, true)} is not open.");
            return;
        }

        if (intoItemContainer.LiquidMixture?.CanMerge(fromItemContainer.LiquidMixture) == false)
        {
            actor.OutputHandler.Send($"Unfortunately, the liquid contents of those two containers cannot mix.");
            return;
        }

        if (intoItemContainer.LiquidCapacity - intoItemContainer.LiquidVolume <= 0.0)
        {
            actor.OutputHandler.Send($"{intoItem.HowSeen(actor, true)} is full to the brim and can hold no more.");
            return;
        }

		PlayerEmote emote = null;
		if (!string.IsNullOrEmpty(parsed.Emote))
		{
			emote = new PlayerEmote(parsed.Emote, actor);
			if (!emote.Valid)
			{
                actor.Send(emote.ErrorMessage);
                return;
            }
        }

        amount = Math.Min(amount, intoItemContainer.LiquidCapacity - intoItemContainer.LiquidVolume);
        ICharacter intoCharacter = intoItem.InInventoryOf?.Actor;
        if (intoCharacter == null || CharacterInstanceIdentityComparer.SamePhysicalInstance(intoCharacter, actor))
        {
            actor.OutputHandler.Handle(
                new MixedEmoteOutput(
                    new Emote(
                        $"@ pour|pours {fromItemContainer.LiquidMixture.ColouredLiquidDescription} from $1 into $2",
                        actor, actor, fromItem, intoItem), style: OutputStyle.IgnoreLiquidsAndFlags).Append(emote));
        }
        else
        {
            actor.OutputHandler.Handle(new MixedEmoteOutput(
                    new Emote(
                        $"@ pour|pours {fromItemContainer.LiquidMixture.ColouredLiquidDescription} from $1 into $3's $2",
                        actor, actor, fromItem, intoItem, intoCharacter), style: OutputStyle.IgnoreLiquidsAndFlags)
                .Append(emote));
        }

		var freshnessNow = DateTime.UtcNow;
		fromItemContainer.ResolveLiquidFreshness(freshnessNow);
		intoItemContainer.ResolveLiquidFreshness(freshnessNow);
        intoItemContainer.MergeLiquid(fromItemContainer.RemoveLiquidAmount(amount, actor, "pour"), actor, "pour");
    }

    public const string SpillHelpText = @"The #3spill#0 command allows you to spill liquid from a container onto a person or object. You must be holding the container that you wish to spill.

The syntax is as follows:

	#3spill <vessel> <target> [<amount>]#0 - spill all (or some amount) of liquid onto a target
	#3spill <vessel> self [<amount>]#0 - pour liquid over yourself and your clothing

A rinse can displace liquid clinging to you. Clothing may block it. The liquid you pour can itself be hazardous, and runoff can collect on the ground.";

    [PlayerCommand("Spill", "spill")]
    [RequiredCharacterState(CharacterState.Able)]
    [DelayBlock("general", "You must first stop {0} before you can do that.")]
    [NoMovementCommand]
    [NoCombatCommand]
    [HelpInfo("spill", SpillHelpText, AutoHelp.HelpArgOrNoArg)]
    protected static void Spill(ICharacter character, string command)
    {
        Match match = SpillCommandRegex.Match(command.RemoveFirstWord());
        if (!match.Success)
        {
            character.OutputHandler.Send(SpillHelpText.SubstituteANSIColour());
            return;
        }

        IGameItem vessel = character.TargetHeldItem(match.Groups["vessel"].Value);
        if (vessel == null)
        {
            character.Send("You are holding no such vessel from which you can spill anything.");
            return;
        }

        ILiquidContainer vesselContainer = vessel.GetItemType<ILiquidContainer>();
        if (vesselContainer == null)
        {
            character.Send($"{vessel.HowSeen(character, true)} is not a liquid container.");
            return;
        }

        if (!vesselContainer.IsOpen)
        {
            character.Send($"{vessel.HowSeen(character, true)} is not open.");
            return;
        }

        if (vesselContainer.LiquidMixture?.IsEmpty != false)
        {
            character.Send($"{vessel.HowSeen(character, true)} is empty.");
            return;
        }

        IGameItem target = null;
        ICharacter charTarget = null;
		var self = match.Groups["self"].Success;
        if (match.Groups["subtarget"].Length > 0)
        {
            charTarget = character.TargetActorOrCorpse(match.Groups["target"].Value);
            if (charTarget == null)
            {
                character.Send("You don't see anyone like that upon whom you can spill anything.");
                return;
            }

			if (!character.ColocatedWith(charTarget))
			{
				character.Send($"{charTarget.HowSeen(character, true)} is too far away for you to spill anything on.");
				return;
			}

            target = charTarget.Inventory.GetFromItemListByKeyword(match.Groups["subtarget"].Value, character);
            if (target == null)
            {
                character.Send(
                    $"{charTarget.HowSeen(character, true)} doesn't have any items like that upon which you can spill anything.");
                return;
            }
        }
        else if (!self)
        {
            target = character.TargetItem(match.Groups["target"].Value);
            if (target == null)
            {
                character.Send("You don't see anything like that upon which you can spill anything.");
                return;
            }

			var (canManipulate, manipulationError) = character.CanManipulateItem(target);
			if (!canManipulate)
			{
				character.Send(manipulationError);
				return;
			}
        }

        double amount = vesselContainer.LiquidMixture.TotalVolume;
        if (match.Groups["amount"].Length > 0)
        {
            amount = character.Gameworld.UnitManager.GetBaseUnits(match.Groups["amount"].Value, UnitType.FluidVolume,
                out bool success);
            if (!success || !double.IsFinite(amount) || amount <= 0)
            {
                character.Send("That is not a valid amount of liquid.");
                return;
            }
        }

        amount = Math.Min(vesselContainer.LiquidMixture.TotalVolume, amount);

        PlayerEmote emote = null;
        if (match.Groups["emote"].Length > 0)
        {
            string emoteText = match.Groups["emote"].Value;
            emote = new PlayerEmote(new StringStack(emoteText).PopParentheses(), character);
            if (!emote.Valid)
            {
                character.Send(emote.ErrorMessage);
                return;
            }
        }

		if (self)
		{
			var body = character.Body;
			var parts = body.Bodyparts.OfType<IExternalBodypart>().ToArray();
			if (parts.Length == 0 || !EnvironmentalExposureService.Physical(character))
			{
				character.Send("You cannot spill liquid on yourself in your present form.");
				return;
			}

			var mixture = vesselContainer.RemoveLiquidAmount(amount, character, "spill");
			if (mixture is null || mixture.IsEmpty)
			{
				character.Send("There is no liquid left to spill.");
				return;
			}

			character.OutputHandler.Handle(new MixedEmoteOutput(new Emote(
				$"@ spill|spills {mixture.ColouredLiquidDescription} from $0 over %1.",
				character, vessel, character), style: OutputStyle.IgnoreLiquidsAndFlags).Append(emote));
			using var delivery = new ExposureDeliveryScope(mixture.TotalVolume, sourceVessel: vessel);
			body.ExposeToLiquid(mixture, parts, LiquidExposureDirection.Irrelevant);
			return;
		}

        if (charTarget != null && !charTarget.WillingToPermitInventoryManipulation(character) &&
            charTarget.State.IsAble() && charTarget.CanSee(character))
        {
            ICheck check1 = character.Gameworld.GetCheck(CheckType.SpillLiquidOnPerson);
            double proximityBonus = character.GetProximity(charTarget).In(Proximity.Intimate, Proximity.Immediate)
                ? character.Gameworld.GetStaticDouble("SpillCharacterProximityBonus")
                : 0.0;
            Dictionary<Difficulty, CheckOutcome> results1 =
                check1.CheckAgainstAllDifficulties(character, Difficulty.Normal, null, charTarget, proximityBonus);

            ICheck check2 = character.Gameworld.GetCheck(CheckType.DodgeSpillLiquidOnPerson);
            double unawareBonus = charTarget.IsBlocked("general", "move").Truth
                ? 0.0
                : character.Gameworld.GetStaticDouble("SpillCharacterUnawareBonus");
            Dictionary<Difficulty, CheckOutcome> results2 =
                check2.CheckAgainstAllDifficulties(charTarget, Difficulty.Normal, null, character, unawareBonus);

            OpposedOutcome outcome = new(results1, results2, Difficulty.Normal, Difficulty.Normal);
            if (outcome.Outcome == OpposedOutcomeDirection.Opponent)
            {
                character.OutputHandler.Handle(new MixedEmoteOutput(
                        new Emote(
                            $"@ try|tries to spill {vesselContainer.LiquidMixture.ColouredLiquidDescription} from $0 on $2's !1, but #2 %2|are|is able to avoid it.",
                            character, vessel, target, charTarget), style: OutputStyle.IgnoreLiquidsAndFlags)
                    .Append(emote));
                vesselContainer.LiquidMixture.RemoveLiquidVolume(amount);
                return;
            }
        }

        character.OutputHandler.Handle(new MixedEmoteOutput(new Emote(
            $"@ spill|spills {vesselContainer.LiquidMixture.ColouredLiquidDescription} from $0 on {(charTarget != null ? "$2's !1" : "$1")}",
            character, vessel, target, charTarget), style: OutputStyle.IgnoreLiquidsAndFlags).Append(emote));
        target.ExposeToLiquid(new LiquidMixture(vesselContainer.LiquidMixture.RemoveLiquidVolume(amount)), null,
            LiquidExposureDirection.FromOnTop);
    }

    [PlayerCommand("Smoke", "smoke")]
    [RequiredCharacterState(CharacterState.Able)]
    [DelayBlock("general", "You must first stop {0} before you can do that.")]
    [NoHideCommand]
    [HelpInfo("smoke", @"The #3smoke#0 command uses a held smokeable item. The item determines whether it must be lit, how it is consumed, and any effects it produces. You can attach a parenthesised emote.

The syntax is:

	#3smoke <item> [(<emote>)]#0", AutoHelp.HelpArgOrNoArg)]
    protected static void Smoke(ICharacter character, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());
        if (ss.IsFinished)
        {
            character.Send("What is it that you want to smoke?");
            return;
        }

        IGameItem target = character.TargetHeldItem(ss.PopSpeech());
        if (target == null)
        {
            character.Send("You do not see anything like that to smoke.");
            return;
        }

        if (!target.IsItemType<ISmokeable>())
        {
            character.Send("{0} is not something that can be smoked.", target.HowSeen(character, true));
            return;
        }

        string emoteText = ss.PopParentheses();
        PlayerEmote emote = null;
        if (!string.IsNullOrEmpty(emoteText))
        {
            emote = new PlayerEmote(emoteText, character);
            if (!emote.Valid)
            {
                character.Send(emote.ErrorMessage);
                return;
            }
        }

        target.GetItemType<ISmokeable>().Smoke(character, emote);
    }

    [PlayerCommand("Puff", "puff")]
    [RequiredCharacterState(CharacterState.Able)]
    [DelayBlock("general", "You must first stop {0} before you can do that.")]
    [NoHideCommand]
    [HelpInfo("puff", @"The #3puff#0 command takes a puff from a held puffable item, such as a suitable pipe or electronic device. You can attach a parenthesised emote.

The syntax is:

	#3puff <item> [(<emote>)]#0", AutoHelp.HelpArgOrNoArg)]
    protected static void Puff(ICharacter character, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());
        if (ss.IsFinished)
        {
            character.Send("What is it that you want to puff?");
            return;
        }

        IGameItem target = character.TargetHeldItem(ss.PopSpeech());
        if (target == null)
        {
            character.Send("You do not see anything like that to puff.");
            return;
        }

        IPuffable puffable = target.GetItemType<IPuffable>();
        if (puffable == null)
        {
            character.Send("{0} is not something that can be puffed.", target.HowSeen(character, true));
            return;
        }

        string emoteText = ss.PopParentheses();
        PlayerEmote emote = null;
        if (!string.IsNullOrEmpty(emoteText))
        {
            emote = new PlayerEmote(emoteText, character);
            if (!emote.Valid)
            {
                character.Send(emote.ErrorMessage);
                return;
            }
        }

        puffable.Puff(character, emote);
    }

    [PlayerCommand("Offer", "offer")]
    [DelayBlock("general", "You must first stop {0} before you can do that.")]
    [RequiredCharacterState(CharacterState.Able)]
    [NoHideCommand]
    [NoMeleeCombatCommand]
    [HelpInfo("offer", @"The #3offer#0 command is used to ceremonially place an item on an offering focus, such as an altar, censer basin or votive tray. The focus may run progs, fire offering events, or immediately burn the offering depending on its component settings.

The syntax is:

	#3offer <item> at <focus>#0
	#3offer <item> at <focus> (<emote>)#0

Use quotes around multi-word item or focus names.", AutoHelp.HelpArg)]
    protected static void Offer(ICharacter actor, string command)
    {
        var ss = new StringStack(command.RemoveFirstWord());
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send($"What do you want to offer? See {"help offer".ColourCommand()} for syntax.");
            return;
        }

        var offeringText = ss.PopSpeech();
        if (!ss.PopSpeech().EqualTo("at"))
        {
            actor.OutputHandler.Send($"You must specify a focus with the syntax {"offer <item> at <focus>".ColourCommand()}.");
            return;
        }

        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("What do you want to offer that at?");
            return;
        }

        var focusText = ss.PopSpeech();
        var offering = actor.TargetHeldItem(offeringText);
        if (offering is null)
        {
            actor.OutputHandler.Send("You are not holding anything like that to offer.");
            return;
        }

        var focusItem = actor.TargetItem(focusText);
        if (focusItem is null)
        {
            actor.OutputHandler.Send("You do not see any offering focus like that.");
            return;
        }

        var receiver = focusItem.GetItemType<IOfferingReceiver>();
        if (receiver is null)
        {
            actor.OutputHandler.Send($"{focusItem.HowSeen(actor, true)} is not something that can receive offerings.");
            return;
        }

        var (truth, error) = actor.CanManipulateItem(focusItem);
        if (!truth)
        {
            actor.OutputHandler.Send(error);
            return;
        }

        var emoteText = ss.PopParentheses();
        PlayerEmote? emote = null;
        if (!string.IsNullOrEmpty(emoteText))
        {
            emote = new PlayerEmote(emoteText, actor);
            if (!emote.Valid)
            {
                actor.OutputHandler.Send(emote.ErrorMessage);
                return;
            }
        }

        receiver.Offer(actor, offering, emote);
    }

    [PlayerCommand("Burn", "burn")]
    [DelayBlock("general", "You must first stop {0} before you can do that.")]
    [RequiredCharacterState(CharacterState.Able)]
    [NoHideCommand]
    [NoMeleeCombatCommand]
    [HelpInfo("burn", @"The #3burn#0 command burns an item that has already been placed on an offering focus. The focus may consume the item, leave configured residue, run progs, and fire offering burn events.

The syntax is:

	#3burn <offering> at <focus>#0
	#3burn <offering> at <focus> (<emote>)#0

Use quotes around multi-word offering or focus names.", AutoHelp.HelpArg)]
    protected static void Burn(ICharacter actor, string command)
    {
        var ss = new StringStack(command.RemoveFirstWord());
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send($"What offering do you want to burn? See {"help burn".ColourCommand()} for syntax.");
            return;
        }

        var offeringText = ss.PopSpeech();
        if (!ss.PopSpeech().EqualTo("at"))
        {
            actor.OutputHandler.Send($"You must specify a focus with the syntax {"burn <offering> at <focus>".ColourCommand()}.");
            return;
        }

        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("What focus do you want to burn that offering at?");
            return;
        }

        var focusText = ss.PopSpeech();
        var focusItem = actor.TargetItem(focusText);
        if (focusItem is null)
        {
            actor.OutputHandler.Send("You do not see any offering focus like that.");
            return;
        }

        var receiver = focusItem.GetItemType<IOfferingReceiver>();
        if (receiver is null)
        {
            actor.OutputHandler.Send($"{focusItem.HowSeen(actor, true)} is not something that can burn offerings.");
            return;
        }

        var offering = receiver.Contents.GetFromItemListByKeyword(offeringText, actor);
        if (offering is null)
        {
            actor.OutputHandler.Send($"{focusItem.HowSeen(actor, true)} does not bear any offering like that.");
            return;
        }

        var (truth, error) = actor.CanManipulateItem(focusItem);
        if (!truth)
        {
            actor.OutputHandler.Send(error);
            return;
        }

        var emoteText = ss.PopParentheses();
        PlayerEmote? emote = null;
        if (!string.IsNullOrEmpty(emoteText))
        {
            emote = new PlayerEmote(emoteText, actor);
            if (!emote.Valid)
            {
                actor.OutputHandler.Send(emote.ErrorMessage);
                return;
            }
        }

        receiver.BurnOffering(actor, offering, emote);
    }

    [PlayerCommand("Light", "light")]
    [DelayBlock("general", "You must first stop {0} before you can do that.")]
    [RequiredCharacterState(CharacterState.Able)]
    [NoHideCommand]
    [HelpInfo("light", @"The #3light#0 command lights a lightable item. An ignition source is optional; whether one is required depends on the item. You can attach a parenthesised emote.

The syntax is:

	#3light <item> [<ignition source>] [(<emote>)]#0", AutoHelp.HelpArgOrNoArg)]
    protected static void Light(ICharacter character, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());
        if (ss.IsFinished)
        {
            character.Send("What is it that you want to light?");
            return;
        }

        IGameItem target = character.TargetItem(ss.PopSpeech());
        if (target == null)
        {
            character.Send("You do not see that to light.");
            return;
        }

        string ignitionText = ss.PopSpeech();
        IPerceivable ignition = character.Target(ignitionText);
        if (ignition == null && !string.IsNullOrEmpty(ignitionText))
        {
            character.Send("You do not see that ignition source.");
            return;
        }

		if (ignition is IGameItem ignitionItem)
		{
			var (canManipulateIgnition, ignitionError) = character.CanManipulateItem(ignitionItem);
			if (!canManipulateIgnition)
			{
				character.Send(ignitionError);
				return;
			}
		}
		else if (ignition is not null && !character.ColocatedWith(ignition))
		{
			character.Send($"{ignition.HowSeen(character, true)} is too far away to use as an ignition source.");
			return;
		}

        ILightable lightable = target.GetItemType<ILightable>();
        if (lightable == null)
        {
            character.Send("{0} is not something that can be lit.", target.HowSeen(character, true));
            return;
        }

        (bool truth, string error) = character.CanManipulateItem(target);
        if (!truth)
        {
            character.Send(error);
            return;
        }

        string emoteText = ss.PopParentheses();
        PlayerEmote emote = null;
        if (!string.IsNullOrEmpty(emoteText))
        {
            emote = new PlayerEmote(emoteText, character);
            if (!emote.Valid)
            {
                character.Send(emote.ErrorMessage);
                return;
            }
        }

        lightable.Light(character, ignition, emote);
    }

    [PlayerCommand("Extinguish", "extinguish")]
    [DelayBlock("general", "You must first stop {0} before you can do that.")]
    [RequiredCharacterState(CharacterState.Able)]
    [NoHideCommand]
    [HelpInfo("extinguish", @"The #3extinguish#0 command puts out a visible lightable item. You can attach a parenthesised emote.

The syntax is:

	#3extinguish <item> [(<emote>)]#0", AutoHelp.HelpArgOrNoArg)]
    protected static void Extinguish(ICharacter character, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());
        if (ss.IsFinished)
        {
            character.Send("What is it that you want to extinguish?");
            return;
        }

        IGameItem target = character.TargetItem(ss.PopSpeech());
        if (target == null)
        {
            character.Send("You do not see that to extinguish.");
            return;
        }

        ILightable lightable = target.GetItemType<ILightable>();
        if (lightable == null)
        {
            character.Send("{0} is not something that can be extinguished.", target.HowSeen(character, true));
            return;
        }

		var (canManipulate, manipulationError) = character.CanManipulateItem(target);
		if (!canManipulate)
		{
			character.Send(manipulationError);
			return;
		}

        string emoteText = ss.PopParentheses();
        PlayerEmote emote = null;
        if (!string.IsNullOrEmpty(emoteText))
        {
            emote = new PlayerEmote(emoteText, character);
            if (!emote.Valid)
            {
                character.Send(emote.ErrorMessage);
                return;
            }
        }

        lightable.Extinguish(character, emote);
    }

    [PlayerCommand("Knock", "knock")]
    [DelayBlock("general", "You must first stop {0} before you can do that.")]
    [RequiredCharacterState(CharacterState.Able)]
    [NoHideCommand]
    [NoCombatCommand]
    [HelpInfo("knock", @"The #3knock#0 command knocks on a door. You can name the exit direction or the installed door itself, and attach a parenthesised emote.

The syntax is:

	#3knock <exit|door> [(<emote>)]#0", AutoHelp.HelpArgOrNoArg)]
    protected static void Knock(ICharacter character, string command)
    {
        if (!character.CanPerformManualAction(out var manualReason))
        {
            character.Send(manualReason);
            return;
        }

        StringStack ss = new(command.RemoveFirstWord());
        if (ss.IsFinished)
        {
            character.Send("What is it that you want to knock upon?");
            return;
        }

        IDoor openable = null;

        IRoomExit targetExit = character.Location.GetExitKeyword(ss.PopSpeech(), character);
        if (targetExit != null)
        {
            if (targetExit.Exit.Door == null)
            {
                character.Send("There is no door in that direction to knock upon.");
                return;
            }

            openable = targetExit.Exit.Door;
        }
        else
        {
            IGameItem doorItem =
                character.Location.ExitsFor(character).SelectNotNull(x => x.Exit.Door)
                     .Select(x => x.Parent)
                     .GetFromItemListByKeyword(ss.Last, character);
            if (doorItem != null)
            {
                openable = doorItem.GetItemType<IDoor>();
                targetExit = openable.InstalledExit.RoomExitFor(character.Location);
            }
        }

        if (openable == null)
        {
            character.Send("You do not see that to knock upon.");
            return;
        }

        string emoteText = ss.PopParentheses();
        PlayerEmote emote = null;
        if (!string.IsNullOrEmpty(emoteText))
        {
            emote = new PlayerEmote(emoteText, character);
            if (!emote.Valid)
            {
                character.Send(emote.ErrorMessage);
                return;
            }
        }

        targetExit.Exit.Door.Knock(character, emote);
    }

	private const string InstallHelpText = @"The #3install#0 command is used to put compatible loose items into their working location. It can install a door into an exit, a loose lock into a lockable item or door, or a vehicle module into a compatible vehicle installation point. You must usually be holding the thing being installed, and ordinary characters take time to complete the work.

Doors are installed into exits, which may be cardinal directions like #3north#0 or non-cardinal exit keywords like #3room1#0. The exit must accept doors, must not already have one, and must be sized for the door. If you specify #3inwards#0 or #3outwards#0, that is from your current side of the exit.

Locks must be loose installable lock items and must be unlocked before installation. Vehicle modules use the vehicle's own installation points and access checks. Any delayed installation can be interrupted if you move, lose the item, or the target stops being present.

The syntax is as follows:

	#3install <door> <exit> [inwards|outwards]#0 - installs a held door into an exit
	#3install <lock> <door|container|exit>#0 - installs a held lock into a lockable target
	#3install <module> <vehicle> [<point>]#0 - installs a held vehicle module into a vehicle";

	[PlayerCommand("Install", "install")]
    [DelayBlock("general", "You must first stop {0} before you can do that.")]
    [CommandPermission(PermissionLevel.NPC)]
    [RequiredCharacterState(CharacterState.Able)]
    [NoHideCommand]
    [NoCombatCommand]
    [NoMovementCommand]
	[HelpInfo("install", InstallHelpText, AutoHelp.HelpArgOrNoArg)]
    protected static void Install(ICharacter character, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());
        if (ss.IsFinished)
        {
            character.Send("What do you want to install?");
            return;
        }

        string installText = ss.PopSpeech();
        if (ss.IsFinished)
        {
            character.Send("Where do you want to install that?");
            return;
        }

        IGameItem target = character.TargetHeldItem(installText);
        if (target == null)
        {
            character.Send("You do not see anything like that to install.");
            return;
        }

        IVehicleInstallable targetAsVehicleInstallable = target.GetItemType<IVehicleInstallable>();
        if (targetAsVehicleInstallable != null)
        {
            InstallVehicleModule(character, ss, target, targetAsVehicleInstallable);
            return;
        }

        IDoor targetAsDoor = target.GetItemType<IDoor>();
        if (targetAsDoor != null)
        {
            InstallDoor(character, ss, target, targetAsDoor);
            return;
        }

        ILock targetAsLock = target.GetItemType<ILock>();
        if (targetAsLock != null)
        {
            InstallLock(character, ss, target, targetAsLock);
            return;
        }

        character.Send("{0} is not something that can be installed.", target.HowSeen(character, true));
    }

    private static void InstallVehicleModule(ICharacter character, StringStack ss, IGameItem moduleItem,
        IVehicleInstallable installable)
    {
        var vehicleItem = character.TargetLocalItem(ss.PopSpeech());
        if (vehicleItem is null)
        {
            character.Send("You do not see any vehicle like that here.");
            return;
        }
		if (!vehicleItem.ColocatedWith(character))
		{
			character.Send($"{vehicleItem.HowSeen(character, true)} is too far away for you to install anything into.");
			return;
		}

        var vehicle = vehicleItem.GetItemType<IVehicleExterior>()?.Vehicle;
        if (vehicle is null)
        {
            character.Send("{0} is not a linked vehicle.", vehicleItem.HowSeen(character, true));
            return;
        }

        if (!VehicleReadinessService.CanPerformAction(vehicle, character, VehicleOperationalAction.Service, out var accessResult))
        {
            character.Send(accessResult.Reason);
            return;
        }

        IVehicleInstallation installation = null;
        if (!ss.IsFinished)
        {
            var pointText = ss.SafeRemainingArgument;
            installation = ResolveVehicleInstallation(vehicle, pointText);
            if (installation is null)
            {
                character.Send("There is no such installation point on that vehicle.");
                return;
            }
        }
        else
        {
            installation = vehicle.Installations.FirstOrDefault(x => x.CanInstall(character, moduleItem, out _));
        }

        if (installation is null)
        {
            character.Send("There is no compatible empty installation point on that vehicle.");
            return;
        }

        if (!installation.CanInstall(character, moduleItem, out var reason))
        {
            character.Send(reason);
            return;
        }

        installation.Install(character, moduleItem);
        character.OutputHandler.Handle(new EmoteOutput(new Emote("@ install|installs $1 into $2.", character, character,
            moduleItem, vehicleItem)));
    }

    private static IVehicleInstallation ResolveVehicleInstallation(IVehicle vehicle, string text)
    {
        if (long.TryParse(text, out var id))
        {
            return vehicle.Installations.FirstOrDefault(x => x.Id == id || x.Prototype.Id == id);
        }

        return vehicle.Installations.FirstOrDefault(x =>
                   x.Prototype.Name.StartsWith(text, StringComparison.InvariantCultureIgnoreCase)) ??
               vehicle.Installations.FirstOrDefault(x =>
                   x.Prototype.MountType.StartsWith(text, StringComparison.InvariantCultureIgnoreCase));
    }

	private static IGameItem ResolveDoorItemFromExit(IRoomExit exit)
	{
		if (exit?.Exit.Door == null)
		{
			return null;
		}

		RepairDoorExitBackReference(exit, exit.Exit.Door);
		return exit.Exit.Door.Parent;
	}

	private static IRoomExit ResolveDoorExit(ICharacter character, IDoor door, IRoomExit exit = null)
	{
		if (exit?.Exit.Door == door)
		{
			RepairDoorExitBackReference(exit, door);
			return exit;
		}

		var installedExit = door.InstalledExit?.RoomExitFor(character.Location);
		if (installedExit?.Exit.Door == door)
		{
			return installedExit;
		}

		var visibleExit = character.Location.ExitsFor(character).FirstOrDefault(x => x.Exit.Door == door);
		if (visibleExit != null)
		{
			RepairDoorExitBackReference(visibleExit, door);
		}

		return visibleExit;
	}

	private static void RepairDoorExitBackReference(IRoomExit exit, IDoor door)
	{
		if (exit?.Exit.Door != door || door.InstalledExit == exit.Exit || door.InstalledExit != null)
		{
			return;
		}

		door.InstalledExit = exit.Exit;
		door.Changed = true;
		exit.Exit.Changed = true;
	}

	private static bool TargetRemainsPresentForInstall(ICharacter character, IGameItem targetItem, IRoomExit exit)
	{
		if (targetItem is null || !character.CanManipulateItem(targetItem).Truth)
		{
			return false;
		}

		if (targetItem.TrueLocations.Contains(character.Location))
		{
			return true;
		}

		var targetAsDoor = targetItem?.GetItemType<IDoor>();
		return targetAsDoor != null &&
		       ResolveDoorExit(character, targetAsDoor, exit)?.Exit.Rooms.Contains(character.Location) == true;
	}

    private static void InstallLock(ICharacter character, StringStack ss, IGameItem lockItem, ILock theLock)
    {
        if (ss.IsFinished)
        {
            character.Send("Where do you want to install {0}?", lockItem.HowSeen(character));
            return;
        }

        string targetText = ss.PopSpeech();
        IGameItem targetItem = null;

        IRoomExit exit = character.Location.GetExitKeyword(targetText, character);
        if (exit == null)
        {
            targetItem = character.TargetItem(targetText);
        }
        else
        {
            targetItem = ResolveDoorItemFromExit(exit) ?? character.TargetItem(targetText);
        }

        if (targetItem == null)
        {
            character.Send("You do not see that to install {0} in.", lockItem.HowSeen(character));
            return;
        }

        ILockable targetAsLockable = targetItem.GetItemType<ILockable>();
        if (targetAsLockable == null)
        {
            character.Send("{0} is not something that can have locks installed in it.",
                targetItem.HowSeen(character, true));
            return;
        }

		var (canManipulateTarget, targetError) = character.CanManipulateItem(targetItem);
		if (!canManipulateTarget)
		{
			character.Send(targetError);
			return;
		}

		if (!theLock.CanBeInstalled)
		{
			character.Send("{0} is not something that can be installed.", lockItem.HowSeen(character, true));
			return;
		}

        if (theLock.IsLocked)
        {
            character.Send("You cannot install locks unless they are currently unlocked.");
            return;
        }

        void LockInstallCompletionAction(IPerceivable perceivable)
        {
            if (lockItem == null || !character.Body.HeldItems.Contains(lockItem))
            {
                character.OutputHandler.Handle(new EmoteOutput(
                    new Emote("@ stop|stops installing the lock as #0 no longer have|has it.", character, character)));
                return;
            }

            if (theLock.IsLocked)
            {
                character.OutputHandler.Handle(
                    new EmoteOutput(
                        new Emote("@ stop|stops installing the lock as it is locked.", character, character)));
                return;
            }

            if (targetItem == null || !TargetRemainsPresentForInstall(character, targetItem, exit))
            {
                character.OutputHandler.Handle(new EmoteOutput(new Emote(
                    "@ stop|stops installing the lock as the target is no longer there.", character, character)));
                return;
            }

            character.OutputHandler.Handle(new EmoteOutput(new Emote("@ finish|finishes installing $0 in $1.",
                character, lockItem, targetItem)));
            character.Body.Take(lockItem);
            targetAsLockable.InstallLock(theLock, character);
        }

        character.OutputHandler.Handle(
            new EmoteOutput(
                new Emote("@ begin|begins installing $0 in $1.", character, lockItem, targetItem)));

        if (character.IsAdministrator())
        {
            LockInstallCompletionAction(character);
        }
        else
        {
            character.AddEffect(
                new SimpleCharacterAction(character, LockInstallCompletionAction, "installing a lock",
                    new[] { "general", "movement" }, "installing a lock"),
                TimeSpan.FromSeconds(30));
        }
    }

    private static void InstallDoor(ICharacter character, StringStack ss, IGameItem doorItem, IDoor door)
    {
        if (ss.IsFinished)
        {
            character.Send("What exit do you want to install {0} in?", doorItem.HowSeen(character));
            return;
        }

        string exitText = ss.PopSpeech();

        IRoomExit exit = character.Location.GetExitKeyword(exitText, character);
        if (exit == null)
        {
            character.Send("There is no exit in that direction.");
            return;
        }

        if (!exit.Exit.AcceptsDoor)
        {
            character.Send("That exit is not suitable for the installation of doors.");
            return;
        }

        if (exit.Exit.Door != null)
        {
            character.Send("There is already a door installed in that exit. You must remove it first.");
            return;
        }

        if (exit.Exit.DoorSize != doorItem.Size)
        {
            character.Send("That exit takes only {0} size doors, and {1} is {2}.",
                exit.Exit.DoorSize.Describe().Colour(Telnet.Green),
                doorItem.HowSeen(character),
                doorItem.Size.Describe().Colour(Telnet.Green)
            );
            return;
        }

        IRoom openDirection = null;
        if (!ss.IsFinished)
        {
            switch (ss.PopSpeech().ToLowerInvariant())
            {
                case "inwards":
                    openDirection = exit.Origin;
                    break;
                case "outwards":
                    openDirection = exit.Destination;
                    break;
                default:
                    character.Send("Valid options are inwards or outwards as a direction to install this door.");
                    return;
            }
        }

        void doorInstallCompletionAction(IPerceivable perceivable)
        {
            if (exit.Exit.Door == null)
            {
                door.State = DoorState.Open;
                door.OpenDirectionRoom = openDirection;
                door.HingeRoom = character.Location;
                door.Changed = true;
                door.InstalledExit = exit.Exit;
                character.Body.Take(doorItem);
                exit.Exit.Door = door;
                exit.Exit.Changed = true;
                ILockable doorAsUnlockable = door.Parent.GetItemType<ILockable>();
                foreach (ILock lo in door.Locks.ToList())
                {
                    doorAsUnlockable.RemoveLock(lo);
                    doorAsUnlockable.InstallLock(lo);
                }

                character.OutputHandler.Handle(
                    new EmoteOutput(
                        new Emote(
                            $"@ install|installs $0 in the exit to {exit.OutboundDirectionDescription}{(openDirection != null ? ", opening " + ss.Last.ToLowerInvariant() : "")}.",
                            character, doorItem)));
            }
            else
            {
                character.OutputHandler.Handle(
                    new EmoteOutput(new Emote("@ stop|stops installing the door as one is already there.", character)));
            }
        }

        character.OutputHandler.Handle(
            new EmoteOutput(
                new Emote(
                    $"@ begin|begins installing $0 in the exit to {exit.OutboundDirectionDescription}.",
                    character, doorItem)));

        if (character.IsAdministrator())
        {
            doorInstallCompletionAction(character);
        }
        else
        {
            character.AddEffect(
                new SimpleCharacterAction(character, doorInstallCompletionAction, "installing a door",
                    new[] { "general", "movement" }, "installing a door"),
                TimeSpan.FromSeconds(30));
        }
    }

	private const string UninstallHelpText = @"The #3uninstall#0 command is used to remove installed things from their working location. It can remove a door from an exit, a lock from a lockable item or door, or a vehicle module from a vehicle installation point. Ordinary characters take time to complete most removals, while administrators complete them immediately.

Doors are addressed either by the door item or by the exit keyword shown in LOOK, including non-cardinal exits like #3room1#0. Removing a door may require the door to be player-removable, may be easier or harder from the hinge side, and may require a successful check with the appropriate trait.

Locks must usually be unlocked first, and if the locked object can open it must be open before you remove its lock. Removed locks go to your hands if possible or are set down; removed doors are placed in the room. Delayed removals can be interrupted if the target disappears, closes, locks, or otherwise changes while you work.

The syntax is as follows:

	#3uninstall <door|exit>#0 - removes an installed door from an exit
	#3uninstall <door|container|exit> [<lock>]#0 - removes a lock from a lockable target
	#3uninstall <vehicle module>#0 - removes an installed vehicle module from its vehicle";

	[PlayerCommand("Uninstall", "uninstall")]
    [DelayBlock("general", "You must first stop {0} before you can do that.")]
    [CommandPermission(PermissionLevel.NPC)]
    [RequiredCharacterState(CharacterState.Able)]
    [NoHideCommand]
    [NoCombatCommand]
    [NoMovementCommand]
	[HelpInfo("uninstall", UninstallHelpText, AutoHelp.HelpArgOrNoArg)]
    protected static void Uninstall(ICharacter character, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());
        if (ss.IsFinished)
        {
            character.Send("What is it that you want to uninstall?");
            return;
        }

        string targetText = ss.PopSpeech();
        IGameItem targetItem = null;
        IRoomExit exit = character.Location.GetExitKeyword(targetText, character);
        if (exit == null)
        {
            targetItem = character.TargetItem(targetText);
        }
        else
        {
            targetItem = ResolveDoorItemFromExit(exit) ?? character.TargetItem(targetText);
        }

        if (targetItem == null)
        {
            character.Send("You do not see that to uninstall.");
            return;
        }

		var (canManipulate, manipulationError) = character.CanManipulateItem(targetItem);
		if (!canManipulate)
		{
			character.Send(manipulationError);
			return;
		}

        if (CrimeExtensions.HandleCrimesAndLawfulActing(character, CrimeTypes.BreakAndEnter, null, targetItem))
        {
            return;
        }

        if (ss.IsFinished)
        {
            IDoor targetAsDoor = targetItem.GetItemType<IDoor>();
            if (targetAsDoor != null)
            {
				var doorExit = ResolveDoorExit(character, targetAsDoor, exit);
				if (doorExit == null)
				{
					character.Send("{0} is not installed anywhere.", targetItem.HowSeen(character, true));
					return;
				}

                UninstallDoor(character, targetItem, targetAsDoor, doorExit);
                return;
            }

            var targetAsVehicleInstallable = targetItem.GetItemType<IVehicleInstallable>();
            if (targetAsVehicleInstallable?.Installation is not null)
            {
                UninstallVehicleModule(character, targetItem, targetAsVehicleInstallable);
                return;
            }
        }

        ILockable targetAsLockable = targetItem.GetItemType<ILockable>();
        if (targetAsLockable != null)
        {
            UninstallLock(character, ss, targetItem, targetAsLockable);
            return;
        }

        character.Send("{0} is not something that can be a target of an uninstallation.",
            targetItem.HowSeen(character, true));
    }

    private static void UninstallVehicleModule(ICharacter character, IGameItem moduleItem,
        IVehicleInstallable installable)
    {
        var installation = installable.Installation;
        if (installation is null)
        {
            character.Send("{0} is not installed in a vehicle.", moduleItem.HowSeen(character, true));
            return;
        }
		if (!installation.Vehicle.ExteriorItem.ColocatedWith(character))
		{
			character.Send($"{installation.Vehicle.ExteriorItem.HowSeen(character, true)} is too far away for you to uninstall anything from.");
			return;
		}

        if (!VehicleReadinessService.CanPerformAction(installation.Vehicle, character, VehicleOperationalAction.Service, out var accessResult))
        {
            character.Send(accessResult.Reason);
            return;
        }

        if (!installation.CanRemove(character, out var reason))
        {
            character.Send(reason);
            return;
        }

        var vehicle = installation.Vehicle;
        var removed = installation.Remove(character);
        if (removed is null)
        {
            character.Send("Something went wrong trying to uninstall that module.");
            return;
        }

        character.Body.Get(removed, silent: true);
        character.OutputHandler.Handle(new EmoteOutput(new Emote("@ uninstall|uninstalls $1 from $2.", character,
            character, removed, vehicle.ExteriorItem)));
    }

    private static void UninstallLock(ICharacter character, StringStack ss, IGameItem lockableItem,
        ILockable lockable)
    {
        ILock theLock;
        if (ss.IsFinished)
        {
            theLock = lockable.Locks.FirstOrDefault();

            if (theLock == null)
            {
                character.Send("{0} does not have any locks for you to uninstall.",
                    lockableItem.HowSeen(character, true));
                return;
            }
        }
        else
        {
            IGameItem targetLock = lockable.Locks.Select(x => x.Parent).GetFromItemListByKeyword(ss.PopSpeech(), character);
            if (targetLock == null)
            {
                character.Send("{0} does not have any such lock for you to uninstall.",
                    lockableItem.HowSeen(character, true));
                return;
            }

            theLock = targetLock.GetItemType<ILock>();
        }

        if (!character.IsAdministrator())
        {
            if (theLock.IsLocked)
            {
                character.Send("You must first unlock {0} before you can remove it.",
                    theLock.Parent.HowSeen(character));
                return;
            }

            if (lockableItem.IsItemType<IOpenable>() && !lockableItem.GetItemType<IOpenable>().IsOpen)
            {
                character.Send("You must first open {0} before you can remove {1} from it.",
                    lockableItem.HowSeen(character), theLock.Parent.HowSeen(character));
                return;
            }
        }

        CrimeExtensions.CheckPossibleCrimeAllAuthorities(character, CrimeTypes.BreakAndEnter, null, lockableItem, "");

        void lockUninstallAction(IPerceivable perceivable)
        {
			if (!lockableItem.TrueLocations.Contains(character.Location) ||
			    !character.CanManipulateItem(lockableItem).Truth)
            {
                character.OutputHandler.Handle(
                    new EmoteOutput(new Emote("@ stop|stops removing the lock as it is no longer there.", character)));
                return;
            }

            if (!character.IsAdministrator())
            {
                if (theLock.IsLocked)
                {
                    character.OutputHandler.Handle(
                        new EmoteOutput(new Emote("@ stop|stops removing the lock as it is now locked.", character)));
                    return;
                }

                if (lockableItem.IsItemType<IOpenable>() && !lockableItem.GetItemType<IOpenable>().IsOpen)
                {
                    character.OutputHandler.Handle(
                        new EmoteOutput(new Emote("@ stop|stops removing the lock as $0 is now closed.", character,
                            lockableItem)));
                    return;
                }
            }

            character.OutputHandler.Handle(
                new EmoteOutput(new Emote("@ finish|finishes removing $0 from $1.", character, theLock.Parent,
                    lockableItem)));
            lockable.RemoveLock(theLock);
            if (character.Body.CanGet(theLock.Parent, 0))
            {
                character.Body.Get(theLock.Parent);
            }
            else
            {
                theLock.Parent.RoomLayer = character.RoomLayer;
                theLock.Parent.InsertAtSource(character);
                character.Send("You set the lock down on the ground as you cannot hold it.");
            }
        }

        character.OutputHandler.Handle(
            new EmoteOutput(new Emote("@ begin|begins removing $0 from $1.", character, theLock.Parent, lockableItem)));

        if (character.IsAdministrator())
        {
            lockUninstallAction(character);
        }
        else
        {
            character.AddEffect(
                new SimpleCharacterAction(character, lockUninstallAction, "removing a lock",
                    new[] { "general", "movement" }, "removing a lock"),
                TimeSpan.FromSeconds(30));
        }
    }

    private static void UninstallDoor(ICharacter character, IGameItem doorItem, IDoor door, IRoomExit exit)
    {
		exit = ResolveDoorExit(character, door, exit);
		if (exit == null || door.InstalledExit == null)
		{
			character.Send("{0} is not installed anywhere.", doorItem.HowSeen(character, true));
			return;
		}

        if (!character.IsAdministrator())
        {
            if (!door.CanPlayersUninstall)
            {
                character.Send($"You cannot think of a way to remove {doorItem.HowSeen(character)}.");
                return;
            }

            if ((door.UninstallDifficultyHingeSide == Difficulty.Impossible &&
                 door.HingeRoom == character.Location) ||
                (door.UninstallDifficultyNotHingeSide == Difficulty.Impossible &&
                 door.HingeRoom != character.Location))
            {
                character.Send($"You cannot think of a way to remove {doorItem.HowSeen(character)} from this side.");
                return;
            }
        }

        if (character.AffectedBy<IHideEffect>() && !character.IsAdministrator())
        {
            character.Send("That is not something you can do while you are trying to remain hidden.");
            return;
        }

        if (character.Movement != null)
        {
            character.Send("You must stop moving first.");
            return;
        }

        CrimeExtensions.CheckPossibleCrimeAllAuthorities(character, CrimeTypes.BreakAndEnter, null, doorItem, "");

        Difficulty difficulty = door.HingeRoom == character.Location
            ? door.UninstallDifficultyHingeSide
            : door.UninstallDifficultyNotHingeSide;

        void DoorUninstallAction(IPerceivable perceivable)
        {
            if (exit.Exit.Door == door)
            {
                if (character.IsAdministrator() || character.Gameworld.GetCheck(CheckType.UninstallDoorCheck)
                                                            .Check(character, difficulty, door.UninstallTrait,
                                                                door.Parent)
                                                            .IsPass())
                {
                    exit.Exit.Door = null;
                    exit.Exit.Changed = true;
                    door.OpenDirectionRoom = null;
                    door.HingeRoom = null;
                    door.State = DoorState.Uninstalled;
                    door.InstalledExit = null;
                    ILockable doorAsUnlockable = door.Parent.GetItemType<ILockable>();
                    foreach (ILock lo in door.Locks.ToList())
                    {
                        doorAsUnlockable.RemoveLock(lo);
                        doorAsUnlockable.InstallLock(lo);
                    }

                    door.Changed = true;
                    door.Parent.RoomLayer = character.RoomLayer;
                    door.Parent.InsertAtSource(character);
                    character.OutputHandler.Handle(new EmoteOutput(new Emote(
                        $"@ remove|removes $0 from the exit to {exit.OutboundDirectionDescription}.", character,
                        door.Parent)));
                }
                else
                {
                    character.OutputHandler.Handle(new EmoteOutput(new Emote(
                        $"@ fail|fails to remove|removes $0 from the exit to {exit.OutboundDirectionDescription}.",
                        character, door.Parent)));
                }
            }
            else
            {
                character.OutputHandler.Handle(
                    new EmoteOutput(new Emote("@ stop|stops removing the door as it is no longer there.", character)));
            }
        }

        character.OutputHandler.Handle(new EmoteOutput(new Emote(
            $"@ begin|begins removing $0 from the exit to {exit.OutboundDirectionDescription}.", character,
            door.Parent)));

        if (character.IsAdministrator())
        {
            DoorUninstallAction(character);
        }
        else
        {
            character.AddEffect(
                new SimpleCharacterAction(character, DoorUninstallAction, "removing a door",
                    new[] { "general", "movement" }, "removing a door"),
                TimeSpan.FromSeconds((int)difficulty * 20));
        }
    }

    [PlayerCommand("Junk", "junk")]
    [DelayBlock("general", "You must first stop {0} before you can do that.")]
    [CommandPermission(PermissionLevel.NPC)]
    [RequiredCharacterState(CharacterState.Able)]
    [HelpInfo("junk", @"The #3junk#0 command permanently destroys a held item, where game permissions allow it. You must type the full command word. Containers with contents require confirmation through #3accept#0. Only a Creator-access folded pocket's creator or staff may junk it.

The syntax is:

	#3junk <held item>#0", AutoHelp.HelpArgOrNoArg)]
    protected static void Junk(ICharacter character, string command)
    {
        if (!character.Gameworld.GetStaticBool("PlayersCanJunk") && !character.IsAdministrator())
        {
            character.Send("You are not allowed to junk things.");
            return;
        }

        StringStack ss = new(command);
        string junkCmd = ss.PopSpeech();
        if (!junkCmd.EqualTo("junk"))
        {
            character.Send(
                "For your protection, you must type out the entirety of the command 'Junk' in order for it to work.");
            return;
        }

        string cmd = ss.PopSpeech().ToLowerInvariant();

        if (string.IsNullOrEmpty(cmd))
        {
            character.OutputHandler.Send("What is it that you wish to junk?");
            return;
        }

        IGameItem item = character.TargetHeldItem(cmd);
        if (item == null)
        {
            character.OutputHandler.Send("You do not see that to junk.");
            return;
        }

        if (item.IsItemType<ICorpse>())
        {
            character.OutputHandler.Send("You cannot junk corpses.");
            return;
        }

        if (item.IsItemType<ISeveredBodypart>())
        {
            character.OutputHandler.Send("You cannot junk severed body parts.");
            return;
        }

		bool CanJunkPocket()
		{
			if (!item.IsItemType<ISpellPocket>() ||
			    item.GetItemType<ISpellPocket>()?.Anchor?.Configuration.Access == MudSharp.Magic.SpellPocketAccess.Bearer ||
			    character.IsAdministrator()) return true;
			if (item.SpellCreationOrigin is { CreatorId: > 0 } origin &&
			    origin.CreatorId == CharacterInstanceIdentityComparer.IdentityId(character)) return true;
			character.Send("Only the creator or staff may junk that folded pocket.");
			return false;
		}

		if (!CanJunkPocket()) return;

        // TODO - no junk component

        void JunkAction()
        {
            if (!character.Body.HeldOrWieldedItems.Contains(item))
            {
                character.Send("You no longer have the item that you were going to junk.");
                return;
            }

			if (!CanJunkPocket()) return;
            character.OutputHandler.Handle(new EmoteOutput(new Emote("@ junk|junks $0.", character, item),
                flags: OutputFlags.SuppressObscured));
            item.HandleEvent(EventType.ItemAboutToBeJunked, character, item);
            if (item.Deleted) return;
			var accountId = character.Account?.Id;
			var hasAccount = accountId is > 0;
			using var retirement = EconomicActivityAttribution.ForDeletion(character.Gameworld,
				EconomicActivityType.ItemJunk, hasAccount ? accountId.Value : character.Id, hasAccount ? "Account" : "Character", item);
			if (item.IsItemType<ISpellPocket>())
			{
				// Pocket deletion may be blocked by borrowed contents. Leave the carrier in the hand in that case.
				item.Delete();
				if (!item.Deleted) character.Send("The pocket's contents or dependencies prevent safe collapse; it remains in your custody.");
				return;
			}

			character.Body.Take(item);
			item.Delete();
        }

        if (item.GetItemType<IContainer>()?.Contents.Any() == true)
        {
            character.OutputHandler.Send(
                $"{item.HowSeen(character, true)} is not empty. Are you sure you want to junk it? Type ACCEPT if so.");
            character.AddEffect(new Accept(character, new GenericProposal
            {
                AcceptAction = text => { JunkAction(); },
                DescriptionString = "junking an item",
                Keywords = new List<string> { "junk" },
                RejectAction = text => { character.Send($"You decide not to junk {item.HowSeen(character)}."); },
                ExpireAction = () => { character.Send($"You decide not to junk {item.HowSeen(character)}."); }
            }), TimeSpan.FromSeconds(90));
            return;
        }

        JunkAction();
    }

    private static bool IsAutomationServicePanelSpecifier(string specifier)
    {
        return specifier.EqualToAny("panel", "housing", "service");
    }

    private static bool ShouldAttemptAutomationServicePanelResolution(IGameItem targetItem, string specifier)
    {
        return IsAutomationServicePanelSpecifier(specifier) ||
               targetItem.Components.OfType<IAutomationHousing>().Any();
    }

    private static bool TryResolveAutomationServicePanelOpenable(ICharacter actor, IGameItem targetItem,
        string specifier, out IOpenable openable, out string error)
    {
        var housings = targetItem.Components
                                 .OfType<IAutomationHousing>()
                                 .OfType<IOpenable>()
                                 .Select(x => (Openable: x, Component: x as IGameItemComponent))
                                 .Where(x => x.Component is not null)
                                 .ToList();
        openable = null;

        if (!housings.Any())
        {
            error = $"{targetItem.HowSeen(actor, true)} does not have any automation service panel.";
            return false;
        }

        if (IsAutomationServicePanelSpecifier(specifier))
        {
            if (housings.Count == 1)
            {
                openable = housings[0].Openable;
                error = string.Empty;
                return true;
            }

            error =
                $"There is more than one automation service panel on {targetItem.HowSeen(actor, true)}. You must specify which housing you mean.";
            return false;
        }

        var matches = housings.Where(x =>
                                  x.Component!.Name.StartsWith(specifier, StringComparison.InvariantCultureIgnoreCase) ||
                                  x.Component.Prototype.Name.StartsWith(specifier,
                                      StringComparison.InvariantCultureIgnoreCase))
                              .ToList();
        if (matches.Count == 1)
        {
            openable = matches[0].Openable;
            error = string.Empty;
            return true;
        }

        error = matches.Count > 1
            ? $"There is more than one automation service panel on {targetItem.HowSeen(actor, true)} matching {specifier.ColourCommand()}."
            : $"There is no automation service panel on {targetItem.HowSeen(actor, true)} matching {specifier.ColourCommand()}.";
        return false;
    }

    [PlayerCommand("Open", "open")]
    [DelayBlock("general", "You must first stop {0} before you can do that.")]
    [RequiredCharacterState(CharacterState.Able)]
    [HelpInfo("open", @"The #3open#0 command opens a door, container, or other openable item that you can manipulate. You can name a door by exit, a door and exit together, an item, a permitted character's external item, or an automation service panel on an item.

The common syntax is:

	#3open <exit|item>#0
	#3open <door> <exit>#0
	#3open <character> <external item>#0
	#3open <item|exit> <panel|housing>#0

On worlds enabling hostile guard challenges, append #3!!#0 before an optional emote to challenge an item guard: #3open chest !!#0 or #3open north !!#0. This supports room items and installed doors, and preserves locks and all other access rules. Opening a door does not challenge an exit guard or authorise passage. Other-character items and automation panels do not support challenges.", AutoHelp.HelpArgOrNoArg)]
    protected static void Open(ICharacter actor, string command)
    {
		if (!GuardChallengeSyntax.TryExtract(command, out var parsedCommand, out var challenge, out var syntaxError))
		{
			actor.Send(syntaxError);
			return;
		}
		if (challenge)
		{
			OpenWithGuardChallenge(actor, parsedCommand);
			return;
		}
        StringStack ss = new(command.RemoveFirstWord());
        string cmd = ss.PopSafe();
        string cmd2 = ss.PopSafe();

        if (string.IsNullOrEmpty(cmd))
        {
            actor.OutputHandler.Send("What do you want to open?");
            return;
        }

        IEnumerable<IRoomExit> exits = actor.Location.ExitsFor(actor);
        IOpenable openable = null;
        ICharacter openableOwner = null;
        IRoomExit[] cellExits = exits as IRoomExit[] ?? exits.ToArray();
        IRoomExit targetExit = actor.Location.GetExitKeyword(cmd, actor);
        if (targetExit != null)
        {
            if (targetExit.Exit.Door == null)
            {
                actor.OutputHandler.Send("There is no door in that direction to open.");
                return;
            }

            if (!string.IsNullOrEmpty(cmd2) &&
                ShouldAttemptAutomationServicePanelResolution(targetExit.Exit.Door.Parent, cmd2))
            {
                if (!TryResolveAutomationServicePanelOpenable(actor, targetExit.Exit.Door.Parent, cmd2,
                        out openable, out var serviceError))
                {
                    actor.OutputHandler.Send(serviceError);
                    return;
                }
            }
            else
            {
                openable = targetExit.Exit.Door;
            }
        }
        else if (!string.IsNullOrEmpty(cmd2))
        {
            if ((targetExit = actor.Location.GetExitKeyword(cmd2, actor)) != null)
            {
                if (targetExit.Exit.Door == null)
                {
                    actor.OutputHandler.Send("There is no door in that direction to open.");
                    return;
                }

                if (new[] { targetExit.Exit.Door.Parent }.GetFromItemListByKeyword(cmd, actor) == null)
                {
                    actor.OutputHandler.Send("There is no such door in that direction for you to open.");
                    return;
                }

                openable = targetExit.Exit.Door;
            }
            else
            {
                IGameItem item = cellExits.SelectNotNull(x => x.Exit.Door)
                                          .Select(x => x.Parent)
                                          .GetFromItemListByKeyword(cmd, actor) ??
                                 actor.TargetItem(cmd);
                if (item != null && ShouldAttemptAutomationServicePanelResolution(item, cmd2))
                {
                    if (!TryResolveAutomationServicePanelOpenable(actor, item, cmd2, out openable,
                            out var serviceError))
                    {
                        actor.OutputHandler.Send(serviceError);
                        return;
                    }

                    goto resolvedOpenable;
                }

                openableOwner = actor.TargetActor(cmd);
                if (openableOwner == null)
                {
                    actor.OutputHandler.Send("There is nobody here like that whose things you can open.");
                    return;
                }

                if (CharacterInstanceIdentityComparer.SamePhysicalInstance(openableOwner, actor))
                {
                    Open(actor, $"{cmd2} {ss.RemainingArgument}");
                    return;
                }

                if (!openableOwner.WillingToPermitInventoryManipulation(actor))
                {
                    actor.OutputHandler.Send(
                        $"{openableOwner.HowSeen(actor, true)} is not willing to permit you to interact with {openableOwner.ApparentGender(actor).Possessive()} inventory.");
                    return;
                }

                item = openableOwner.Body.ExternalItemsForOtherActors.Where(x => actor.CanSee(x))
                                   .GetFromItemListByKeyword(cmd2, actor);
                if (item == null)
                {
                    actor.OutputHandler.Send(
                        $"{openableOwner.HowSeen(actor, true)} does not have anything like that for you to open.");
                    return;
                }

                openable = item.GetItemType<IOpenable>();
                if (openable == null)
                {
                    actor.OutputHandler.Send($"{item.HowSeen(actor, true)} is not something that can be opened.");
                    return;
                }
            }
        }
        else
        {
            IGameItem doorItem = cellExits.SelectNotNull(x => x.Exit.Door)
                                    .Select(x => x.Parent)
                                    .GetFromItemListByKeyword(cmd, actor);
            if (doorItem != null)
            {
                openable = doorItem.GetItemType<IOpenable>();
            }
            else
            {
                IGameItem item = actor.TargetItem(cmd);
                if (item != null)
                {
                    openable = item.GetItemType<IOpenable>();
                    if (openable == null)
                    {
                        actor.OutputHandler.Send(item.HowSeen(actor.Body, true) +
                                                 " is not something that can be opened.");
                        return;
                    }
                }
            }
        }

resolvedOpenable:
        if (openable == null)
        {
            actor.OutputHandler.Send("You do not see that here to open.");
            return;
        }

        PlayerEmote playerEmote = null;
        string emoteText = ss.PopParentheses();
        if (!string.IsNullOrEmpty(emoteText))
        {
            playerEmote = new PlayerEmote(emoteText, actor);
            if (!playerEmote.Valid)
            {
                actor.OutputHandler.Send(playerEmote.ErrorMessage);
                return;
            }
        }

        (bool truth, string error) = actor.CanManipulateItem(openable.Parent);
        if (!truth)
        {
            actor.OutputHandler.Send(error);
            return;
        }

        if (actor.Body.CanOpen(openable))
        {
            actor.Body.Open(openable, openableOwner, playerEmote);
        }
        else
        {
            switch (openable.WhyCannotOpen(actor.Body))
            {
				case WhyCannotOpenReason.AccessDenied:
					actor.OutputHandler.Send(openable is IDoor deniedDoor
						? RoomPolicyRules.OpeningDenial(actor, deniedDoor.InstalledExit) ?? "You are not permitted to open that."
						: "You are not permitted to open that.");
					break;
                case WhyCannotOpenReason.Jammed:
                    actor.OutputHandler.Handle(
                        new MixedEmoteOutput(new Emote("@ try|tries to open $?1|$1's !0|$0|$, but it will not budge.",
                            actor.Body,
                            openable.Parent, openableOwner)).Append(playerEmote));
                    break;
                case WhyCannotOpenReason.Locked:
                    actor.OutputHandler.Handle(
                        new MixedEmoteOutput(new Emote(
                            "@ try|tries to open $?1|$1's !0|$0|$, but it appears to be locked.",
                            actor.Body, openable.Parent, openableOwner)).Append(playerEmote));
                    break;
                case WhyCannotOpenReason.NotOpenable:
                    actor.OutputHandler.Handle(
                        new MixedEmoteOutput(
                            new Emote(
                                "@ try|tries to open $?1|$1's !0|$0|$, but it doesn't appear to be something that can opened.",
                                actor.Body, openable.Parent, openableOwner)).Append(playerEmote));
                    break;
                default:
                    actor.OutputHandler.Send("You cannot open " + openable.Parent.HowSeen(actor.Body) + " because it" +
                                             actor.Body.WhyCannotOpen);
                    break;
            }
        }
    }

    [PlayerCommand("Attach", "attach")]
    [DelayBlock("general", "You must first stop {0} before you can do that.")]
    [HelpInfo("attach", @"The #3attach#0 command is used to attach things to other things, usually either belts or weapon attachments.

The syntax is as follows:

	#3attach <item> <target> [slot]#0 - attaches an item to a belt or compatible firearm slot
	#3attach <gunflint|pyrite> <musket>#0 - installs one ignition stone in a compatible lock
	#3attach <prosthetic> [<target player>]#0 - attaches a prosthetic to a player (or yourself if not specified)",
        AutoHelp.HelpArgOrNoArg)]
    [RequiredCharacterState(CharacterState.Able)]
    protected static void Attach(ICharacter actor, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());
        string cmd = ss.PopSpeech();

        IGameItem targetItem = actor.TargetHeldItem(cmd);
        if (targetItem == null)
        {
            actor.OutputHandler.Send("You do not have anything like that to attach.");
            return;
        }

        if (targetItem.GetItemType<IFirearmAttachment>() is { } firearmAttachment)
        {
            AttachFirearmAttachment(actor, firearmAttachment, ss);
            return;
        }

		if (targetItem.GetItemType<IWeaponCarrierAttachment>() is { } carrierAttachment)
		{
			AttachWeaponCarrier(actor, carrierAttachment, ss);
			return;
		}

		var targetAsBeltable = targetItem.GetItemType<IBeltable>();
		if (!ss.IsFinished &&
		    actor.TargetItem(ss.PeekSpeech())?.GetItemType<MusketGameItemComponent>() is { } musket &&
		    (targetAsBeltable is null ||
		     musket.CanAttachBeltable(targetAsBeltable) == IBeltCanAttachBeltableResult.NotValidType))
		{
			var (canManipulateMusket, musketError) = actor.CanManipulateItem(musket.Parent);
			if (!canManipulateMusket)
			{
				actor.Send(musketError);
				return;
			}

			if (!musket.TryInstallIgnitionStone(actor, targetItem, out var ignitionReason))
			{
				actor.Send(ignitionReason);
				return;
			}
			actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ fit|fits $0 to $1.", actor, targetItem, musket.Parent)));
			return;
		}

        if (targetAsBeltable == null)
        {
            if (targetItem.IsItemType<IProsthetic>())
            {
                AttachProsthetic(actor, targetItem, ss);
                return;
            }

            actor.Send("{0} is not something that can be attached to things.", targetItem.HowSeen(actor, true));
            return;
        }

        cmd = ss.PopSpeech();
        if (string.IsNullOrEmpty(cmd))
        {
            actor.Send("What is it that you want to attach {0} to?", targetItem.HowSeen(actor));
            return;
        }

        IGameItem targetBelt = actor.TargetItem(cmd);
        if (targetBelt == null)
        {
            actor.Send("You do not see anything like that to attach {0} to.", targetItem.HowSeen(actor));
            return;
        }

        IBelt targetBeltAsBelt = targetBelt.GetItemType<IBelt>();
        if (targetBeltAsBelt == null)
        {
            actor.Send("{0} is not something that can have things attached to it.", targetBelt.HowSeen(actor, true));
            return;
        }

        if (!(targetBelt.Location?.CanGetAccess(targetBelt, actor) ?? true))
        {
            actor.Send(targetBelt.Location.WhyCannotGetAccess(targetBelt, actor));
            return;
        }

        PlayerEmote playerEmote = null;
        if (!ss.IsFinished)
        {
            playerEmote = new PlayerEmote(ss.PopParentheses(), actor);
            if (!playerEmote.Valid)
            {
                actor.OutputHandler.Send(playerEmote.ErrorMessage);
                return;
            }
        }

        switch (targetBeltAsBelt.CanAttachBeltable(targetAsBeltable))
        {
            case IBeltCanAttachBeltableResult.Success:
                actor.Body.Take(targetItem);
                targetBeltAsBelt.AddConnectedItem(targetAsBeltable);
                targetBelt.InInventoryOf?.RecalculateItemHelpers();
                actor.OutputHandler.Handle(
                    new MixedEmoteOutput(new Emote("@ attach|attaches $0 to $1", actor, targetItem, targetBelt),
                        flags: OutputFlags.SuppressObscured).Append(playerEmote)
                );
                break;
            case IBeltCanAttachBeltableResult.FailureTooLarge:
                actor.OutputHandler.Handle(
                    new EmoteOutput(new Emote("$0 is far too large for you to attach to $1.", actor, targetItem,
                        targetBelt)), OutputRange.Personal);
                break;
            case IBeltCanAttachBeltableResult.FailureExceedMaximumNumber:
                actor.OutputHandler.Handle(
                    new EmoteOutput(
                        new Emote("You cannot attached $0 because $1 has no spare room to which to attach things.",
                            actor, targetItem, targetBelt)), OutputRange.Personal);
                break;
            case IBeltCanAttachBeltableResult.NotValidType:
                actor.OutputHandler.Handle(
                    new EmoteOutput(
                        new Emote("You cannot attached $0 to $1 because it is not a valid type for that attachment.",
                            actor, targetItem, targetBelt)), OutputRange.Personal);
                break;
        }
    }

    private static void AttachFirearmAttachment(ICharacter actor, IFirearmAttachment attachment, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send($"Which firearm do you want to attach {attachment.Parent.HowSeen(actor)} to?");
            return;
        }

        var hostItem = actor.TargetItem(command.PopSpeech());
        var host = hostItem?.GetItemType<IFirearmAttachmentHost>();
        if (host is null)
        {
            actor.OutputHandler.Send("You do not see a compatible firearm attachment host like that.");
            return;
        }

        if (!(hostItem.Location?.CanGetAccess(hostItem, actor) ?? true))
        {
            actor.OutputHandler.Send(hostItem.Location.WhyCannotGetAccess(hostItem, actor));
            return;
        }

        var slotName = command.IsFinished ? null : command.PopSpeech();
        if (!host.CanAttach(attachment, slotName, out var whyNot))
        {
            actor.OutputHandler.Send(whyNot);
            return;
        }

        actor.Body.Take(attachment.Parent);
        host.Attach(attachment, slotName, out _);
        hostItem.InInventoryOf?.RecalculateItemHelpers();
        actor.OutputHandler.Handle(new EmoteOutput(
            new Emote("@ attach|attaches $0 to $1.", actor, attachment.Parent, hostItem),
            flags: OutputFlags.SuppressObscured));
    }

    private static void AttachWeaponCarrier(ICharacter actor, IWeaponCarrierAttachment carrier, StringStack command)
	{
		if (command.IsFinished)
		{
			actor.Send($"Which weapon do you want to attach {carrier.Parent.HowSeen(actor)} to?");
			return;
		}

		var weapon = actor.TargetHeldItem(command.PopSpeech());
		if (weapon is null)
		{
			actor.Send("You are not holding a weapon like that.");
			return;
		}

		if (!carrier.Attach(weapon, actor, out var reason))
		{
			actor.Send(reason);
			return;
		}

		actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ attach|attaches $0 to $1.", actor, carrier.Parent, weapon)));
	}

	[PlayerCommand("Recover", "recover")]
	[RequiredCharacterState(CharacterState.Able)]
	[HelpInfo("recover", "Syntax: recover <weapon>\n\nRecovers a weapon that is hanging from one of your worn or held weapon carriers.", AutoHelp.HelpArg)]
	protected static void RecoverHangingWeapon(ICharacter actor, string command)
	{
		var name = new StringStack(command.RemoveFirstWord()).SafeRemainingArgument;
		var carriers = actor.Body.WornItems
			.Concat(actor.Body.HeldOrWieldedItems)
			.SelectNotNull(x => x.GetItemType<WeaponCarrierAttachmentGameItemComponent>())
			.ToList();
		var weapon = carriers.Select(x => x.AttachedWeapon).SelectNotNull(x => x).GetFromItemListByKeyword(name, actor);
		var carrier = carriers.FirstOrDefault(x => x.AttachedWeapon == weapon);
		if (carrier is null)
		{
			actor.Send("You are not carrying a hanging weapon like that.");
			return;
		}
		var recoveredWeapon = carrier.AttachedWeapon;
		if (!carrier.Recover(actor, out var reason))
		{
			actor.Send(reason);
			return;
		}
		actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ recover|recovers $1 from $2.", actor, actor, recoveredWeapon, carrier.Parent)));
	}

	[PlayerCommand("Release Weapon", "releaseweapon")]
	[RequiredCharacterState(CharacterState.Able)]
	[HelpInfo("releaseweapon", "Syntax: releaseweapon <weapon>\n\nReleases a weapon that is hanging from one of your weapon carriers. The normal #3release <weapon>#0 form also works when you are not grappling or dragging.", AutoHelp.HelpArg)]
	protected static void ReleaseHangingWeapon(ICharacter actor, string command)
	{
		if (!TryReleaseHangingWeapon(actor, command))
		{
			actor.Send("You are not carrying a hanging weapon like that.");
		}
	}

	internal static bool TryReleaseHangingWeapon(ICharacter actor, string command)
	{
		var name = new StringStack(command.RemoveFirstWord()).SafeRemainingArgument;
		var carriers = actor.Body.WornItems
			.Concat(actor.Body.HeldOrWieldedItems)
			.SelectNotNull(x => x.GetItemType<WeaponCarrierAttachmentGameItemComponent>())
			.ToList();
		var weapon = carriers.Select(x => x.AttachedWeapon).SelectNotNull(x => x).GetFromItemListByKeyword(name, actor);
		var carrier = carriers.FirstOrDefault(x => x.AttachedWeapon == weapon);
		if (carrier is null)
		{
			return false;
		}
		var releasedWeapon = carrier.AttachedWeapon;
		if (!carrier.Release(actor, out var reason))
		{
			return false;
		}
		actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ release|releases $1 from $2.", actor, actor, releasedWeapon, carrier.Parent)));
		return true;
	}

    private static void AttachProsthetic(ICharacter actor, IGameItem targetItem, StringStack ss)
    {
        ICharacter target = null;
        target = ss.IsFinished ? actor : actor.TargetActor(ss.PopSpeech());

        if (target == null)
        {
            actor.Send($"There is nobody like that for you to attach {targetItem.HowSeen(actor)} to.");
            return;
        }

        IProsthetic targetProsthetic = targetItem.GetItemType<IProsthetic>();
        if (!CanAttachProsthetic(actor, target, targetProsthetic, false))
        {
            return;
        }

        void onSuccessAction()
        {
            if (!CanAttachProsthetic(actor, target, targetProsthetic, true))
            {
                return;
            }

            void delayedAction(IPerceivable perceivable)
            {
                if (!CanAttachProsthetic(actor, target, targetProsthetic, true))
                {
                    return;
                }

                actor.Body.Take(targetItem);
                target.Body.InstallProsthetic(targetProsthetic);
                actor.OutputHandler.Handle(
                    new EmoteOutput(
                        new Emote(
                            $"@ finish|finishes attaching $2 to $1's {targetProsthetic.TargetBodypart.FullDescription()}",
                            actor, actor, target, targetItem)));
            }

            if (actor.IsAdministrator())
            {
                delayedAction(actor);
            }
            else
            {
                actor.OutputHandler.Handle(
                    new EmoteOutput(new Emote("@ begin|begins attaching $2 to $1.", actor, actor, target, targetItem)));
                actor.AddEffect(
                    new SimpleCharacterAction(actor, delayedAction,
                        $"attaching a prosthetic to {target.HowSeen(actor, colour: false)}",
                        new[] { "general", "movement" }, "attaching a prosthetic"),
                    TimeSpan.FromSeconds(10));
            }
        }

        if (!CharacterInstanceIdentityComparer.SamePhysicalInstance(actor, target) &&
            !actor.IsAdministrator() && CharacterState.Able.HasFlag(target.State) &&
            !target.IsAlly(actor))
        {
            target.AddEffect(new Accept(target, new GenericProposal(
                text =>
                {
                    target.OutputHandler.Handle(
                        new EmoteOutput(new Emote("@ accept|accepts $1's proposal to attach $2.", target, target,
                            actor, targetProsthetic.Parent)));
                    onSuccessAction();
                },
                text =>
                {
                    target.OutputHandler.Handle(
                        new EmoteOutput(new Emote("@ decline|declines $1's proposal to attach $2.", target, target,
                            actor, targetProsthetic.Parent)));
                },
                () =>
                {
                    target.OutputHandler.Handle(
                        new EmoteOutput(new Emote("@ decline|declines $1's proposal to attach $2.", target, target,
                            actor, targetProsthetic.Parent)));
                },
                "proposal to attach a prosthetic limb", "attach", "prosthetic")));
            actor.OutputHandler.Handle(
                new EmoteOutput(new Emote("@ propose|proposes to $1 that #0 will attach $2.", actor, actor, target,
                    targetProsthetic.Parent)));
            target.Send(
                $"You can use {"accept".Colour(Telnet.Yellow)} to allow {actor.ApparentGender(target).Objective()} to do this or {"decline".Colour(Telnet.Yellow)} to prevent it.");
            return;
        }

        onSuccessAction();
    }

    private static bool CanAttachProsthetic(ICharacter actor, ICharacter target, IProsthetic targetProsthetic,
        bool delayed)
    {
		if (!actor.ColocatedWith(target))
		{
			if (delayed)
			{
				actor.OutputHandler.Handle(
					new EmoteOutput(new Emote("@ stop|stops attaching $1 because &0's patient is no longer close enough.",
						actor, actor, targetProsthetic.Parent)));
			}
			else
			{
				actor.Send($"{target.HowSeen(actor, true)} is too far away for you to attach a prosthetic to.");
			}

			return false;
		}

        if (delayed)
        {
            if (target.State.HasFlag(CharacterState.Dead))
            {
                actor.OutputHandler.Handle(
                    new EmoteOutput(new Emote("@ stop|stops attaching $1 because &0's patient has died.", actor,
                        actor, targetProsthetic.Parent)));
                return false;
            }

            if (actor.Combat != null && actor.MeleeRange)
            {
                actor.OutputHandler.Handle(
                    new EmoteOutput(
                        new Emote("@ stop|stops trying to attach $2 to $1 because &0 is engaged in melee combat!",
                            actor, actor, target,
                            targetProsthetic.Parent)));
                return false;
            }

            if (target.Combat != null && target.MeleeRange)
            {
                actor.OutputHandler.Handle(
                    new EmoteOutput(
                        new Emote(
                            "@ stop|stops trying to attach $2 to $1 because &0's patient is engaged in melee combat!",
                            actor, actor, target,
                            targetProsthetic.Parent)));
                return false;
            }
        }

        if (!target.Body.Prototype.CountsAs(targetProsthetic.TargetBody))
        {
            if (delayed)
            {
                actor.OutputHandler.Handle(
                    new EmoteOutput(new Emote("@ stop|stops trying to attach $1 to $0.", actor, target,
                        targetProsthetic.Parent)));
            }

            actor.Send(
                $"{target.HowSeen(actor, true)} {(CharacterInstanceIdentityComparer.SamePhysicalInstance(target, actor) ? "are" : "is")} not the right body type to have {targetProsthetic.Parent.HowSeen(actor)} installed.");
            return false;
        }

        if (target.Body.SeveredRoots.All(x => x != targetProsthetic.TargetBodypart))
        {
            if (delayed)
            {
                actor.OutputHandler.Handle(
                    new EmoteOutput(new Emote("@ stop|stops trying to attach $1 to $0.", actor, target,
                        targetProsthetic.Parent)));
            }

            actor.Send(
                $"{target.HowSeen(actor, true)} {(CharacterInstanceIdentityComparer.SamePhysicalInstance(target, actor) ? "do" : "does")} not have the appropriate disability to have {targetProsthetic.Parent.HowSeen(actor)} installed. It is designed for individuals with a sever at the {targetProsthetic.TargetBodypart.FullDescription()}.");
            return false;
        }

        if (target.Body.Prosthetics.Any(x => x.TargetBodypart == targetProsthetic.TargetBodypart))
        {
            if (delayed)
            {
                actor.OutputHandler.Handle(
                    new EmoteOutput(new Emote("@ stop|stops trying to attach $1 to $0.", actor, target,
                        targetProsthetic.Parent)));
            }

            if (target.Body.Prosthetics.First(x => x.TargetBodypart == targetProsthetic.TargetBodypart).Obvious ||
                CharacterInstanceIdentityComparer.SamePhysicalInstance(actor, target) || actor.IsAdministrator())
            {
                actor.Send(
                    $"{target.HowSeen(actor, true)} already {(CharacterInstanceIdentityComparer.SamePhysicalInstance(target, actor) ? "have" : "has")} a prosthetic for that location. The existing one must first be removed.");
                return false;
            }

            actor.Send(
                $"{target.HowSeen(actor, true)} {(CharacterInstanceIdentityComparer.SamePhysicalInstance(target, actor) ? "do" : "does")} not have the appropriate disability to have {targetProsthetic.Parent.HowSeen(actor)} installed. It is designed for individuals with a sever at the {targetProsthetic.TargetBodypart.FullDescription()}.");
            return false;
        }

        List<Body.IBodypart> affectedParts =
            target.Body.Prototype.BodypartsFor(target.Race, target.Gender.Enum)
                  .Where(
                      x =>
                          x.DownstreamOfPart(targetProsthetic.TargetBodypart) ||
                          x == targetProsthetic.TargetBodypart)
                  .ToList();

        if (!actor.IsAdministrator() &&
            target.Body.WornItems.Select(x => x.GetItemType<IWearable>())
                  .Any(
                      x =>
                          x != null && x.CurrentProfile.AllProfiles.Any(
                              y => affectedParts.Contains(y.Key) && y.Value.PreventsRemoval)))
        {
            if (delayed)
            {
                actor.OutputHandler.Handle(
                    new EmoteOutput(new Emote("@ stop|stops trying to attach $1 to $0.", actor, target,
                        targetProsthetic.Parent)));
            }

            actor.Send(
                $"{target.HowSeen(actor, true)} {(CharacterInstanceIdentityComparer.SamePhysicalInstance(target, actor) ? "have" : "has")} clothing obstructing the installation of {targetProsthetic.Parent.HowSeen(actor)}. You must first remove it.");
            return false;
        }

        return true;
    }

    [PlayerCommand("Detach", "detach", "detatch", "unattach")]
    [DelayBlock("general", "You must first stop {0} before you can do that.")]
    [RequiredCharacterState(CharacterState.Able)]
    [HelpInfo("detatch", "Syntax: detatch <belt|firearm> <item>\n\tdetatch [<target>] <prosthetic>", AutoHelp.HelpArgOrNoArg)]
    protected static void Detach(ICharacter actor, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());
        string cmd = ss.PopSpeech();

        IGameItem targetBelt = actor.TargetItem(cmd);
		if (targetBelt is not null)
		{
			var (canManipulate, manipulationError) = actor.CanManipulateItem(targetBelt);
			if (!canManipulate)
			{
				actor.Send(manipulationError);
				return;
			}
		}

        if (targetBelt?.GetItemType<IFirearmAttachmentHost>() is { } firearmHost)
        {
            DetachFirearmAttachment(actor, targetBelt, firearmHost, ss);
            return;
        }

		if (targetBelt?.GetItemType<IWeaponCarrierAttachment>() is { } carrier)
		{
			if (!carrier.Detach(actor, out var reason))
			{
				actor.Send(reason);
				return;
			}
			actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ detach|detaches the weapon from $1.", actor, actor, targetBelt)));
			return;
		}

        if (targetBelt?.GetItemType<IBelt>() == null)
        {
            targetBelt = actor.Body.Prosthetics.Select(x => x.Parent).GetFromItemListByKeyword(cmd, actor);
            if (targetBelt != null)
            {
                DetachProsthetic(actor, actor, targetBelt.GetItemType<IProsthetic>(), ss);
                return;
            }

            ICharacter targetActor = actor.TargetActor(cmd);
            if (targetActor != null)
            {
                targetBelt =
                    targetActor.Body.Prosthetics.Where(x => x.Obvious || actor.IsAdministrator())
                               .Select(x => x.Parent)
                               .GetFromItemListByKeyword(ss.Peek(), actor);
                if (targetBelt != null)
                {
                    ss.PopSpeech();
                    DetachProsthetic(actor, targetActor, targetBelt.GetItemType<IProsthetic>(), ss);
                    return;
                }
            }

            actor.OutputHandler.Send("You do not see anything like that to detach things from.");
            return;
        }

        IBelt targetBeltAsBelt = targetBelt.GetItemType<IBelt>();
        if (targetBeltAsBelt == null)
        {
            actor.Send("{0} is not something that can have things attached to it.", targetBelt.HowSeen(actor, true));
            return;
        }

        cmd = ss.PopSpeech();
        if (string.IsNullOrEmpty(cmd))
        {
            actor.Send("What is it that you want to detach from {0}?", targetBelt.HowSeen(actor));
            return;
        }

        IGameItem targetItem = targetBeltAsBelt.ConnectedItems.Select(x => x.Parent).GetFromItemListByKeyword(cmd, actor);
        if (targetItem == null)
        {
            actor.Send("{0} does not have anything like that attached to it.", targetBelt.HowSeen(actor, true));
            return;
        }

        if (!(targetBelt.Location?.CanGetAccess(targetBelt, actor) ?? true))
        {
            actor.Send(targetBelt.Location.WhyCannotGetAccess(targetBelt, actor));
            return;
        }

        PlayerEmote playerEmote = null;
        if (!ss.IsFinished)
        {
            playerEmote = new PlayerEmote(ss.PopParentheses(), actor);
            if (!playerEmote.Valid)
            {
                actor.OutputHandler.Send(playerEmote.ErrorMessage);
                return;
            }
        }

        if (!actor.Body.CanGet(targetItem, 0))
        {
            actor.Send("You do not have any free {0} with which to hold {1} once removed from {2}.",
                actor.Body.WielderDescriptionPlural, targetItem.HowSeen(actor), targetBelt.HowSeen(actor));
            return;
        }

        targetBeltAsBelt.RemoveConnectedItem(targetItem.GetItemType<IBeltable>());
        actor.Body.Get(targetItem, 0, silent: true);
        targetBelt.InInventoryOf?.RecalculateItemHelpers();
        actor.OutputHandler.Handle(
            new MixedEmoteOutput(new Emote("@ detach|detaches $0 from $1", actor, targetItem, targetBelt),
                flags: OutputFlags.SuppressObscured).Append(playerEmote)
        );
    }

    private static void DetachFirearmAttachment(ICharacter actor, IGameItem hostItem,
        IFirearmAttachmentHost host, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send($"Which attachment do you want to detach from {hostItem.HowSeen(actor)}?");
            return;
        }

        var attachmentItem = host.InstalledAttachments.Values
            .Select(x => x.Parent)
            .GetFromItemListByKeyword(command.PopSpeech(), actor);
        var attachment = attachmentItem?.GetItemType<IFirearmAttachment>();
        if (attachment is null)
        {
            actor.OutputHandler.Send($"{hostItem.HowSeen(actor, true)} does not have an attachment like that.");
            return;
        }

        if (!actor.Body.CanGet(attachmentItem, 0))
        {
            actor.OutputHandler.Send(
                $"You need a free {actor.Body.WielderDescriptionSingular} to hold {attachmentItem.HowSeen(actor)}.");
            return;
        }

        if (!host.Detach(attachment, out var whyNot))
        {
            actor.OutputHandler.Send(whyNot);
            return;
        }

        actor.Body.Get(attachmentItem, 0, silent: true);
        hostItem.InInventoryOf?.RecalculateItemHelpers();
        actor.OutputHandler.Handle(new EmoteOutput(
            new Emote("@ detach|detaches $0 from $1.", actor, attachmentItem, hostItem),
            flags: OutputFlags.SuppressObscured));
    }

    protected static void DetachProsthetic(ICharacter actor, ICharacter target, IProsthetic targetItem,
        StringStack ss)
    {
        bool canRemoveProsthethic()
        {
            if (actor.State.HasFlag(CharacterState.Dead))
            {
                return false;
            }

            if (!CharacterState.Able.HasFlag(actor.State))
            {
                return false;
            }

            if (!target.Body.Prosthetics.Contains(targetItem))
            {
                actor.OutputHandler.Handle(
                    new EmoteOutput(
                        new Emote("@ stop|stops removing $2 from $1 because &1 no longer has it attached.", actor,
                            actor, target, targetItem.Parent)));
                return false;
            }

            if (actor.Combat != null && actor.MeleeRange)
            {
                actor.OutputHandler.Handle(
                    new EmoteOutput(new Emote("@ stop|stops removing $2 from $1 because &0 is in melee combat!",
                        actor, actor, target, targetItem.Parent)));
                return false;
            }

            if (target.Combat != null && target.MeleeRange)
            {
                actor.OutputHandler.Handle(
                    new EmoteOutput(
                        new Emote("@ stop|stops removing $2 from $1 because &0's target is in melee combat!", actor,
                            actor, target, targetItem.Parent)));
                return false;
            }

            if (target.State.HasFlag(CharacterState.Dead))
            {
                actor.OutputHandler.Handle(
                    new EmoteOutput(new Emote("@ stop|stops removing $2 from $1 because &0's patient has died.",
                        actor, actor, target, targetItem.Parent)));
                return false;
            }

			if (!actor.ColocatedWith(target))
            {
                actor.OutputHandler.Handle(
                    new EmoteOutput(
                        new Emote(
							"@ stop|stops removing $2 from $1 because &0's patient is no longer close enough.",
                            actor, actor, target, targetItem.Parent)));
                return false;
            }

            List<Body.IBodypart> affectedParts =
                target.Body.Prototype.BodypartsFor(target.Race, target.Gender.Enum)
                      .Where(
                          x => x.DownstreamOfPart(targetItem.TargetBodypart) || x == targetItem.TargetBodypart)
                      .ToList();

            if (!actor.IsAdministrator() &&
                target.Body.WornItems.Select(x => x.GetItemType<IWearable>())
                      .Any(
                          x =>
                              x != null && x.CurrentProfile.AllProfiles.Any(
                                  y => affectedParts.Contains(y.Key) && y.Value.PreventsRemoval)))
            {
                actor.OutputHandler.Handle(
                    new EmoteOutput(
                        new Emote(
                            "@ stop|stops removing $2 from $1 because there is clothing obstructing the procedure.",
                            actor, actor, target, targetItem.Parent)));
                return false;
            }

            return true;
        }

        void onSuccessAction()
        {
            if (!canRemoveProsthethic())
            {
                return;
            }

            void delayedAction(IPerceivable perceivable)
            {
                if (!canRemoveProsthethic())
                {
                    return;
                }

                actor.OutputHandler.Handle(
                    new EmoteOutput(
                        new Emote("@ finish|finishes removing $1 from $0", actor, target, targetItem.Parent)));

                target.Body.RemoveProsthetic(targetItem);
                if (actor.Body.CanGet(targetItem.Parent, 0))
                {
                    actor.Body.Get(targetItem.Parent, 0, silent: true);
                }
                else
                {
                    targetItem.Parent.RoomLayer = actor.RoomLayer;
                    targetItem.Parent.InsertAtSource(actor);
                    actor.Send(
                        $"Your {actor.Body.Prototype.WielderDescriptionPlural} are full, so you set {targetItem.Parent.HowSeen(actor)} down.");
                }
            }

            if (actor.IsAdministrator())
            {
                delayedAction(actor);
            }
            else
            {
                actor.OutputHandler.Handle(
                    new EmoteOutput(
                        new Emote("@ begin|begins detatching $2 from $1.", actor, actor, target, targetItem.Parent)));
                actor.AddEffect(
                    new SimpleCharacterAction(actor, delayedAction,
                        $"detatching a prosthetic from {target.HowSeen(actor, colour: false)}",
                        new[] { "general", "movement" }, "detatching a prosthetic"),
                    TimeSpan.FromSeconds(10));
            }
        }

        if (!CharacterInstanceIdentityComparer.SamePhysicalInstance(actor, target) &&
            !actor.IsAdministrator() && CharacterState.Able.HasFlag(target.State) &&
            !target.IsAlly(actor))
        {
            target.AddEffect(new Accept(target, new GenericProposal(
                text =>
                {
                    target.OutputHandler.Handle(
                        new EmoteOutput(new Emote("@ accept|accepts $1's proposal to remove $2.", target, target,
                            actor, targetItem.Parent)));
                    onSuccessAction();
                },
                text =>
                {
                    target.OutputHandler.Handle(
                        new EmoteOutput(new Emote("@ decline|declines $1's proposal to remove $2.", target, target,
                            actor, targetItem.Parent)));
                },
                () =>
                {
                    target.OutputHandler.Handle(
                        new EmoteOutput(new Emote("@ decline|declines $1's proposal to remove $2.", target, target,
                            actor, targetItem.Parent)));
                },
                "proposal to remove a prosthetic limb", "remove", "prosthetic")));
            actor.OutputHandler.Handle(
                new EmoteOutput(new Emote("@ propose|proposes to $1 that #0 will remove $2.", actor, actor, target,
                    targetItem.Parent)));
            target.Send(
                $"You can use {"accept".Colour(Telnet.Yellow)} to allow {actor.ApparentGender(target).Objective()} to do this or {"decline".Colour(Telnet.Yellow)} to prevent it.");
            return;
        }

        onSuccessAction();
    }

    [PlayerCommand("Close", "close", "cl", "clo")]
    [DelayBlock("general", "You must first stop {0} before you can do that.")]
    [RequiredCharacterState(CharacterState.Able)]
    [HelpInfo("close", @"The #3close#0 command closes a door, container, or other closeable item that you can manipulate. The aliases #3cl#0 and #3clo#0 work the same way. It accepts the same door, item, permitted-inventory and automation-panel forms as #3open#0.

The common syntax is:

	#3close <exit|item>#0
	#3close <door> <exit>#0
	#3close <character> <external item>#0
	#3close <item|exit> <panel|housing>#0", AutoHelp.HelpArgOrNoArg)]
    protected static void Close(ICharacter actor, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());
        string cmd = ss.PopSafe();
        string cmd2 = ss.PopSafe();

        if (string.IsNullOrEmpty(cmd))
        {
            actor.OutputHandler.Send("What do you want to close?");
            return;
        }

        IEnumerable<IRoomExit> exits = actor.Body.Location.ExitsFor(actor.Body);

        IOpenable openable = null;
        ICharacter openableOwner = null;
        IRoomExit[] cellExits = exits as IRoomExit[] ?? exits.ToArray();
        IRoomExit targetExit = actor.Body.Location.GetExitKeyword(cmd, actor.Body);
        if (targetExit != null)
        {
            if (targetExit.Exit.Door == null)
            {
                actor.OutputHandler.Send("There is no door in that direction to close.");
                return;
            }

            if (!string.IsNullOrEmpty(cmd2) &&
                ShouldAttemptAutomationServicePanelResolution(targetExit.Exit.Door.Parent, cmd2))
            {
                if (!TryResolveAutomationServicePanelOpenable(actor, targetExit.Exit.Door.Parent, cmd2,
                        out openable, out var serviceError))
                {
                    actor.OutputHandler.Send(serviceError);
                    return;
                }
            }
            else
            {
                openable = targetExit.Exit.Door;
            }
        }
        else if (!string.IsNullOrEmpty(cmd2))
        {
            if ((targetExit = actor.Location.GetExitKeyword(cmd2, actor)) != null)
            {
                if (targetExit.Exit.Door == null)
                {
                    actor.OutputHandler.Send("There is no door in that direction to close.");
                    return;
                }

                if (new[] { targetExit.Exit.Door.Parent }.GetFromItemListByKeyword(cmd, actor) == null)
                {
                    actor.OutputHandler.Send("There is no such door in that direction for you to close.");
                    return;
                }

                openable = targetExit.Exit.Door;
            }
            else
            {
                IGameItem item = cellExits.SelectNotNull(x => x.Exit.Door)
                                          .Select(x => x.Parent)
                                          .GetFromItemListByKeyword(cmd, actor.Body) ??
                                 actor.Body.TargetItem(cmd);
                if (item != null && ShouldAttemptAutomationServicePanelResolution(item, cmd2))
                {
                    if (!TryResolveAutomationServicePanelOpenable(actor, item, cmd2, out openable,
                            out var serviceError))
                    {
                        actor.OutputHandler.Send(serviceError);
                        return;
                    }

                    goto resolvedCloseable;
                }

                openableOwner = actor.TargetActor(cmd);
                if (openableOwner == null)
                {
                    actor.OutputHandler.Send("There is nobody here like that whose things you can close.");
                    return;
                }

                if (CharacterInstanceIdentityComparer.SamePhysicalInstance(openableOwner, actor))
                {
                    Close(actor, $"{cmd2} {ss.RemainingArgument}");
                    return;
                }

                if (!openableOwner.WillingToPermitInventoryManipulation(actor))
                {
                    actor.OutputHandler.Send(
                        $"{openableOwner.HowSeen(actor, true)} is not willing to permit you to interact with {openableOwner.ApparentGender(actor).Possessive()} inventory.");
                    return;
                }

                item = openableOwner.Body.ExternalItemsForOtherActors.Where(x => actor.CanSee(x))
                                   .GetFromItemListByKeyword(cmd2, actor);
                if (item == null)
                {
                    actor.OutputHandler.Send(
                        $"{openableOwner.HowSeen(actor, true)} does not have anything like that for you to close.");
                    return;
                }

                openable = item.GetItemType<IOpenable>();
                if (openable == null)
                {
                    actor.OutputHandler.Send($"{item.HowSeen(actor, true)} is not something that can be closed.");
                    return;
                }
            }
        }
        else
        {
            IGameItem doorItem =
                cellExits.SelectNotNull(x => x.Exit.Door)
                         .Select(x => x.Parent)
                         .GetFromItemListByKeyword(cmd, actor.Body);
            if (doorItem != null)
            {
                openable = doorItem.GetItemType<IOpenable>();
            }
            else
            {
                IGameItem item = actor.Body.TargetItem(cmd);
                if (item != null)
                {
                    openable = item.GetItemType<IOpenable>();
                    if (openable == null)
                    {
                        actor.OutputHandler.Send(item.HowSeen(actor.Body, true) +
                                                 " is not something that can be closed.");
                        return;
                    }
                }
            }
        }

resolvedCloseable:
        if (openable == null)
        {
            actor.OutputHandler.Send("You do not see that here to close.");
            return;
        }

        PlayerEmote playerEmote = null;
        string emoteText = ss.PopParentheses();
        if (!string.IsNullOrEmpty(emoteText))
        {
            playerEmote = new PlayerEmote(emoteText, actor.Body);
            if (!playerEmote.Valid)
            {
                actor.OutputHandler.Send(playerEmote.ErrorMessage);
                return;
            }
        }


        (bool truth, string error) = actor.CanManipulateItem(openable.Parent);
        if (!truth)
        {
            actor.OutputHandler.Send(error);
            return;
        }

        if (actor.Body.CanClose(openable))
        {
            actor.Body.Close(openable, openableOwner, playerEmote);
        }
        else
        {
            if (openable.CanClose(actor.Body))
            {
                actor.Send(actor.Body.WhyCannotClose);
                return;
            }

            switch (openable.WhyCannotClose(actor.Body))
            {
                case WhyCannotCloseReason.Jammed:
                    actor.OutputHandler.Handle(
                        new MixedEmoteOutput(new Emote("@ try|tries to close $?1|$1's !0|$0$, but it will not budge",
                            actor,
                            openable.Parent, openableOwner)).Append(playerEmote));
                    break;
                case WhyCannotCloseReason.Locked:
                    actor.OutputHandler.Handle(
                        new MixedEmoteOutput(new Emote(
                            "@ try|tries to close $?1|$1's !0|$0$, but it appears to be locked", actor,
                            openable.Parent, openableOwner)).Append(playerEmote));
                    break;
                case WhyCannotCloseReason.NotOpenable:
                    actor.OutputHandler.Handle(
                        new MixedEmoteOutput(
                            new Emote(
                                "@ try|tries to close $?1|$1's !0|$0|$, but it doesn't appear to be something that can close",
                                actor, openable.Parent, openableOwner)).Append(playerEmote));
                    break;
                case WhyCannotCloseReason.SingleUse:
                    actor.OutputHandler.Send("You cannot close " + openable.Parent.HowSeen(actor) +
                                             " because it cannot be closed once it has been opened.");
                    break;
                default:
                    actor.OutputHandler.Send("You cannot close " + openable.Parent.HowSeen(actor) + " because" +
                                             actor.Body.WhyCannotClose);
                    break;
            }
        }
    }

    [PlayerCommand("Lock", "lock")]
    [DelayBlock("general", "You must first stop {0} before you can do that.")]
    [RequiredCharacterState(CharacterState.Able)]
    [NoHideCommand]
    [NoMeleeCombatCommand]
    [HelpInfo("lock",
        @"This command allows you to lock all of the locks that you can lock on a door or container, or optionally a specific lock. You must be holding the key to any locks that require them.

The syntax is as follows:

	#3lock <item>#0 - locks a lock item, or all locks on an item if it is lockable
	#3lock <item> <lock>#0 - locks a specific lock on an item", AutoHelp.HelpArgOrNoArg)]
    protected static void Lock(ICharacter actor, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());
        if (ss.IsFinished)
        {
            actor.Send("What is it that you want to lock?");
            return;
        }

        string cmd = ss.PopSafe();
        string cmd2 = ss.PopSafe();

        IGameItem targetItem = null;
        ILockable lockable = null;
        ILock theLock = null;
        IRoomExit targetExit = actor.Location.GetExitKeyword(cmd, actor);
        if (targetExit != null)
        {
            if (targetExit.Exit.Door == null)
            {
                actor.OutputHandler.Send("There is no door in that direction to lock.");
                return;
            }

            lockable = targetExit.Exit.Door;
            targetItem = targetExit.Exit.Door.Parent;
        }
        else
        {
            targetItem = actor.TargetItem(cmd);
            if (targetItem == null)
            {
                actor.OutputHandler.Send("You do not see that here to lock.");
                return;
            }

            lockable = targetItem.GetItemType<ILockable>();
            if (lockable == null)
            {
                theLock = targetItem.GetItemType<ILock>();
                if (theLock == null)
                {
                    actor.OutputHandler.Send($"{targetItem.HowSeen(actor, true)} is not something that can be locked.");
                    return;
                }
            }
        }

        if (theLock is null && !string.IsNullOrEmpty(cmd2))
        {
            if ((theLock = GetTargetLock(actor, lockable.Parent, cmd2)) == null)
            {
                return;
            }
        }

        (bool truth, string error) = actor.CanManipulateItem(targetItem);
        if (!truth)
        {
            actor.OutputHandler.Send(error);
            return;
        }

        PlayerEmote playerEmote = null;
        string emoteText = ss.PopParentheses();
        if (!string.IsNullOrEmpty(emoteText))
        {
            playerEmote = new PlayerEmote(emoteText, actor);
            if (!playerEmote.Valid)
            {
                actor.OutputHandler.Send(playerEmote.ErrorMessage);
                return;
            }
        }

        IKey whichKey = null;
        List<IKey> heldKeys = actor.Body.HeldOrWieldedItems.SelectNotNull(x => x.GetItemType<IKey>()).ToList();
        if (theLock is not null)
        {
            if (theLock.IsLocked)
            {
                actor.Send("{0} is already locked.", theLock.Parent.HowSeen(actor, true));
                return;
            }

            foreach (IKey key in heldKeys.Where(key => theLock.CanLock(actor, key)))
            {
                whichKey = key;
                break;
            }

            if (whichKey == null)
            {
                if (!theLock.CanLock(actor, null))
                {
                    actor.Send("You cannot lock {0}.", theLock.Parent.HowSeen(actor));
                    return;
                }
            }

            theLock.Lock(actor, whichKey, lockable?.Parent, playerEmote);
            return;
        }

        if (lockable is not ILock && !lockable.Locks.Any())
        {
            actor.Send("{0} does not have any locks for you to lock.", lockable.Parent.HowSeen(actor, true));
            return;
        }

        if (lockable.Locks.All(x => x.IsLocked) && (lockable as ILock)?.IsLocked != false)
        {
            actor.Send("{0} is already completely locked up.", lockable.Parent.HowSeen(actor, true));
            return;
        }

        bool changedAny = false;
        foreach (ILock item in lockable.Locks.Where(x => !x.IsLocked).ToList())
        {
            if (item.CanLock(actor, null))
            {
                item.Lock(actor, null, lockable.Parent, playerEmote);
                changedAny = true;
                continue;
            }

            foreach (IKey key in heldKeys.Where(x => item.CanLock(actor, x)))
            {
                item.Lock(actor, key, lockable?.Parent, playerEmote);
                changedAny = true;
                break;
            }
        }

        if (lockable is ILock selfLock)
        {
            if (selfLock.CanLock(actor, null))
            {
                selfLock.Lock(actor, null, null, playerEmote);
                changedAny = true;
                return;
            }

            foreach (IKey key in heldKeys.Where(x => selfLock.CanLock(actor, x)))
            {
                selfLock.Lock(actor, key, null, playerEmote);
                changedAny = true;
                return;
            }
        }

        if (!changedAny)
        {
            actor.OutputHandler.Send($"{targetItem.HowSeen(actor, true)} does not have any locks that you can lock.");
            return;
        }
    }

    [PlayerCommand("Unlock", "unlock")]
    [DelayBlock("general", "You must first stop {0} before you can do that.")]
    [RequiredCharacterState(CharacterState.Able)]
    [NoHideCommand]
    [NoMeleeCombatCommand]
    [HelpInfo("unlock",
        @"This command allows you to unlock all of the locks that you can unlock on a door or container, or optionally a specific lock. You must be holding the key to any locks that require them.

The syntax is as follows:

	#3unlock <item>#0 - unlocks a lock item, or all locks on an item if it is lockable
	#3unlock <item> <lock>#0 - unlocks a specific lock on an item", AutoHelp.HelpArgOrNoArg)]
    protected static void Unlock(ICharacter actor, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());
        if (ss.IsFinished)
        {
            actor.Send("What is it that you want to unlock?");
            return;
        }

        string cmd = ss.PopSafe();
        string cmd2 = ss.PopSafe();

        IGameItem targetItem = null;
        ILockable lockable = null;
        ILock theLock = null;
        IRoomExit targetExit = actor.Location.GetExitKeyword(cmd, actor);
        if (targetExit != null)
        {
            if (targetExit.Exit.Door == null)
            {
                actor.OutputHandler.Send("There is no door in that direction to unlock.");
                return;
            }

            lockable = targetExit.Exit.Door;
            targetItem = targetExit.Exit.Door.Parent;
        }
        else
        {
            targetItem = actor.TargetItem(cmd);
            if (targetItem == null)
            {
                actor.OutputHandler.Send("You do not see that here to unlock.");
                return;
            }

            lockable = targetItem.GetItemType<ILockable>();
            if (lockable == null)
            {
                theLock = targetItem.GetItemType<ILock>();
                if (theLock == null)
                {
                    actor.OutputHandler.Send(
                        $"{targetItem.HowSeen(actor, true)} is not something that can be unlocked.");
                    return;
                }
            }
        }

        if (theLock is null && !string.IsNullOrEmpty(cmd2))
        {
            if ((theLock = GetTargetLock(actor, lockable.Parent, cmd2)) == null)
            {
                return;
            }
        }

        (bool truth, string error) = actor.CanManipulateItem(targetItem);
        if (!truth)
        {
            actor.OutputHandler.Send(error);
            return;
        }

        PlayerEmote playerEmote = null;
        string emoteText = ss.PopParentheses();
        if (!string.IsNullOrEmpty(emoteText))
        {
            playerEmote = new PlayerEmote(emoteText, actor);
            if (!playerEmote.Valid)
            {
                actor.OutputHandler.Send(playerEmote.ErrorMessage);
                return;
            }
        }

        IKey whichKey = null;
        List<IKey> heldKeys = actor.Body.HeldOrWieldedItems.SelectNotNull(x => x.GetItemType<IKey>()).ToList();
        if (theLock is not null)
        {
            if (!theLock.IsLocked)
            {
                actor.Send("{0} is already unlocked.", theLock.Parent.HowSeen(actor, true));
                return;
            }

            foreach (IKey key in heldKeys.Where(key => theLock.CanUnlock(actor, key)))
            {
                whichKey = key;
                break;
            }

            if (whichKey == null)
            {
                if (!theLock.CanUnlock(actor, null))
                {
                    actor.Send("You cannot unlock {0}.", theLock.Parent.HowSeen(actor));
                    return;
                }
            }

            theLock.Unlock(actor, whichKey, lockable?.Parent, playerEmote);
            return;
        }

        if (lockable is not ILock && !lockable.Locks.Any())
        {
            actor.Send("{0} does not have any locks for you to unlock.", lockable.Parent.HowSeen(actor, true));
            return;
        }

        if (lockable.Locks.All(x => !x.IsLocked) && (lockable as ILock)?.IsLocked != true)
        {
            actor.Send("{0} is already completely unlocked.", lockable.Parent.HowSeen(actor, true));
            return;
        }

        bool changedAny = false;
        foreach (ILock item in lockable.Locks.Where(x => x.IsLocked).ToList())
        {
            if (item.CanUnlock(actor, null))
            {
                item.Unlock(actor, null, lockable.Parent, playerEmote);
                changedAny = true;
                continue;
            }

            foreach (IKey key in heldKeys.Where(x => item.CanUnlock(actor, x)))
            {
                item.Unlock(actor, key, lockable?.Parent, playerEmote);
                changedAny = true;
                break;
            }
        }

        if (lockable is ILock selfLock)
        {
            if (selfLock.CanUnlock(actor, null))
            {
                selfLock.Unlock(actor, null, null, playerEmote);
                changedAny = true;
                return;
            }

            foreach (IKey key in heldKeys.Where(x => selfLock.CanUnlock(actor, x)))
            {
                selfLock.Unlock(actor, key, null, playerEmote);
                changedAny = true;
                return;
            }
        }

        if (!changedAny)
        {
            actor.OutputHandler.Send($"{targetItem.HowSeen(actor, true)} does not have any locks that you can unlock.");
            return;
        }
    }

    private const string LocksmithHelp =
        @"The #3locksmith#0 command is used for both legitimate and criminal manipulation of locking mechanisms. 

It may be illegal to do this command in a public place, consider using #3set lawful#0 if you're trying to do legal locksmith work to avoid any accidents.

You typically need a set of locksmithing tools to use this command.

The syntax for this command is as follows:

	#3locksmith inspect [<parent>] <lock/key>#0 - work out the key settings for a given lock or key. Can inspect a lock on a door or container.
	#3locksmith lock [<parent>] <lock>#0 - set a lock to locked without the key
	#3locksmith unlock [<parent>] <lock>#0  - set a lock to unlocked without the key
	#3locksmith set [<parent>] <lock/key> <combination>#0 - set a lock or key to use a specific numeric combination
	#3locksmith set [<parent>] <lock/key> random#0 - set a lock or key to use a random numeric combination
	#3locksmith pair [<parent>] <lock> <key>#0 - pairs a lock and key to the same numeric combination";

    [PlayerCommand("Locksmith", "locksmith")]
    [DelayBlock("general", "You must first stop {0} before you can do that.")]
    [CommandPermission(PermissionLevel.NPC)]
    [RequiredCharacterState(CharacterState.Able)]
    [NoHideCommand]
    [NoCombatCommand]
    [NoMovementCommand]
    [HelpInfo("locksmith", LocksmithHelp,
        AutoHelp.HelpArgOrNoArg)]
    protected static void Locksmith(ICharacter actor, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());

        if (!actor.IsAdministrator() && !actor.Body.HeldOrWieldedItems.Any(x => x.IsItemType<ILocksmithingTool>()))
        {
            actor.Send("You must be holding a set of locksmithing tools to do any locksmithing action.");
            return;
        }

        switch (ss.PopSpeech().ToLowerInvariant())
        {
            case "set":
                LockSmithSet(actor, ss);
                break;
            case "pair":
                LockSmithPair(actor, ss);
                break;
            case "lock":
                LockSmithLock(actor, ss);
                break;
            case "unlock":
                LockSmithUnlock(actor, ss);
                break;
            case "inspect":
                LockSmithInspect(actor, ss);
                break;
            default:
                actor.Send(LocksmithHelp.SubstituteANSIColour());
                return;
        }
    }

    [PlayerCommand("Connect", "connect")]
    [DelayBlock("general", "You must first stop {0} before you can do that.")]
    [RequiredCharacterState(CharacterState.Able)]
    [HelpInfo("connect", @"The #3connect#0 command joins two compatible connectable items. The second item may be an external implant on a character; name the character and, when necessary, the implant. You can attach a parenthesised emote.

The syntax is:

	#3connect <item> <item> [(<emote>)]#0
	#3connect <item> <character> [<external implant>] [(<emote>)]#0", AutoHelp.HelpArgOrNoArg)]
    protected static void Connect(ICharacter? actor, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());
        if (ss.IsFinished)
        {
            actor.Send("What is it that you want to connect?");
            return;
        }

        IGameItem target1 = actor.TargetItem(ss.PopSpeech());
        if (target1 == null)
        {
            actor.Send("You do not see anything like that to connect.");
            return;
        }

        List<IConnectable> target1Connectables = target1.GetItemTypes<IConnectable>().ToList();
        if (!target1Connectables.Any())
        {
            actor.Send($"{target1.HowSeen(actor, true)} is not something that can be connected to other things.");
            return;
        }

        if (ss.IsFinished)
        {
            actor.Send($"What is it that you want to connect {target1.HowSeen(actor)} to?");
            return;
        }

        ICharacter targetActor = null;
        IGameItem target2 = actor.TargetItem(ss.PopSpeech());
        if (target2 == null)
        {
            targetActor = actor.TargetActor(ss.Last);
            if (targetActor != null)
            {
				if (!actor.ColocatedWith(targetActor))
				{
					actor.Send($"{targetActor.HowSeen(actor, true)} is too far away for you to connect anything to.");
					return;
				}

                target2 = ss.IsFinished
                    ? targetActor.Body.Implants.FirstOrDefault(x => x.External && x.Parent.IsItemType<IConnectable>())
                                 ?.Parent
                    : targetActor.Body.Implants.Where(x => x.External && x.Parent.IsItemType<IConnectable>())
                                 .Select(x => x.Parent).GetFromItemListByKeyword(ss.PopSpeech(), actor);
            }

            if (target2 == null)
            {
                actor.Send($"You do not see anything like that to connect {target1.HowSeen(actor)} to.");
                return;
            }
        }

        if (target2 == target1)
        {
            actor.Send($"You cannot connect {target1.HowSeen(actor)} to itself.");
            return;
        }

        List<IConnectable> target2Connectables = target2.GetItemTypes<IConnectable>().ToList();
        if (!target2Connectables.Any())
        {
            actor.Send($"{target2.HowSeen(actor, true)} is not something that can be connected to other things.");
            return;
        }

        (bool truth, string error) = actor.CanManipulateItem(target1);
        if (!truth)
        {
            actor.OutputHandler.Send(error);
            return;
        }

        (truth, error) = actor.CanManipulateItem(target2);
        if (!truth)
        {
            actor.OutputHandler.Send(error);
            return;
        }

        string emoteText = ss.PopParentheses();
        PlayerEmote emote = null;
        if (!string.IsNullOrEmpty(emoteText))
        {
            emote = new PlayerEmote(emoteText, actor);
            if (!emote.Valid)
            {
                actor.Send(emote.ErrorMessage);
                return;
            }
        }

        foreach (IConnectable connectable1 in target1Connectables)
        {
            foreach (IConnectable connectable2 in target2Connectables)
            {
                if (connectable1.CanConnect(actor, connectable2))
                {
                    actor.Body.Connect(connectable1, connectable2, null, targetActor, emote);
                    return;
                }
            }
        }

        actor.OutputHandler.Send(target1Connectables.Count == 1 && target2Connectables.Count == 1
            ? target1Connectables[0].WhyCannotConnect(actor, target2Connectables[0])
            : $"{target1.HowSeen(actor, true)} and {target2.HowSeen(actor)} cannot be connected because they have no free, compatible connections.");
    }

    [PlayerCommand("Disconnect", "disconnect")]
    [DelayBlock("general", "You must first stop {0} before you can do that.")]
    [RequiredCharacterState(CharacterState.Able)]
    [HelpInfo("disconnect", @"The #3disconnect#0 command separates two connected compatible items. The second item may be an external implant on a character; name the character and, when necessary, the implant. You can attach a parenthesised emote.

The syntax is:

	#3disconnect <item> <item> [(<emote>)]#0
	#3disconnect <item> <character> [<external implant>] [(<emote>)]#0", AutoHelp.HelpArgOrNoArg)]
    protected static void Disconnect(ICharacter actor, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());
        if (ss.IsFinished)
        {
            actor.Send("What is it that you want to disconnect?");
            return;
        }

        IGameItem target1 = actor.TargetItem(ss.PopSafe());
        if (target1 == null)
        {
            actor.Send("You do not see anything like that to disconnect.");
            return;
        }

        IConnectable target1AsConnectable = target1.GetItemType<IConnectable>();
        if (target1AsConnectable == null)
        {
            actor.Send($"{target1.HowSeen(actor, true)} is not something that can be disconnected from other things.");
            return;
        }

        if (ss.IsFinished)
        {
            actor.Send($"What is it that you want to disconnect {target1.HowSeen(actor)} from?");
            return;
        }

        ICharacter targetActor = null;
        IGameItem target2 = actor.TargetItem(ss.PopSafe());
        if (target2 == null)
        {
            targetActor = actor.TargetActor(ss.Last);
            if (targetActor != null)
            {
				if (!actor.ColocatedWith(targetActor))
				{
					actor.Send($"{targetActor.HowSeen(actor, true)} is too far away for you to disconnect anything from.");
					return;
				}

                target2 = ss.IsFinished
                    ? targetActor.Body.Implants.FirstOrDefault(x => x.External && x.Parent.IsItemType<IConnectable>())
                                 ?.Parent
                    : targetActor.Body.Implants.Where(x => x.External && x.Parent.IsItemType<IConnectable>())
                                 .Select(x => x.Parent).GetFromItemListByKeyword(ss.PopSpeech(), actor);
            }

            if (target2 == null)
            {
                actor.Send($"You do not see anything like that to disconnect {target1.HowSeen(actor)} from.");
                return;
            }
        }

        if (target2 == target1)
        {
            actor.Send($"You cannot disconnect {target1.HowSeen(actor)} from itself.");
            return;
        }

        IConnectable target2AsConnectable = target2.GetItemType<IConnectable>();
        if (target2AsConnectable == null)
        {
            actor.Send(
                $"{target2.HowSeen(actor, true)} is not something that can be disconnected from other things.");
            return;
        }

        (bool truth, string error) = actor.CanManipulateItem(target1);
        if (!truth)
        {
            actor.OutputHandler.Send(error);
            return;
        }

        (truth, error) = actor.CanManipulateItem(target2);
        if (!truth)
        {
            actor.OutputHandler.Send(error);
            return;
        }

        string emoteText = ss.PopParentheses();
        PlayerEmote emote = null;
        if (!string.IsNullOrEmpty(emoteText))
        {
            emote = new PlayerEmote(emoteText, actor);
            if (!emote.Valid)
            {
                actor.Send(emote.ErrorMessage);
                return;
            }
        }

        actor.Body.Disconnect(target1AsConnectable, target2AsConnectable, null, targetActor, emote);
    }

    [PlayerCommand("Select", "select")]
    [RequiredCharacterState(CharacterState.Able)]
    [HelpInfo("select", @"The #3select#0 command chooses an option on a selectable item in your possession or nearby. If there is more than one selectable item, name the item first. You can attach a parenthesised emote.

The syntax is:

	#3select <option> [(<emote>)]#0
	#3select <item|exit direction> <option> [(<emote>)]#0", AutoHelp.HelpArgOrNoArg)]
    protected static void Select(ICharacter actor, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());

        if (ss.IsFinished)
        {
            actor.Send("What option do you want to select, or what thing do you want to select an option from?");
            return;
        }

        PlayerEmote emote = null;
        string argumentText = "";
        Match regexResult = ArgumentsAndEmoteRegex.Match(ss.SafeRemainingArgument ?? "");
        if (regexResult.Success)
        {
            emote = new PlayerEmote(regexResult.Groups["emote"].Value, actor);
            if (!emote.Valid)
            {
                actor.Send(emote.ErrorMessage);
                return;
            }

            argumentText = regexResult.Groups["arguments"].Value;
        }

        StringStack argSS = new(argumentText);
        argSS.PopSpeechAll();

        IEnumerable<ISelectable> selectables;
        ISelectable selectable;
        if (argSS.Memory.Count() > 1)
        {
            var targetText = argSS.Memory.ElementAt(0);
            IGameItem selectableItem = actor.TargetItem(targetText);
            if (selectableItem?.GetItemType<ISelectable>() is null)
            {
	            selectableItem = actor.ContextualItems.WhereNotNull(x => x.GetItemType<ISelectable>())
	                .GetFromItemListByKeyword(targetText, actor);
            }
            if (selectableItem == null)
            {
                actor.Send("You do not see anything by that keyword that you can select things with.");
                return;
            }

            selectable = selectableItem.GetItemType<ISelectable>();
            selectables = new List<ISelectable> { selectable };
            argumentText = argumentText.RemoveFirstWord();
        }
        else
        {
            selectables = actor.ContextualItems.SelectNotNull(x => x.GetItemType<ISelectable>()).ToList();
            selectable = selectables.FirstOrDefault();
        }

        if (selectable == null)
        {
            actor.Send("There is nothing in your location or in your possession that has options to be selected.");
            return;
        }

        (bool truth, string error) = actor.CanManipulateItem(selectable.Parent);
        if (!truth)
        {
            actor.OutputHandler.Send(error);
            return;
        }

        if (!selectable.CanSelect(actor, argumentText) && selectables.Count() > 1)
        {
            foreach (ISelectable item in selectables)
            {
                if (item.CanSelect(actor, argumentText))
                {
                    item.Select(actor, argumentText, emote);
                    return;
                }
            }
        }

        selectable.Select(actor, argumentText, emote);
    }

	[PlayerCommand("Arm", "arm")]
	[RequiredCharacterState(CharacterState.Able)]
	[HelpInfo("arm", @"The #3arm#0 command re-arms a known trap on an item or arms an explosive trigger. You must be able to manipulate the item. Countdown triggers accept a duration, clock triggers accept an exact in-game date and time, and signal triggers need no additional argument.

The syntax is:

	#3arm <item> [<duration|in-game datetime>] [(<emote>)]#0", AutoHelp.HelpArgOrNoArg)]
	protected static void Arm(ICharacter actor, string command)
	{
		var ss = new StringStack(command.RemoveFirstWord());
		if (ss.IsFinished)
		{
			actor.Send("What explosive item do you want to arm?");
			return;
		}

		var target = actor.TargetItem(ss.PopSpeech());
		if (target is null)
		{
			actor.Send("You do not see any such explosive item to arm.");
			return;
		}

		var (truth, error) = actor.CanManipulateItem(target);
		if (!truth)
		{
			actor.Send(error);
			return;
		}

		var trap = target.EffectsOfType<TrapEffect>().FirstOrDefault(x => x.IsKnownBy(actor));
		if (trap is not null)
		{
			if (trap.State is not (TrapState.Unarmed or TrapState.Disarmed))
			{
				actor.Send("Only an unarmed or disarmed trap can be armed this way.");
				return;
			}

			if (!trap.Arm())
			{
				actor.Send("That trap cannot be armed in its current state.");
				return;
			}

			actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ arm|arms a trap on $0.", actor, target)));
			return;
		}

		var trigger = target.GetItemType<IArmableExplosiveTrigger>();
		if (trigger is null)
		{
			actor.Send($"{target.HowSeen(actor, true)} does not have an armable explosive trigger.");
			return;
		}

		var match = ArgumentsAndEmoteRegex.Match(ss.SafeRemainingArgument ?? string.Empty);
		var argument = match.Success ? match.Groups["arguments"].Value.Trim() : ss.SafeRemainingArgument;
		PlayerEmote? emote = null;
		if (match.Success && match.Groups["emote"].Success)
		{
			emote = new PlayerEmote(match.Groups["emote"].Value, actor);
			if (!emote.Valid)
			{
				actor.Send(emote.ErrorMessage);
				return;
			}
		}

		if (!trigger.CanArm(actor, argument))
		{
			actor.Send(trigger.WhyCannotArm(actor, argument));
			return;
		}

		trigger.Arm(actor, argument, emote);
	}

	[PlayerCommand("Disarm", "disarm")]
	[RequiredCharacterState(CharacterState.Able)]
	[HelpInfo("disarm", @"The #3disarm#0 command stops an armed explosive trigger when its design permits disarming.

The syntax is:

	#3disarm <item> [(<emote>)]#0", AutoHelp.HelpArgOrNoArg)]
	protected static void Disarm(ICharacter actor, string command)
	{
		var ss = new StringStack(command.RemoveFirstWord());
		if (ss.IsFinished)
		{
			actor.Send("What explosive item do you want to disarm?");
			return;
		}

		var target = actor.TargetItem(ss.PopSpeech());
		if (target is null)
		{
			actor.Send("You do not see any such explosive item to disarm.");
			return;
		}

		var trap = target.EffectsOfType<TrapEffect>().FirstOrDefault();
		if (trap is not null)
		{
			actor.Send("Use trap disarm <item> to identify and safely disarm a trap.");
			return;
		}

		var trigger = target.GetItemType<IArmableExplosiveTrigger>();
		if (trigger is null)
		{
			actor.Send($"{target.HowSeen(actor, true)} does not have an armable explosive trigger.");
			return;
		}

		var (truth, error) = actor.CanManipulateItem(target);
		if (!truth)
		{
			actor.Send(error);
			return;
		}

		PlayerEmote? emote = null;
		var emoteText = ss.PopParentheses();
		if (!string.IsNullOrWhiteSpace(emoteText))
		{
			emote = new PlayerEmote(emoteText, actor);
			if (!emote.Valid)
			{
				actor.Send(emote.ErrorMessage);
				return;
			}
		}

		if (!ss.IsFinished)
		{
			actor.Send("The disarm command takes only an item and an optional parenthesised emote.");
			return;
		}

		if (!trigger.CanDisarm(actor))
		{
			actor.Send(trigger.WhyCannotDisarm(actor));
			return;
		}

		trigger.Disarm(actor, emote);
	}

	[PlayerCommand("PullPin", "pullpin", "pinpull")]
	[RequiredCharacterState(CharacterState.Able)]
	[HelpInfo("pullpin", @"The #3pullpin#0 command irreversibly starts the countdown on a pin-pull explosive trigger.

The syntax is:

	#3pullpin <item> [(<emote>)]#0", AutoHelp.HelpArgOrNoArg)]
	protected static void PullPin(ICharacter actor, string command)
	{
		var ss = new StringStack(command.RemoveFirstWord());
		if (ss.IsFinished)
		{
			actor.Send("What explosive item do you want to pull the pin from?");
			return;
		}

		var target = actor.TargetItem(ss.PopSpeech());
		if (target is null)
		{
			actor.Send("You do not see any such explosive item here.");
			return;
		}

		var trigger = target.GetItemType<IPinPullExplosiveTrigger>();
		if (trigger is null)
		{
			actor.Send($"{target.HowSeen(actor, true)} does not have a pin-pull explosive trigger.");
			return;
		}

		var (truth, error) = actor.CanManipulateItem(target);
		if (!truth)
		{
			actor.Send(error);
			return;
		}

		PlayerEmote? emote = null;
		var emoteText = ss.PopParentheses();
		if (!string.IsNullOrWhiteSpace(emoteText))
		{
			emote = new PlayerEmote(emoteText, actor);
			if (!emote.Valid)
			{
				actor.Send(emote.ErrorMessage);
				return;
			}
		}

		if (!ss.IsFinished)
		{
			actor.Send("The pullpin command takes only an item and an optional parenthesised emote.");
			return;
		}

		if (!trigger.CanPullPin(actor))
		{
			actor.Send(trigger.WhyCannotPullPin(actor));
			return;
		}

		trigger.PullPin(actor, emote);
	}

    [PlayerCommand("Insert", "insert")]
    [RequiredCharacterState(CharacterState.Able)]
    [HelpInfo("insert", @"The #3insert#0 command places a held insertable item into a nearby compatible receptacle. If there is exactly one suitable nearby receptacle, you may omit it. You can attach a parenthesised emote.

The syntax is:

	#3insert <held item> [<receptacle>] [(<emote>)]#0", AutoHelp.HelpArgOrNoArg)]
    protected static void Insert(ICharacter actor, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());
        if (ss.IsFinished)
        {
            actor.Send("What is it that you want to insert?");
            return;
        }

        IGameItem target = actor.TargetHeldItem(ss.PopSpeech());
        if (target == null)
        {
            actor.Send("You aren't holding anything like that which you can insert.");
            return;
        }

        IGameItem insertable;
        if (ss.IsFinished)
        {
            insertable = actor.ContextualItems.FirstOrDefault(x => x.IsItemType<IInsertable>());
            if (insertable == null)
            {
                actor.Send("There is nothing nearby that you can insert {0} into.", target.HowSeen(actor));
                return;
            }
        }
        else
        {
            insertable = actor.TargetItem(ss.PopSpeech());
            if (insertable == null)
            {
                actor.Send("You do not see anything like that to insert {0} into.", target.HowSeen(actor));
                return;
            }

			if (!insertable.IsItemType<IInsertable>())
			{
				actor.Send("{0} is not the sort of thing that can have anything inserted into it.",
					insertable.HowSeen(actor, true));
				return;
			}
        }

        (bool truth, string error) = actor.CanManipulateItem(insertable);
        if (!truth)
        {
            actor.OutputHandler.Send(error);
            return;
        }

        PlayerEmote emote = null;
        string emoteText = ss.PopParentheses();
        if (!string.IsNullOrEmpty(emoteText))
        {
            emote = new PlayerEmote(emoteText, actor);
            if (!emote.Valid)
            {
                actor.Send(emote.ErrorMessage);
                return;
            }
        }

        insertable.GetItemType<IInsertable>().Insert(actor, target, emote);
    }

    [PlayerCommand("Switch", "switch")]
    [RequiredCharacterState(CharacterState.Able)]
    [HelpInfo("switch", @"The #3switch#0 command allows you to activate a switch or dial on an item to change it to a particular setting.

The syntax is as follows:

	#3switch <item|exit direction>#0 - see a list of possible switch options for an item
	#3switch <item|exit direction> <option>#0 - switch an item to the specified option (e.g. on, off, safe, etc.)", AutoHelp.HelpArgOrNoArg)]
    protected static void Switch(ICharacter actor, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());
        if (ss.IsFinished)
        {
            actor.Send("What is it that you want to switch?");
            return;
        }

        IGameItem target = actor.TargetItem(ss.PopSpeech());
        if (target == null)
        {
            actor.Send("You can't see anything like that which can be switched.");
            return;
        }

        List<ISwitchable> switchables = target
                          .GetItemTypes<ISwitchable>()
                          .Where(x => x.SwitchSettings.Any())
                          .ToList();
        if (!switchables.Any())
        {
            actor.Send($"{target.HowSeen(actor, true)} is not something that can be switched.");
            return;
        }

        (bool truth, string error) = actor.CanManipulateItem(target);
        if (!truth)
        {
            actor.OutputHandler.Send(error);
            return;
        }

        PlayerEmote emote = null;
        string emoteText = ss.PopParentheses();
        if (!string.IsNullOrEmpty(emoteText))
        {
            emote = new PlayerEmote(emoteText, actor);
            if (!emote.Valid)
            {
                actor.Send(emote.ErrorMessage);
                return;
            }
        }

        if (ss.IsFinished)
        {
            actor.Send(
                $"{target.HowSeen(actor, true)} has the following options for switch: {switchables.SelectMany(x => x.SwitchSettings.Select(y => y.ColourCommand())).Distinct().ListToString()}.");
            return;
        }

        string switchText = ss.PopSpeech();
        List<ISwitchable> canSwitchables = switchables.Where(x => x.CanSwitch(actor, switchText)).ToList();
        if (!canSwitchables.Any())
        {
			if (!switchables.SelectMany(x => x.SwitchSettings).Distinct().Any(x => x.EqualTo(switchText)))
			{
				actor.Send(
					$"{switchText.ColourCommand()} is not a valid switch option for {target.HowSeen(actor)}. The valid options are {switchables.SelectMany(x => x.SwitchSettings.Select(y => y.ColourCommand())).Distinct().ListToString()}.");
				return;
			}

            StringBuilder sb = new();
            foreach (ISwitchable switchable in switchables.Where(x => !canSwitchables.Contains(x)))
            {
                if (!switchable.SwitchSettings.Any(x => x.EqualTo(switchText)))
                {
                    continue;
                }

                sb.AppendLine(switchable.WhyCannotSwitch(actor, switchText));
            }

            actor.OutputHandler.Send(sb.ToString());
            return;
        }

        actor.OutputHandler.Handle(
            new MixedEmoteOutput(new Emote($"@ switch|switches $0 to '{ss.Last.ToLowerInvariant()}'", actor,
                target)).Append(emote));
        foreach (ISwitchable switchable in canSwitchables)
        {
            switchable.Switch(actor, switchText);
        }
    }

    #region Locksmithing Sub-commands

#nullable enable
    private static ILock? GetTargetLock(ICharacter actor, IGameItem target, string lockName)
    {
        if (target.IsItemType<ILockable>())
        {
            ILockable lockable = target.GetItemType<ILockable>();
            IGameItem? targetLockItem;
            if (!string.IsNullOrEmpty(lockName))
            {
                targetLockItem = lockable.Locks.Select(x => x.Parent).GetFromItemListByKeyword(lockName, actor);
                if (targetLockItem == null)
                {
                    actor.Send("You do not see any such lock on {0}.", target.HowSeen(actor));
                    return null;
                }

                return targetLockItem.GetItemType<ILock>();
            }

            if (target.IsItemType<ILock>())
            {
                return target.GetItemType<ILock>();
            }

            // Otherwise, return the only lock on the target
			targetLockItem = lockable.Locks.FirstOrDefault()?.Parent;
			ILock? theLock = targetLockItem?.GetItemType<ILock>();
			if (theLock is not null)
			{
				return theLock;
			}

			actor.OutputHandler.Send($"{target.HowSeen(actor, true)} does not have any locks on it.");
			return null;
        }

        if (target.IsItemType<ILock>())
        {
            return target.GetItemType<ILock>();
        }

        actor.Send("{0} has no locking mechanism.", target.HowSeen(actor, true));
        return null;
    }
#nullable restore

    private static void LockSmithSet(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which lock do you want to set the combination for?");
            return;
        }

        string targetName = ss.PopSpeech();
        IGameItem target = actor.TargetItem(targetName);
        if (target == null)
        {
            actor.Send("You do not see anything like that here.");
            return;
        }

        string patternName = ss.PopSpeech();
        string lockName = string.Empty;

        if (!patternName.Equals("random", StringComparison.InvariantCultureIgnoreCase)
            && !int.TryParse(patternName, out int newCombination))
        {
            lockName = patternName;
            patternName = ss.PopSpeech();
        }

        ILock targetLock = GetTargetLock(actor, target, lockName);
        if (targetLock == null)
        {
            return;
        }

        //Verify the lock is unlocked and that the container is open
        if (targetLock.IsLocked && !actor.IsAdministrator())
        {
            actor.Send("You cannot change the combination on a lock when it is locked.");
            return;
        }

        if (target.GetItemType<IOpenable>()?.IsOpen == false && !actor.IsAdministrator())
        {
            actor.Send("You must open {0} before changing locks on it.", target.HowSeen(actor));
            return;
        }

        if (patternName.Equals("random", StringComparison.InvariantCultureIgnoreCase))
        {
            newCombination = RandomUtilities.Random(0, 1000000);
        }
        else
        {
            if (!int.TryParse(patternName, out newCombination))
            {
                actor.Send("What combination do you want to set this lock to? Either specify {0} or a number.",
                    "random".Colour(Telnet.Yellow));
                return;
            }
        }

        (bool truth, string error) = actor.CanManipulateItem(targetLock.Parent);
        if (!truth)
        {
            actor.OutputHandler.Send(error);
            return;
        }

        TimeSpan timespan = TimeSpan.FromSeconds(30);

        void finalAction(IPerceivable perceivable)
        {
            if (!actor.CanSee(targetLock.Parent) || !actor.CanSee(target))
            {
                actor.Send("You stop tinkering as you seem to have lost the lock.");
                return;
            }

            if (!actor.IsAdministrator() && !actor.Body.HeldItems.Any(x => x.IsItemType<ILocksmithingTool>()))
            {
                actor.Send("You stop tinkering as you are not holding a set of locksmithing tools.");
                return;
            }

            //Sanity check that everything is still valid. States could have changed while we were tinkering
            if (targetLock.IsLocked && !actor.IsAdministrator())
            {
                actor.Send("You cannot change the combination on a lock when it is locked.");
                return;
            }

            if (target.GetItemType<IOpenable>()?.IsOpen == false && !actor.IsAdministrator())
            {
                actor.Send("You must open {0} before changing locks on it.", target.HowSeen(actor));
                return;
            }

            CheckOutcome finalOutcome = actor.Gameworld.GetCheck(CheckType.LocksmithingCheck)
                                    .Check(actor, Difficulty.Easy, targetLock.Parent);
            if (finalOutcome.IsPass() || actor.IsAdministrator())
            {
                targetLock.Pattern = newCombination;
                actor.Send($"You set the combination to {newCombination:N0}.");
            }
            else
            {
                actor.Send($"You fail to manipulate the lock into a new combination.");
            }

            actor.OutputHandler.Handle(new EmoteOutput(
                new Emote("@ finish|finishes working on the combination for $0.", actor, targetLock.Parent),
                flags: OutputFlags.SuppressObscured));
        }

        void intermediateAction(IPerceivable perceivable)
        {
            if (!actor.CanSee(targetLock.Parent) || !actor.CanSee(target))
            {
                actor.Send("You stop tinkering as you seem to have lost the lock.");
                actor.RemoveAllEffects(
                    x => x.IsEffectType<MultiStageBlockingDelayedAction>() && x.IsBlockingEffect("general"));
                return;
            }

            if (!actor.IsAdministrator() && !actor.Body.HeldItems.Any(x => x.IsItemType<ILocksmithingTool>()))
            {
                actor.Send("You stop tinkering as you are not holding a set of locksmithing tools.");
                return;
            }

            actor.OutputHandler.Handle(
                new EmoteOutput(new Emote("@ continue|continues to tinker with $0.", actor, targetLock.Parent),
                    flags: OutputFlags.SuppressObscured));
        }

        if (!actor.IsAdministrator())
        {
            actor.AddEffect(new MultiStageBlockingDelayedAction(actor, new Action<IPerceivable>[]
            {
                intermediateAction,
                intermediateAction,
                intermediateAction,
                finalAction
            }, "setting a combination for a lock", new[] { "general", "movement" }, 4, timespan), timespan);
            actor.OutputHandler.Handle(
                new EmoteOutput(new Emote("@ begin|begins to tinker with $0.", actor, targetLock.Parent),
                    flags: OutputFlags.SuppressObscured));
        }
        else
        {
            finalAction(actor);
        }
    }

    private static void LockSmithPair(ICharacter actor, StringStack ss)
    {
        if (ss.CountRemainingArguments() < 2)
        {
            actor.Send(StringUtilities.HMark + "Syntax: locksmith pair <lock> <key>");
            return;
        }

        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which lock do you want to pair?");
            return;
        }

        string targetName = ss.PopSpeech();

        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which key do you want to pair that lock with?");
            return;
        }

        string lockName = ss.PopSpeech();
        string keyName = string.Empty;

        if (ss.IsFinished)
        {
            //If we're out of arguments, then the last argument is treated as the key, not the lock, so shuffle
            //arguments around
            keyName = lockName;
            lockName = string.Empty;
        }
        else
        {
            keyName = ss.PopSpeech();
        }

        IGameItem target = actor.TargetItem(targetName);
        if (target == null)
        {
            actor.Send("You do not see anything like that here.");
            return;
        }

        ILock targetLock = GetTargetLock(actor, target, lockName);
        if (targetLock == null)
        {
            return;
        }

        (bool truth, string error) = actor.CanManipulateItem(targetLock.Parent);
        if (!truth)
        {
            actor.OutputHandler.Send(error);
            return;
        }

        //Verify the lock is unlocked and that the container is open
        if (targetLock.IsLocked && !actor.IsAdministrator())
        {
            actor.Send("You cannot pair a key to a lock that is currently locked.");
            return;
        }

        if (targetLock.Pattern == 0)
        {
            actor.Send("{0} has no combination set so cannot have a key paired to it.",
                targetLock.Parent.HowSeen(actor, true));
            return;
        }

        if (target.GetItemType<IOpenable>()?.IsOpen == false && !actor.IsAdministrator())
        {
            actor.Send("You must open {0} before pairing keys to locks on it.", target.HowSeen(actor));
            return;
        }

        IGameItem targetKeyItem = actor.TargetHeldItem(keyName);
        if (targetKeyItem == null)
        {
            actor.Send("You are not holding any such key.");
            return;
        }

        if (!targetKeyItem.IsItemType<IKey>() || targetKeyItem.IsItemType<IKeyring>())
        {
            actor.Send("{0} is not a key.", targetKeyItem.HowSeen(actor, true));
            return;
        }

        IKey targetKey = targetKeyItem.GetItemType<IKey>();

        if (targetKey.LockType == null)
        {
            actor.Send("{0} is not configured to work with any type of lock. Please report this build error to staff.",
                targetKeyItem.HowSeen(actor, true));
            return;
        }

        if (!targetKey.LockType.Equals(targetLock.LockType, StringComparison.InvariantCultureIgnoreCase))
        {
            actor.Send("{0} will not work with {1}. It is designed to work with {2} style locks.",
                targetKeyItem.HowSeen(actor, true), targetLock.Parent.HowSeen(actor),
                targetKey.LockType);
            return;
        }

        if (targetKey.Pattern == targetLock.Pattern)
        {
            actor.Send("{0} is already paired with {1}.", targetKeyItem.HowSeen(actor, true),
                targetLock.Parent.HowSeen(actor));
            return;
        }

        bool attemptingRekey = false;
        if (targetKey.Pattern != 0 && !actor.IsAdministrator())
        {
            //Attempting to re-pair a key that's already been paired is extremely hard and destroys the
            //key on failure.
            attemptingRekey = true;
            actor.Send("You are attempting to rekey {0}. This is a difficult process and may destroy the key...",
                targetKeyItem.HowSeen(actor));
        }

        TimeSpan timespan = TimeSpan.FromSeconds(30);

        void finalAction(IPerceivable perceivable)
        {
            if (!actor.Body.HeldItems.Contains(targetKeyItem))
            {
                actor.Send("You stop tinkering as you seem to have lost the key.");
                return;
            }

            if (!actor.CanSee(targetLock.Parent) || !actor.CanSee(target))
            {
                actor.Send("You stop tinkering as you seem to have lost the lock.");
                return;
            }

            if (!actor.IsAdministrator() && !actor.Body.HeldItems.Any(x => x.IsItemType<ILocksmithingTool>()))
            {
                actor.Send("You stop tinkering as you are not holding a set of locksmithing tools.");
                return;
            }

            //Sanity check that everything is still valid. States could have changed while we were tinkering
            if (targetLock.IsLocked && !actor.IsAdministrator())
            {
                actor.Send("You cannot pair a key to a lock that is currently locked.");
                return;
            }

            if (targetLock.Pattern == 0)
            {
                actor.Send("{0} has no combination set so cannot have a key paired to it.",
                    targetLock.Parent.HowSeen(actor, true));
                return;
            }

            if (target.GetItemType<IOpenable>()?.IsOpen == false && !actor.IsAdministrator())
            {
                actor.Send("You must open {0} before pairing keys to locks on it.", target.HowSeen(actor));
                return;
            }

            actor.OutputHandler.Handle(
                new EmoteOutput(
                    new Emote("@ finish|finishes trying to pair $0 with $1.", actor, targetLock.Parent, targetKeyItem),
                    flags: OutputFlags.SuppressObscured));

            CheckOutcome checkOutcome = actor.Gameworld.GetCheck(CheckType.LocksmithingCheck)
                                    .Check(actor, attemptingRekey ? Difficulty.VeryHard : Difficulty.Easy,
                                        targetLock.Parent);

            if (checkOutcome.IsPass() || actor.IsAdministrator())
            {
                targetKey.Pattern = targetLock.Pattern;
                actor.Send("You pair {0} and {1} together, both now sharing pattern {2:N0}.",
                    targetLock.Parent.HowSeen(actor), targetKeyItem.HowSeen(actor), targetLock.Pattern);
            }
            else
            {
                if (attemptingRekey && checkOutcome.FailureDegrees() > 1)
                {
                    actor.Send("You fail to pair {0} and {1} together and ruin the key in the process.",
                        targetLock.Parent.HowSeen(actor), targetKeyItem.HowSeen(actor));
                    targetKeyItem.Die();
                }
                else
                {
                    actor.Send("You fail to pair {0} and {1} together but the key is still usable.",
                        targetLock.Parent.HowSeen(actor), targetKeyItem.HowSeen(actor));
                }
            }
        }

        void intermediateAction(IPerceivable perceivable)
        {
            if (!actor.Body.HeldItems.Contains(targetKeyItem))
            {
                actor.Send("You stop tinkering as you seem to have lost the key.");
                actor.RemoveAllEffects(
                    x => x.IsEffectType<MultiStageBlockingDelayedAction>() && x.IsBlockingEffect("general"));
                return;
            }

            if (!actor.CanSee(targetLock.Parent) || !actor.CanSee(target))
            {
                actor.Send("You stop tinkering as you seem to have lost the lock.");
                actor.RemoveAllEffects(
                    x => x.IsEffectType<MultiStageBlockingDelayedAction>() && x.IsBlockingEffect("general"));
                return;
            }

            if (!actor.IsAdministrator() && !actor.Body.HeldItems.Any(x => x.IsItemType<ILocksmithingTool>()))
            {
                actor.Send("You stop tinkering as you are not holding a set of locksmithing tools.");
                actor.RemoveAllEffects(
                    x => x.IsEffectType<MultiStageBlockingDelayedAction>() && x.IsBlockingEffect("general"));
                return;
            }

            actor.OutputHandler.Handle(
                new EmoteOutput(
                    new Emote("@ continue|continues to tinker with $0 and $1.", actor, targetLock.Parent,
                        targetKeyItem),
                    flags: OutputFlags.SuppressObscured));
        }

        if (!actor.IsAdministrator())
        {
            actor.AddEffect(new MultiStageBlockingDelayedAction(actor, new Action<IPerceivable>[]
            {
                intermediateAction,
                intermediateAction,
                intermediateAction,
                finalAction
            }, "pairing a lock and key", new[] { "general", "movement" }, 4, timespan), timespan);
            actor.OutputHandler.Handle(
                new EmoteOutput(
                    new Emote("@ begin|begins to tinker with $0 and $1.", actor, targetLock.Parent, targetKeyItem),
                    flags: OutputFlags.SuppressObscured));
        }
        else
        {
            finalAction(actor);
        }
    }

    private static void LockSmithUnlock(ICharacter actor, StringStack ss)
    {
        if (ss.CountRemainingArguments() < 1)
        {
            actor.Send(StringUtilities.HMark + "Syntax: locksmith unlock <lock>");
            return;
        }

        string targetName = ss.PopSpeech();
        string lockName = ss.IsFinished ? string.Empty : ss.PopSpeech();

        IGameItem target = actor.TargetItem(targetName);
        if (target == null)
        {
            actor.Send("You do not see anything like that here.");
            return;
        }

        ILock targetLock = GetTargetLock(actor, target, lockName);
        if (targetLock == null)
        {
            return;
        }

        (bool truth, string error) = actor.CanManipulateItem(targetLock.Parent);
        if (!truth)
        {
            actor.OutputHandler.Send(error);
            return;
        }

        if (!targetLock.IsLocked)
        {
            actor.Send("{0} is not locked.", targetLock.Parent.HowSeen(actor, true));
            return;
        }

        ILocksmithingTool lockTool = actor.Body.HeldItems.SelectNotNull(x => x.GetItemType<ILocksmithingTool>()).FirstOrDefault();
        TimeSpan timespan = TimeSpan.FromSeconds(45);

        void finalAction(IPerceivable perceivable)
        {
            if (!actor.CanSee(targetLock.Parent) || !actor.CanSee(target))
            {
                actor.Send("You stop tinkering as you seem to have lost the lock.");
                return;
            }

            if (!actor.IsAdministrator() && !actor.Body.HeldItems.Contains(lockTool?.Parent))
            {
                actor.Send("You stop tinkering as you are not holding a set of locksmithing tools.");
                return;
            }

            if (!targetLock.IsLocked)
            {
                actor.Send("{0} is not locked.", targetLock.Parent.HowSeen(actor, true));
                return;
            }

            CheckOutcome outcome = actor.Gameworld.GetCheck(CheckType.LocksmithingCheck)
                               .Check(actor, targetLock.PickDifficulty.StageDown(lockTool?.DifficultyAdjustment ?? 0),
                                   targetLock.Parent, customParameters: [(CheckEvaluationContext.FlatBonusParameterName, lockTool?.CheckBonus ?? 0.0)]);
            if (outcome.IsPass() || actor.IsAdministrator())
            {
                actor.OutputHandler.Handle(
                    new EmoteOutput(
                        new Emote("@ finish|finishes unlocking $0 with $1.", actor, targetLock.Parent,
                            lockTool?.Parent), flags: OutputFlags.SuppressObscured));
                targetLock.SetLocked(false, true);
            }
            else if (outcome.Outcome == Outcome.MajorFail && (lockTool?.Breakable ?? false))
            {
                actor.OutputHandler.Handle(
                    new EmoteOutput(
                        new Emote("@ fail|fails to unlock $0, and break|breaks $1 in the process.", actor,
                            targetLock.Parent, lockTool?.Parent), flags: OutputFlags.SuppressObscured));
                lockTool?.Parent.Die();
            }
            else
			{
				actor.OutputHandler.Handle(
					new EmoteOutput(
						new Emote("@ fail|fails to unlock $0 with $1.", actor, targetLock.Parent,
							lockTool?.Parent), flags: OutputFlags.SuppressObscured));
            }
        }

        void intermediateAction(IPerceivable perceivable)
        {
            if (!actor.CanSee(targetLock.Parent) || !actor.CanSee(target))
            {
                actor.Send("You stop tinkering as you seem to have lost the lock.");
                actor.RemoveAllEffects(
                    x => x.IsEffectType<MultiStageBlockingDelayedAction>() && x.IsBlockingEffect("general"));
                return;
            }

            if (!actor.IsAdministrator() && !actor.Body.HeldItems.Contains(lockTool?.Parent))
            {
                actor.Send("You stop tinkering as you are not holding a set of locksmithing tools.");
                actor.RemoveAllEffects(
                    x => x.IsEffectType<MultiStageBlockingDelayedAction>() && x.IsBlockingEffect("general"));
                return;
            }

            if (!targetLock.IsLocked)
            {
                actor.Send("{0} is not locked.", targetLock.Parent.HowSeen(actor, true));
                actor.RemoveAllEffects(
                    x => x.IsEffectType<MultiStageBlockingDelayedAction>() && x.IsBlockingEffect("general"));
                return;
            }

            actor.OutputHandler.Handle(
                new EmoteOutput(new Emote("@ continue|continues to unlock $0.", actor, targetLock.Parent),
                    flags: OutputFlags.SuppressObscured));
        }

        if (!actor.IsAdministrator())
        {
            actor.AddEffect(new MultiStageBlockingDelayedAction(actor, new Action<IPerceivable>[]
            {
                intermediateAction,
                intermediateAction,
                finalAction
            }, "picking a lock", new[] { "general", "movement" }, 3, timespan), timespan);
            actor.OutputHandler.Handle(
                new EmoteOutput(
                    new Emote("@ begin|begins to unlock $0 with $1.", actor, targetLock.Parent,
                        lockTool?.Parent), flags: OutputFlags.SuppressObscured));
        }
        else
        {
            finalAction(actor);
        }
    }

    private static void LockSmithLock(ICharacter actor, StringStack ss)
    {
        if (ss.CountRemainingArguments() < 1)
        {
            actor.Send(StringUtilities.HMark + "Syntax: locksmith lock <lock>");
            return;
        }

        string targetName = ss.PopSpeech();
        string lockName = ss.IsFinished ? string.Empty : ss.PopSpeech();

        IGameItem target = actor.TargetItem(targetName);
        if (target == null)
        {
            actor.Send("You do not see anything like that here.");
            return;
        }

        ILock targetLock = GetTargetLock(actor, target, lockName);
        if (targetLock == null)
        {
            return;
        }

        (bool truth, string error) = actor.CanManipulateItem(targetLock.Parent);
        if (!truth)
        {
            actor.OutputHandler.Send(error);
            return;
        }

        if (targetLock.IsLocked)
        {
            actor.Send("{0} is already locked.", targetLock.Parent.HowSeen(actor, true));
            return;
        }

        ILocksmithingTool lockTool = actor.Body.HeldItems.SelectNotNull(x => x.GetItemType<ILocksmithingTool>()).FirstOrDefault();
        TimeSpan timespan = TimeSpan.FromSeconds(30);

        void finalAction(IPerceivable perceivable)
        {
            if (!actor.CanSee(targetLock.Parent) || !actor.CanSee(target))
            {
                actor.Send("You stop tinkering as you seem to have lost the lock.");
                return;
            }

            if (!actor.IsAdministrator() && !actor.Body.HeldItems.Contains(lockTool?.Parent))
            {
                actor.Send("You stop tinkering as you are not holding a set of locksmithing tools.");
                return;
            }

            if (targetLock.IsLocked)
            {
                actor.Send("{0} is already locked.", targetLock.Parent.HowSeen(actor, true));
                return;
            }

            CheckOutcome outcome = actor.Gameworld.GetCheck(CheckType.LocksmithingCheck)
                               .Check(actor, targetLock.PickDifficulty.StageDown(lockTool?.DifficultyAdjustment ?? 0),
                                   targetLock.Parent, customParameters: [(CheckEvaluationContext.FlatBonusParameterName, lockTool?.CheckBonus ?? 0.0)]);

            if (outcome.IsPass() || actor.IsAdministrator())
            {
                actor.OutputHandler.Handle(
                    new EmoteOutput(
                        new Emote("@ finish|finishes locking $0 with $1.", actor, targetLock.Parent,
                            lockTool?.Parent), flags: OutputFlags.SuppressObscured));
                targetLock.SetLocked(true, true);
            }
            else if (outcome.Outcome == Outcome.MajorFail && (lockTool?.Breakable ?? false))
            {
                actor.OutputHandler.Handle(
                    new EmoteOutput(
                        new Emote("@ fail|fails to lock $0, and break|breaks $1 in the process.", actor,
                            targetLock.Parent, lockTool?.Parent), flags: OutputFlags.SuppressObscured));
                lockTool?.Parent.Die();
            }
            else
            {
                actor.OutputHandler.Handle(
                    new EmoteOutput(
                        new Emote("@ fail|fails to lock $0 with $1.", actor, targetLock.Parent,
                            lockTool?.Parent), flags: OutputFlags.SuppressObscured));
            }
        }

        void intermediateAction(IPerceivable perceivable)
        {
            if (!actor.CanSee(targetLock.Parent) || !actor.CanSee(target))
            {
                actor.Send("You stop tinkering as you seem to have lost the lock.");
                actor.RemoveAllEffects(
                    x => x.IsEffectType<MultiStageBlockingDelayedAction>() && x.IsBlockingEffect("general"));
                return;
            }

            if (!actor.IsAdministrator() && !actor.Body.HeldItems.Contains(lockTool?.Parent))
            {
                actor.Send("You stop tinkering as you are not holding a set of locksmithing tools.");
                actor.RemoveAllEffects(
                    x => x.IsEffectType<MultiStageBlockingDelayedAction>() && x.IsBlockingEffect("general"));
                return;
            }

            if (targetLock.IsLocked)
            {
                actor.Send("{0} is already locked.", targetLock.Parent.HowSeen(actor, true));
                actor.RemoveAllEffects(
                    x => x.IsEffectType<MultiStageBlockingDelayedAction>() && x.IsBlockingEffect("general"));
                return;
            }

			actor.OutputHandler.Handle(
				new EmoteOutput(
					new Emote("@ continue|continues to lock $0.", actor, targetLock.Parent),
					flags: OutputFlags.SuppressObscured));
        }

        if (!actor.IsAdministrator())
        {
            actor.AddEffect(new MultiStageBlockingDelayedAction(actor, new Action<IPerceivable>[]
            {
                intermediateAction,
                intermediateAction,
                finalAction
			}, "picking a lock", new[] { "general", "movement" }, 3, timespan), timespan);
            actor.OutputHandler.Handle(
                new EmoteOutput(
                    new Emote("@ begin|begins to lock $0 with $1.", actor, targetLock.Parent,
                        lockTool?.Parent), flags: OutputFlags.SuppressObscured));
        }
        else
        {
            finalAction(actor);
        }
    }

    private static void LockSmithInspect(ICharacter actor, StringStack ss)
    {
        if (ss.CountRemainingArguments() < 1)
        {
            actor.Send(StringUtilities.HMark + "Syntax: locksmith inspect <lock or key>");
            return;
        }

        string targetName = ss.PopSpeech();
        string lockName = ss.IsFinished ? string.Empty : ss.PopSpeech();

        IGameItem target = actor.TargetItem(targetName);

        if (target == null)
        {
            actor.Send("You do not see anything like that here.");
            return;
        }

        if (target.IsItemType<IKeyring>())
        {
            actor.OutputHandler.Send($"You cannot use this command with keyrings.");
            return;
        }

        ILock targetLock;
        if (!target.IsItemType<IKey>())
        {
            //Item isn't a key, so assume it's a lock and try to find it
            targetLock = GetTargetLock(actor, target, lockName);

            if (targetLock == null)
            {
                return;
            }

            target = targetLock.Parent;
        }

        (bool truth, string error) = actor.CanManipulateItem(target);
        if (!truth)
        {
            actor.OutputHandler.Send(error);
            return;
        }

        ILocksmithingTool lockTool = actor.Body.HeldItems.SelectNotNull(x => x.GetItemType<ILocksmithingTool>()).FirstOrDefault();
        TimeSpan timespan = TimeSpan.FromSeconds(20);

        void finalAction(IPerceivable perceivable)
        {
            if (!actor.CanSee(target))
            {
                actor.Send("You stop inspecting as you seem to have lost track of what you were inspecting.");
                return;
            }

            if (!actor.IsAdministrator() && !actor.Body.HeldItems.Contains(lockTool?.Parent))
            {
                actor.Send("You stop inspecting as you are not holding a set of locksmithing tools.");
                return;
            }

            //generate output here
            string output = string.Empty;
            if (target.IsItemType<IKey>())
            {
                output = target.GetItemType<IKey>().Inspect(actor, output);
                actor.Send(output);
            }
            else if (target.IsItemType<ILock>())
            {
                output = target.GetItemType<ILock>().Inspect(actor, output);
                actor.Send(output);
            }
            else
            {
                throw new ApplicationException("LockSmithInspect() - unexpected target.");
            }
        }

        void intermediateAction(IPerceivable perceivable)
        {
            if (!actor.CanSee(target))
            {
                actor.Send("You stop inspecting as you seem to have lost track of what you were inspecting.");
                actor.RemoveAllEffects(
                    x => x.IsEffectType<MultiStageBlockingDelayedAction>() && x.IsBlockingEffect("general"));
                return;
            }

            if (!actor.IsAdministrator() && !actor.Body.HeldItems.Contains(lockTool?.Parent))
            {
                actor.Send("You stop inspecting as you are not holding a set of locksmithing tools.");
                actor.RemoveAllEffects(
                    x => x.IsEffectType<MultiStageBlockingDelayedAction>() && x.IsBlockingEffect("general"));
                return;
            }

            actor.OutputHandler.Handle(
                new EmoteOutput(
                    new Emote("@ continue|continues to inspect $0.", actor, target),
                    flags: OutputFlags.SuppressObscured));
        }

        if (!actor.IsAdministrator())
        {
            actor.AddEffect(new MultiStageBlockingDelayedAction(actor, new Action<IPerceivable>[]
            {
                intermediateAction,
                intermediateAction,
                finalAction
            }, "inspecting a lock", new[] { "general", "movement" }, 3, timespan), timespan);
            actor.OutputHandler.Handle(
                new EmoteOutput(
                    new Emote("@ begin|begins to inspect $0.", actor, target),
                    flags: OutputFlags.SuppressObscured));
        }
        else
        {
            finalAction(actor);
        }
    }

    #endregion

    [PlayerCommand("Sharpen", "sharpen")]
    [HelpInfo("sharpen", @"The #3sharpen#0 command sharpens a held item using a visible sharpening tool that you can manipulate.

The syntax is:

	#3sharpen <held item> <sharpener>#0", AutoHelp.HelpArgOrNoArg)]
    protected static void Sharpen(ICharacter actor, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());
        if (ss.IsFinished || ss.Peek().EqualTo("help") || ss.Peek().EqualTo("?"))
        {
            actor.Send(
                $"The syntax for the sharpen command is {"sharpen <thing to be sharpened> <thing doing the sharpening>".Colour(Telnet.Yellow)}.");
            return;
        }

        IGameItem target = actor.TargetHeldItem(ss.PopSpeech());
        if (target == null)
        {
            actor.Send("You don't see anything like that to sharpen.");
            return;
        }

        if (ss.IsFinished)
        {
            actor.Send("What do you want to sharpen {0} with?", target.HowSeen(actor));
            return;
        }

        IGameItem sharpener = actor.TargetItem(ss.PopSpeech());
        if (sharpener == null)
        {
            actor.Send("You don't see anything like that with which to sharpen {0}.", target.HowSeen(actor));
            return;
        }

        (bool truth, string error) = actor.CanManipulateItem(sharpener);
        if (!truth)
        {
            actor.OutputHandler.Send(error);
            return;
        }

        ISharpen sharpenerAsSharpen = sharpener.GetItemType<ISharpen>();
        if (sharpenerAsSharpen == null)
        {
            actor.Send("{0} is not something that can sharpen things.", target.HowSeen(actor));
            return;
        }

        if (!sharpenerAsSharpen.CanSharpen(actor, target))
        {
            actor.Send(sharpenerAsSharpen.WhyCannotSharpen(actor, target));
            return;
        }

        sharpenerAsSharpen.Sharpen(actor, target);
    }

    [PlayerCommand("Lob", "lob")]
    [RequiredCharacterState(CharacterState.Able)]
    [NoMovementCommand]
    [HelpInfo("lob", @"The #3lob#0 command throws a held item into an adjacent room or another room layer. You may specify a target to aim near and append a parenthesised emote. Closed doors block lobs unless they can be fired through.

The syntax is:

	#3lob <item> <direction|layer> [<target>] [(<emote>)]#0", AutoHelp.HelpArgOrNoArg)]
    protected static void Lob(ICharacter actor, string command)
    {
        if (!actor.CanPerformManualAction(out var manualReason))
        {
            actor.Send(manualReason);
            return;
        }

        StringStack ss = new(command.RemoveFirstWord());
        IGameItem tossable = actor.TargetHeldItem(ss.PopSpeech());
        if (tossable == null)
        {
            actor.OutputHandler.Send("You don't have anything like that to lob.");
            return;
        }

        if (ss.IsFinished)
        {
            actor.OutputHandler.Send($"In which layer or direction do you want to lob {tossable.HowSeen(actor)}?");
            return;
        }

        string whereText = ss.PopSpeech();

        IRoomExit exit = null;
        if (!Enum.TryParse<RoomLayer>(whereText, true, out RoomLayer layer))
        {
            exit = actor.Location.GetExitKeyword(whereText, actor);
            if (exit == null)
            {
                actor.Send("There is no exit in that direction that you can see.");
                return;
            }
        }

        if (exit?.Exit.Door is not null && !exit.Exit.Door.IsOpen && !exit.Exit.Door.CanFireThrough)
        {
            actor.OutputHandler.Send($"You can't lob anything through {exit.Exit.Door.Parent.HowSeen(actor)}.");
            return;
        }

        IPerceiver target = null;
        string targetText = ss.PopSafe();
        if (!string.IsNullOrEmpty(targetText))
        {
            if (exit is not null)
            {
                target = exit.Destination.Characters.OfType<IPerceiver>().Concat(exit.Destination.GameItems)
                             .Where(x => actor.CanSee(x)).GetFromItemListByKeyword(targetText, actor);
                if (target == null)
                {
                    actor.OutputHandler.Send(
                        $"You can't see anyone or anything like that to {exit.OutboundDirectionDescription.ColourName()}.");
                    return;
                }
            }
            else
            {
                target = actor.Location
	                              .PerceivablesInImmediateVicinity(actor, false)
	                              .Where(x => x.RoomLayer == layer)
	                              .OfType<IPerceiver>()
                              .Where(x => actor.CanSee(x))
                              .GetFromItemListByKeyword(targetText, actor);
                if (target == null)
                {
                    actor.OutputHandler.Send(
                        $"You can't see anyone or anything like that {layer.LocativeDescription().ColourName()}.");
                    return;
                }
            }
        }

        string emoteText = ss.PopParentheses();
        PlayerEmote emote = null;
        if (!string.IsNullOrEmpty(emoteText))
        {
            emote = new PlayerEmote(emoteText, actor);
            if (!emote.Valid)
            {
                actor.Send(emote.ErrorMessage);
                return;
            }
        }

        Difficulty difficulty = actor.ArmourUseCheckDifficulty(ArmourUseDifficultyContext.LobItem);
        string tossEmote;
        Outcome minimumSuccessThreshold = Outcome.MinorPass;
        if (exit is not null)
        {
            tossEmote = $"@ lob|lobs $1 {exit.OutboundMovementSuffix}$?2| at $2||$";
            difficulty = difficulty.StageUp(1);
        }
        else
        {
            if (layer.IsHigherThan(actor.RoomLayer))
            {
                minimumSuccessThreshold = minimumSuccessThreshold.StageUp(1);
            }

            if (actor.Location.IsUnderwaterLayer(actor.RoomLayer))
            {
                minimumSuccessThreshold = minimumSuccessThreshold.StageUp(1);
                difficulty = difficulty.StageUp(1);
                if (!actor.Location.IsSwimmingLayer(layer))
                {
                    minimumSuccessThreshold = minimumSuccessThreshold.StageUp(1);
                    difficulty = difficulty.StageUp(2);
                }
            }

            tossEmote = $"@ lob|lobs $1 {layer.DativeDescription()}$?2| at $2||$";
        }

        if (target is not null)
        {
            difficulty = difficulty.StageUp(1);
        }

        ICheck check = actor.Gameworld.GetCheck(CheckType.TossItemCheck);
        CheckOutcome result = check.Check(actor, difficulty);

        actor.OutputHandler.Handle(
            new MixedEmoteOutput(new Emote(tossEmote, actor, actor, tossable, target)).Append(emote));

        if (result.Outcome < minimumSuccessThreshold)
        {
            if (result.Outcome == Outcome.MajorFail)
            {
                if (actor.Location.IsSwimmingLayer(actor.RoomLayer))
                {
                    actor.OutputHandler.Handle(new EmoteOutput(new Emote(
                        "&0 completely flub|flubs &0's lobbing of $1, and it lands in the water nearby!", actor, actor,
                        tossable)));
                }
                else
                {
                    actor.OutputHandler.Handle(new EmoteOutput(new Emote(
                        "&0 completely flub|flubs &0's lobbing of $1, and it lands at &0's feet!", actor, actor,
                        tossable)));
                }

                actor.Body.Take(tossable);
                tossable.RoomLayer = actor.RoomLayer;
                tossable.InsertAtSource(actor, true);
                tossable.SetTarget(actor);
                return;
            }

            if (exit == null)
            {
                List<RoomLayer> intermediates = actor.Location.Terrain(actor).TerrainLayers
                                         .IntermediateLayers(actor.RoomLayer, layer).ToList();
                if (intermediates.Any())
                {
                    RoomLayer random = intermediates.GetRandomElement();
                    actor.OutputHandler.Handle(new EmoteOutput(new Emote(
                        $"&0's lob is too short, and $1 lands {random.LocativeDescription()} instead.", actor, actor,
                        tossable)));
                    actor.Body.Take(tossable);
                    tossable.RoomLayer = random;
                    tossable.InsertAtSource(actor, true);
                    return;
                }
            }

            if (actor.Location.IsSwimmingLayer(actor.RoomLayer))
            {
                actor.OutputHandler.Handle(new EmoteOutput(new Emote(
                    "&0's lob is too short, and $1 splashes into the water some distance away.", actor, actor,
                    tossable)));
            }
            else
            {
                actor.OutputHandler.Handle(new EmoteOutput(
                    new Emote("&0's lob is too short, and $1 lands on the ground here.", actor, actor, tossable)));
            }

            actor.Body.Take(tossable);
            tossable.RoomLayer = actor.RoomLayer;
            tossable.InsertAtSource(actor, true);
            if (exit != null)
            {
                tossable.AddEffect(new AdjacentToExit(tossable, exit), AdjacentToExit.DefaultEffectTimeSpan);
            }

            return;
        }

        actor.Body.Take(tossable);
        if (target != null && result.Outcome != Outcome.MajorPass)
        {
            List<IPerceiver> potentialTargets = (exit == null
	                                       ? actor.Location.PerceivablesInImmediateVicinity(actor, false)
	                                              .Where(x => x.RoomLayer == layer)
	                                              .OfType<IPerceiver>()
									   : exit.Destination.PerceivablesInImmediateVicinity(target, false)
									         .Where(x => x.RoomLayer == target.RoomLayer)
									         .OfType<IPerceiver>())
                                   .Except(target)
                                   .ToList();
            if (potentialTargets.Any() && Dice.Roll(1, 2) == 1)
            {
                // Scatter to a new target
                target = potentialTargets.GetWeightedRandom(x =>
                    x is ICharacter ch
                        ? (int)ch.CurrentContextualSize(SizeContext.RangedTarget)
                        : (int)((IGameItem)x).Size);
                actor.OutputHandler.Send(
                    $"Your lob landed a bit wide of your target and scattered to {target.HowSeen(actor)} instead!");
            }
            else
            {
                // Land vague
                target = null;
                actor.OutputHandler.Send("Your lob landed a bit wide of your target.");
            }
        }

        if (exit == null)
        {
            tossable.RoomLayer = layer;
            tossable.InsertAtSource(target ?? actor);
            if (layer.IsLowerThan(actor.RoomLayer))
            {
				tossable.OutputHandler.Handle(new EmoteOutput(
					new Emote($"@ fly|flies in from above$?1|, ending up right by $1||$.", tossable, tossable, target)));
            }
            else
            {
                tossable.OutputHandler.Handle(new EmoteOutput(new Emote(
                    $"@ fly|flies in from below$?1|, ending up right by $1||$.", tossable, tossable, target)));
            }
        }
        else
        {
            tossable.RoomLayer = target?.RoomLayer ?? actor.RoomLayer;
            if (target is not null)
            {
                tossable.InsertAtSource(target);
            }
            else
            {
                tossable.MoveTo(exit.Destination, tossable.RoomLayer, exit);
                exit.Destination.Insert(tossable);
            }
            tossable.SetTarget(target);
            tossable.OutputHandler.Handle(new EmoteOutput(new Emote(
                $"@ fly|flies in {exit.InboundDirectionSuffix} $?1|and lands right by $1|and lands on the ground|$.",
                tossable, tossable, target)));
        }

        actor.AddEffect(
            new CommandDelay(actor, "Lob",
                onExpireAction: () => { actor.Send("You feel as if you could lob something again."); }),
            TimeSpan.FromSeconds(10));
    }

    [PlayerCommand("Bundle", "bundle")]
    [RequiredCharacterState(CharacterState.Able)]
    [NoMovementCommand]
    [NoMeleeCombatCommand]
    [HelpInfo("bundle", @"The #3bundle#0 command combines two or more compatible local or held items into a single pile. Every named item must be bundleable and accessible.

The syntax is:

	#3bundle <item> <item> [<item> ...]#0", AutoHelp.HelpArgOrNoArg)]
    protected static void Bundle(ICharacter actor, string command)
    {
        if (!actor.CanPerformManualAction(out var manualReason))
        {
            actor.Send(manualReason);
            return;
        }

        StringStack ss = new(command.RemoveFirstWord());
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("You must specify items to bundle.");
            return;
        }

        List<IGameItem> items = new();
        while (!ss.IsFinished)
        {
            IGameItem target = actor.TargetLocalOrHeldItem(ss.PopSpeech());
            if (target == null)
            {
                actor.OutputHandler.Send(
                    $"You don't see anything with the keyword {ss.Last.ColourCommand()} to bundle.");
                return;
            }

            if (items.Contains(target))
            {
                actor.OutputHandler.Send($"You cannot include {target.HowSeen(actor)} more than once in your bundle.");
                return;
            }

            if (!target.CanBeBundled)
            {
                actor.OutputHandler.Send(
                    $"{target.HowSeen(actor, true)} is not something that can be put into bundles.");
                return;
            }

            if (!actor.Location.CanGet(target, actor))
            {
                actor.OutputHandler.Send(actor.Location.WhyCannotGet(target, actor));
                return;
            }

            items.Add(target);
        }

        if (items.Count < 2)
        {
            actor.OutputHandler.Send("You must have at least two items in your bundle.");
            return;
        }

        foreach (IGameItem item in items)
        {
            item.InInventoryOf?.Take(item);
            item.ContainedIn?.Take(item);
            item.Location?.Extract(item);
        }

        actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ bundle|bundles $1 into a single pile.", actor, actor,
            new PerceivableGroup(items))));
        IGameItem bundle = PileGameItemComponentProto.CreateNewBundle(items);
        actor.Gameworld.Add(bundle);
        if (actor.Body.CanGet(bundle, 0))
        {
            actor.Body.Get(bundle, silent: true);
        }
        else
        {
            bundle.RoomLayer = actor.RoomLayer;
            bundle.InsertAtSource(actor, true);
            actor.OutputHandler.Send("You were unable to carry the bundle, so you set it down.");
        }
    }

    [PlayerCommand("Roll", "roll")]
    [RequiredCharacterState(CharacterState.Able)]
    [NoMovementCommand]
    [NoMeleeCombatCommand]
    [HelpInfo("roll", @"The #3roll#0 command rolls a held die or a bundle containing only dice. By default the dice are rolled onto the ground; name a compatible table to roll them onto it. You can attach a parenthesised emote.

The syntax is:

	#3roll <die|dice bundle> [<table>] [(<emote>)]#0", AutoHelp.HelpArgOrNoArg)]
    protected static void Roll(ICharacter actor, string command)
    {
        if (!actor.CanPerformManualAction(out var manualReason))
        {
            actor.Send(manualReason);
            return;
        }

        StringStack ss = new(command.RemoveFirstWord());
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("What do you want to roll?");
            return;
        }

        IGameItem target = actor.TargetHeldItem(ss.PopSpeech());
        if (target == null)
        {
            actor.OutputHandler.Send("You are not holding anything like that.");
            return;
        }

        PileGameItemComponent targetBundle = target.GetItemType<PileGameItemComponent>();
        if (targetBundle != null)
        {
            if (!targetBundle.Contents.All(x => x.IsItemType<IDice>()))
            {
                actor.OutputHandler.Send("You can only roll bundles when they contain nothing but dice.");
                return;
            }
        }

        IDice targetDice = target.GetItemType<IDice>();
        if (targetDice == null && targetBundle == null)
        {
            actor.OutputHandler.Send("You can only roll dice or bundles of dice.");
            return;
        }

        IGameItem surfaceTarget = null;
        string surfaceText = ss.PopSafe();
        if (!string.IsNullOrEmpty(surfaceText))
        {
            surfaceTarget = actor.TargetLocalItem(surfaceText);
            if (surfaceTarget == null)
            {
                actor.OutputHandler.Send("There is no such surface for you to roll something onto.");
                return;
            }

            if (!surfaceTarget.IsItemType<ITable>() || !surfaceTarget.IsItemType<IContainer>())
            {
                actor.OutputHandler.Send("You can only roll things onto tables that accept contents.");
                return;
            }

			var (canManipulateSurface, surfaceError) = actor.CanManipulateItem(surfaceTarget);
			if (!canManipulateSurface)
			{
				actor.OutputHandler.Send(surfaceError);
				return;
			}

            if (!surfaceTarget.GetItemType<IContainer>().CanPut(target))
            {
                switch (surfaceTarget.GetItemType<IContainer>().WhyCannotPut(target))
                {
                    case WhyCannotPutReason.NotContainer:
                        actor.OutputHandler.Send(
                            $"You cannot roll anything onto {surfaceTarget.HowSeen(actor)} because it is not a container.");
                        return;
                    case WhyCannotPutReason.ContainerClosed:
                        actor.OutputHandler.Send(
                            $"You cannot roll anything onto {surfaceTarget.HowSeen(actor)} because it is closed.");
                        return;
                    case WhyCannotPutReason.ContainerFull:
                    case WhyCannotPutReason.ContainerFullButCouldAcceptLesserQuantity:
                        actor.OutputHandler.Send(
                            $"You cannot {target.HowSeen(actor)} onto {surfaceTarget.HowSeen(actor)} because it would not fit.");
                        return;
                    case WhyCannotPutReason.ItemTooLarge:
                        actor.OutputHandler.Send(
                            $"You cannot roll {target.HowSeen(actor)} onto {surfaceTarget.HowSeen(actor)} because it is too large.");
                        return;
                    case WhyCannotPutReason.NotCorrectItemType:
                        actor.OutputHandler.Send(
                            $"You cannot roll {target.HowSeen(actor)} onto {surfaceTarget.HowSeen(actor)} because it is not the correct item type to fit.");
                        return;
                    case WhyCannotPutReason.CantPutContainerInItself:
                        throw new ApplicationException(
                            "Got WhyCannotPutReason.CantPutContaineInItself when it cannot be true.");
                }

                return;
            }
        }

        PlayerEmote emote = null;
        string text = ss.PopParentheses();
        if (!string.IsNullOrWhiteSpace(text))
        {
            emote = new PlayerEmote(text, actor);
            if (!emote.Valid)
            {
                actor.Send(emote.ErrorMessage);
                return;
            }
        }

        List<IDice> dice = new();
        actor.OutputHandler.Handle(
            new MixedEmoteOutput(new Emote("@ roll|rolls $1$?2| onto $2||$", actor, actor, target, surfaceTarget))
                .Append(emote));
        if (targetBundle != null)
        {
            dice.AddRange(targetBundle.Contents.Select(x => x.GetItemType<IDice>()));
        }
        else
        {
            dice.Add(targetDice);
        }

        actor.Body.Take(target);
        if (surfaceTarget != null)
        {
            surfaceTarget.GetItemType<IContainer>().Put(actor, target, false);
        }
        else
        {
            target.RoomLayer = actor.RoomLayer;
            target.InsertAtSource(actor, true);
        }

        List<string> results = new();
        foreach (IDice die in dice)
        {
            for (int i = 0; i < die.Parent.Quantity; i++)
            {
                results.Add(die.Roll());
            }
        }

        actor.OutputHandler.Handle($"The results come up as {results.Select(x => x.ColourValue()).ListToString()}.");
    }
}
