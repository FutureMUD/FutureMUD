using MudSharp.Accounts;
using MudSharp.Character.Name;
using MudSharp.Communication;
using MudSharp.Communication.Language;
using MudSharp.Community.Boards;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.RPG.Checks;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Time;

namespace MudSharp.Commands.Modules;

internal class CommunicationsModule : Module<ICharacter>
{
    private CommunicationsModule()
        : base("Communications")
    {
        IsNecessary = true;
    }

    public static CommunicationsModule Instance { get; } = new();

    public override int CommandsDisplayOrder => 6;

    [PlayerCommand("Think", "think")]
    [RequiredCharacterState(CharacterState.SleepingOrBetter)]
    [HelpInfo("think", @"The #3think#0 command lets you express an internal thought. It is normally private, but characters connected to you by an applicable telepathy effect may perceive it according to that effect's settings.

You can attach a parenthetical emote before the thought to describe how you think it. Think text is normalised into a sentence before it is shown.

The syntax is:

	#3think <thought>#0
	#3think (<emote>) <thought>#0", AutoHelp.HelpArgOrNoArg)]
    protected static void Think(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());

        PlayerEmote emote = new(ss.PopParentheses(), actor);
        if (!emote.Valid)
        {
            actor.OutputHandler.Send(emote.ErrorMessage);
            return;
        }

        if (ss.IsFinished)
        {
            actor.Send("What is it that you want to think?");
            return;
        }

        if (ss.SafeRemainingArgument.Length > actor.Gameworld.GetStaticInt("MaximumSayLength"))
        {
            actor.Send("You could not possibly think so much at once.");
            return;
        }

        string thinkText = ss.SafeRemainingArgument.Sanitise().ProperSentences().NormaliseSpacing().Fullstop();
        actor.Send(
            $"You think{(!string.IsNullOrWhiteSpace(emote.RawText) ? $", {emote.ParseFor(actor)}, " : "")}\n\t\"{thinkText}\"");
        foreach (var (_, recipient, effects) in TelepathyRecipients(actor, x => x.ShowThinks))
        {
            bool showDesc = effects.Any(x => x.ShowDescription(actor));
            var concealment = actor.EffectsOfType<IMindContactConcealmentEffect>()
                                  .FirstOrDefault(x => effects.OfType<IMagicEffect>()
                                                              .Any(y => x.ConcealsIdentityFrom(actor, recipient,
                                                                  y.School)));
            bool showName = concealment is null && effects.Any(x => x.ShowName(actor));
            bool showEmote = effects.Any(x => x.ShowThinkEmote(actor));
            var thinkerDescription = concealment?.UnknownIdentityDescription.ColourCharacter() ??
                                     (showDesc ? actor.HowSeen(recipient, true) : "Someone");

            recipient.Send(
                $"{thinkerDescription} {(showName ? $"({actor.PersonalName.GetName(NameStyle.SimpleFull)}) " : "")}thinks{(showEmote && !string.IsNullOrWhiteSpace(emote.RawText) ? $", {emote.ParseFor(recipient)}, " : ",")}\n\t\"{thinkText}\"");
        }
    }

    [PlayerCommand("Feel", "feel")]
    [RequiredCharacterState(CharacterState.SleepingOrBetter)]
    [HelpInfo("feel", @"The #3feel#0 command expresses an internal feeling or emotional state. It is normally private, but characters connected to you by an applicable telepathy effect may perceive it according to that effect's settings.

Use normal emote markup for the feeling itself. A parenthetical emote immediately after the command can describe the manner in which the feeling is experienced.

The syntax is:

	#3feel <emote text>#0
	#3feel (<emote>) <emote text>#0", AutoHelp.HelpArgOrNoArg)]
    protected static void Feel(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());

        PlayerEmote emote = new(ss.PopParentheses(), actor);
        if (!emote.Valid)
        {
            actor.OutputHandler.Send(emote.ErrorMessage);
            return;
        }

        if (ss.IsFinished)
        {
            actor.Send("What is it that you want to feel?");
            return;
        }

        if (ss.SafeRemainingArgument.Length > actor.Gameworld.GetStaticInt("MaximumSayLength"))
        {
            actor.Send("You could not possibly feel so much at once.");
            return;
        }

        PlayerEmote feelEmote = new(ss.RemainingArgument, actor);
        if (!feelEmote.Valid)
        {
            actor.OutputHandler.Send(feelEmote.ErrorMessage);
			return;
        }
		MudSharp.Magic.PsychometricRecorder.Record(actor, MudSharp.Magic.ImpressionKind.Feeling, feelEmote.ParseFor(actor));

        actor.OutputHandler.Send(
            $"You feel{(!string.IsNullOrWhiteSpace(emote.RawText) ? $", {emote.ParseFor(actor)}, " : " ")}{feelEmote.ParseFor(actor)}");
        foreach (var (_, recipient, effects) in TelepathyRecipients(actor, x => x.ShowFeels))
        {
            bool showDesc = effects.Any(x => x.ShowDescription(actor));
            var concealment = actor.EffectsOfType<IMindContactConcealmentEffect>()
                                  .FirstOrDefault(x => effects.OfType<IMagicEffect>()
                                                              .Any(y => x.ConcealsIdentityFrom(actor, recipient,
                                                                  y.School)));
            bool showName = concealment is null && effects.Any(x => x.ShowName(actor));
            bool showEmote = effects.Any(x => x.ShowThinkEmote(actor));
            var thinkerDescription = concealment?.UnknownIdentityDescription.ColourCharacter() ??
                                     (showDesc ? actor.HowSeen(recipient, true) : "Someone");

            recipient.OutputHandler.Send(
                $"{thinkerDescription} {(showName ? $"({actor.PersonalName.GetName(NameStyle.SimpleFull)}) " : "")}feels{(showEmote && !string.IsNullOrWhiteSpace(emote.RawText) ? $", {emote.ParseFor(recipient)}, " : " ")}{feelEmote.ParseFor(recipient)}");
        }
    }

    private static IEnumerable<(ICharacter IdentityActor, ICharacter Recipient, List<ITelepathyEffect> Effects)> TelepathyRecipients(
        ICharacter actor,
        Func<ITelepathyEffect, bool> effectSelector)
    {
        return actor.Gameworld.Characters
                    .Where(x => !CharacterInstanceIdentityComparer.SameIdentity(actor, x))
                    .GroupBy(CharacterInstanceIdentityComparer.IdentityId)
                    .Select(x => x.First())
                    .Select(identityActor =>
                    {
                        var recipient = identityActor.Identity.FocusedInstance as ICharacter ?? identityActor;
                        var effects = identityActor.EffectsOfType<ITelepathyEffect>()
                                                   .Where(x => x.Applies(actor) && effectSelector(x))
                                                   .ToList();
                        return (IdentityActor: identityActor, Recipient: recipient, Effects: effects);
                    })
                    .Where(x => x.Effects.Any());
    }

    [PlayerCommand("Languages", "languages")]
    [HelpInfo("languages", @"The #3languages#0 command lists every language known by your character and your current ability with each one. It is useful when choosing a language with #3speak#0 or checking whether you can understand another character.

The syntax is:

	#3languages#0", AutoHelp.HelpArg)]
    protected static void Languages(ICharacter actor, string input)
    {
		actor.OutputHandler.Send($"Native Language: {actor.NativeLanguage?.Name.ColourName() ?? "None"}");
        StringBuilder sb = new();
        sb.AppendLine("You know the following languages:");
        sb.AppendLine();
        foreach (ILanguage lang in actor.Languages)
        {
            sb.AppendLine(lang.Name.Proper() + " @ " + actor.Body.GetTraitDecorated(lang.LinkedTrait));
        }

        actor.OutputHandler.Send(sb.ToString());
    }

	[PlayerCommand("SignedLanguages", "signedlanguages")]
	[HelpInfo("signedlanguages", @"The #3signedlanguages#0 command lists the signed languages your character understands. Signed languages are learned independently from spoken and written languages, so knowing one does not imply knowing another. Use #3signedlanguages list#0 to browse every signed language configured in the game; an optional name filter narrows the catalogue.

	#3signedlanguages#0
	#3signedlanguages list [<name filter>]#0", AutoHelp.HelpArg)]
	protected static void SignedLanguages(ICharacter actor, string input)
	{
		var ss = new StringStack(input.RemoveFirstWord());
		if (ss.PopForSwitch().EqualTo("list"))
		{
			var filter = ss.SafeRemainingArgument;
			var languages = actor.Gameworld.SignedLanguages
				.Where(x => filter.Length == 0 || x.Name.Contains(filter, StringComparison.InvariantCultureIgnoreCase))
				.OrderBy(x => x.Name)
				.ToList();
			actor.OutputHandler.Send(StringUtilities.GetTextTable(
				languages.Select(language => new[]
				{
					language.Name.TitleCase(),
					actor.SignedLanguages.Contains(language).ToColouredString(),
					actor.CurrentSignedLanguage == language ? "Current".ColourValue() : string.Empty,
					language.Varieties.Select(x => x.Name.TitleCase()).ListToString()
				}),
				new[] { "Signed Language", "Known?", "In Use", "Varieties" },
				actor.Account.LineFormatLength,
				colour: Telnet.Green,
				unicodeTable: actor.Account.UseUnicode));
			return;
		}

		var sb = new StringBuilder();
		sb.AppendLine("You know the following signed languages:");
		sb.AppendLine();
		foreach (var language in actor.SignedLanguages.OrderBy(x => x.Name))
		{
			var varieties = actor.SignedLanguageVarieties
				.Where(x => x.Language == language)
				.Select(x => x.Name.ColourName())
				.ListToString();
			sb.AppendLine($"{language.Name.TitleCase().ColourName()} @ {actor.Body.GetTraitDecorated(language.LinkedTrait)}" +
			              (varieties.Length > 0 ? $" ({varieties})" : string.Empty));
		}

		if (!actor.SignedLanguages.Any())
		{
			sb.AppendLine("You do not know any signed languages.");
		}
		actor.OutputHandler.Send(sb.ToString());
	}

	[PlayerCommand("SignLanguage", "signlanguage")]
	[HelpInfo("signlanguage", @"The #3signlanguage#0 command shows or changes the signed language and regional variety used by #3sign#0, #3signto#0, and backtick-delimited signing in emotes. You can understand a signed language without having the anatomy needed to produce it.

	#3signlanguage#0
	#3signlanguage <language> [<variety>]#0", AutoHelp.HelpArg)]
	protected static void SignLanguage(ICharacter actor, string input)
	{
		var ss = new StringStack(input.RemoveFirstWord());
		if (ss.IsFinished)
		{
			if (actor.CurrentSignedLanguage is null)
			{
				actor.OutputHandler.Send("You are not currently using a signed language.");
				return;
			}
			actor.OutputHandler.Send($"You are currently signing in {actor.CurrentSignedLanguage.Name.TitleCase().ColourName()}" +
			                         (actor.CurrentSignedLanguageVariety is null
				                         ? "."
				                         : $" using the {actor.CurrentSignedLanguageVariety.Name.TitleCase().ColourName()} variety."));
			return;
		}

		var languageText = ss.PopSpeech();
		var language = actor.SignedLanguages.FirstOrDefault(x =>
			x.Name.StartsWith(languageText, StringComparison.InvariantCultureIgnoreCase));
		if (language is null)
		{
			actor.OutputHandler.Send("You do not know any signed language by that name.");
			return;
		}

		ISignedLanguageVariety variety = null;
		if (!ss.IsFinished)
		{
			var varietyText = ss.SafeRemainingArgument;
			variety = actor.SignedLanguageVarieties
				.Where(x => x.Language == language)
				.FirstOrDefault(x => x.Name.StartsWith(varietyText, StringComparison.InvariantCultureIgnoreCase));
			if (variety is null)
			{
				actor.OutputHandler.Send($"You do not know that variety of {language.Name.TitleCase().ColourName()}.");
				return;
			}
		}

		actor.CurrentSignedLanguage = language;
		actor.CurrentSignedLanguageVariety = variety;
		actor.OutputHandler.Send($"You will now sign in {language.Name.TitleCase().ColourName()}" +
		                         (variety is null ? "." : $" using the {variety.Name.TitleCase().ColourName()} variety."));
	}

    [PlayerCommand("PreferAccent", "preferaccent")]
    [HelpInfo("preferaccent", @"The #3preferaccent#0 command selects the accent you prefer to use for a language. When you have several accents for the same language, this is the accent automatically selected by #3speak#0 unless you explicitly choose another one.

You only need to include the language when you know accents with the same name in more than one language.

The syntax is:

	#3preferaccent <accent> [<language>]#0", AutoHelp.HelpArgOrNoArg)]
    protected static void PreferAccent(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        if (ss.IsFinished || ss.Peek().EqualToAny("help", "?"))
        {
            actor.Send(
                $"This command allows you to set a preferred accent for a particular language. The syntax is {"preferaccent <accent> [<language>]".Colour(Telnet.Yellow)}. You only need to specify the language if you have two accents with the same name for different languages.");
            return;
        }

        string accentText = ss.PopSpeech();
        string languageText = ss.PopSpeech();

        IAccent accent = actor.Accents.FirstOrDefault(x => x.Name.EqualTo(accentText) &&
                                                                                                     (string.IsNullOrEmpty(languageText) ||
                                                                                                        x.Language.Name.EqualTo(languageText)));
        if (accent == null)
        {
            actor.Send("You have no accent like that to set as a preferred accent.");
            return;
        }

        actor.Send(
            $"You will now prefer to use the {accent.Name.Colour(Telnet.Green)} accent when speaking in the {accent.Language.Name.Colour(Telnet.Green)} language.");
        actor.SetPreferredAccent(accent);
    }

    [PlayerCommand("Accents", "accents")]
    [HelpInfo("accents", @"The #3accents#0 command lists accents known by your character, grouped by language. Your preferred accent is marked in the display; use #3preferaccent#0 to change it.

Supplying a language narrows the list to accents for that language. The language name may be abbreviated when it remains unambiguous.

The syntax is:

	#3accents#0
	#3accents <language>#0", AutoHelp.HelpArg)]
    protected static void Accents(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        string cmd = ss.PopSpeech().ToLowerInvariant();
        IEnumerable<IAccent> accents;
        if (string.IsNullOrEmpty(cmd))
        {
            accents = actor.Body.Accents;
        }
        else
        {
            ILanguage lang = actor.Body.Languages.FirstOrDefault(x =>
                x.Name.ToLowerInvariant().StartsWith(cmd, StringComparison.Ordinal));
            if (lang == null)
            {
                actor.OutputHandler.Send("You do not know such a language for which to list accents.");
                return;
            }

            accents = actor.Body.Accents.Where(x => lang.Accents.Contains(x));
        }

        StringBuilder sb = new();
        sb.AppendLine("You know the following accents:");
        sb.AppendLine();
        foreach (IGrouping<ILanguage, IAccent> language in accents.GroupBy(x => x.Language))
        {
            IAccent preferred = actor.PreferredAccent(language.Key);
            sb.AppendLine(language.Key.Name.Proper().Colour(Telnet.Yellow));
            foreach (IAccent accent in language.OrderBy(x => actor.Body.AccentDifficulty(x, false)).ThenBy(x => x.Name))
            {
                sb.AppendLine(
					$"{$"{accent.Name.Proper()} \"{accent.AccentSuffix}\"".FluentColour(Telnet.BoldWhite, preferred == accent)} {actor.Body.AccentDifficulty(accent, false).Describe().Colour(Telnet.Green).Parentheses()}{(preferred == accent ? " [Preferred]" : "")}{(actor.AcquisitionAccent(language.Key) == accent ? " [Acquisition]" : "")}");
            }

            sb.AppendLine();
        }

        actor.OutputHandler.Send(sb.ToString());
    }

    [PlayerCommand("Speak", "speak")]
    [HelpInfo("speak", @"The #3speak#0 command allows you to select which language and which accent or dialect you will use when you use commands that make you speak. You can also use it to view what language and accent you are currently using.

The syntax is as follows:

	#3speak#0 - see what accents you are currently speaking
	#3speak <language>#0 - start speaking a language with your preferred or otherwise best known accent
	#3speak <language> <accent>#0 - start speaking a language with a specific accent", AutoHelp.HelpArg)]
    protected static void Speak(ICharacter actor, string input)
    {
        if (!actor.Languages.Any())
        {
            actor.OutputHandler.Send("You don't know how to speak any languages.");
            return;
        }

        StringStack ss = new(input.RemoveFirstWord());
        string lang = ss.PopSpeech();
        if (lang.Length == 0)
        {
            if (actor.CurrentLanguage is null)
            {
                actor.OutputHandler.Send("You are not currently speaking any languages.");
                return;
            }

            if (actor.CurrentAccent is null)
            {
                actor.CurrentAccent = actor.Accents.Where(x => x.Language == actor.CurrentLanguage).FirstMin(x => actor.AccentDifficulty(x, false));
                if (actor.CurrentAccent is null)
                {
					var acquired = actor.AcquisitionAccent(actor.CurrentLanguage) ?? LanguageAcquisition.ResolveAccent(actor.CurrentLanguage, actor.NativeLanguage);
					if (acquired is not null) actor.LearnAccent(acquired, Difficulty.Normal);
					actor.CurrentAccent = acquired;
                }
            }
			var suffix = actor.CurrentAccent is { } currentAccent ? $" {currentAccent.AccentSuffix}" : "";
			actor.OutputHandler.Send($"You are currently speaking {actor.CurrentLanguage.Name.Proper().ColourValue()}{suffix}.");
            return;
        }

        ILanguage language =
            actor.Languages.FirstOrDefault(
                x => x.Name.StartsWith(lang, StringComparison.InvariantCultureIgnoreCase));
        if (language == null)
        {
            actor.OutputHandler.Send("You do not know that language.");
            return;
        }

        IAccent accent = null;
        string taccent = ss.PopSpeech();
        if (!string.IsNullOrEmpty(taccent))
        {
            accent =
                actor.Accents.Where(x => language.Accents.Contains(x))
                         .FirstOrDefault(x => x.Name.StartsWith(taccent, StringComparison.InvariantCultureIgnoreCase));
        }
        else
        {
            accent = actor.PreferredAccent(language) ?? actor.Accents.Where(x => language.Accents.Contains(x))
                                                                                                             .FirstMin(x => actor.AccentDifficulty(x, false));
        }

        if (accent == null)
        {
			if (string.IsNullOrEmpty(taccent) && !language.Accents.Any())
			{
				actor.CurrentLanguage = language;
				actor.CurrentAccent = null;
				actor.OutputHandler.Send($"You will now speak in {language.Name.Proper().ColourValue()}.");
				return;
			}
            actor.OutputHandler.Send($"You do not know that accent of {language.Name.Proper().ColourValue()}.");
            return;
        }

        if (actor.AccentDifficulty(accent, false) > Difficulty.Easy && !actor.IsAdministrator() &&
                actor.Accents.Count(x => x.Language == language) > 1)
        {
            actor.OutputHandler.Send($"You do not have sufficient command over {accent.Description.ColourValue()} to speak it.");
            return;
        }

        actor.CurrentLanguage = language;
        actor.CurrentAccent = accent;
        actor.OutputHandler.Send($"You will now speak in {language.Name.Proper().ColourValue()} {accent.AccentSuffix}.");
    }

    [PlayerCommand("Semote", "semote")]
    [HelpInfo("semote", @"The #3semote#0 command sends a silent emote. Use it for visible actions that do not themselves make an audible speech or sound echo.

It uses the same emote markup as #3emote#0, including #6@#0 for yourself, #6~target#0 for characters and #6*target#0 for items.

The syntax is:

	#3semote <emote text>#0", AutoHelp.HelpArgOrNoArg)]
    protected static void Semote(ICharacter actor, string input)
    {
        if (string.IsNullOrWhiteSpace(input.RemoveFirstWord()))
        {
            actor.OutputHandler.Send("What do you want to silently emote?");
            return;
        }

        actor.Body.Emote(input.RemoveFirstWord(), CharacterState.Able.HasFlag(actor.State),
            OutputFlags.SuppressObscured);
    }

    [PlayerCommand("Hemote", "hemote")]
    [HelpInfo("hemote", @"The #3hemote#0 command sends a hidden emote: observers must notice it before they receive the echo. Use it for subtle actions that may escape attention rather than for actions that should be openly visible.

It uses the normal #3emote#0 markup rules, including #6@#0 for yourself, #6~target#0 for characters and #6*target#0 for items.

The syntax is:

	#3hemote <emote text>#0", AutoHelp.HelpArgOrNoArg)]
    protected static void Hemote(ICharacter actor, string input)
    {
        string message = input.RemoveFirstWord();
        if (string.IsNullOrWhiteSpace(message))
        {
            actor.OutputHandler.Send("What do you want to hidden emote?");
            return;
        }

        if (message.Length > actor.Gameworld.GetStaticInt("MaximumEmoteLength"))
        {
            actor.Send($"That is far too much to emote at any one time. Keep it under {actor.Gameworld.GetStaticInt("MaximumEmoteLength").ToString("N0", actor).ColourValue()} characters.");
            return;
        }

        actor.Body.Emote(message, CharacterState.Conscious.HasFlag(actor.State),
            OutputFlags.NoticeCheckRequired);
    }

    [PlayerCommand("Emote", "emote", "em", "emo", "emot", ",")]
    [HelpInfo("emote", @"The #3emote#0 command is used to send an in-character echo to others in your room describing your character's actions. It is one of the main roleplaying tools that you will use and so it is worth understanding what you can do with it.

Many other parts of the engine also accept an emote, such as the communication commands like #3say#0. The emotes in those commands use the same markup syntax as described in this command.

The syntax for using the emote command is #3emote <message>#0. Note that if you do not use the @ token at some point in your emote, it will be prepended to the beginning of your emote automatically. For example, #3emote ducks down#0 is equivalent to #3emote @ ducks down#0.

You can use the following tokens in your emotes:

	#6~target#0 will substitute the short description of the target person or ""you"" to them
	#6~keyword's#0 - targets a person and displays their short description + 's or ""your"" to them
	#6~#keyword#0 - targets a person and displays ""he/she/it/they"" or ""you""
	#6~!keyword#0 - targets a person and displays ""him/her/it/they"" or ""you""
	#6~!keyword#0 - targets a person and displays ""his/her/its/their"" or ""your""
	#6~keyword|one|two#0 - displays #3one#0 to the target or #3two#0 to others, use for grammar
	#6@#0 - equivalent to using ~ and targeting yourself, however it cannot be modified with ! or #.
	#6*target#0 will substitute the short description of the target item

Double quotes (#6""#0) use your current language and accent. To prefer another language for one quotation, put #6[lang=Language Name]#0 immediately before its opening quote. Use the full language name. If you cannot speak it, you use your usual language. This leaves #3speak#0 unchanged.

Some examples are below:

	#3emote brushes the hair out of her face with a soft sigh#0
	#3emote bows and says [lang=Language Name]""Peace be with you.""#0
	#3emote stares angrily at ~brute, his fury palpable#0
	#3emote Without so much as a single word, @ turns around and leaves the room#0

If you care about getting grammatically correct echoes to yourself (for log purposes etc), consider the difference between the below two examples:

	#3emote smacks his hand with *hammer and says ""Ouch!""
	#3emote ~me|smack|smacks ~!me hand with *hammer and ~me|say|says ""Ouch!""", AutoHelp.HelpArgOrNoArg)]
    protected static void Emote(ICharacter actor, string input)
    {
        string message = input.RemoveFirstWord();
        if (string.IsNullOrWhiteSpace(message))
        {
            actor.OutputHandler.Send("What do you want to emote?");
            return;
        }

        if (message.Length > actor.Gameworld.GetStaticInt("MaximumEmoteLength"))
        {
            actor.Send($"That is far too much to emote at any one time. Keep it under {actor.Gameworld.GetStaticInt("MaximumEmoteLength").ToString("N0", actor).ColourValue()} characters.");
            return;
        }

        actor.Body.Emote(message, CharacterState.Conscious.HasFlag(actor.State));
    }

    [PlayerCommand("Say", "say", ".")]
    [RequiredCharacterState(CharacterState.Conscious)]
    [HelpInfo("say", @"The #3say#0 command speaks aloud to people who can hear you in your current location. Your selected language and accent, set with #3speak#0, determine how the speech is presented.

You can put a parenthetical emote before the words to add accompanying action or delivery. The #3.#0 alias is equivalent to #3say#0.

The syntax is:

	#3say <message>#0
	#3say (<emote>) <message>#0
	#3. <message>#0", AutoHelp.HelpArgOrNoArg)]
    protected static void Say(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());

        PlayerEmote emote = new(ss.PopParentheses(), actor);

        if (!emote.Valid)
        {
            actor.OutputHandler.Send(emote.ErrorMessage);
            return;
        }

        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("What do you want to say?");
            return;
        }

        string message = ss.SafeRemainingArgument;
        if (message.Length > actor.Gameworld.GetStaticInt("MaximumSayLength"))
        {
            actor.Send($"That is far too much to say at any one time. Keep it under {actor.Gameworld.GetStaticInt("MaximumSayLength").ToString("N0", actor).ColourValue()} characters.");
            return;
        }

		using var speechOrigin = MagicSpeechContext.AuthorizeNativeSpeech(actor, "Say", message, ss.RemainingArgument);
        actor.Body.Say(null, message, emote);
    }

	[PlayerCommand("Sign", "sign")]
	[RequiredCharacterState(CharacterState.Conscious)]
	[HelpInfo("sign", @"The #3sign#0 command communicates visually in your selected signed language. Observers must be able to see you; hearing is irrelevant. The command checks that your body has enough currently functional parts for that language.

You can put a parenthetical emote before the signed message to add accompanying action or expression.

	#3sign <message>#0
	#3sign (<emote>) <message>#0", AutoHelp.HelpArgOrNoArg)]
	protected static void Sign(ICharacter actor, string input)
	{
		var ss = new StringStack(input.RemoveFirstWord());
		var emote = new PlayerEmote(ss.PopParentheses(), actor);
		if (!emote.Valid)
		{
			actor.OutputHandler.Send(emote.ErrorMessage);
			return;
		}
		if (ss.IsFinished)
		{
			actor.OutputHandler.Send("What do you want to sign?");
			return;
		}
		var message = ss.SafeRemainingArgument;
		if (message.Length > actor.Gameworld.GetStaticInt("MaximumSayLength"))
		{
			actor.OutputHandler.Send($"That is far too much to sign at one time. Keep it under {actor.Gameworld.GetStaticInt("MaximumSayLength").ToString("N0", actor).ColourValue()} characters.");
			return;
		}
		actor.Body.Sign(null, message, emote);
	}

    [PlayerCommand("Sing", "sing")]
    [RequiredCharacterState(CharacterState.Conscious)]
    [HelpInfo("sing", @"The #3sing#0 command sings aloud using your current language and accent. Separate verses or lines with #6/#0; each non-empty segment is presented as a separate sung line.

You can put a parenthetical emote before the lyrics to describe your performance.

The syntax is:

	#3sing <lyrics>#0
	#3sing <line one> / <line two>#0
	#3sing (<emote>) <lyrics>#0", AutoHelp.HelpArgOrNoArg)]
    protected static void Sing(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());

        PlayerEmote emote = new(ss.PopParentheses(), actor);

        if (!emote.Valid)
        {
            actor.OutputHandler.Send(emote.ErrorMessage);
            return;
        }

        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("What do you want to sing?");
            return;
        }

        string message = ss.SafeRemainingArgument;
        if (message.Length > actor.Gameworld.GetStaticInt("MaximumSayLength"))
        {
            actor.Send($"That is far too much to sing at any one time. Keep it under {actor.Gameworld.GetStaticInt("MaximumSayLength").ToString("N0", actor).ColourValue()} characters.");
            return;
        }

        List<string> splitMessage =
            message.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries)
                         .Select(x => x.Trim())
                         .Where(x => !string.IsNullOrWhiteSpace(x))
                         .ToList();
        if (!splitMessage.Any())
        {
            actor.OutputHandler.Send("What do you want to sing?");
            return;
        }

        message = splitMessage.Select(x => x.ProperSentences())
                                                    .ListToString(separator: "\n ", conjunction: "", twoItemJoiner: "\n ");

		using var speechOrigin = MagicSpeechContext.AuthorizeNativeSpeech(actor, "Sing", message, ss.RemainingArgument);
        actor.Body.Sing(null, message, emote);
    }

    [PlayerCommand("SingTo", "singto")]
    [RequiredCharacterState(CharacterState.Conscious)]
    [HelpInfo("singto", @"The #3singto#0 command sings to a particular visible person or object. The target receives the directed presentation while the song is still audible in the location.

Separate lyric lines with #6/#0, and put an optional parenthetical emote after the target and before the lyrics.

The syntax is:

	#3singto <target> <lyrics>#0
	#3singto <target> (<emote>) <lyrics>#0
	#3singto <target> <line one> / <line two>#0", AutoHelp.HelpArgOrNoArg)]
    protected static void SingTo(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        string target = ss.PopSpeech();
        IPerceivable ptarget = actor.Target(target);
        if (ptarget == null)
        {
            actor.OutputHandler.Send("You cannot see them to sing to.");
            return;
        }

        PlayerEmote emote = new(ss.PopParentheses(), actor);

        if (!emote.Valid)
        {
            actor.OutputHandler.Send(emote.ErrorMessage);
            return;
        }

        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("What do you want to sing?");
            return;
        }

        string message = ss.SafeRemainingArgument;
        if (message.Length > actor.Gameworld.GetStaticInt("MaximumSayLength"))
        {
            actor.Send($"That is far too much to sing at any one time. Keep it under {actor.Gameworld.GetStaticInt("MaximumSayLength").ToString("N0", actor).ColourValue()} characters.");
            return;
        }

        List<string> splitMessage =
            message.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries)
                         .Select(x => x.Trim())
                         .Where(x => !string.IsNullOrWhiteSpace(x))
                         .ToList();
        if (!splitMessage.Any())
        {
            actor.OutputHandler.Send("What do you want to sing?");
            return;
        }

        message = splitMessage.Select(x => x.ProperSentences())
                                                    .ListToString(separator: "\n ", conjunction: "", twoItemJoiner: "\n ");
		using var speechOrigin = MagicSpeechContext.AuthorizeNativeSpeech(actor, "Sing", message, ss.RemainingArgument);
        actor.Body.Sing(ptarget, message, emote);
    }

    [PlayerCommand("Talk", "talk", "talkto")]
    [DisplayOptions(CommandDisplayOptions.DisplayCommandWords)]
    [RequiredCharacterState(CharacterState.SleepingOrBetter)]
    [HelpInfo("talk", @"The #3talk#0 command is a conversational alternative to #3say#0. It uses your current language and accent, but has its own presentation style. Use #3talkto#0 when you want to direct the conversation at a visible person or object.

An optional parenthetical emote goes before the message. #3talk#0 does not take a target; use the #3talkto#0 alias for that form.

The syntax is:

	#3talk <message>#0
	#3talk (<emote>) <message>#0
	#3talkto <target> <message>#0
	#3talkto <target> (<emote>) <message>#0", AutoHelp.HelpArgOrNoArg)]
    protected static void Talk(ICharacter actor, string input)
    {
        StringStack ss = new(input);
        string argument = ss.PopSpeech();

        IPerceivable target = null;
        if (argument.Equals("talkto", StringComparison.InvariantCultureIgnoreCase))
        {
            if (ss.IsFinished)
            {
                actor.OutputHandler.Send("To whom do you want to talk?");
                return;
            }

            target = actor.Target(ss.PopSpeech());
            if (target == null)
            {
                actor.OutputHandler.Send("You do not see anyone or anything like that to talk to.");
                return;
            }
        }

        PlayerEmote emote = new(ss.PopParentheses(), actor);

        if (!emote.Valid)
        {
            actor.OutputHandler.Send(emote.ErrorMessage);
            return;
        }

        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("What do you want to say?");
            return;
        }

        string message = ss.SafeRemainingArgument;
        if (message.Length > actor.Gameworld.GetStaticInt("MaximumSayLength"))
        {
            actor.Send($"That is far too much to say at any one time. Keep it under {actor.Gameworld.GetStaticInt("MaximumSayLength").ToString("N0", actor).ColourValue()} characters.");
            return;
        }

		using var speechOrigin = MagicSpeechContext.AuthorizeNativeSpeech(actor, "Talk", message, ss.RemainingArgument);
        actor.Body.Talk(target, message, emote);
    }

    [PlayerCommand("Transmit", "transmit", "transmitwith")]
    [DisplayOptions(CommandDisplayOptions.DisplayCommandWords)]
    [RequiredCharacterState(CharacterState.Able)]
    [HelpInfo("transmit", @"The #3transmit#0 command sends speech through suitable transmitting equipment available to your character. It uses your current language and accent. Use #3transmitwith#0 to choose the specific item to operate when more than one transmitter is available.

The selected item must be something you can manipulate and must support manual transmission. A parenthetical emote may be placed before the message.

The syntax is:

	#3transmit <message>#0
	#3transmit (<emote>) <message>#0
	#3transmitwith <item> <message>#0
	#3transmitwith <item> (<emote>) <message>#0", AutoHelp.HelpArgOrNoArg)]
    protected static void Transmit(ICharacter actor, string input)
    {
        StringStack ss = new(input);
        string argument = ss.PopSpeech();

        IGameItem target = null;
        if (argument.Equals("transmitwith", StringComparison.InvariantCultureIgnoreCase))
        {
            if (ss.IsFinished)
            {
                actor.OutputHandler.Send("What do you want to transmit with?");
                return;
            }

            target = actor.TargetItem(ss.PopSpeech());
            if (target == null)
            {
                actor.OutputHandler.Send("You do not see anything like that to transmit with.");
                return;
            }

            if (!(target.GetItemType<ITransmit>()?.ManualTransmit ?? true))
            {
                actor.OutputHandler.Send("That is not something that you can transmit with.");
                return;
            }

            (bool truth, string error) = actor.CanManipulateItem(target);
            if (!truth)
            {
                actor.OutputHandler.Send(error);
                return;
            }
        }

        PlayerEmote emote = new(ss.PopParentheses(), actor);

        if (!emote.Valid)
        {
            actor.OutputHandler.Send(emote.ErrorMessage);
            return;
        }

        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("What do you want to say?");
            return;
        }

        string message = ss.SafeRemainingArgument;
        if (message.Length > actor.Gameworld.GetStaticInt("MaximumSayLength"))
        {
            actor.Send($"That is far too much to say at any one time. Keep it under {actor.Gameworld.GetStaticInt("MaximumSayLength").ToString("N0", actor).ColourValue()} characters.");
            return;
        }

        actor.Body.Transmit(target, message, emote);
    }

    [PlayerCommand("Dial", "dial")]
    [HelpInfo("dial",
        @"The #3dial#0 command is used to place a call on a connected telephone. Once the other party answers, use #3transmitwith <phone> <message>#0 to speak over the line. While a call is already connected, the same command sends in-call keypad digits instead of placing a new call. If the destination is already off the hook you will get a busy signal and remain off the hook until you #3hangup#0 or dial another number.

If exchanges have been linked together, you can dial another exchange by using its full prefix as an area code. Calls will ring out automatically after the destination exchange's configured maximum number of rings.
  
  The syntax is:
  
   	#3dial <phone> <number>#0
	#3dial <phone> <digits>#0", AutoHelp.HelpArgOrNoArg)]
    [RequiredCharacterState(CharacterState.Able)]
    protected static void Dial(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which telephone do you want to use?");
            return;
        }

        if (!TryGetTelephone(actor, ss.PopSpeech(), "use", out IGameItem item, out ITelephone telephone, out string error))
        {
            actor.OutputHandler.Send(error);
            return;
        }

        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which number do you want to dial?");
            return;
        }

        string number = ss.SafeRemainingArgument;
        if (!telephone.Dial(actor, number, out error))
        {
            actor.OutputHandler.Send(error);
            return;
        }

        actor.OutputHandler.Send(
            $"You dial {number.ColourCommand()} on {item.HowSeen(actor).ColourName()}.");
    }

    [PlayerCommand("Fax", "fax")]
    [HelpInfo("fax",
        @"The #3fax#0 command is used to scan a readable document into a connected fax machine and transmit it to another fax number. If the destination is a normal voice line, the far end will only hear modem-like screeching and the transmission will fail. Incoming faxes are queued in the machine if it has no paper or ink available to print them immediately.

The syntax is:

	#3fax <machine> <number> <document>#0", AutoHelp.HelpArgOrNoArg)]
    [RequiredCharacterState(CharacterState.Able)]
    protected static void Fax(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which fax machine do you want to use?");
            return;
        }

        if (!TryGetFaxMachine(actor, ss.PopSpeech(), "use", out IGameItem item, out IFaxMachine faxMachine, out string error))
        {
            actor.OutputHandler.Send(error);
            return;
        }

        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which number do you want to fax?");
            return;
        }

        string number = ss.PopSpeech();
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("What readable document do you want to fax?");
            return;
        }

        IGameItem documentItem = actor.TargetHeldItem(ss.SafeRemainingArgument);
        if (documentItem == null)
        {
            actor.OutputHandler.Send("You are not holding any readable document like that.");
            return;
        }

        IReadable readable = documentItem.GetItemType<IReadable>();
        if (readable == null)
        {
            actor.OutputHandler.Send($"{documentItem.HowSeen(actor, true)} is not something that can be faxed.");
            return;
        }

        if (!faxMachine.SendFax(actor, number, readable, out error))
        {
            actor.OutputHandler.Send(error);
            return;
        }

        actor.OutputHandler.Send(
            $"You send {documentItem.HowSeen(actor).ColourName()} as a fax to {number.ColourCommand()} using {item.HowSeen(actor).ColourName()}.");
    }

    [PlayerCommand("Answer", "answer")]
    [HelpInfo("answer",
        @"The #3answer#0 command is used to answer a ringing telephone. Once the call is connected, use #3transmitwith <phone> <message>#0 to speak over the line.

The syntax is:

	#3answer <phone>#0", AutoHelp.HelpArgOrNoArg)]
    [RequiredCharacterState(CharacterState.Able)]
    protected static void Answer(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which telephone do you want to answer?");
            return;
        }

        if (!TryGetTelephone(actor, ss.SafeRemainingArgument, "answer", out IGameItem item, out ITelephone telephone, out string error))
        {
            actor.OutputHandler.Send(error);
            return;
        }

        if (!telephone.Answer(actor, out error))
        {
            actor.OutputHandler.Send(error);
            return;
        }

        actor.OutputHandler.Send(
            $"You answer {item.HowSeen(actor).ColourName()}.");
    }

    [PlayerCommand("PickUp", "pickup")]
    [HelpInfo("pickup",
        @"The #3pickup#0 command is used to take a telephone off the hook without dialling. This will also answer or join a live call on the same line if one is present. Leaving a phone off the hook prevents incoming calls.

The syntax is:

	#3pickup <phone>#0", AutoHelp.HelpArgOrNoArg)]
    [RequiredCharacterState(CharacterState.Able)]
    protected static void PickUp(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which telephone do you want to pick up?");
            return;
        }

        if (!TryGetTelephone(actor, ss.SafeRemainingArgument, "pick up", out IGameItem item, out ITelephone telephone,
                out string error))
        {
            actor.OutputHandler.Send(error);
            return;
        }

        if (!telephone.PickUp(actor, out error))
        {
            actor.OutputHandler.Send(error);
            return;
        }

        actor.OutputHandler.Send($"You pick up {item.HowSeen(actor).ColourName()}.");
    }

    [PlayerCommand("HangUp", "hangup")]
    [HelpInfo("hangup",
        @"The #3hangup#0 command is used to end a call, stop a ringing telephone, or put an off-hook telephone back on the hook.

The syntax is:

	#3hangup <phone>#0", AutoHelp.HelpArgOrNoArg)]
    [RequiredCharacterState(CharacterState.Able)]
    protected static void HangUp(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which telephone do you want to hang up?");
            return;
        }

        if (!TryGetTelephone(actor, ss.SafeRemainingArgument, "hang up", out IGameItem item, out ITelephone telephone,
                out string error))
        {
            actor.OutputHandler.Send(error);
            return;
        }

        if (!telephone.HangUp(actor, out error))
        {
            actor.OutputHandler.Send(error);
            return;
        }

        actor.OutputHandler.Send(
            $"You hang up {item.HowSeen(actor).ColourName()}.");
    }

    private static bool TryGetTelephone(ICharacter actor, string targetText, string verb, out IGameItem item,
        out ITelephone telephone, out string error)
    {
        item = actor.TargetItem(targetText);
        if (item == null)
        {
            telephone = null;
            error = $"You do not see any telephone like that to {verb}.";
            return false;
        }

        (bool truth, string manipulationError) = actor.CanManipulateItem(item);
        if (!truth)
        {
            telephone = null;
            error = manipulationError;
            return false;
        }

        telephone = item.GetItemType<ITelephone>();
        if (telephone == null)
        {
            error = $"{item.HowSeen(actor, true)} is not a telephone.";
            return false;
        }

        if (!telephone.SupportsVoiceCalls)
        {
            error = $"{item.HowSeen(actor, true)} cannot be used for voice calls.";
            return false;
        }

		if (telephone is IImplant)
		{
			error = "Implant telephones must be controlled through their wearer's neural interface.";
			return false;
		}

        error = string.Empty;
        return true;
    }

    private static bool TryGetFaxMachine(ICharacter actor, string targetText, string verb, out IGameItem item,
        out IFaxMachine faxMachine, out string error)
    {
        item = actor.TargetItem(targetText);
        if (item == null)
        {
            faxMachine = null;
            error = $"You do not see any fax machine like that to {verb}.";
            return false;
        }

        (bool truth, string manipulationError) = actor.CanManipulateItem(item);
        if (!truth)
        {
            faxMachine = null;
            error = manipulationError;
            return false;
        }

        faxMachine = item.GetItemType<IFaxMachine>();
        if (faxMachine == null)
        {
            error = $"{item.HowSeen(actor, true)} is not a fax machine.";
            return false;
        }

        error = string.Empty;
        return true;
    }

    [PlayerCommand("Tell", "tell", "sayto")]
    [DisplayOptions(CommandDisplayOptions.DisplayCommandWords)]
    [RequiredCharacterState(CharacterState.Conscious)]
    [HelpInfo("tell", @"The #3tell#0 command speaks directly to a visible person or object. It still uses ordinary speech, so others nearby may hear it; it is not a private communication channel.

Use the #3sayto#0 alias for the same command. A parenthetical emote after the target can describe the delivery of the message.

The syntax is:

	#3tell <target> <message>#0
	#3tell <target> (<emote>) <message>#0
	#3sayto <target> <message>#0", AutoHelp.HelpArgOrNoArg)]
    protected static void Tell(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        string target = ss.PopSpeech();

        PlayerEmote emote = new(ss.PopParentheses(), actor);

        if (!emote.Valid)
        {
            actor.OutputHandler.Send(emote.ErrorMessage);
            return;
        }

        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("What do you want to tell them?");
            return;
        }

        string message = ss.SafeRemainingArgument;
        if (message.Length > actor.Gameworld.GetStaticInt("MaximumSayLength"))
        {
            actor.Send($"That is far too much to say at any one time. Keep it under {actor.Gameworld.GetStaticInt("MaximumSayLength").ToString("N0", actor).ColourValue()} characters.");
            return;
        }

        IPerceivable ptarget = actor.Target(target);
        if (ptarget == null)
        {
            actor.OutputHandler.Send("You cannot see them to tell.");
            return;
        }

		using var speechOrigin = MagicSpeechContext.AuthorizeNativeSpeech(actor, "Say", message, ss.RemainingArgument);
        actor.Body.Say(ptarget, message, emote);
    }

	[PlayerCommand("SignTo", "signto")]
	[DisplayOptions(CommandDisplayOptions.DisplayCommandWords)]
	[RequiredCharacterState(CharacterState.Conscious)]
	[HelpInfo("signto", @"The #3signto#0 command visually directs a signed message to a visible person or object. It is not private: anyone nearby who can see you may recognise it.

	#3signto <target> <message>#0
	#3signto <target> (<emote>) <message>#0", AutoHelp.HelpArgOrNoArg)]
	protected static void SignTo(ICharacter actor, string input)
	{
		var ss = new StringStack(input.RemoveFirstWord());
		var targetText = ss.PopSpeech();
		var emote = new PlayerEmote(ss.PopParentheses(), actor);
		if (!emote.Valid)
		{
			actor.OutputHandler.Send(emote.ErrorMessage);
			return;
		}
		if (targetText.Length == 0 || ss.IsFinished)
		{
			actor.OutputHandler.Send("Whom do you want to sign to, and what do you want to sign?");
			return;
		}
		var target = actor.Target(targetText);
		if (target is null)
		{
			actor.OutputHandler.Send("You cannot see anyone or anything like that to sign to.");
			return;
		}
		var message = ss.SafeRemainingArgument;
		if (message.Length > actor.Gameworld.GetStaticInt("MaximumSayLength"))
		{
			actor.OutputHandler.Send($"That is far too much to sign at one time. Keep it under {actor.Gameworld.GetStaticInt("MaximumSayLength").ToString("N0", actor).ColourValue()} characters.");
			return;
		}
		actor.Body.Sign(target, message, emote);
	}

    [PlayerCommand("Shout", "shout", "shoutat")]
    [DisplayOptions(CommandDisplayOptions.DisplayCommandWords)]
    [RequiredCharacterState(CharacterState.Conscious)]
    [HelpInfo("shout", @"The #3shout#0 command sends forceful speech that carries farther than ordinary conversation. Use #3shoutat#0 to direct that shout at a visible person or object.

Your current language and accent are used. A parenthetical emote can be placed before the shouted message.

The syntax is:

	#3shout <message>#0
	#3shout (<emote>) <message>#0
	#3shoutat <target> <message>#0
	#3shoutat <target> (<emote>) <message>#0", AutoHelp.HelpArgOrNoArg)]
    protected static void Shout(ICharacter actor, string input)
    {
        StringStack ss = new(input);
        string argument = ss.PopSpeech();

        IPerceivable target = null;
        if (argument.Equals("shoutat", StringComparison.InvariantCultureIgnoreCase))
        {
            if (ss.IsFinished)
            {
                actor.OutputHandler.Send("At whom do you want to shout?");
                return;
            }

            target = actor.Target(ss.PopSpeech());
            if (target == null)
            {
                actor.OutputHandler.Send("You do not see anyone or anything like that to shout at.");
                return;
            }
        }

        PlayerEmote emote = new(ss.PopParentheses(), actor);

        if (!emote.Valid)
        {
            actor.OutputHandler.Send(emote.ErrorMessage);
            return;
        }

        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("What do you want to shout?");
            return;
        }

        string message = ss.SafeRemainingArgument;
        if (message.Length > actor.Gameworld.GetStaticInt("MaximumSayLength"))
        {
            actor.Send($"That is far too much to say at any one time. Keep it under {actor.Gameworld.GetStaticInt("MaximumSayLength").ToString("N0", actor).ColourValue()} characters.");
            return;
        }

		using var speechOrigin = MagicSpeechContext.AuthorizeNativeSpeech(actor, "Shout", message, ss.RemainingArgument);
        actor.Body.Shout(target, message, emote);
    }

    [PlayerCommand("Alert", "alert")]
    [HelpInfo("alert",
        @"The #3alert#0 command sends a loud non-language alert, like a shout, whistle, howl or other urgent vocalisation, to nearby rooms. NPC AIs can react to hearing alerts.

The syntax is:

	#3alert#0 - uses your stored alert emote or the race/global default
	#3alert <emote>#0 - sends a one-time alert emote
	#3alert show#0 - shows your current alert settings
	#3alert set <emote>#0 - stores your default in-room alert emote
	#3alert setdistant <emote>#0 - stores your nearby-room alert echo; use #6{0}#0 for the direction
	#3alert clear#0 - clears your in-room alert emote
	#3alert cleardistant#0 - clears your nearby-room alert echo
	#3alert clearall#0 - clears both stored alert emotes

Your in-room emote uses normal emote syntax. If you omit the #6@#0 token, your short description is automatically inserted at the start.", AutoHelp.HelpArg)]
    [DisplayOptions(CommandDisplayOptions.DisplayCommandWords)]
    [RequiredCharacterState(CharacterState.Conscious)]
    protected static void Alert(ICharacter actor, string input)
    {
        var ss = new StringStack(input.RemoveFirstWord());
        if (ss.IsFinished)
        {
            AlertUtilities.DoAlert(actor);
            return;
        }

        switch (ss.PeekSpeech().ToLowerInvariant())
        {
            case "show":
                ss.PopSpeech();
                AlertShow(actor);
                return;
            case "set":
            case "setlocal":
            case "setemote":
                ss.PopSpeech();
                AlertSet(actor, ss);
                return;
            case "setdistant":
            case "setfar":
            case "setremote":
                ss.PopSpeech();
                AlertSetDistant(actor, ss);
                return;
            case "clear":
            case "clearlocal":
                ss.PopSpeech();
                actor.CustomAlertEmote = null;
                actor.OutputHandler.Send("You clear your custom ALERT emote. You will now use your AI, race or global default.");
                return;
            case "cleardistant":
            case "clearfar":
            case "clearremote":
                ss.PopSpeech();
                actor.CustomDistantAlertEmote = null;
                actor.OutputHandler.Send("You clear your custom distant ALERT echo. You will now use your AI, race or global default.");
                return;
            case "clearall":
                ss.PopSpeech();
                actor.CustomAlertEmote = null;
                actor.CustomDistantAlertEmote = null;
                actor.OutputHandler.Send("You clear both of your custom ALERT emotes. You will now use your AI, race or global defaults.");
                return;
        }

        var emoteText = ss.SafeRemainingArgument;
        if (!AlertUtilities.ValidateStoredAlertEmote(emoteText, actor, out var error))
        {
            actor.OutputHandler.Send(error);
            return;
        }

        AlertUtilities.DoAlert(actor, emoteText);
    }

    private static void AlertShow(ICharacter actor)
    {
        var sb = new StringBuilder();
        sb.AppendLine("ALERT Emotes".GetLineWithTitle(actor, Telnet.Cyan, Telnet.BoldWhite));
        sb.AppendLine();
        sb.AppendLine($"Custom Local: {actor.CustomAlertEmote?.ColourCommand() ?? "None".ColourError()}");
        sb.AppendLine($"Custom Distant: {actor.CustomDistantAlertEmote?.ColourCommand() ?? "None".ColourError()}");
        sb.AppendLine($"Race Local: {actor.Race.DefaultAlertEmote?.ColourCommand() ?? "None".ColourError()}");
        sb.AppendLine($"Race Distant: {actor.Race.DefaultDistantAlertEmote?.ColourCommand() ?? "None".ColourError()}");
        sb.AppendLine();
        sb.AppendLine($"Effective Local: {AlertUtilities.ResolveAlertEmote(actor).ColourCommand()}");
        sb.AppendLine($"Effective Distant: {AlertUtilities.ResolveDistantAlertEmote(actor).ColourCommand()}");
        actor.OutputHandler.Send(sb.ToString());
    }

    private static void AlertSet(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("What emote do you want to use for your default ALERT?");
            return;
        }

        var emoteText = ss.SafeRemainingArgument;
        if (!AlertUtilities.ValidateStoredAlertEmote(emoteText, actor, out var error))
        {
            actor.OutputHandler.Send(error);
            return;
        }

        actor.CustomAlertEmote = emoteText;
        actor.OutputHandler.Send($"Your default ALERT emote is now {actor.CustomAlertEmote.ColourCommand()}.");
    }

    private static void AlertSetDistant(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("What distant echo do you want people in nearby rooms to receive? Use #6{0}#0 for the direction text.".SubstituteANSIColour());
            return;
        }

        var emoteText = ss.SafeRemainingArgument;
        if (!AlertUtilities.ValidateStoredDistantAlertEmote(emoteText, actor, out var error))
        {
            actor.OutputHandler.Send(error);
            return;
        }

        actor.CustomDistantAlertEmote = emoteText;
        actor.OutputHandler.Send($"Your distant ALERT echo is now {actor.CustomDistantAlertEmote.ColourCommand()}.");
    }

    [PlayerCommand("LoudSay", "loudsay", "loudtell")]
    [DisplayOptions(CommandDisplayOptions.DisplayCommandWords)]
    [RequiredCharacterState(CharacterState.Conscious)]
    [HelpInfo("loudsay", @"The #3loudsay#0 command speaks loudly in your current location. It is useful when you want a more forceful delivery without using the longer-ranging #3shout#0 or #3yell#0 commands.

Use #3loudtell#0 to direct the loud speech at a visible target. A parenthetical emote can describe the delivery.

The syntax is:

	#3loudsay <message>#0
	#3loudsay (<emote>) <message>#0
	#3loudtell <target> <message>#0
	#3loudtell <target> (<emote>) <message>#0", AutoHelp.HelpArgOrNoArg)]
    protected static void LoudSay(ICharacter actor, string input)
    {
        StringStack ss = new(input);
        string argument = ss.PopSpeech();

        IPerceivable target = null;
        if (argument.Equals("loudtell", StringComparison.InvariantCultureIgnoreCase))
        {
            if (ss.IsFinished)
            {
                actor.OutputHandler.Send("Who do you want to tell loudly?");
                return;
            }

            target = actor.Target(ss.PopSpeech());
            if (target == null)
            {
                actor.OutputHandler.Send("You do not see anyone or anything like that to tell loudly.");
                return;
            }
        }

        PlayerEmote emote = new(ss.PopParentheses(), actor);

        if (!emote.Valid)
        {
            actor.OutputHandler.Send(emote.ErrorMessage);
            return;
        }

        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("What do you want to say loudly?");
            return;
        }

        string message = ss.SafeRemainingArgument;
        if (message.Length > actor.Gameworld.GetStaticInt("MaximumSayLength"))
        {
            actor.Send($"That is far too much to say at any one time. Keep it under {actor.Gameworld.GetStaticInt("MaximumSayLength").ToString("N0", actor).ColourValue()} characters.");
            return;
        }

		using var speechOrigin = MagicSpeechContext.AuthorizeNativeSpeech(actor, "LoudSay", message, ss.RemainingArgument);
        actor.Body.LoudSay(target, message, emote);
    }

    [PlayerCommand("Yell", "yell", "yellat")]
    [DisplayOptions(CommandDisplayOptions.DisplayCommandWords)]
    [RequiredCharacterState(CharacterState.Conscious)]
    [HelpInfo("yell", @"The #3yell#0 command projects speech as a yell, carrying it farther than normal conversation. Use #3yellat#0 to direct the yell at a visible person or object.

Your current language and accent apply. You can attach a parenthetical emote before the words to describe the action.

The syntax is:

	#3yell <message>#0
	#3yell (<emote>) <message>#0
	#3yellat <target> <message>#0
	#3yellat <target> (<emote>) <message>#0", AutoHelp.HelpArgOrNoArg)]
    protected static void Yell(ICharacter actor, string input)
    {
        StringStack ss = new(input);
        string argument = ss.PopSpeech();

        IPerceivable target = null;
        if (argument.Equals("yellat", StringComparison.InvariantCultureIgnoreCase))
        {
            if (ss.IsFinished)
            {
                actor.OutputHandler.Send("At whom do you want to yell?");
                return;
            }

            target = actor.Target(ss.PopSpeech());
            if (target == null)
            {
                actor.OutputHandler.Send("You do not see anyone or anything like that to yell at.");
                return;
            }
        }

        PlayerEmote emote = new(ss.PopParentheses(), actor);

        if (!emote.Valid)
        {
            actor.OutputHandler.Send(emote.ErrorMessage);
            return;
        }

        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("What do you want to yell?");
            return;
        }

        string message = ss.SafeRemainingArgument;
        if (message.Length > actor.Gameworld.GetStaticInt("MaximumSayLength"))
        {
            actor.Send($"That is far too much to say at any one time. Keep it under {actor.Gameworld.GetStaticInt("MaximumSayLength").ToString("N0", actor).ColourValue()} characters.");
            return;
        }

		using var speechOrigin = MagicSpeechContext.AuthorizeNativeSpeech(actor, "Yell", message, ss.RemainingArgument);
        actor.Body.Yell(target, message, emote);
    }

    [PlayerCommand("Whisper", "whisper", "whisperto")]
    [DisplayOptions(CommandDisplayOptions.DisplayCommandWords)]
    [RequiredCharacterState(CharacterState.SleepingOrBetter)]
    [HelpInfo("whisper", @"The #3whisper#0 command speaks quietly. Use #3whisperto#0 to direct the whisper at a visible person or object; nearby characters may still hear it according to the normal perception rules.

Whispers use your current language and accent. A parenthetical emote can be placed before the whispered message.

The syntax is:

	#3whisper <message>#0
	#3whisper (<emote>) <message>#0
	#3whisperto <target> <message>#0
	#3whisperto <target> (<emote>) <message>#0", AutoHelp.HelpArgOrNoArg)]
    protected static void Whisper(ICharacter actor, string input)
    {
        StringStack ss = new(input);
        string argument = ss.PopSpeech();

        IPerceivable target = null;
        if (argument.Equals("whisperto", StringComparison.InvariantCultureIgnoreCase))
        {
            if (ss.IsFinished)
            {
                actor.OutputHandler.Send("To whom do you want to whisper?");
                return;
            }

            target = actor.Target(ss.PopSpeech());
            if (target == null)
            {
                actor.OutputHandler.Send("You do not see anyone or anything like that to whisper to.");
                return;
            }
        }

        PlayerEmote emote = new(ss.PopParentheses(), actor);

        if (!emote.Valid)
        {
            actor.OutputHandler.Send(emote.ErrorMessage);
            return;
        }

        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("What do you want to say?");
            return;
        }

        string message = ss.SafeRemainingArgument;
        if (message.Length > actor.Gameworld.GetStaticInt("MaximumSayLength"))
        {
            actor.Send($"That is far too much to say at any one time. Keep it under {actor.Gameworld.GetStaticInt("MaximumSayLength").ToString("N0", actor).ColourValue()} characters.");
            return;
        }

		using var speechOrigin = MagicSpeechContext.AuthorizeNativeSpeech(actor, "Whisper", message, ss.RemainingArgument);
        actor.Body.Whisper(target, message, emote);
    }

	[PlayerCommand("OOC", "ooc")]
	[HelpInfo("ooc",
		@"This command is used to communicate in an out of character manner with players nearby in your current location. In a RouteRoom, it reaches only the local audible area rather than the entire route. Any usage of this command is considered to be you, the player, communicating with other people and not your character. This command should be reserved for helping new players and urgent clarifications of mistakes only. Overuse of this command is very poor form.

The syntax is simply #3OOC <your message>#0 to send a message to everyone nearby.", AutoHelp.HelpArg)]
    protected static void OOC(ICharacter actor, string input)
    {
        string message = input.RemoveFirstWord();
        if (string.IsNullOrEmpty(message))
        {
            actor.OutputHandler.Send("What is it that you wish to say out of character?");
            return;
        }

        if (message.Length > 350)
        {
            actor.Send("That is far too much to say at any one time. Keep it under 350 characters.");
            return;
        }

		foreach (ICharacter ch in actor.Location.CharactersInSpatialVicinity(actor))
        {
            ch.OutputHandler.Send(
                $"{(ch == actor ? "You say" : $"{actor.HowSeen(ch, true)} says")} out of character, \"{message.ProperSentences().NormaliseSpacing().Trim().Fullstop()}\"");
        }
    }

	private const string BoardHelpPlayer =
		@"The board command allows you to interact with discussion boards that are immediately nearby. In order to see the list of posts on a board, simply LOOK at it.

You can use the following syntax with this command:

	#3board look [<board>]#0 - shows a list of posts on a particular board
	#3board read <##>#0 - reads the specified board post
	#3board write <title>#0 - drops you into an editor to make a post
	#3board delete <##>#0 - deletes a board post you authored";

	private const string BoardHelpAdmin =
		@"The board command can be used either to interact with an immediately nearby discussion board item or to view boards, including ones that have no in-game item presence. See the BOARDS command for a list of board.

#6Note: Consider POSSESSing an appropriate NPC when making a post to an in-room board#0.

You can use the following syntax with this command:

	#3board look <board>#0 - shows a list of posts on a particular board
	#3board posts <board>#0 - view all posts on a specified board
	#3board read <board> <##>#0 - views a particular board post
	#3board read <##>#0 - reads the specified board post from an in-room board
	#3board write <title>#0 - drops you into an editor to make a post to an in-room board
	#3board delete <##>#0 - deletes a board post
	#3board view <##>#0 - views a post for a virtual board
	#3board create <name> <calendar>#0 - creates a new board";

    [PlayerCommand("Board", "board")]
    [RequiredCharacterState(CharacterState.Conscious)]
    [NoMovementCommand]
    [NoHideCommand]
    [HelpInfo("board", BoardHelpPlayer, AutoHelp.HelpArgOrNoArg, BoardHelpAdmin)]
    protected static void Board(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        switch (ss.PopSpeech().ToLowerInvariant())
        {
            case "read":
                BoardRead(actor, ss);
                return;
            case "write":
                BoardWrite(actor, ss);
                return;
            case "delete":
            case "del":
            case "remove":
            case "rem":
                BoardDelete(actor, ss);
                return;
            case "look":
                BoardLook(actor, ss);
                return;
            case "list":
            case "posts":
                if (!actor.IsAdministrator())
                {
                    goto default;
                }

                BoardList(actor, ss);
                break;
            case "view":
                if (!actor.IsAdministrator())
                {
                    goto default;
                }

                BoardView(actor, ss);
                break;
            case "create":
            case "new":
                if (!actor.IsAdministrator())
                {
                    goto default;
                }

                BoardCreate(actor, ss);
                break;
            default:
                actor.Send((actor.IsAdministrator() ? BoardHelpAdmin : BoardHelpPlayer).SubstituteANSIColour());
                return;
        }
    }

    private static void BoardLook(ICharacter actor, StringStack input)
    {
        IBoardItem boardItem = null;
		if (input.IsFinished)
		{
			List<IBoardItem> boards = actor.Location
				.GameItemsInImmediateVicinity(actor)
				.Where(x => actor.CanSee(x))
				.SelectNotNull(x => x.GetItemType<IBoardItem>())
				.ToList();
            if (boards.Count == 0)
            {
                actor.OutputHandler.Send("There are no boards here.");
                return;
            }

            if (boards.Count > 1)
            {
                var choices = string.Join("\n", boards.Select(x => $"\t{x.Parent.HowSeen(actor)}"));
                actor.OutputHandler.Send($"There are the following boards here that you could look at:\n\n{choices}");
                return;
            }

            boardItem = boards[0];
        }
        else
        {
            IGameItem target = actor.TargetLocalItem(input.SafeRemainingArgument);
            if (target is null)
            {
                actor.OutputHandler.Send("You don't see anything like that here.");
                return;
            }

            boardItem = target.GetItemType<IBoardItem>();
            if (boardItem is null)
            {
                actor.OutputHandler.Send($"Unfortunately, {target.HowSeen(actor)} is not a board that you can look at.");
                return;
            }
        }

        if (boardItem.CanViewBoard.Execute<bool?>(actor) == false)
        {
            actor.OutputHandler.Send(boardItem.CantViewBoardEcho.SubstituteANSIColour());
            return;
        }

        if (!boardItem.Board.Posts.Any())
        {
            actor.OutputHandler.Send($"That board does not currently have any posts.");
            return;
        }

        StringBuilder sb = new();
        sb.AppendLine($"Showing posts for {boardItem.Parent.HowSeen(actor)}:\n");
        int i = 1;
        foreach (IBoardPost post in BoardPostsInDisplayOrder(boardItem))
        {
            sb.AppendLine($"\t{i++.ToString("N0", actor)}) {post.Title.SubstituteANSIColour().ColourIfNotColoured(Telnet.BoldWhite)}{Telnet.RESET}");
        }

        actor.OutputHandler.Send(sb.ToString());
    }

    private static void BoardDelete(ICharacter actor, StringStack input)
    {
		IBoardItem board = actor.Location
			.GameItemsInImmediateVicinity(actor)
			.SelectNotNull(x => x.GetItemType<IBoardItem>())
			.FirstOrDefault();
        if (board is null)
        {
            actor.OutputHandler.Send("There is not a discussion board present in your location.");
            return;
        }

        if (board.CanViewBoard.Execute<bool?>(actor) == false)
        {
            actor.OutputHandler.Send(board.CantViewBoardEcho.SubstituteANSIColour());
            return;
        }

        if (input.IsFinished)
        {
            actor.OutputHandler.Send("What number post on the board would you like to delete?");
            return;
        }

        if (!int.TryParse(input.SafeRemainingArgument, out int value))
        {
            actor.OutputHandler.Send("That is not a valid number.");
            return;
        }

        IBoardPost post = BoardPostsInDisplayOrder(board).ElementAtOrDefault(value - 1);
        if (post is null)
        {
            actor.OutputHandler.Send("There is no such post on that board.");
            return;
        }

        if (!actor.IsAdministrator() && post.AuthorId != CharacterInstanceIdentityComparer.IdentityId(actor))
        {
            actor.OutputHandler.Send($"The post {post.Title.ColourName()} (#{post.Id.ToStringN0(actor)}) was not authored by you and so you cannot delete it.");
            return;
        }

        board.Board.DeletePost(post);
        actor.OutputHandler.Send($"You delete the post {post.Title.ColourName()} (#{post.Id.ToStringN0(actor)}).");
    }

    private static void BoardCreate(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("What name do you want to give to your new board?");
            return;
        }

        string name = ss.PopSpeech().TitleCase();
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which calendar do you want to use for displaying in-game dates for posts on this board?");
            return;
        }

        ICalendar calendar = actor.Gameworld.Calendars.GetByIdOrNames(ss.PopSpeech());
        if (calendar is null)
        {
            actor.OutputHandler.Send($"There is no calendar identified by the text \"{ss.Last.ColourCommand()}\".");
            return;
        }

        using (new FMDB())
        {
            Models.Board dbBoard = new()
            {
                Name = name,
                ShowOnLogin = true,
                CalendarId = calendar.Id,
            };
            FMDB.Context.Boards.Add(dbBoard);
            FMDB.Context.SaveChanges();
            Board board = new(dbBoard, actor.Gameworld);
            actor.Gameworld.Add(board);
            actor.OutputHandler.Send($"You create a new board with ID #{dbBoard.Id.ToString("N0", actor)} called {name.ColourName()} and controlled by the {calendar.Name.ColourName()} calendar.");
        }
    }

    private static void BoardRead(ICharacter actor, StringStack input)
    {
		IBoardItem board = actor.Location
			.GameItemsInImmediateVicinity(actor)
			.SelectNotNull(x => x.GetItemType<IBoardItem>())
			.FirstOrDefault();
        if (board is null)
        {
            actor.OutputHandler.Send("There is not a discussion board present in your location.");
            return;
        }

        if (board.CanViewBoard.Execute<bool?>(actor) == false)
        {
            actor.OutputHandler.Send(board.CantViewBoardEcho.SubstituteANSIColour());
            return;
        }

        if (input.IsFinished)
        {
            actor.OutputHandler.Send("What number post on the board would you like to read?");
            return;
        }

        if (!int.TryParse(input.SafeRemainingArgument, out int value))
        {
            actor.OutputHandler.Send("That is not a valid number.");
            return;
        }

        IBoardPost post = BoardPostsInDisplayOrder(board).ElementAtOrDefault(value - 1);
        if (post is null)
        {
            actor.OutputHandler.Send("There is no such post on that board.");
            return;
        }

        StringBuilder sb = new();
        sb.AppendLine(post.Title.ColourName());
        if (post.InGameDateTime is not null)
        {
            sb.AppendLine(
                $"Posted: {post.InGameDateTime.ToString(CalendarDisplayMode.Short, TimeDisplayTypes.Short).ColourValue()}");
        }

        if (actor.IsAdministrator())
        {
            sb.AppendLine($"Real Time: {post.PostTime.GetLocalDateString(actor, true).ColourValue()}");
            sb.AppendLine($"Author: {post.AuthorName.ColourName()}");
            if (!string.IsNullOrEmpty(post.AuthorShortDescription))
            {
                sb.AppendLine($"SDesc: {post.AuthorShortDescription.ColourCharacter()}");
            }
        }
        else
        {
            if (board.ShowAuthorName)
            {
                sb.AppendLine($"Author: {post.AuthorName.ColourName()}");
            }

            if (board.ShowAuthorShortDescription && !string.IsNullOrEmpty(post.AuthorShortDescription))
            {
                sb.AppendLine($"Author: {post.AuthorShortDescription.ColourCharacter()}");
            }
        }

        sb.AppendLine();
        sb.AppendLine(post.Text.SubstituteANSIColour().Wrap(actor.InnerLineFormatLength));
        if (board.ShowAuthorDescription && !string.IsNullOrEmpty(post.AuthorFullDescription))
        {
            sb.AppendLine();
            sb.AppendLine("Author Description:");
            sb.AppendLine();
            sb.AppendLine(post.AuthorFullDescription.Wrap(actor.InnerLineFormatLength, "\t"));
        }

        actor.OutputHandler.Send(sb.ToString());
    }

    private static void BoardWrite(ICharacter actor, StringStack input)
    {
		IBoardItem board = actor.Location
			.GameItemsInImmediateVicinity(actor)
			.SelectNotNull(x => x.GetItemType<IBoardItem>())
			.FirstOrDefault();
        if (board is null)
        {
            actor.OutputHandler.Send("There is not a discussion board present in your location.");
            return;
        }

        if (board.CanPostToBoard.Execute<bool?>(actor) == false)
        {
            actor.OutputHandler.Send(board.CantPostToBoardEcho.SubstituteANSIColour());
            return;
        }

        if (input.IsFinished)
        {
            actor.OutputHandler.Send("What title do you want to give to your board post?");
            return;
        }

        if (input.SafeRemainingArgument.Length > 200)
        {
            actor.OutputHandler.Send("Post titles must be under 200 characters in length.");
            return;
        }

        actor.OutputHandler.Send("Enter the post in the editor below.");
        actor.EditorMode(PostAction, CancelAction, 1.0,
            suppliedArguments: new object[] { actor, input.SafeRemainingArgument, board });
    }

    private static IOrderedEnumerable<IBoardPost> BoardPostsInDisplayOrder(IBoardItem board)
    {
        return board.Board.Posts.OrderByDescending(x => x.PostTime)
                                  .ThenByDescending(x => x.Id);
    }

    private static void CancelAction(IOutputHandler handler, object[] args)
    {
        handler.Send("You decide not to make a board post.");
    }

    private static void PostAction(string text, IOutputHandler handler, object[] args)
    {
        if (text.Length > 5000)
        {
            handler.Send("Board posts must be under 5000 characters in length.");
            return;
        }

        ICharacter actor = (ICharacter)args[0];
        string title = ((string)args[1]).TitleCase();
        IBoardItem board = (IBoardItem)args[2];

        IBoardItem currentBoard = actor.Location.GameItemsInImmediateVicinity(actor)
            .SelectNotNull(x => x.GetItemType<IBoardItem>())
            .FirstOrDefault(x => ReferenceEquals(x.Parent, board.Parent));
        if (currentBoard is null)
        {
            handler.Send("You can no longer reach that board, so your post was not submitted.");
            return;
        }

        if (currentBoard.CanPostToBoard.Execute<bool?>(actor) == false)
        {
            handler.Send(currentBoard.CantPostToBoardEcho.SubstituteANSIColour());
            return;
        }

        currentBoard.Board.MakeNewPost(actor, title, text);
        handler.Send($"You successfully make your post {title.ColourName()}.");
    }

    private static void BoardView(ICharacter actor, StringStack input)
    {
        if (input.IsFinished)
        {
            actor.Send("Which post do you want to view?");
            return;
        }

        if (!long.TryParse(input.SafeRemainingArgument, out long value))
        {
            actor.Send("That is not a valid ID for a post to view.");
            return;
        }

        IBoardPost post = actor.Gameworld.Boards.SelectMany(x => x.Posts).FirstOrDefault(x => x.Id == value);
        if (post == null)
        {
            actor.Send("There is no post like that to view.");
            return;
        }

        StringBuilder sb = new();
        sb.AppendLine(
            $"Post #{post.Id.ToString("N0", actor)} by {post.AuthorName?.Colour(Telnet.Magenta) ?? "System".Colour(Telnet.BoldYellow)} on {actor.Gameworld.Boards.First(x => x.Posts.Contains(post)).Name.Colour(Telnet.Green)}");
        sb.AppendLine($"Title: {post.Title.Colour(Telnet.Cyan)}");
        sb.AppendLine($"When (OOC): {post.PostTime.GetLocalDate(actor).ToString("G", actor).ColourValue()}");
        sb.AppendLine(
            $"When (IC): {post.InGameDateTime?.ToString(CalendarDisplayMode.Short, TimeDisplayTypes.Immortal).ColourValue() ?? "Unspecified".ColourError()}");
        sb.AppendLine();
        sb.AppendLine(post.Text.SubstituteANSIColour().Wrap(actor.InnerLineFormatLength));
        actor.Send(sb.ToString());
    }

    private static void BoardList(ICharacter actor, StringStack input)
    {
        if (input.IsFinished)
        {
            actor.Send("Which board do you want to list posts for?");
            return;
        }

        IBoard board = actor.Gameworld.Boards.GetByName(input.PopSpeech());
        if (board == null)
        {
            actor.Send("There is no board like that.");
            return;
        }

        if (!board.Posts.Any())
        {
            actor.Send($"The {board.Name.Colour(Telnet.Green)} board has no posts.");
            return;
        }

        uint offset = 0U;
        if (!input.IsFinished && !uint.TryParse(input.SafeRemainingArgument, out offset))
        {
            actor.Send("That is not a valid offset for this board.");
            return;
        }

        if (offset >= board.Posts.Count())
        {
            actor.Send("There are not that many posts on that board.");
            return;
        }

        List<IBoardPost> offsetPosts = board.Posts.Reverse().Skip((int)offset).ToList();
        List<IBoardPost> posts = offsetPosts.Take(actor.Account.PageLength - 3).ToList();
        StringBuilder sb = new();
        sb.AppendLine($"The {board.Name.Colour(Telnet.Green)} board has the following posts:");
        foreach (IBoardPost post in posts)
        {
            string leadin =
                $"#{post.Id} - {post.AuthorName?.Colour(Telnet.BoldGreen) ?? "System".Colour(Telnet.BoldYellow)}: ";
            sb.AppendLine(post.Title.Length + leadin.RawTextLength() <= actor.LineFormatLength
                ? $"{leadin}{post.Title}"
                : $"{leadin}{post.Title.RawTextSubstring(0, actor.Account.LineFormatLength - leadin.RawTextLength() - 3)}...");
        }

        if (offsetPosts.Count != posts.Count)
        {
            sb.AppendLine(
                $"Use the command {$"show {board.Name.ToLowerInvariant()} {offset + posts.Count:N0}".Colour(Telnet.Yellow)} to view the next page of posts.");
        }

        actor.Send(sb.ToString());
    }

    [PlayerCommand("Boards", "boards")]
    [CommandPermission(PermissionLevel.JuniorAdmin)]
    [HelpInfo("boards", @"The #3boards#0 command lists every discussion board configured in the game and the number of posts on each. It is an administrative overview; use #3board#0 to inspect or maintain individual boards and their posts.

The syntax is:

	#3boards#0", AutoHelp.HelpArg)]
    protected static void Boards(ICharacter actor, string input)
    {
        StringBuilder sb = new("There are the following boards available:\n");
        foreach (IBoard board in actor.Gameworld.Boards)
        {
            sb.AppendLine($"\t{board.Name} - {board.Posts.Count():N0} posts");
        }

        actor.Send(sb.ToString());
    }
}
