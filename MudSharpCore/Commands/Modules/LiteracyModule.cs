using MudSharp.Body;
using MudSharp.GameItems;
using MudSharp.Communication;
using MudSharp.Communication.Language;
using MudSharp.Construction;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems.Components;
using MudSharp.Models;
using Org.BouncyCastle.Asn1.X509;
using Drawing = MudSharp.Communication.Drawing;

namespace MudSharp.Commands.Modules;

public class LiteracyModule : Module<ICharacter>
{
    private LiteracyModule()
        : base("Literacy")
    {
        IsNecessary = true;
    }

    public static LiteracyModule Instance { get; } = new();

	private static bool BreakSealForAccess(ICharacter actor, GameItems.IGameItem target, string reason)
	{
		var sealable = target.GetItemType<ISealable>();
		if (sealable is null || !sealable.IsSealed)
		{
			return true;
		}

		var (truth, error) = actor.CanManipulateItem(target);
		if (!truth)
		{
			actor.OutputHandler.Send(error);
			return false;
		}

		sealable.BreakSeal(actor, reason);
		return true;
	}

    [PlayerCommand("Scripts", "scripts")]
    [HelpInfo("Scripts", @"The #3scripts#0 command is used to show all of the scripts (systems of writing) that you know, and which one you are currently using when you write.

The syntax is simply #3scripts#0.", AutoHelp.HelpArg)]
    protected static void Scripts(ICharacter actor, string command)
    {
        if (!actor.IsLiterate)
        {
            actor.Send("You're illiterate. You don't know anything about fancy squiggly lines.");
            return;
        }

        StringBuilder sb = new();
        sb.AppendLine("You know the following scripts:");
        foreach (IScript script in actor.Scripts)
        {
            sb.AppendLine(
                $"\t{script.Name.Colour(Telnet.Cyan)}: {script.KnownScriptDescription}{(script == actor.CurrentScript ? $" ({"Current".Colour(Telnet.Green)})" : "")}");
        }

        actor.Send(sb.ToString());
    }

    [PlayerCommand("Read", "read")]
    [HelpInfo("Read", @"The #3read#0 command is used to read written text, like a book or a sheet of paper. 

You can use the syntax #3read <thing>#0 to see a list of writings and drawings on the thing. You can then use #3read <thing> <##>#0 to read a specific piece of text on the thing.

For graffiti, see the #3look#0 command instead.", AutoHelp.HelpArgOrNoArg)]
    protected static void Read(ICharacter actor, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());
        if (ss.IsFinished)
        {
            actor.Send("What is it that you want to read?");
            return;
        }

        GameItems.IGameItem target = actor.TargetItem(ss.PopSpeech());
        if (target == null)
        {
            actor.Send("You don't see anything like that to read.");
            return;
        }

        IReadable targetAsReadable = target.GetItemType<IReadable>();
        if (targetAsReadable == null)
        {
            actor.Send($"{target.HowSeen(actor, true)} is not something that can be read.");
            return;
        }

        IOpenable targetAsOpenable = target.GetItemType<IOpenable>();
        if (targetAsOpenable != null && !targetAsOpenable.IsOpen)
        {
            actor.Send($"{target.HowSeen(actor, true)} must first be opened before it can be read.");
            return;
        }

		if (!BreakSealForAccess(actor, target, "read"))
		{
			return;
		}

        StringBuilder sb = new();
        if (ss.IsFinished)
        {
            int textNumber = 1;
            foreach (ICanBeRead item in targetAsReadable.Readables)
            {
                if (item is IWriting writingItem)
                {
                    sb.AppendLine($"Writing #{textNumber++:N0}: {actor.GetWritingHeader(writingItem)}"
                        .ColourIncludingReset(Telnet.Yellow));
                    if (actor.CanRead(writingItem))
                    {
                        sb.AppendLine(new string(actor.Account.UseUnicode ? '═' : '=', actor.InnerLineFormatLength));
                        sb.AppendLine(writingItem.ParseFor(actor));
						if (target.GetItemType<MarketReportGameItemComponent>()?.ReadReport(actor, writingItem) == true)
							sb.AppendLine("You update your knowledge of the market from the report.");
                    }
                    else
                    {
                        sb.AppendLine($"***{actor.WhyCannotRead(writingItem)}***".Colour(Telnet.Red));
                    }
                }
                else if (item is IDrawing drawingItem)
                {
                    sb.AppendLine(
                        $"Drawing #{(textNumber++).ToString("N0", actor)}: {drawingItem.ShortDescription} ({drawingItem.DrawingSize.DescribeEnum()})"
                            .ColourIncludingReset(Telnet.Yellow));
                    sb.AppendLine(new string(actor.Account.UseUnicode ? '═' : '=', actor.InnerLineFormatLength));
                    sb.AppendLine(drawingItem.ParseFor(actor));
                }

                sb.AppendLine();
            }

            actor.OutputHandler.Send(sb.ToString());
            return;
        }

        if (!int.TryParse(ss.PopSpeech(), out int value))
        {
            actor.Send(
                "If you specify an additional argument for read, it must be the number of the writing or drawing on that item that you wish to view.");
            return;
        }

        ICanBeRead readable = targetAsReadable.Readables.ElementAtOrDefault(value - 1);
        if (readable == null)
        {
            actor.Send(
                $"There are only {targetAsReadable.Readables.Count():N0} writings or drawings available to read on that item.");
            return;
        }

        if (readable is IWriting writing)
        {
            sb.AppendLine($"Writing #{value:N0}: {actor.GetWritingHeader(writing)}");
            if (actor.CanRead(writing))
            {
                sb.AppendLine(new string(actor.Account.UseUnicode ? '═' : '=', actor.InnerLineFormatLength));
                sb.AppendLine(readable.ParseFor(actor));
				if (target.GetItemType<MarketReportGameItemComponent>()?.ReadReport(actor, writing) == true)
					sb.AppendLine("You update your knowledge of the market from the report.");
            }
            else
            {
                sb.AppendLine($"***{actor.WhyCannotRead(writing)}***".Colour(Telnet.Red));
            }
        }
        else if (readable is IDrawing drawing)
        {
            sb.AppendLine(
                $"Drawing #{value.ToString("N0", actor)}: {drawing.ShortDescription} ({drawing.DrawingSize.DescribeEnum()})");
            sb.AppendLine(new string(actor.Account.UseUnicode ? '═' : '=', actor.InnerLineFormatLength));
            sb.AppendLine(drawing.ParseFor(actor));
        }

        actor.OutputHandler.Send(sb.ToString());
    }

    [PlayerCommand("CopyBook", "copybook")]
    [RequiredCharacterState(CharacterState.Able)]
    [HelpInfo("CopyBook", @"The #3copybook#0 command copies all readable page content from one book into another book by appending it after the destination book's last written page.

The command copies immutable references to the individual writings and drawings, preserving source page gaps and ordering. It does not overwrite existing destination pages.

Syntax:
	#3copybook <source book> to <destination book>#0", AutoHelp.HelpArgOrNoArg)]
    protected static void CopyBook(ICharacter actor, string command)
    {
        var ss = new StringStack(command.RemoveFirstWord());
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which book do you want to copy from?");
            return;
        }

        var source = actor.TargetItem(ss.PopSpeech());
        if (source is null)
        {
            actor.OutputHandler.Send("You don't see any such source book.");
            return;
        }

        if (!ss.IsFinished && ss.PeekSpeech().EqualTo("to"))
        {
            ss.PopSpeech();
        }

        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which book do you want to copy into?");
            return;
        }

        var destination = actor.TargetItem(ss.PopSpeech());
        if (destination is null)
        {
            actor.OutputHandler.Send("You don't see any such destination book.");
            return;
        }

        if (ReferenceEquals(source, destination))
        {
            actor.OutputHandler.Send("You cannot copy a book into itself.");
            return;
        }

        var sourceBook = source.GetItemType<BookGameItemComponent>();
        var destinationBook = destination.GetItemType<BookGameItemComponent>();
        if (sourceBook is null)
        {
            actor.OutputHandler.Send($"{source.HowSeen(actor, true)} is not a book.");
            return;
        }

        if (destinationBook is null)
        {
            actor.OutputHandler.Send($"{destination.HowSeen(actor, true)} is not a book.");
            return;
        }

        if (!sourceBook.IsOpen)
        {
            actor.OutputHandler.Send($"{source.HowSeen(actor, true)} must first be opened before it can be copied.");
            return;
        }

        if (!destinationBook.IsOpen)
        {
            actor.OutputHandler.Send($"{destination.HowSeen(actor, true)} must first be opened before it can be copied into.");
            return;
        }

        var (truth, error) = actor.CanManipulateItem(source);
        if (!truth)
        {
            actor.OutputHandler.Send(error);
            return;
        }

        (truth, error) = actor.CanManipulateItem(destination);
        if (!truth)
        {
            actor.OutputHandler.Send(error);
            return;
        }

        if (!BreakSealForAccess(actor, source, "copied"))
        {
            return;
        }

        if (!BreakSealForAccess(actor, destination, "copied into"))
        {
            return;
        }

        if (!TryCopyBook(sourceBook, destinationBook, out error, mutate: false))
        {
            actor.OutputHandler.Send(error);
            return;
        }

        TryCopyBook(sourceBook, destinationBook, out _, mutate: true);
        if (string.IsNullOrWhiteSpace(destinationBook.Title) && !string.IsNullOrWhiteSpace(sourceBook.Title))
        {
            destinationBook.Title = sourceBook.Title;
            destinationBook.Changed = true;
        }

        actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ copy|copies the contents of $0 into $1.", actor, source, destination)));
    }

    private static bool TryCopyBook(BookGameItemComponent source, BookGameItemComponent destination, out string error, bool mutate)
    {
        error = string.Empty;
        var sourceEntries = source.PresentPagesAndReadables.ToList();
        if (!sourceEntries.Any())
        {
            error = $"{source.Parent.HowSeen(null, true)} does not have any readable content to copy.";
            return false;
        }

        var firstSourcePage = sourceEntries.Min(x => x.Page);
        var startPage = destination.HighestWrittenPage + 1;
        var mapped = sourceEntries
            .Select(x => (Page: startPage + x.Page - firstSourcePage, x.Readable))
            .ToList();
        var pageUsage = mapped.GroupBy(x => x.Page)
                              .ToDictionary(x => x.Key, x => destination.DocumentLengthUsedForPage(x.Key));
        foreach (var entry in mapped)
        {
            if (!destination.CanAddReadable(entry.Readable, entry.Page))
            {
                error = destination.WhyCannotAddReadable(entry.Readable, entry.Page);
                return false;
            }

            pageUsage[entry.Page] += entry.Readable.DocumentLength;
            if (pageUsage[entry.Page] > destination.MaximumCharacterLengthOfText)
            {
                error = $"The copied book would exceed the capacity of page {entry.Page:N0} in {destination.Parent.HowSeen(null)}.";
                return false;
            }
        }

        if (!mutate)
        {
            return true;
        }

        foreach (var entry in mapped)
        {
            destination.AddReadable(entry.Readable, entry.Page);
        }

        return true;
    }
    [PlayerCommand("Write", "write")]
    [RequiredCharacterState(CharacterState.Able)]
    [HelpInfo("Write", @"This command is used to write on things designed to have writing on them, like books or sheets of paper.

You will use the language, script and handwriting style you have set with the #3script#0 command and #3set writing#0 command. You must have a writing implement to write something.

The syntax is as follows:

	#3write <thing>#0 - writes on a book or paper or similar", AutoHelp.HelpArgOrNoArg)]
    protected static void Write(ICharacter actor, string command)
    {
        if (!actor.IsLiterate)
        {
            actor.Send("You're illiterate. You won't be writing anything.");
            return;
        }

        if (actor.CurrentScript == null)
        {
            actor.Send("You must first decide what script you will use when writing, before you can write.");
            actor.Send(
                $"See {"help script".FluentTagMXP("send", "href='help script'")} for more information".Colour(
                    Telnet.Yellow));
            return;
        }

        if (actor.CurrentWritingLanguage == null)
        {
            actor.Send("You must first decide what language you will use when writing, before you can write.");
            actor.Send(
                $"See {"help script".FluentTagMXP("send", "href='help script'")} for more information".Colour(
                    Telnet.Yellow));
            return;
        }

        StringStack ss = new(command.RemoveFirstWord());
        if (ss.IsFinished)
        {
            actor.Send("What do you want to write on?");
            return;
        }

        GameItems.IGameItem target = actor.TargetItem(ss.PopSpeech());
        if (target == null)
        {
            actor.Send("You don't see anything like that to write on.");
            return;
        }

        IWriteable targetAsWritable = target.GetItemType<IWriteable>();
        if (targetAsWritable == null)
        {
            actor.Send($"{target.HowSeen(actor, true)} is not something that can be written on.");
            return;
        }

        (bool truth, string error) = actor.CanManipulateItem(target);
        if (!truth)
        {
            actor.OutputHandler.Send(error);
            return;
        }

        IWritingImplement implement = actor.Body.HeldOrWieldedItems.SelectNotNull(x => x.GetItemType<IWritingImplement>())
                             .FirstOrDefault();
        if (implement == null)
        {
            actor.Send(
                "You must be holding a writing implement of some description that matches the thing you want to write on.");
            return;
        }

        if (!targetAsWritable.CanWrite(actor, implement, null))
        {
            actor.Send(targetAsWritable.WhyCannotWrite(actor, implement, null));
            return;
        }

        actor.EditorMode((text, handler, pars) =>
            {
                actor.RemoveAllEffects(x => x.IsEffectType<StoredEditorText>());
                actor.AddEffect(new StoredEditorText(actor, text), TimeSpan.FromMinutes(30));

                // First, check they still have the writing implement and can still see the writeable
                if (!actor.Body.HeldOrWieldedItems.Contains(implement.Parent))
                {
                    handler.Send(
                        "You seem to have lost your writing implement while you were pondering what to write.");
                    return;
                }

                if ((!actor.CanSee(target) && target.TrueLocations.All(x => x.Location != actor.Location)) ||
                    target.Destroyed)
                {
                    handler.Send("The thing you were writing on is no longer there.");
                    return;
                }

                SimpleWriting writing = new(actor.Gameworld, actor, text)
                {
                    WritingColour = implement.WritingImplementColour,
                    ImplementType = implement.WritingImplementType
                };
                if (!targetAsWritable.CanWrite(actor, implement, writing))
                {
                    handler.Send(targetAsWritable.WhyCannotWrite(actor, implement, writing));
                    actor.Gameworld.SaveManager.Abort(writing);
                    return;
                }

				if (!BreakSealForAccess(actor, target, "written on"))
				{
					actor.Gameworld.SaveManager.Abort(writing);
					return;
				}

                targetAsWritable.Write(actor, implement, writing);
                handler.Handle(new EmoteOutput(new Emote("@ write|writes on $0 with $1.", actor, target,
                    implement.Parent)));
            }, (handler, pars) => { handler.Send("You decide not to write anything."); },
            actor.CurrentScript.DocumentLengthModifier);
    }

    [PlayerCommand("Graffiti", "graffiti")]
    [RequiredCharacterState(CharacterState.Able)]
    [HelpInfo("graffiti", @"The graffiti command is used to draw or write things or locations and create images and text that others can then read. Graffiti may be a crime that is automatically enforced if you're putting graffiti in a public place or on items in a public place.

You must have a writing implement to make graffiti, and it will use your current writing language and script for any language in the text.

The syntax is as follows:

	#3graffiti here ""<short description>"" [<specific location description>]#0 - create graffiti in the room
	#3graffiti <thing> <short description>#0 - create graffiti on an item

Both of these will drop you into an editor to describe your graffiti and any text on it.", AutoHelp.HelpArgOrNoArg)]
    protected static void Graffiti(ICharacter actor, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());
        if (ss.IsFinished)
        {
            actor.Send("What do you want to draw graffiti on?");
            return;
        }

        if (actor.CurrentWritingLanguage is null)
        {
            actor.OutputHandler.Send("You must have set a current writing language in order to draw graffiti.");
            return;
        }

        if (actor.CurrentScript is null)
        {
            actor.OutputHandler.Send("You must have set a current script in order to order draw graffiti.");
            return;
        }

        string targetText = ss.PopSpeech();
        if (targetText.EqualTo("here"))
        {
            GraffitiRoom(actor, ss);
            return;
        }

        GameItems.IGameItem target = actor.TargetItem(targetText);
        if (target is null)
        {
            actor.OutputHandler.Send("You don't see anything like that here.");
            return;
        }

        (bool truth, string error) = actor.CanManipulateItem(target);
        if (!truth)
        {
            actor.OutputHandler.Send(error);
            return;
        }

        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("You must specify a short description for your graffiti, in a format like #E\"an image of a black lotus\"#0".SubstituteANSIColour());
            return;
        }

        string sdesc = ss.SafeRemainingArgument;
        if (sdesc.Length > 80)
        {
            actor.OutputHandler.Send("The maximum length for short descriptions is 80 characters.");
            return;
        }

        IWritingImplement implement = actor.Body.HeldOrWieldedItems
                             .SelectNotNull(x => x.GetItemType<IWritingImplement>())
                             .FirstOrDefault();
        if (implement is null)
        {
            actor.Send("You must be holding a writing implement in order to make some graffiti.");
            return;
        }

        if (!implement.Primed)
        {
            actor.OutputHandler.Send($"You must prime {implement.Parent.HowSeen(actor)} before you can use it.");
            return;
        }

        actor.OutputHandler.Send($@"Please enter the description of the graffiti that you are creating.
You are drawing on {target.HowSeen(actor)} and you have given a graffiti short description of {sdesc.Colour(Telnet.BoldCyan)}.

Anything you enter in between double quotes (e.g. "") will be interpreted as writing within the drawing and parsed appropriately.

You are writing with these settings:

Language: {actor.CurrentWritingLanguage.Name.ColourValue()}
Script: {actor.CurrentScript.Name.ColourValue()}
Style: {actor.WritingStyle.Describe().ColourValue()}
");
        actor.EditorMode((text, handler, pars) =>
        {
            actor.RemoveAllEffects(x => x.IsEffectType<StoredEditorText>());
            actor.AddEffect(new StoredEditorText(actor, text), TimeSpan.FromMinutes(30));
            // First, check they still have the writing implement and can still see the writeable
            if (!actor.Body.HeldOrWieldedItems.Contains(implement.Parent))
            {
                handler.Send("You seem to have lost your writing implement while you were pondering what to graffiti.\n#3Note: the text you wrote can be recalled in the editor for the next 30 minutes with the *recall command#0".SubstituteANSIColour());
                return;
            }

            if ((!actor.CanSee(target) && target.TrueLocations.All(x => x.Location != actor.Location)) ||
                target.Destroyed)
            {
                handler.Send("The thing you were drawing on is no longer there.\n#3Note: the text you wrote can be recalled in the editor for the next 30 minutes with the *recall command#0".SubstituteANSIColour());
                return;
            }

            if (!ItemManipulationGuard.CanManipulate(actor, out var accessReason, target, implement.Parent))
            {
                handler.Send(accessReason);
                return;
            }

			if (!BreakSealForAccess(actor, target, "graffiti"))
			{
				return;
			}

            CompositeWriting graffiti = new(actor.Gameworld, actor, implement, text, sdesc);
            actor.Gameworld.Add(graffiti);
            target.AddEffect(new GraffitiEffect(actor, graffiti, RoomLayer.GroundLevel, string.Empty));
            handler.Handle(new EmoteOutput(new Emote("@ draw|draws graffiti on $0 with $1.", actor, target, implement.Parent)));
            handler.Send(new EmoteOutput(new Emote("You draw graffiti on $0 with $1.", actor, target, implement.Parent)));
        }, (handler, pars) => { handler.Send("You decide not to graffiti anything."); }, 1.0);
    }

    private static void GraffitiRoom(ICharacter actor, StringStack ss)
    {
        if (!actor.CanPerformManualAction(out var manualReason))
        {
            actor.Send(manualReason);
            return;
        }

        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("You must specify a short description for your graffiti, in a format like #E\"an image of a black lotus\"#0".SubstituteANSIColour());
            return;
        }

        string sdesc = ss.PopSpeech();
        if (sdesc.Length > 80)
        {
            actor.OutputHandler.Send("The maximum length for short descriptions is 80 characters.");
            return;
        }

        string localDescription = string.Empty;
        if (!ss.IsFinished)
        {
            localDescription = ss.SafeRemainingArgument;
        }

        IWritingImplement implement = actor.Body.HeldOrWieldedItems
                             .SelectNotNull(x => x.GetItemType<IWritingImplement>())
                             .FirstOrDefault();
        if (implement is null)
        {
            actor.Send("You must be holding a writing implement in order to make some graffiti.");
            return;
        }

        if (!implement.Primed)
        {
            actor.OutputHandler.Send($"You must prime {implement.Parent.HowSeen(actor)} before you can use it.");
            return;
        }
        actor.OutputHandler.Send($@"Please enter the description of the graffiti that you are creating.
You are drawing on the location you are at and you have given a graffiti short description of {sdesc.Colour(Telnet.BoldCyan)}.

Anything you enter in between double quotes (e.g. "") will be interpreted as writing within the drawing and parsed appropriately.

You are writing with these settings:

Language: {actor.CurrentWritingLanguage.Name.ColourValue()}
Script: {actor.CurrentScript.Name.ColourValue()}
Style: {actor.WritingStyle.Describe().ColourValue()}
");

        actor.EditorMode((text, handler, pars) =>
        {
            actor.RemoveAllEffects(x => x.IsEffectType<StoredEditorText>());
            actor.AddEffect(new StoredEditorText(actor, text), TimeSpan.FromMinutes(30));
            if (!actor.CanPerformManualAction(out var continuationReason))
            {
                handler.Send(continuationReason);
                return;
            }

            // First, check they still have the writing implement and can still see the writeable
            if (!actor.Body.HeldOrWieldedItems.Contains(implement.Parent))
            {
                handler.Send("You seem to have lost your writing implement while you were pondering what to graffiti.\n#3Note: the text you wrote can be recalled in the editor for the next 30 minutes with the *recall command#0".SubstituteANSIColour());
                return;
            }

            CompositeWriting graffiti = new(actor.Gameworld, actor, implement, text, sdesc);
            actor.Gameworld.Add(graffiti);
            actor.Location.AddEffect(new GraffitiEffect(actor, graffiti, actor.RoomLayer, localDescription));
            handler.Handle(new EmoteOutput(new Emote($"@ draw|draws graffiti here{(string.IsNullOrEmpty(localDescription) ? "" : $" {localDescription}")} with $1.", actor, actor, implement.Parent)));
            handler.Send(new EmoteOutput(new Emote($"You draw graffiti here{(string.IsNullOrEmpty(localDescription) ? "" : $" {localDescription}")} with $1.", actor, actor, implement.Parent)));
        }, (handler, pars) => { handler.Send("You decide not to graffiti anything."); }, 1.0);
    }

    [PlayerCommand("DrawPicture", "drawpicture")]
    [RequiredCharacterState(CharacterState.Able)]
    [HelpInfo("DrawPicture", @"The #3DrawPicture#0 command is used to create a drawing on a writing object. This is essentially just a description of something that your character is drawing. Other players will be able to view the picture and also will see how good your drawing skill is.

You must have a writing implement and something to write on in order to draw a picture.

The syntax for this command is as follows:

	#3drawpicture <writeable> <size> ""<sdesc>""#0 - drops you into an editor to describe your drawing

To draw on locations or things that aren't normally meant for writing and drawing, see the #3graffiti#0 command.", AutoHelp.HelpArgOrNoArg)]
    protected static void DrawPicture(ICharacter actor, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());
        if (ss.IsFinished)
        {
            actor.Send("What do you want to draw on?");
            return;
        }

        GameItems.IGameItem target = actor.TargetItem(ss.PopSpeech());
        if (target == null)
        {
            actor.Send("You don't see anything like that to draw on.");
            return;
        }

        (bool truth, string error) = actor.CanManipulateItem(target);
        if (!truth)
        {
            actor.OutputHandler.Send(error);
            return;
        }

        IWriteable targetAsWritable = target.GetItemType<IWriteable>();
        if (targetAsWritable == null)
        {
            actor.Send($"{target.HowSeen(actor, true)} is not something that can be drawn on.");
            return;
        }

        IWritingImplement implement = actor.Body.HeldOrWieldedItems.SelectNotNull(x => x.GetItemType<IWritingImplement>())
                             .FirstOrDefault();
        if (implement == null)
        {
            actor.Send(
                "You must be holding a writing implement of some description that matches the thing you want to draw on.");
            return;
        }

        if (ss.IsFinished)
        {
            actor.OutputHandler.Send(
                $"You must specify a size of the drawing that you want to draw. The valid sizes and their equivalent amount of document length consumption are: {Enum.GetValues(typeof(DrawingSize)).OfType<DrawingSize>().Select(x => $"{x.DescribeEnum().ColourName()} ({x.DocumentLength().ToString("N0", actor).ColourValue()})").ListToString()}.");
            return;
        }

        if (!ss.PopSpeech().TryParseEnum<DrawingSize>(out DrawingSize size))
        {
            actor.OutputHandler.Send(
                $"That is not a valid drawing size. The valid sizes and their equivalent amount of document length consumption are: {Enum.GetValues(typeof(DrawingSize)).OfType<DrawingSize>().Select(x => $"{x.DescribeEnum().ColourName()} ({x.DocumentLength().ToString("N0", actor).ColourValue()})").ListToString()}.");
            return;
        }

        DummyDrawing dummy = new() { DrawingSize = size, ImplementType = implement.WritingImplementType, Author = actor };

        if (!targetAsWritable.CanDraw(actor, implement, dummy))
        {
            actor.Send(targetAsWritable.WhyCannotDraw(actor, implement, dummy));
            return;
        }

        if (ss.IsFinished)
        {
            actor.OutputHandler.Send(
                "You must specify a short description for your picture, in a format like #E\"a picture of a beautiful flower\"#0".SubstituteANSIColour());
            return;
        }

        string sdesc = ss.PopSpeech();
        if (sdesc.Length > 80)
        {
            actor.OutputHandler.Send("The maximum length for short descriptions is 80 characters.");
            return;
        }

        actor.EditorMode((text, handler, pars) =>
        {
            actor.RemoveAllEffects(x => x.IsEffectType<StoredEditorText>());
            actor.AddEffect(new StoredEditorText(actor, text), TimeSpan.FromMinutes(30));
            // First, check they still have the writing implement and can still see the writeable
            if (!actor.Body.HeldOrWieldedItems.Contains(implement.Parent))
            {
                handler.Send("You seem to have lost your writing implement while you were pondering what to draw.");
                return;
            }

            if ((!actor.CanSee(target) && target.TrueLocations.All(x => x.Location != actor.Location)) ||
                target.Destroyed)
            {
                handler.Send("The thing you were drawing on is no longer there.");
                return;
            }

            Drawing drawing = new(actor,
                actor.TraitValue(actor.Gameworld.Traits.Get(actor.Gameworld.GetStaticLong("DrawingTraitId"))), sdesc,
                text, implement.WritingImplementType, size);
            if (!targetAsWritable.CanDraw(actor, implement, drawing))
            {
                handler.Send(targetAsWritable.WhyCannotDraw(actor, implement, drawing));
                actor.Gameworld.SaveManager.Abort(drawing);
                return;
            }

			if (!BreakSealForAccess(actor, target, "drawn on"))
			{
				actor.Gameworld.SaveManager.Abort(drawing);
				return;
			}

            targetAsWritable.Draw(actor, implement, drawing);
            handler.Handle(new EmoteOutput(new Emote("@ draw|draws on $0 with $1.", actor, target, implement.Parent)));
        }, (handler, pars) => { handler.Send("You decide not to draw anything."); }, 1.0);
    }

    [PlayerCommand("Title", "title")]
    [HelpInfo("Title", @"The #3title#0 command is used to set the title of a book or other writing object. Titles are visible in many contexts like short descriptions, and help differentiate different written items.

Texts can have no title, but once a title has been given they can only be changed, not revoked.

The syntax is #3title <item> <title>#0.", AutoHelp.HelpArgOrNoArg)]
    protected static void Title(ICharacter actor, string command)
    {
        if (!actor.IsLiterate)
        {
            actor.Send("You're illiterate, you don't know anything about titling works.");
            return;
        }

        StringStack ss = new(command.RemoveFirstWord());
        if (ss.IsFinished || ss.Peek().EqualTo("help") || ss.Peek().EqualTo("?"))
        {
            actor.Send($"The syntax for this command is {"title <item> <title>".Colour(Telnet.Yellow)}");
            return;
        }

        GameItems.IGameItem target = actor.TargetItem(ss.PopSpeech());
        if (target == null)
        {
            actor.Send("You don't see anything like that to title.");
            return;
        }

        (bool truth, string error) = actor.CanManipulateItem(target);
        if (!truth)
        {
            actor.OutputHandler.Send(error);
            return;
        }

        IWriteable targetAsWritable = target.GetItemType<IWriteable>();
        if (targetAsWritable == null)
        {
            actor.OutputHandler.Send($"{target.HowSeen(actor, true)} is not something that can be given titles.");
            return;
        }

        if (ss.IsFinished)
        {
            actor.OutputHandler.Send($"What title do you want to give to {target.HowSeen(actor)}?");
            return;
        }

        if (!targetAsWritable.CanGiveTitle(actor, ss.SafeRemainingArgument))
        {
            actor.Send(targetAsWritable.WhyCannotGiveTitle(actor, ss.SafeRemainingArgument));
            return;
        }

		if (!BreakSealForAccess(actor, target, "retitled"))
		{
			return;
		}

        string oldTitle = targetAsWritable.Title ?? string.Empty;
        targetAsWritable.GiveTitle(actor, ss.SafeRemainingArgument);
        if (oldTitle.Equals(string.Empty))
        {
            actor.OutputHandler.Send($"You give the title of #F\"{targetAsWritable.Title}\"#0 to {target.HowSeen(actor)}".SubstituteANSIColour());
        }
        else
        {
            actor.OutputHandler.Send(
                $"You change the title from #F\"{oldTitle}\"#0 to #F\"{targetAsWritable.Title}\"#0".SubstituteANSIColour());
        }
    }
}
