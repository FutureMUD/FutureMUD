using MudSharp.Commands.Helpers;
using MudSharp.Accounts;
using MudSharp.Database;
using MudSharp.Editor;
using MudSharp.Effects.Concrete;
using MudSharp.Help;

namespace MudSharp.Commands.Modules;

internal partial class HelpModule : Module<ICharacter>
{
    private HelpModule()
        : base("Help")
    {
        IsNecessary = true;
    }

    public static HelpModule Instance { get; } = new();

    private static void HEditNewPost(string text, IOutputHandler handler, object[] parameters)
    {
        ICharacter character = (ICharacter)parameters[0];
        var name = (string)parameters[1];
        if (!CanFinishHelpEdit(character, handler) || !PrepareHelpBody(ref text, handler))
        {
            return;
        }

        if (character.Gameworld.Helpfiles.Any(x => x.Name.EqualTo(name)))
        {
            handler.Send("A helpfile with that name was created while you were editing.");
            return;
        }

        using (new FMDB())
        {
            Models.Helpfile dbhelpfile = new()
            {
                Name = name,
                Category = (string)parameters[2],
                Subcategory = (string)parameters[3]
            };
            dbhelpfile.TagLine = string.IsNullOrWhiteSpace((string)parameters[4])
                ? "Tagline for helpfile " + dbhelpfile.Name
                : (string)parameters[4];
            dbhelpfile.Keywords = dbhelpfile.Name;
            dbhelpfile.LastEditedBy = character.Account.Name.Proper();
            dbhelpfile.LastEditedDate = DateTime.UtcNow;
            dbhelpfile.PublicText = text;
            FMDB.Context.Helpfiles.Add(dbhelpfile);
            FMDB.Context.SaveChanges();
            character.Gameworld.Add(new Helpfile(dbhelpfile, character.Gameworld));
            handler.Send(
                $"You create helpfile {dbhelpfile.Name.TitleCase().Colour(Telnet.Green)} (ID {dbhelpfile.Id})");
        }
    }

    private static void HEditNewCancel(IOutputHandler handler, object[] parameters)
    {
        handler.Send("You decide not to create any helpfile after all.");
    }

    private static void HEditNew(ICharacter actor, StringStack command)
    {
        if (command.CountRemainingArguments() < 3)
        {
            actor.Send(StringUtilities.HMark + "Syntax: hedit new <name> <category> <subcategory> [<tag line>]");
            return;
        }

        string nameText = command.PopSpeech().Trim();
        string categoryText = command.PopSpeech().Trim();
        string subcategoryText = command.PopSpeech().Trim();
        var tagline = command.SafeRemainingArgument;
        if (!ValidateHelpField(actor.OutputHandler, "name", nameText, 255) ||
            !ValidateHelpField(actor.OutputHandler, "category", categoryText, 255) ||
            !ValidateHelpField(actor.OutputHandler, "subcategory", subcategoryText, 255) ||
            !ValidateHelpField(actor.OutputHandler, "tagline", tagline, 500, allowEmpty: true))
        {
            return;
        }

        if (actor.Gameworld.Helpfiles.Any(x => x.Name.Equals(nameText, StringComparison.InvariantCultureIgnoreCase)))
        {
            actor.Send("There is already a helpfile with that name. Helpfile names must be unique.");
            return;
        }

        actor.Send(
            "You are creating the helpfile {0} in Category {1}, Subcategory {2}. Enter your helpfile text in the editor below:",
            nameText.Proper().Colour(Telnet.Green), categoryText.TitleCase().Colour(Telnet.Green),
            subcategoryText.TitleCase().Colour(Telnet.Green));
        actor.EditorMode(HEditNewPost, HEditNewCancel, 1.0, null, EditorOptions.None,
            new object[] { actor, nameText, categoryText, subcategoryText, tagline });
    }

    private static void HEditDelete(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which helpfile do you want to delete?");
            return;
        }

        IHelpfile helpfile = GetHelpfile(actor, command, true);
        if (helpfile == null)
        {
            actor.OutputHandler.Send("There is no such helpfile.");
            return;
        }

