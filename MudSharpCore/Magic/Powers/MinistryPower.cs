#nullable enable

using MudSharp.Commands.Modules;
using MudSharp.Effects.Concrete;
using MudSharp.Models;
using MudSharp.RPG.Influences;

namespace MudSharp.Magic.Powers;

/// <summary>A school power that uses an existing timed ministry or an offer of surety.
/// The influence service owns the case, consent, timing and any exchange of standing.</summary>
public sealed partial class MinistryPower : MagicPowerBase
{
	public override string PowerType => "Ministry";
	public override string DatabaseType => "ministry";
	public long ScaleId { get; }
	public string RiteKey { get; }
	public string Verb { get; private set; }
	public override IEnumerable<string> Verbs => [Verb];

	public static void RegisterLoader()
	{
		MagicPowerFactory.RegisterLoader("ministry", (row, world) => new MinistryPower(row, world));
		MagicPowerFactory.RegisterBuilderLoader("ministry", (world, school, name, actor, args) =>
		{
			var scaleName = args.PopSpeech();
			var key = args.PopSpeech().ToLowerInvariant();
			if (!args.IsFinished || world.Influences is not InfluenceService service ||
			    service.Find(scaleName) is not { } scale || !scale.Rules.Rites.TryGetValue(key, out var rite) ||
			    !Supports(rite, school) || !ValidVerb(key) ||
			    world.MagicPowers.Any(x => x.School == school && x.Verbs.Any(v => v.EqualTo(key))) ||
			    world.MagicPowers.OfType<MinistryPower>().Any(x => x.Binds(scale.Row.Id, key)))
			{
				actor.OutputHandler.Send("Specify an influence scale and an unbound ministry or surety rite belonging to this school.");
				return null;
			}

			return new MinistryPower(world, school, name, scale.Row.Id, key, rite);
		});
	}

	private MinistryPower(MagicPower row, IFuturemud world) : base(row, world)
	{
		var xml = XElement.Parse(row.Definition);
		ScaleId = (long?)xml.Element("ScaleId") ?? 0;
		RiteKey = xml.Element("Rite")?.Value.Trim().ToLowerInvariant() ?? string.Empty;
		Verb = xml.Element("Verb")?.Value.Trim().ToLowerInvariant() ?? RiteKey;
		if (ScaleId <= 0 || string.IsNullOrWhiteSpace(RiteKey) || !ValidVerb(Verb))
			throw new FormatException("A ministry requires a valid scale ID, rite and invocation verb.");
		if (InvocationCosts.Any() || BodilyCost is not null || StunUpkeep is not null)
			throw new FormatException("Configure a ministry's exchange on its rite, without a second power price.");
		LoadEchoes(xml);
	}

	private MinistryPower(IFuturemud world, IMagicSchool school, string name, long scaleId, string key, InfluenceRite rite)
		: base(world, school, name)
	{
		ScaleId = scaleId;
		RiteKey = Verb = key;
		Blurb = rite.Description;
		_showHelpText = rite.Description;
		DoDatabaseInsert();
	}

	private static bool ValidVerb(string verb) => verb.Length > 0 && verb.All(c => char.IsLetterOrDigit(c) || c == '-') &&
		!verb.EqualToAny("cast", "rite", "spells", "spell", "spellhelp", "powers", "help", "gather", "vancian",
			"practice", "area", "quiet", "formula");

	private static bool Supports(InfluenceRite rite, IMagicSchool school) =>
		rite.SchoolId == school.Id && (InfluenceService.IsMinistry(rite) || rite.Kind == InfluenceRiteKind.Surety);

	internal bool Binds(long scaleId, string key) => ScaleId == scaleId && RiteKey.EqualTo(key);

	internal InfluenceService.Scale? BoundScale => (Gameworld.Influences as InfluenceService)?.Scales
		.FirstOrDefault(x => x.Row.Id == ScaleId);

	private InfluenceRite? BoundRite => BoundScale?.Rules.Rites.GetValueOrDefault(RiteKey);
	protected override ProgVariableTypes InvocationTargetType => BoundRite?.Kind == InfluenceRiteKind.ItemMinistry
		? ProgVariableTypes.Item : ProgVariableTypes.Character;

	public override bool IsVisibleTo(ICharacter actor) =>
		base.IsVisibleTo(actor) && Gameworld.Influences is InfluenceService service &&
		BoundScale is { Active: true } scale && scale.Applies(actor) &&
		scale.Rules.Rites.TryGetValue(RiteKey, out var rite) && Supports(rite, School) && service.KnowsRite(actor, rite);

