#nullable enable

using MudSharp.Accounts;
using MudSharp.Framework.Revision;
using MudSharp.GameItems.Cards;
using MudSharp.GameItems.Components;

namespace MudSharp.GameItems.Prototypes;

public sealed class PlayingCardPackGameItemComponentProto : GameItemComponentProto, IPlayingCardPackPrototype,
	IGameItemComponentPrototypeRequirementProvider
{
	private const string Help = @"Makes a single holdable item into a working pack for the cards command.
	#3template italian|french#0 - reset the printing to forty Italian or fifty-two French cards
	#3back <description>#0 - set the artwork on the back
	#3grace <seconds>#0 - reserve a disconnected seat for this long when hosting
	#3face add <rank> [<suit>]#0 - append one face, quoting words together if needed
	#3face remove <number>#0 - remove one face by position
	#3face wear <number> <detail>|clear#0 - set a visible detail on one face
	#3copies <number>#0 - repeat the present set of faces
Each face becomes a distinct card. Include duplicate ranks or unsuited special cards as needed.
Printing changes affect new packs only. Use one pack per item, without a stackable component.";

	private PlayingCardPackGameItemComponentProto(IFuturemud world, IAccount account)
		: base(world, account, "PlayingCardPack")
	{
		Pattern = PlayingCardPattern.French();
	}

	private PlayingCardPackGameItemComponentProto(Models.GameItemComponentProto model, IFuturemud world)
		: base(model, world)
	{
	}

	public override string TypeDescription => "PlayingCardPack";
	public override string ShowBuildingHelp => Help;
	public PlayingCardPattern Pattern { get; private set; } = null!;
	internal int GraceSeconds { get; private set; } = 120;
	public IReadOnlyCollection<GameItemComponentPrototypeRequirement> RequiredSiblingComponents =>
		[new(typeof(IHoldable), "Players must be able to place and recover the pack.")];

	public static void RegisterComponentInitialiser(GameItemComponentManager manager)
	{
		manager.AddBuilderLoader("playingcardpack", true,
			(world, account) => new PlayingCardPackGameItemComponentProto(world, account));
		manager.AddDatabaseLoader("PlayingCardPack", (model, world) => new PlayingCardPackGameItemComponentProto(model, world));
		manager.AddTypeHelpInfo("PlayingCardPack", "A pack of playing cards for dealing, shuffling and free play.", Help);
	}

	protected override void LoadFromXml(XElement root)
	{
		Pattern = PlayingCardPattern.FromXml(root);
		GraceSeconds = Math.Clamp((int?)root.Attribute("grace") ?? 120, 0, 3600);
	}

	protected override string SaveToXml()
	{
		var root = Pattern.ToXml();
		root.SetAttributeValue("grace", GraceSeconds);
		return root.ToString(SaveOptions.DisableFormatting);
	}

	public override IGameItemComponent CreateNew(IGameItem parent, ICharacter? loader = null, bool temporary = false) =>
		new PlayingCardPackGameItemComponent(this, parent, temporary);

	public override IGameItemComponent LoadComponent(Models.GameItemComponent component, IGameItem parent) =>
		new PlayingCardPackGameItemComponent(component, this, parent);

	public override IEditableRevisableItem CreateNewRevision(ICharacter initiator) =>
		CreateNewRevision(initiator, (model, world) => new PlayingCardPackGameItemComponentProto(model, world));

	internal static bool CanPrint(PlayingCardPattern pattern)
	{
		if (!pattern.IsValid)
		{
			return false;
		}

		// A pack which fits only while closed would be impossible to use as the first pack.
		var pack = CardPackState.Print(pattern);
		CardTable.Open(long.MaxValue, int.MinValue, long.MaxValue, long.MaxValue, long.MaxValue, long.MaxValue, pack);
		return CardPersistence.Fits(pack.Save());
	}

	public override bool CanSubmit() => CanPrint(Pattern) && base.CanSubmit();

	public override string WhyCannotSubmit() => CanPrint(Pattern) ? base.WhyCannotSubmit() :
		"Set a valid back and at least one face. Reduce the number or length of labels if the printed pack is too large.";

	public override string ComponentDescriptionOLC(ICharacter actor)
	{
		var lines = Pattern.Faces.Select((face, index) =>
			$"{(index + 1).ToString("N0", actor).ColourValue()}. {face.Name.ColourName()}" +
			(face.Wear.Length == 0 ? "" : $" ({face.Wear})"));
		return $"Playing card pack #{Id.ToString("N0", actor)}r{RevisionNumber.ToString("N0", actor)} {Name.ColourName()}\n" +
		       $"Back shows {Pattern.Back.ColourValue()}. Seat grace is {TimeSpan.FromSeconds(GraceSeconds).Describe(actor)}.\n" +
		       string.Join("\n", lines);
	}

	public override bool BuildingCommand(ICharacter actor, StringStack command)
	{
		var pattern = Pattern;
		var faces = Pattern.Faces.ToList();
		switch (command.PopSpeech().ToLowerInvariant())
		{
			case "grace":
				if (!int.TryParse(command.SafeRemainingArgument, out var seconds) || seconds is < 0 or > 3600)
				{
					actor.OutputHandler.Send("Choose a grace period between zero and 3600 seconds.");
					return false;
				}

				GraceSeconds = seconds;
				Changed = true;
				actor.OutputHandler.Send($"Disconnected seats are reserved for {TimeSpan.FromSeconds(seconds).Describe(actor)}.");
				return true;
			case "template":
				var template = command.SafeRemainingArgument.ToLowerInvariant();
				if (template is not ("italian" or "french"))
				{
					actor.OutputHandler.Send("Choose the Italian or French template.");
					return false;
				}

				pattern = template == "italian" ? PlayingCardPattern.Italian() : PlayingCardPattern.French();
				break;
			case "back":
				pattern = Pattern with { Back = command.SafeRemainingArgument };
				break;
			case "copies":
				if (!int.TryParse(command.SafeRemainingArgument, out var copies) || faces.Count == 0 ||
				    copies < 2 || copies > PlayingCardPattern.MaximumCards / faces.Count)
				{
					actor.OutputHandler.Send($"Specify at least two copies, up to a total of {PlayingCardPattern.MaximumCards.ToString("N0", actor).ColourValue()} cards.");
					return false;
				}

				pattern = Pattern with { Faces = Enumerable.Repeat(faces, copies).SelectMany(x => x).ToArray() };
				break;
			case "face":
				var action = command.PopSpeech().ToLowerInvariant();
				if (action == "add")
				{
					var rank = command.PopSpeech();
					faces.Add(new PlayingCardFace(rank, command.SafeRemainingArgument));
				}
				else if (int.TryParse(command.PopSpeech(), out var position) && position > 0 && position <= faces.Count)
				{
					if (action == "remove" && command.IsFinished)
					{
						faces.RemoveAt(position - 1);
					}
					else if (action == "wear" && !command.IsFinished)
					{
						var detail = command.SafeRemainingArgument;
						faces[position - 1] = faces[position - 1] with { Wear = detail.EqualTo("clear") ? "" : detail };
					}
					else
					{
						actor.OutputHandler.Send(Help.SubstituteANSIColour());
						return false;
					}
				}
				else
				{
					actor.OutputHandler.Send("Specify a valid position in this pack.");
					return false;
				}

				pattern = Pattern with { Faces = faces };
				break;
			default:
				return base.BuildingCommand(actor, command);
		}

		if (!pattern.IsValid)
		{
			actor.OutputHandler.Send($"Use one to {PlayingCardPattern.MaximumCards.ToString("N0", actor).ColourValue()} faces. Use plain text up to 32 characters per rank or suit and 80 per detail or back.");
			return false;
		}

		if (!CanPrint(pattern))
		{
			actor.OutputHandler.Send("This printing is too large to save. Shorten the descriptions or use fewer cards.");
			return false;
		}

		Pattern = pattern;
		Changed = true;
		actor.OutputHandler.Send($"New packs will have {pattern.Faces.Count.ToString("N0", actor).ColourValue()} cards with {pattern.Back.ColourValue()} on the back.");
		return true;
	}
}