        actor.OutputHandler.Send($"Are you sure you want to delete the {helpfile.Name.ColourName()} ({helpfile.Category.ColourValue()}/{helpfile.Subcategory.ColourValue()}) help file? This cannot be undone.\n{Accept.StandardAcceptPhrasing}");
        actor.AddEffect(new Accept(actor, new GenericProposal
        {
            DescriptionString = $"Deleting the {helpfile.Name.ColourName()} ({helpfile.Category.ColourValue()}/{helpfile.Subcategory.ColourValue()}) help file",
            AcceptAction = text =>
            {
                if (!CanFinishHelpEdit(actor, actor.OutputHandler, helpfile)) return;
                helpfile.Delete();
                actor.Gameworld.Destroy(helpfile);
                actor.OutputHandler.Send($"You delete the {helpfile.Name.ColourName()} ({helpfile.Category.ColourValue()}/{helpfile.Subcategory.ColourValue()}) help file.");
            },
            RejectAction = text =>
            {
                actor.OutputHandler.Send($"You decide not to delete the {helpfile.Name.ColourName()} ({helpfile.Category.ColourValue()}/{helpfile.Subcategory.ColourValue()}) help file.");
            },
            ExpireAction = () =>
            {
                actor.OutputHandler.Send($"You decide not to delete the {helpfile.Name.ColourName()} ({helpfile.Category.ColourValue()}/{helpfile.Subcategory.ColourValue()}) help file.");
            },
            Keywords = new List<string> { "delete", "help", "file", helpfile.Name }
        }), TimeSpan.FromSeconds(120));
    }

    private static void HEditName(ICharacter actor, StringStack command)
    {
        if (command.CountRemainingArguments() < 2)
        {
            actor.Send(StringUtilities.HMark + "Syntax: hedit name <helpfile> <newname>");
            return;
        }

        IHelpfile helpfile = GetHelpfile(actor, command, false);
        if (helpfile == null)
        {
            actor.Send("There is no such helpfile for you to edit.");
            return;
        }

        string name = command.SafeRemainingArgument;
        if (!ValidateHelpField(actor.OutputHandler, "name", name, 255)) return;

        if (actor.Gameworld.Helpfiles.Any(x => x.Name.Equals(name, StringComparison.InvariantCultureIgnoreCase)))
        {
            actor.Send("There is already a helpfile with that name. Helpfile names must be unique.");
            return;
        }

        actor.Send("You rename the {0} helpfile to {1}.", helpfile.Name.Proper().Colour(Telnet.Green),
            name.Proper().Colour(Telnet.Green));
        helpfile.GetEditableHelpfile.SetName(name);
        helpfile.GetEditableHelpfile.LastEditedBy = actor.Account.Name;
        helpfile.GetEditableHelpfile.LastEditedDate = DateTime.UtcNow;
    }

    private static void HEditKeywords(ICharacter actor, StringStack command)
    {
        if (command.CountRemainingArguments() < 2)
        {
            actor.Send(StringUtilities.HMark + "Syntax: hedit keywords <helpfile> <keywords>");
            return;
        }

        IHelpfile helpfile = GetHelpfile(actor, command);
        if (helpfile == null)
        {
            actor.Send("There is no such helpfile for you to edit.");
            return;
        }

        var keywords = command.SafeRemainingArgument.Split((char[])null, StringSplitOptions.RemoveEmptyEntries)
            .Select(x => x.ToLowerInvariant()).Distinct().ToArray();
        if (!ValidateHelpField(actor.OutputHandler, "keywords", string.Join(" ", keywords), 500)) return;
        helpfile.GetEditableHelpfile.Keywords.Clear();
        helpfile.GetEditableHelpfile.Keywords.AddRange(keywords);
        helpfile.GetEditableHelpfile.LastEditedBy = actor.Account.Name;
        helpfile.GetEditableHelpfile.LastEditedDate = DateTime.UtcNow;
        actor.Send("You change the keywords of helpfile {0} to {1}.", helpfile.Name.Proper().Colour(Telnet.Green),
            helpfile.Keywords.Select(x => x.Colour(Telnet.Green)).ListToString());
    }

    private static void HEditTagline(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which help file do you want to edit the tagline for?");
            return;
        }

        IHelpfile helpfile = GetHelpfile(actor, command);
        if (helpfile == null)
        {
            actor.Send("There is no such helpfile for you to edit.");
            return;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What do you want to set the tagline to for this new helpfile?");
            return;
        }

        var tagline = command.SafeRemainingArgument.NormaliseSpacing().ProperSentences();
        if (!ValidateHelpField(actor.OutputHandler, "tagline", tagline, 500)) return;
        helpfile.GetEditableHelpfile.TagLine = tagline;
        helpfile.GetEditableHelpfile.LastEditedBy = actor.Account.Name;
        helpfile.GetEditableHelpfile.LastEditedDate = DateTime.UtcNow;
        actor.Send("You change the tagline of helpfile {0} to \"{1}\".", helpfile.Name.Proper().Colour(Telnet.Green),
            helpfile.TagLine);
    }

    private static void HEditCategory(ICharacter actor, StringStack command)
    {
        if (command.CountRemainingArguments() < 2)
        {
            actor.Send(StringUtilities.HMark + "Syntax: hedit category <helpfile> <category>");
            return;
        }

        IHelpfile helpfile = GetHelpfile(actor, command);
        if (helpfile == null)
        {
            actor.Send("There is no such helpfile for you to edit.");
            return;
        }

        var category = command.SafeRemainingArgument;
        if (!ValidateHelpField(actor.OutputHandler, "category", category, 255)) return;
        helpfile.GetEditableHelpfile.Category = category;
        helpfile.GetEditableHelpfile.LastEditedBy = actor.Account.Name;
        helpfile.GetEditableHelpfile.LastEditedDate = DateTime.UtcNow;
        actor.Send("You change the category of helpfile {0} to {1}.", helpfile.Name.Proper().Colour(Telnet.Green),
            helpfile.Category.Proper().Colour(Telnet.Green));
    }

    private static void HEditSubcategory(ICharacter actor, StringStack command)
    {
        if (command.CountRemainingArguments() < 2)
        {
            actor.Send(StringUtilities.HMark + "Syntax: hedit subcategory <helpfile> <subcategory>");
            return;
        }

        IHelpfile helpfile = GetHelpfile(actor, command);
        if (helpfile == null)
        {
            actor.Send("There is no such helpfile for you to edit.");
            return;
        }

        var subcategory = command.SafeRemainingArgument;
        if (!ValidateHelpField(actor.OutputHandler, "subcategory", subcategory, 255)) return;
        helpfile.GetEditableHelpfile.Subcategory = subcategory;
        helpfile.GetEditableHelpfile.LastEditedBy = actor.Account.Name;
        helpfile.GetEditableHelpfile.LastEditedDate = DateTime.UtcNow;
        actor.Send("You change the subcategory of helpfile {0} to {1}.", helpfile.Name.Proper().Colour(Telnet.Green),
            helpfile.Subcategory.Proper().Colour(Telnet.Green));
    }

    private static void HEditProg(ICharacter actor, StringStack command)
    {
        if (command.CountRemainingArguments() < 2)
        {
            actor.Send(StringUtilities.HMark + "Syntax: hedit prog <helpfile> <prog ID/name>");
            actor.Send("           hedit prog <helpfile> clear");
            return;
        }

        IHelpfile helpfile = GetHelpfile(actor, command);
        if (helpfile == null)
        {
            actor.Send("There is no such helpfile for you to edit.");
            return;
        }

        var rule = command.SafeRemainingArgument;
        if (rule.EqualTo("clear"))
        {
            if (helpfile.Rule == null)
            {
                actor.Send("Helpfile {0} does not have an availability prog to clear.",
                    helpfile.Name.Proper().Colour(Telnet.Green));
                return;
            }

            helpfile.GetEditableHelpfile.Rule = null;
            RecordHelpEdit(actor, helpfile.GetEditableHelpfile);
            actor.Send("You clear the availability rule from helpfile {0}. It is now fully public.",
                helpfile.Name.Proper().Colour(Telnet.Green));
            return;
        }

        var prog = LookupHelpRule(actor, rule);
        if (prog is null) return;

        helpfile.GetEditableHelpfile.Rule = prog;
        helpfile.GetEditableHelpfile.LastEditedBy = actor.Account.Name;
        helpfile.GetEditableHelpfile.LastEditedDate = DateTime.UtcNow;
        actor.Send("You set the availability rule for helpfile {0} to {1}.",
            helpfile.Name.Proper().Colour(Telnet.Green),
            $"{prog.FunctionName.Colour(Telnet.Cyan)} (#{prog.Id})".FluentTagMXP("send",
                $"href='show futureprog {prog.Id}'"));
    }

    private static void HEditTextPost(string text, IOutputHandler handler, params object[] parameters)
    {
        ICharacter actor = (ICharacter)parameters[0];
        IEditableHelpfile helpfile = ((IHelpfile)parameters[1]).GetEditableHelpfile;
        if (!CanFinishHelpEdit(actor, handler, helpfile) || !PrepareHelpBody(ref text, handler)) return;
        if (!string.Equals(helpfile.PublicText, (string)parameters[2], StringComparison.Ordinal))
        {
            handler.Send("The helpfile text changed while you were editing. Open it again to see the current text.");
            return;
        }

        helpfile.PublicText = text;
        helpfile.LastEditedBy = actor.Account.Name;
        helpfile.LastEditedDate = DateTime.UtcNow;
        handler.Send(
            $"You change the text of helpfile {helpfile.Name.Proper().Colour(Telnet.Green)} to:\n\n{helpfile.PublicText.Wrap(80, "\t").NoWrap()}");
    }

    private static void HEditTextCancel(IOutputHandler handler, params object[] parameters)
    {
        IHelpfile helpfile = (IHelpfile)parameters[1];
        handler.Send($"You decline to edit the text of helpfile {helpfile.Name.Proper().Colour(Telnet.Green)}.");
    }

    private static void HEditText(ICharacter actor, StringStack command)
    {
        if (command.CountRemainingArguments() < 1)
        {
            actor.Send(StringUtilities.HMark + "Syntax: hedit text <helpfile>");
            return;
        }

        IHelpfile helpfile = GetHelpfile(actor, command, true);
        if (helpfile == null)
        {
            actor.Send("There is no such helpfile for you to edit.");
            return;
        }

        actor.Send("Replacing:\n\n{0}\nPlease enter the new text in the editor below.",
            helpfile.PublicText.Wrap(80, "\t").NoWrap());
        actor.EditorMode(HEditTextPost, HEditTextCancel, 1.0, null, EditorOptions.None,
            new object[] { actor, helpfile, helpfile.PublicText });
    }

    private static void HEditExtraTextAddPost(string text, IOutputHandler handler, object[] parameters)
    {
        ICharacter actor = (ICharacter)parameters[0];
        IEditableHelpfile helpfile = ((IHelpfile)parameters[1]).GetEditableHelpfile;
        IFutureProg prog = (IFutureProg)parameters[2];
        if (!CanFinishHelpEdit(actor, handler, helpfile) || !PrepareHelpBody(ref text, handler)) return;
        if (!ReferenceEquals(actor.Gameworld.FutureProgs.Get(prog.Id), prog) || !IsHelpRuleValid(prog))
        {
            handler.Send("The availability prog changed while you were editing. Choose a valid prog and try again.");
            return;
        }

        helpfile.AdditionalTexts.Add(Tuple.Create(prog, text));
        helpfile.LastEditedBy = actor.Account.Name;
        helpfile.LastEditedDate = DateTime.UtcNow;
        handler.Send(
            $"You add an extra text to helpfile {helpfile.Name.Proper().Colour(Telnet.Green)} with prog {$"{prog.Name.Colour(Telnet.Cyan)} (#{prog.Id})".FluentTagMXP("send", $"href='show futureprog {prog.Id}'")} to:\n\n{text.Wrap(80, "\t").NoWrap()}");
    }

    private static void HEditExtraTextAddCancel(IOutputHandler handler, object[] parameters)
    {
        handler.Send("You decide not to add any new extra text to the helpfile.");
    }

    private static void HEditExtraTextAdd(ICharacter actor, StringStack command)
    {
        if (command.CountRemainingArguments() < 2)
        {
            actor.Send(StringUtilities.HMark + "Syntax: hedit extra add <helpfile> <prog id/name>");
            return;
        }

        IHelpfile helpfile = GetHelpfile(actor, command);
        if (helpfile == null)
        {
            actor.Send("There is no such helpfile for you to edit.");
            return;
        }

        var prog = LookupHelpRule(actor, command.SafeRemainingArgument);
        if (prog is null) return;

        actor.Send("Enter the extra text for this helpfile in the editor below.");
        actor.EditorMode(HEditExtraTextAddPost, HEditExtraTextAddCancel, 1.0, null, EditorOptions.None,
            new object[] { actor, helpfile, prog });
    }

    private static void HEditExtraTextRemove(ICharacter actor, StringStack command)
    {
        if (command.CountRemainingArguments() < 2)
        {
            actor.Send(StringUtilities.HMark + "Syntax: hedit extra remove <helpfile> <extra index>");
            return;
        }

        IHelpfile helpfile = GetHelpfile(actor, command);
        if (helpfile == null)
        {
            actor.Send("There is no such helpfile for you to edit.");
            return;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which extra text did you want to remove?");
            return;
        }

        if (!int.TryParse(command.PopSpeech(), out int index) || index < 1 || index > helpfile.AdditionalTexts.Count())
        {
            actor.OutputHandler.Send(
                $"You must enter a valid number between {1.ToString("N0", actor).ColourValue()} and {helpfile.AdditionalTexts.Count().ToString("N0", actor).ColourValue()}.");
            return;
        }

        var selected = helpfile.AdditionalTexts.ElementAt(index - 1);
        actor.OutputHandler.Send(
            $"Are you sure you want to delete the {index.ToOrdinal().ColourValue()} extra text (below)? This cannot be undone.\n\n{selected.Item2.Wrap(actor.InnerLineFormatLength, "\t")}\n\n{Accept.StandardAcceptPhrasing}");
        actor.AddEffect(new Accept(actor, new GenericProposal
        {
            DescriptionString = $"Deleting the {index.ToOrdinal().ColourValue()} extra text of help file {helpfile.Name.ColourName()}",
            AcceptAction = text =>
            {
                if (!CanFinishHelpEdit(actor, actor.OutputHandler, helpfile)) return;
                var editable = helpfile.GetEditableHelpfile;
                var currentIndex = editable.AdditionalTexts.FindIndex(x => ReferenceEquals(x, selected));
                if (currentIndex < 0)
                {
                    actor.OutputHandler.Send("That extra text changed or was removed. Use hedit show to check the current paragraphs.");
                    return;
                }

                helpfile.DeleteExtraText(currentIndex);
                RecordHelpEdit(actor, editable);
                actor.OutputHandler.Send("You delete the extra text.");
            },
            RejectAction = text =>
            {
                actor.OutputHandler.Send("You decide not to delete the helpfile's extra text.");
            },
            ExpireAction = () =>
            {
                actor.OutputHandler.Send("You decide not to delete the helpfile's extra text.");
            },
            Keywords = new List<string> { "delete", "help", "extra" }
        }), TimeSpan.FromSeconds(120));
    }

    private static void HEditExtraTextEditPost(string text, IOutputHandler handler, object[] parameters)
    {
        ICharacter actor = (ICharacter)parameters[0];
        IEditableHelpfile helpfile = ((IHelpfile)parameters[1]).GetEditableHelpfile;
        if (!CanFinishHelpEdit(actor, handler, helpfile) || !PrepareHelpBody(ref text, handler)) return;
        Tuple<IFutureProg, string> additionalText = (Tuple<IFutureProg, string>)parameters[2];
        int index = helpfile.AdditionalTexts.FindIndex(x => ReferenceEquals(x, additionalText));
        if (index < 0)
        {
            handler.Send("That extra text changed or was removed while you were editing. Use hedit show to check the current paragraphs.");
            return;
        }

        helpfile.AdditionalTexts[index] = Tuple.Create(additionalText.Item1, text);
        helpfile.LastEditedBy = actor.Account.Name;
        helpfile.LastEditedDate = DateTime.UtcNow;
        handler.Send(string.Format(actor, "You change extra text #{0:N0} for helpfile {1} to:\n\n{2}", index + 1,
            helpfile.Name.Proper().Colour(Telnet.Green),
            text.Wrap(80, "\t").NoWrap()
        ));
    }

    private static void HEditExtraTextEditCancel(IOutputHandler handler, object[] parameters)
    {
        handler.Send("You decide not to change the extra text.");
    }

    private static void HEditExtraTextEdit(ICharacter actor, StringStack command)
    {
        if (command.CountRemainingArguments() < 2)
        {
            actor.Send(StringUtilities.HMark + "Syntax: hedit extra text <helpfile> <extraindex>");
            actor.Send("           Enter 'hedit show <helpfile> to find <extraindex>");
            return;
        }

        IHelpfile helpfile = GetHelpfile(actor, command);
        if (helpfile == null)
        {
            actor.Send("There is no such helpfile for you to edit.");
            return;
        }

        if (!int.TryParse(command.PopSpeech(), out int value))
        {
            actor.Send("You must enter a valid number for the extra text to edit.");
            return;
        }

        Tuple<IFutureProg, string> additionalText = helpfile.AdditionalTexts.ElementAtOrDefault(value - 1);
        if (additionalText == null)
        {
            actor.Send("There is no such numbered additional text.");
            return;
        }

        actor.Send("Enter the extra text for this helpfile in the editor below.");
        actor.Send("Replacing:\n{0}", additionalText.Item2.Wrap(80, "\t").NoWrap());
        actor.EditorMode(HEditExtraTextEditPost, HEditExtraTextEditCancel, 1.0, null, EditorOptions.None,
            new object[] { actor, helpfile, additionalText });
    }

    private static void HEditExtraTextProg(ICharacter actor, StringStack command)
    {
        if (command.CountRemainingArguments() < 3)
        {
            actor.Send(StringUtilities.HMark + "Syntax: hedit extra prog <helpfile> <extraindex> <prog id/name>");
            actor.Send("           Enter 'hedit show <helpfile> to find <extraindex>");
            return;
        }

        IHelpfile helpfile = GetHelpfile(actor, command);
        if (helpfile == null)
        {
            actor.Send("There is no such helpfile for you to edit.");
            return;
        }

        if (!int.TryParse(command.PopSpeech(), out int value))
        {
            actor.Send("You must enter a valid number for the extra text to edit.");
            return;
        }

        Tuple<IFutureProg, string> additionalText = helpfile.AdditionalTexts.ElementAtOrDefault(value - 1);
        if (additionalText == null)
        {
            actor.Send("There is no such numbered additional text.");
            return;
        }

        var prog = LookupHelpRule(actor, command.SafeRemainingArgument);
        if (prog is null) return;

        IEditableHelpfile ehelp = helpfile.GetEditableHelpfile;
        int index = value - 1;
        ehelp.AdditionalTexts[index] = Tuple.Create(prog, additionalText.Item2);
        ehelp.LastEditedBy = actor.Account.Name.Proper();
        ehelp.LastEditedDate = DateTime.UtcNow;
        actor.Send("You edit additional text {0:N0} of helpfile {1} to use prog {2}.", index + 1,
            helpfile.Name.Proper().Colour(Telnet.Green),
            $"{prog.FunctionName.Colour(Telnet.Cyan)} (#{prog.Id})".FluentTagMXP("send",
                $"href='show futureprog {prog.Id}'")
        );
    }

    private static void HEditExtraText(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.Send(StringUtilities.HMark + "Subcommands of 'hedit extra' include: add, remove, text, prog");
            return;
        }

        switch (command.PopSpeech().ToLowerInvariant())
        {
            case "add":
            case "new":
                HEditExtraTextAdd(actor, command);
                break;
            case "remove":
            case "delete":
                HEditExtraTextRemove(actor, command);
                break;
            case "text":
                HEditExtraTextEdit(actor, command);
                break;
            case "prog":
                HEditExtraTextProg(actor, command);
                break;
            default:
                actor.Send(
                    StringUtilities.HMark + "Subcommands of 'hedit extra' include: add, remove, text, prog");
                return;
        }
    }

    private static void HEditView(ICharacter actor, StringStack command)
    {
        if (command.CountRemainingArguments() < 1)
        {
            actor.Send(StringUtilities.HMark + "Syntax: hedit show <helpfile>");
            return;
        }

        IHelpfile helpfile = GetHelpfile(actor, command, true);
        if (helpfile == null)
        {
            actor.Send("There is no such helpfile to show you.");
            return;
        }

        StringBuilder sb = new();
        sb.AppendLine(
            string.Format(actor, "Helpfile {0} (#{1:N0})", helpfile.Name.Proper(), helpfile.Id).Colour(Telnet.Cyan));
        sb.AppendLine();
        sb.Append(new[]
        {
            $"Category: {helpfile.Category.Proper().Colour(Telnet.Green)}",
            $"Subcategory: {helpfile.Subcategory.Proper().Colour(Telnet.Green)}"
        }.ArrangeStringsOntoLines(2, (uint)actor.Account.LineFormatLength));
        sb.AppendLine(
            $"Keywords: {(helpfile.Keywords.Any() ? helpfile.Keywords.Select(x => x.Colour(Telnet.Green)).ListToString() : "none".Colour(Telnet.Red))}");
        sb.AppendLine($"Tagline: {helpfile.TagLine}");
        sb.AppendLine(
            $"Prog: {(helpfile.Rule == null ? "none".Colour(Telnet.Red) : $"{helpfile.Rule.FunctionName.Colour(Telnet.Cyan)} (#{helpfile.Rule.Id})".FluentTagMXP("send", $"href='show futureprog {helpfile.Rule.Id}'"))}");
        sb.AppendLine();
        sb.AppendLine("Text:");
        sb.AppendLine();
        sb.AppendLine(helpfile.PublicText);
        int count = 1;
        foreach (Tuple<IFutureProg, string> additional in helpfile.AdditionalTexts)
        {
            sb.AppendLine();
            sb.AppendLine(string.Format("Additional Text {1:N0} - Prog {0}",
                $"{additional.Item1.FunctionName.Colour(Telnet.Cyan)} (#{additional.Item1.Id})".FluentTagMXP("send",
                    $"href='show futureprog {additional.Item1.Id}'"), count++));
            sb.AppendLine();
            sb.AppendLine(additional.Item2);
        }

        sb.AppendLine();
        sb.AppendLine(
            $"Last edited by {helpfile.LastEditedBy.Proper().Colour(Telnet.Green)} on {helpfile.LastEditedDate.GetLocalDateString(actor).Colour(Telnet.Green)}");
        actor.Send(sb.ToString());
    }

    // - useFullArgument - If true, will use the entirety of 'command' to search. If not, will attempt to parse
    //                     help file name either from between quote marks or as a single word.
    private static IHelpfile GetHelpfile(ICharacter actor, StringStack command, bool useFullArgument = false)
    {
        string helpName = useFullArgument ? command.SafeRemainingArgument : command.PopSpeech();
        return actor.Gameworld.Helpfiles.GetByIdOrName(helpName);
    }

    private static IFutureProg LookupHelpRule(ICharacter actor, string input)
    {
        var prog = new ProgLookupFromBuilderInput(actor, input, ProgVariableTypes.Boolean,
            [ProgVariableTypes.Character]).LookupProg();
        if (prog is not null && !string.IsNullOrEmpty(prog.CompileError))
        {
            actor.Send("That prog failed to compile and is thus not available.");
            return null;
        }

        return prog;
    }

    private static bool IsHelpRuleValid(IFutureProg prog) =>
        prog.ReturnType == ProgVariableTypes.Boolean &&
        prog.MatchesParameters([ProgVariableTypes.Character]) &&
        string.IsNullOrEmpty(prog.CompileError);

    private static bool CanFinishHelpEdit(ICharacter actor, IOutputHandler handler, IHelpfile topic = null)
    {
        if (!actor.IsAdministrator())
        {
            handler.Send("You no longer have permission to edit helpfiles.");
            return false;
        }

        if (topic is not null && !ReferenceEquals(actor.Gameworld.Helpfiles.Get(topic.Id), topic))
        {
            handler.Send("That helpfile is no longer available to edit.");
            return false;
        }

        return true;
    }

    private static bool ValidateHelpField(IOutputHandler handler, string field, string value, int limit,
        bool allowEmpty = false)
    {
        if (!allowEmpty && string.IsNullOrWhiteSpace(value))
        {
            handler.Send($"The helpfile {field} cannot be blank.");
            return false;
        }

        if (value.Length > limit || value.Any(char.IsSurrogate))
        {
            handler.Send($"The helpfile {field} must fit within {limit} characters using supported text.");
            return false;
        }

        return true;
    }

    private static bool PrepareHelpBody(ref string text, IOutputHandler handler)
    {
        text = text.SubstituteANSIColour();
        if (System.Text.Encoding.UTF8.GetByteCount(text) > ushort.MaxValue || text.Any(char.IsSurrogate))
        {
            handler.Send("That helpfile text is too long or contains unsupported characters.");
            return false;
        }

        return true;
    }

    private static void RecordHelpEdit(ICharacter actor, IEditableHelpfile topic)
    {
        topic.LastEditedBy = actor.Account.Name;
        topic.LastEditedDate = DateTime.UtcNow;
    }

    public const string HEditHelpText = @"This command allows you to create and edit help files.

The syntax for this is as follows:

	#3hedit list [<id>|+keyword|-keyword|category <name>|subcategory <name>|prog <id|name>]#0 - lists matching helpfiles, including reader-restricted topics
	#3hedit categories#0 - summarises authored topics by category and subcategory
	#3hedit show <helpfile>#0 - shows builder information about a helpfile
	#3hedit new <name> <category> <subcategory> [<tagline>]#0 - creates a new helpfile
	#3hedit delete <which>#0 - deletes a helpfile
	#3hedit name <helpfile> <newname>#0 - renames a helpfile
	#3hedit keywords <helpfile> <keywords separated by spaces>#0 - sets keywords for searching
	#3hedit tagline <helpfile> <tagline>#0 - sets the tagline for a helpfile
	#3hedit category <helpfile> <category>#0 - sets the category of a helpfile
	#3hedit subcategory <helpfile> <subcategory>#0 - sets the subcategory of a helpfile
	#3hedit prog <helpfile> <prog>#0 - sets a prog that controls if someone can see the helpfile
	#3hedit prog <helpfile> clear#0 - clears a prog from a helpfile (instead always visible)
	#3hedit text <helpfile>#0 - drops you into an editor to edit the helpfile text
	#3hedit extra add <helpfile> <prog>#0 - drops you into an editor to add a new extra text
	#3hedit extra remove <helpfile> <##>#0 - removes the specified extra text
	#3hedit extra text <helpfile> <##>#0 - drops you into an editor to edit the text of an extra text
	#3hedit extra prog <helpfile> <##> <prog>#0 - changes the prog associated with an extra text

Quote multi-word helpfile names. Extra-text indexes start at 1. Editor cancellation leaves the existing text unchanged.";

    [PlayerCommand("Hedit", "hedit")]
    [CommandPermission(PermissionLevel.JuniorAdmin)]
    [HelpInfo("hedit", HEditHelpText, AutoHelp.HelpArgOrNoArg)]
    protected static void HEdit(ICharacter actor, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());

        switch (ss.PopForSwitch())
        {
            case "categories":
                ShowHelpCategories(actor, actor.Gameworld.Helpfiles, "Authored Help Categories",
                    "Use hedit list category <category> to inspect a category's topics.");
                return;
            case "list":
                HEditList(actor, ss);
                return;
            case "new":
            case "create":
                HEditNew(actor, ss);
                break;
            case "delete":
                HEditDelete(actor, ss);
                break;
            case "name":
                HEditName(actor, ss);
                break;
            case "keywords":
                HEditKeywords(actor, ss);
                break;
            case "tagline":
                HEditTagline(actor, ss);
                break;
            case "category":
                HEditCategory(actor, ss);
                break;
            case "subcategory":
                HEditSubcategory(actor, ss);
                break;
            case "prog":
                HEditProg(actor, ss);
                break;
            case "text":
                HEditText(actor, ss);
                break;
            case "extra":
                HEditExtraText(actor, ss);
                break;
            case "view":
            case "show":
                HEditView(actor, ss);
                break;
            default:
                actor.OutputHandler.Send(HEditHelpText.SubstituteANSIColour());
                return;
        }
    }

    private static void HEditList(ICharacter actor, StringStack ss)
    {
        StringBuilder sb = new();
        if (!BuilderListFilter.TryApply(actor.Gameworld.Helpfiles, ss, out var helpfiles, out var error,
                item => new[] { item.Name, item.Category, item.Subcategory, item.TagLine }.Concat(item.Keywords),
                new Dictionary<string, Func<IHelpfile, string, bool>>
                {
                    ["category"] = (item, value) => item.Category.EqualTo(value),
                    ["subcategory"] = (item, value) => item.Subcategory.EqualTo(value),
                    ["prog"] = (item, value) => BuilderListFilter.IsIdOrName(item.Rule, value)
                }))
        { actor.OutputHandler.Send(error); return; }
        sb.AppendLine(StringUtilities.GetTextTable(
            from help in helpfiles
            select new List<string>
            {
                help.Id.ToString("N0", actor),
                help.Name.TitleCase(),
                help.Category.TitleCase(),
                help.Subcategory.TitleCase(),
                help.Rule?.MXPClickableFunctionName() ?? "",
                help.TagLine
            },
            new List<string>
            {
                "ID",
                "Name",
                "Category",
                "Subcategory",
                "Prog",
                "Tagline"
            },
            actor,
            Telnet.Orange));
        actor.OutputHandler.Send(sb.ToString());
    }

}