	// Both the initial action and the final response must still be authorised for this exact target.
	internal bool CanPerform(ICharacter actor, IPerceivable target) =>
		actor.Capabilities.Any(x => x.School == School) && actor.Powers.Contains(this) &&
		!actor.AffectedBy<CommandDelayMagicPower>(this) && CanInvokePower(actor, target) &&
		MagicInterdictionHelper.GetInterdiction(actor, target, School, false) is null;

	public override void UseCommand(ICharacter actor, string verb, StringStack command)
	{
		if (!Verb.EqualTo(verb) || !IsVisibleTo(actor) || !actor.Powers.Contains(this))
		{
			actor.OutputHandler.Send("You do not know that power.");
			return;
		}

		if (MudSharp.Construction.RoomPolicyRules.PowerDenial(this, actor, []) is { } denial)
		{
			actor.OutputHandler.Send(denial);
			return;
		}

		if (!HandleGeneralUseRestrictions(actor)) return;
		if (command.IsFinished)
		{
			actor.OutputHandler.Send(ShowHelp(actor));
			return;
		}

		InfluenceModule.PerformMinistryPower(actor, this, command);
	}

	public override string ShowHelp(ICharacter voyeur)
	{
		var help = new StringBuilder(base.ShowHelp(voyeur));
		if (BoundRite is not { } rite) return help.ToString();

		var target = rite.Kind == InfluenceRiteKind.ItemMinistry ? "<item>" : "<person>";
		help.AppendLine();
		help.AppendLine($"Syntax: {$"{School.SchoolVerb} {Verb} {target}".ColourCommand()}");
		if (InfluenceService.IsMinistry(rite))
			help.AppendLine($"Time required: {TimeSpan.FromSeconds(rite.DurationSeconds).Describe(voyeur).ColourValue()}");
		else
			help.AppendLine($"The other person must use {"accept rite".ColourCommand()} within one minute.");
		return help.ToString().TrimEnd();
	}

	protected override XElement SaveDefinition()
	{
		var root = new XElement("Definition", new XElement("ScaleId", ScaleId),
			new XElement("Rite", RiteKey), new XElement("Verb", Verb));
		SaveEchoes(root);
		AddBaseDefinition(root);
		return root;
	}

	protected override void ShowSubtype(ICharacter actor, StringBuilder sb)
	{
		sb.AppendLine($"Verb: {Verb.ColourCommand()}");
		sb.AppendLine($"Scale: {BoundScale?.Row.Name.ColourName() ?? "Missing".ColourError()} (#{ScaleId.ToString("N0", actor)})");
		sb.AppendLine($"Rite: {RiteKey.ColourName()}");
		if (BoundRite is { } rite) sb.AppendLine(InfluenceService.DescribeRite(rite, actor));
		ShowEchoes(actor, sb);
	}

	protected override string SubtypeHelpText =>
		"""
			#3verb <word>#0 - sets the command for this ministry
			#3startecho <emote|none>#0 - starts a rite or makes an offer
			#3stepecho <seconds> <emote|none>#0 - adds, replaces or removes a step in a timed rite
			#3endecho <emote|none>#0 - completes the rite successfully
			#3cancelecho <emote|none>#0 - interrupts the rite or ends an unsuccessful offer
			#6$0#0 is the officiant and #6$1#0 is the person or item. Use #6[lang=Name]"words"#0 to prefer a spoken language.
		""";

	public override bool BuildingCommand(ICharacter actor, StringStack command)
	{
		var setting = command.PopForSwitch();
		switch (setting)
		{
			case "startecho":
			case "stepecho":
			case "endecho":
			case "cancelecho":
				return BuildingCommandEcho(actor, setting, command);
			case "verb":
				var verb = command.PopSpeech().ToLowerInvariant();
				if (!command.IsFinished || !ValidVerb(verb) || Gameworld.MagicPowers.Any(x =>
					    x.School == School && x != this && x.Verbs.Any(v => v.EqualTo(verb))))
				{
					actor.OutputHandler.Send("Choose one unused power verb in this school.");
					return false;
				}

				Verb = verb;
				Changed = true;
				actor.OutputHandler.Send($"Use {Verb.ColourCommand()} to perform this ministry.");
				return true;
			case "school":
				actor.OutputHandler.Send("A ministry belongs to the school of its bound rite.");
				return false;
			case "cost":
			case "bodilycost":
			case "stunupkeep":
				actor.OutputHandler.Send("The bound rite controls the terms of this ministry.");
				return false;
			default:
				return base.BuildingCommand(actor, command.GetUndo());
		}
	}
}
