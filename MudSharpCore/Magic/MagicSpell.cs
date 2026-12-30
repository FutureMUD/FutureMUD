using JetBrains.Annotations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MudSharp.Body.Traits;
using MudSharp.Commands.Trees;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Effects.Concrete;
using MudSharp.Framework.Save;
using MudSharp.FutureProg.Variables;
using MudSharp.GameItems.Inventory;
using MudSharp.GameItems.Inventory.Plans;
using MudSharp.PerceptionEngine.Lists;
using MudSharp.RPG.Checks;
using MudSharp.RPG.Law;
using System.Net;
using MudSharp.Magic.Vancian;
using MudSharp.Magic.Casting;

#nullable enable
#nullable disable warnings

namespace MudSharp.Magic;

public partial class MagicSpell : SaveableItem, IMagicSpell, IControlledMagicSpell
{
	public string? StockIdentity { get; private set; }
    public MagicSpell(Models.MagicSpell spell, IFuturemud gameworld)
    {
        Gameworld = gameworld;
        _id = spell.Id;
		SpellLevel = spell.SpellLevel;
		ScrollInscriptionAllowed = spell.ScrollInscriptionAllowed;
        _name = spell.Name;
        Blurb = spell.Blurb;
        Description = spell.Description;
        ExclusiveDelay = TimeSpan.FromSeconds(spell.ExclusiveDelay);
        NonExclusiveDelay = TimeSpan.FromSeconds(spell.NonExclusiveDelay);
        AppliedEffectsAreExclusive = spell.AppliedEffectsAreExclusive;
        School = Gameworld.MagicSchools.Get(spell.MagicSchoolId);
        SpellKnownProg = Gameworld.FutureProgs.Get(spell.SpellKnownProgId);
        EffectDurationExpression = Gameworld.TraitExpressions.Get(spell.EffectDurationExpressionId ?? 0);
        MinimumSuccessThreshold = (Outcome)spell.MinimumSuccessThreshold;

        CastingTrait = Gameworld.Traits.Get(spell.CastingTraitDefinitionId ?? 0);
        OpposedTrait = Gameworld.Traits.Get(spell.ResistingTraitDefinitionId ?? 0);
        CastingDifficulty = (Difficulty)spell.CastingDifficulty;
        OpposedDifficulty = spell.ResistingDifficulty.HasValue ? (Difficulty)spell.ResistingDifficulty : default;

        CastingEmote = spell.CastingEmote;
        FailCastingEmote = spell.FailCastingEmote;
        TargetEmote = spell.TargetEmote;
        TargetResistedEmote = spell.TargetResistedEmote;
        CastingEmoteFlags = (OutputFlags)spell.CastingEmoteFlags;
        TargetEmoteFlags = (OutputFlags)spell.TargetEmoteFlags;
        TargetNullEmote = spell.TargetNullEmote;

        XElement definition = XElement.Parse(spell.Definition);
		InfluenceScale = definition.Element("InfluenceScale")?.Value;
		StockIdentity = definition.Element("StockIdentity")?.Value;
		LoadGradeProfile(definition);
        if (definition.Element("NoTrigger") == null)
        {
            Trigger = SpellTriggerFactory.LoadTrigger(definition.Element("Trigger"), this);
        }

        foreach (XElement cost in definition.Element("Costs").Elements())
        {
            _castingCosts[Gameworld.MagicResources.Get(long.Parse(cost.Attribute("resource").Value))] =
                Gameworld.TraitExpressions.Get(long.Parse(cost.Attribute("expression").Value));
        }

        foreach (XElement effect in definition.Element("Effects").Elements())
        {
            _spellEffects.Add(SpellEffectFactory.LoadEffect(effect, this));
        }

        foreach (XElement effect in definition.Element("CasterEffects").Elements())
        {
            _casterSpellEffects.Add(SpellEffectFactory.LoadEffect(effect, this));
        }

        InventoryPlanTemplate = new InventoryPlanTemplate(definition.Element("Plan"), gameworld);
    }

    public MagicSpell(string name, IMagicSchool school)
    {
        Gameworld = school.Gameworld;
        School = school;
        _name = name;
        Blurb = "An undescribed magic spell";
        Description = "An undescribed magic spell";
        ExclusiveDelay = TimeSpan.Zero;
        NonExclusiveDelay = TimeSpan.Zero;
        AppliedEffectsAreExclusive = true;
        SpellKnownProg = Gameworld.FutureProgs.GetByName("AlwaysFalse");
        InventoryPlanTemplate = new InventoryPlanTemplate(Gameworld,
            new List<IInventoryPlanPhaseTemplate>
                { new InventoryPlanPhaseTemplate(1, Enumerable.Empty<IInventoryPlanAction>()) });

        CastingEmoteFlags = OutputFlags.Normal;
        TargetEmoteFlags = OutputFlags.Normal;
        MinimumSuccessThreshold = Outcome.Fail;

        using (new FMDB())
        {
            Models.MagicSpell dbitem = new()
            {
                Name = name,
                Blurb = Blurb,
                Description = Description,
                ExclusiveDelay = ExclusiveDelay.TotalSeconds,
                NonExclusiveDelay = NonExclusiveDelay.TotalSeconds,
                MagicSchoolId = School.Id,
                SpellKnownProgId = SpellKnownProg.Id,
                CastingTraitDefinitionId = CastingTrait?.Id,
                ResistingTraitDefinitionId = OpposedTrait?.Id,
                CastingDifficulty = (int)CastingDifficulty,
                ResistingDifficulty = (int?)OpposedDifficulty,
                EffectDurationExpressionId = EffectDurationExpression?.Id,
                AppliedEffectsAreExclusive = AppliedEffectsAreExclusive,
                TargetNullEmote = TargetNullEmote,
                CastingEmote = CastingEmote,
                FailCastingEmote = FailCastingEmote,
                TargetEmote = TargetEmote,
                TargetResistedEmote = TargetResistedEmote,
                CastingEmoteFlags = (int)CastingEmoteFlags,
                TargetEmoteFlags = (int)TargetEmoteFlags,
                MinimumSuccessThreshold = (int)MinimumSuccessThreshold,
                Definition = SaveDefinition().ToString()
            };
            FMDB.Context.MagicSpells.Add(dbitem);
            FMDB.Context.SaveChanges();
            _id = dbitem.Id;
        }
    }

    public MagicSpell(MagicSpell rhs, string name)
    {
        Gameworld = rhs.Gameworld;
		InfluenceScale = rhs.InfluenceScale;
        School = rhs.School;
        _name = name;
        Blurb = rhs.Blurb;
		StockIdentity = rhs.StockIdentity;
		GradeProfile = rhs.GradeProfile;
		PracticeInventoryPlanTemplate = rhs.PracticeInventoryPlanTemplate is null ? null :
			new InventoryPlanTemplate(rhs.PracticeInventoryPlanTemplate.SaveToXml(), Gameworld);
		_gradeLoadError = rhs._gradeLoadError;
		_unreadableGradeProfile = rhs._unreadableGradeProfile is null ? null : new XElement(rhs._unreadableGradeProfile);
		SpellLevel = rhs.SpellLevel;
		ScrollInscriptionAllowed = rhs.ScrollInscriptionAllowed;
        Description = rhs.Description;
        AppliedEffectsAreExclusive = rhs.AppliedEffectsAreExclusive;
        ExclusiveDelay = rhs.ExclusiveDelay;
        NonExclusiveDelay = rhs.NonExclusiveDelay;
        SpellKnownProg = rhs.SpellKnownProg;
        Trigger = SpellTriggerFactory.LoadTrigger(rhs.Trigger.SaveToXml(), this);
        CastingTrait = rhs.CastingTrait;
        CastingDifficulty = rhs.CastingDifficulty;
        OpposedDifficulty = rhs.OpposedDifficulty;
        OpposedTrait = rhs.OpposedTrait;
        EffectDurationExpression = rhs.EffectDurationExpression;
        MinimumSuccessThreshold = rhs.MinimumSuccessThreshold;
        InventoryPlanTemplate = new InventoryPlanTemplate(rhs.InventoryPlanTemplate.SaveToXml(), Gameworld);

        foreach (IMagicSpellEffectTemplate effect in rhs.SpellEffects)
        {
            _spellEffects.Add(SpellEffectFactory.LoadEffect(effect.SaveToXml(), this));
        }

        foreach (IMagicSpellEffectTemplate effect in rhs.CasterSpellEffects)
        {
            _casterSpellEffects.Add(SpellEffectFactory.LoadEffect(effect.SaveToXml(), this));
        }

        CastingEmote = rhs.CastingEmote;
        FailCastingEmote = rhs.FailCastingEmote;
        TargetEmote = rhs.TargetEmote;
        TargetResistedEmote = rhs.TargetResistedEmote;
        CastingEmoteFlags = rhs.CastingEmoteFlags;
        TargetEmoteFlags = rhs.TargetEmoteFlags;
        TargetNullEmote = rhs.TargetNullEmote;

        foreach (KeyValuePair<IMagicResource, ITraitExpression> resource in rhs._castingCosts)
        {
            _castingCosts[resource.Key] = resource.Value;
        }

        using (new FMDB())
        {
            Models.MagicSpell dbitem = new()
            {
                Name = Name,
				SpellLevel = SpellLevel,
				ScrollInscriptionAllowed = ScrollInscriptionAllowed,
                Blurb = Blurb,
                Description = Description,
                ExclusiveDelay = ExclusiveDelay.TotalSeconds,
                NonExclusiveDelay = NonExclusiveDelay.TotalSeconds,
                MagicSchoolId = School.Id,
                SpellKnownProgId = SpellKnownProg.Id,
                CastingTraitDefinitionId = CastingTrait?.Id,
                ResistingTraitDefinitionId = OpposedTrait?.Id,
                CastingDifficulty = (int)CastingDifficulty,
                ResistingDifficulty = (int?)OpposedDifficulty,
                EffectDurationExpressionId = EffectDurationExpression?.Id,
                AppliedEffectsAreExclusive = AppliedEffectsAreExclusive,
                TargetNullEmote = TargetNullEmote,
                CastingEmote = CastingEmote,
                FailCastingEmote = FailCastingEmote,
                TargetEmote = TargetEmote,
                TargetResistedEmote = TargetResistedEmote,
                CastingEmoteFlags = (int)CastingEmoteFlags,
                TargetEmoteFlags = (int)TargetEmoteFlags,
                MinimumSuccessThreshold = (int)MinimumSuccessThreshold,
                Definition = SaveDefinition().ToString()
            };
            FMDB.Context.MagicSpells.Add(dbitem);
            FMDB.Context.SaveChanges();
            _id = dbitem.Id;
        }
    }

    private XElement SaveDefinition()
    {
        return new XElement("Spell",
			InfluenceScale is null ? null : new XElement("InfluenceScale", InfluenceScale),
			StockIdentity is null ? null : new XElement("StockIdentity", StockIdentity),
            SaveGradeProfile(),
            Trigger?.SaveToXml() ?? new XElement("NoTrigger"),
            new XElement("Costs",
                from cost in _castingCosts
                select new XElement("Cost", new XAttribute("resource", cost.Key.Id),
                    new XAttribute("expression", cost.Value.Id))
            ),
            new XElement("Effects",
                from effect in _spellEffects
                select effect.SaveToXml()
            ),
            new XElement("CasterEffects",
                from effect in _casterSpellEffects
                select effect.SaveToXml()
            ),
            InventoryPlanTemplate.SaveToXml()
        );
    }

    #region Overrides of FrameworkItem

    public override string FrameworkItemType => "MagicSpell";

    #endregion

    #region Overrides of SaveableItem

    public override void Save()
    {
        Models.MagicSpell dbitem = FMDB.Context.MagicSpells.Find(Id);
        dbitem.Name = Name;
		dbitem.SpellLevel = SpellLevel;
		dbitem.ScrollInscriptionAllowed = ScrollInscriptionAllowed;
        dbitem.Blurb = Blurb;
        dbitem.Description = Description;
        dbitem.ExclusiveDelay = ExclusiveDelay.TotalSeconds;
        dbitem.NonExclusiveDelay = NonExclusiveDelay.TotalSeconds;
        dbitem.MagicSchoolId = School.Id;
        dbitem.SpellKnownProgId = SpellKnownProg.Id;
        dbitem.CastingTraitDefinitionId = CastingTrait?.Id;
        dbitem.ResistingTraitDefinitionId = OpposedTrait?.Id;
        dbitem.CastingDifficulty = (int)CastingDifficulty;
        dbitem.ResistingDifficulty = (int?)OpposedDifficulty;
        dbitem.EffectDurationExpressionId = EffectDurationExpression?.Id;
        dbitem.CastingEmote = CastingEmote;
        dbitem.FailCastingEmote = FailCastingEmote;
        dbitem.TargetEmote = TargetEmote;
        dbitem.TargetResistedEmote = TargetResistedEmote;
        dbitem.TargetNullEmote = TargetNullEmote;
        dbitem.CastingEmoteFlags = (int)CastingEmoteFlags;
        dbitem.TargetEmoteFlags = (int)TargetEmoteFlags;
        dbitem.MinimumSuccessThreshold = (int)MinimumSuccessThreshold;
        dbitem.AppliedEffectsAreExclusive = AppliedEffectsAreExclusive;
        dbitem.Definition = SaveDefinition().ToString();
        Changed = false;
    }

    #endregion

    #region Implementation of IEditableItem

    private const string BuildingCommandHelp = @"You can use the following options with this command:

	#3name <name>#0 - renames this spell
	#3blurb <text>#0 - the summary text that appears in the SPELLS output
	#3description#0 - drops you into an editor for a more detailed description
	#3school <school>#0 - changes the school of this spell
	#3prog <prog>#0 - sets the prog that controls a character knowing the spell
	#3level <non-negative integer>#0 - sets the base spell level, including level zero
	#3scroll <true|false>#0 - enables or revokes new and existing scroll activation
	#3scrollcheck#0 - lists scroll snapshot compatibility diagnostics
	#3exclusivedelay <seconds>#0 - sets the post-cast lockout of all spells
	#3nonexclusivedelay <seconds>#0 - sets the post-cast lockout of same school spells
	#3trigger new <type> [...]#0 - changes the trigger for the spell to a new type
	#3trigger set ...#0 - changes properties of the trigger. See individual trigger help.
	#3effect add <type> [...]#0 - adds a new effect to the spell
	#3effect remove <##>#0 - removes an effect from the spell
	#3effect <##> ...#0 - changes the properties of a spell effect
	#3castereffect add <type> [...]#0 - adds a new caster-only effect to the spell
	#3castereffect remove <##>#0 - removes a caster-only effect from the spell
	#3castereffect <##> ...#0 - changes the properties of a caster-only spell effect
	#3material add held|wielded|inroom|consumed|consumedliquid ...#0 - adds a new material requirement to this spell
	#3material delete <#>#0 - deletes a material requirement
	#3plan carried <#> on|off#0 - restricts a consumed material to direct inventory
	#3plan add retained <tag> <quantity>#0 - requires an item without consuming or moving it
	#3plan required <#> <boolean(character) prog>|none#0 - true requires payment; none always requires it
	#3plan optional <#> on|off#0 - omits unavailable optional casting materials
	#3plan grade <#> <grade 1-7>|all#0 - consumes this material only at the selected grade, or every grade
	#3plan ranks <#> <offset -6..0> <rank 0 tag> ... <highest rank tag>#0 - requires a component rank based on selected grade; tags must form an ascending hierarchy and cover all seven grades
	#3plan ranks <#> none#0 - removes selected-grade rank requirements
	#3cost <resource> <trait expression>#0 - sets the trait expression for casting cost for a resource
	#3cost <resource> remove#0 - removes a casting cost for a resource
	#3castemote <emote>#0 - sets the cast emote. $0 is caster, $1 is target (if any)
	#3targetemote <emote>#0 - sets the target emote. $0 is caster, $1 is target (if any)
	#3failcastemote <emote>#0 - sets the fail cast emote. $0 is caster, $1 is target (if any)
	#3targetresistemote <emote>#0 - sets the target resist emote. $0 is caster, $1 is target (if any)
	#3targetnullemote <emote>#0 - sets a self-only emote if the target trigger fails to find a target. $0 is the caster.
	#3emoteflags <flags>#0 - changes the output flags for the casting emotes
	#3targetemoteflags <flags>#0 - changes the output flags for the target emotes
	#3trait <skill/attribute>#0 - sets the trait used for casting this spell
	#3difficulty <difficulty>#0 - sets the difficulty of casting this spell
	#3threshold <outcome>#0 - sets the minimum success threshold for casting the spell
	#3resist none#0 - makes this spell not resisted
	#3resist <trait> <difficulty>#0 - makes this spell resisted by a trait check
	#3duration <trait expression>#0 - sets the trait expression that controls effect duration
	#3exclusiveeffect#0 - toggles whether effects are exclusive (and overwrite) or not (and stack)";

    public bool BuildingCommand(ICharacter actor, StringStack command)
    {
		if (command.PeekSpeech().EqualTo("grades"))
		{
			command.PopSpeech();
			return BuildingCommandGrades(actor, command);
		}
        switch (command.PopForSwitch())
        {
            case "level":
                if (!int.TryParse(command.SafeRemainingArgument, out var level) || level < 0) { actor.OutputHandler.Send("Supply a non-negative base spell level."); return false; }
                SpellLevel = level; Changed = true; actor.OutputHandler.Send($"Base spell level set to {level.ToString("N0", actor)}. Existing preparations with a different base level are suspended."); return true;
            case "scroll":
                if (!bool.TryParse(command.SafeRemainingArgument, out var scroll)) { actor.OutputHandler.Send("Use scroll true or scroll false."); return false; }
                ScrollInscriptionAllowed = scroll; Changed = true; actor.OutputHandler.Send($"Scroll inscription/activation enabled: {scroll.ToColouredString()}."); return true;
            case "scrollcheck":
                var errors = ScrollSpellCompatibility.Errors(this);
                actor.OutputHandler.Send(errors.Count == 0 ? "This spell supports stored numerical scroll snapshots." : string.Join("\n", errors)); return false;
            case "name":
                return BuildingCommandName(actor, command);
            case "blurb":
            case "summary":
                return BuildingCommandBlurb(actor, command);
            case "exclusiveeffect":
                return BuildingCommandExclusiveEffect(actor);
            case "description":
            case "desc":
                return BuildingCommandDescription(actor);
            case "threshold":
                return BuildingCommandThreshold(actor, command);
            case "school":
                return BuildingCommandSchool(actor, command);
            case "prog":
                return BuildingCommandProg(actor, command);
            case "exclusivedelay":
                return BuildingCommandExclusiveDelay(actor, command);
            case "nonexclusivedelay":
                return BuildingCommandNonExclusiveDelay(actor, command);
            case "trigger":
                return BuildingCommandTrigger(actor, command);
            case "effect":
                return BuildingCommandEffect(actor, command);
            case "castereffect":
                return BuildingCommandCasterEffect(actor, command);
            case "plan":
            case "material":
                return BuildingCommandPlan(actor, command);
            case "cost":
                return BuildingCommandCost(actor, command);
            case "targetnullemote":
                return BuildingCommandTargetNullEmote(actor, command);
            case "castemote":
                return BuildingCommandCastEmote(actor, command);
            case "targetemote":
                return BuildingCommandTargetEmote(actor, command);
            case "failcastemote":
                return BuildingCommandFailCastEmote(actor, command);
            case "targetresistemote":
                return BuildingCommandTargetResistEmote(actor, command);
            case "emoteflags":
                return BuildingCommandEmoteFlags(actor, command);
            case "targetemoteflags":
                return BuildingCommandTargetEmoteFlags(actor, command);
            case "trait":
                return BuildingCommandTrait(actor, command);
            case "difficulty":
                return BuildingCommandDifficulty(actor, command);
            case "resist":
                return BuildingCommandResist(actor, command);
            case "duration":
                return BuildingCommandDuration(actor, command);
            default:
                actor.OutputHandler.Send(BuildingCommandHelp.SubstituteANSIColour());
                return false;
        }
    }

    private bool BuildingCommandCasterEffect(ICharacter actor, StringStack command)
    {
        switch (command.PopSpeech().ToLowerInvariant())
        {
            case "add":
            case "new":
            case "create":
                return BuildingCommandCasterEffectAdd(actor, command);
            case "remove":
            case "rem":
            case "delete":
            case "del":
                return BuildingCommandCasterEffectDelete(actor, command);
        }

        if (string.IsNullOrEmpty(command.Last) || !int.TryParse(command.Last, out int value))
        {
            actor.OutputHandler.Send(
                "You must specify ADD, REMOVE, or the # of a spell effect that you want to edit.");
            return false;
        }

        if (_casterSpellEffects.Count == 0)
        {
            actor.OutputHandler.Send(
                "There are not currently any caster spell effects on this spell for you to edit. You must add one first.");
            return false;
        }

        if (value < 1 || value > _casterSpellEffects.Count)
        {
            actor.OutputHandler.Send(
                $"You must enter a number between {1.ToString("N0", actor).ColourValue()} and {_casterSpellEffects.Count.ToString("N0", actor).ColourValue()}.");
            return false;
        }

        IMagicSpellEffectTemplate effect = _casterSpellEffects[value - 1];
        return effect.BuildingCommand(actor, command);
    }

    private bool BuildingCommandCasterEffectDelete(ICharacter actor, StringStack command)
    {
        if (_casterSpellEffects.Count == 0)
        {
            actor.OutputHandler.Send(
                "There are not currently any caster spell effects on this spell for you to remove.");
            return false;
        }

        if (command.IsFinished || !int.TryParse(command.SafeRemainingArgument, out int value))
        {
            actor.OutputHandler.Send(
                "You must specify the number of a caster spell effect that you wish to remove.");
            return false;
        }

        if (value < 1 || value > _casterSpellEffects.Count)
        {
            actor.OutputHandler.Send(
                $"You must enter a number between {1.ToString("N0", actor).ColourValue()} and {_casterSpellEffects.Count.ToString("N0", actor).ColourValue()}.");
            return false;
        }

        IMagicSpellEffectTemplate effect = _casterSpellEffects[value - 1];
        _casterSpellEffects.RemoveAt(value - 1);
        Changed = true;
        actor.OutputHandler.Send(
            $"You remove the {value.ToOrdinal().ColourValue()} caster spell effect: {effect.Show(actor)}");
        return true;
    }

    private bool BuildingCommandCasterEffectAdd(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                $"Which effect type do you want to set up for this spell?\nThe valid options are: {SpellEffectFactory.MagicEffectTypes.Select(x => x.ColourValue()).ListToString()}.");
            return false;
        }

        (IMagicSpellEffectTemplate effect, string error) = SpellEffectFactory.LoadEffectFromBuilderInput(command.PopSpeech(), command, this);
        if (effect == null)
        {
            actor.OutputHandler.Send(error);
            return false;
        }

        _casterSpellEffects.Add(effect);
        Changed = true;
        actor.OutputHandler.Send(
            $"The {Name.Colour(School.PowerListColour)} spell now has the following caster-only effect (#{_casterSpellEffects.Count.ToString("N0", actor)}):\n{effect.Show(actor)}");
        return true;
    }

    private bool BuildingCommandExclusiveEffect(ICharacter actor)
    {
        AppliedEffectsAreExclusive = !AppliedEffectsAreExclusive;
        Changed = true;
        if (AppliedEffectsAreExclusive)
        {
            actor.OutputHandler.Send(
                "The effects applied by this spell are now exclusive, and will overwrite rather than stack.");
        }
        else
        {
            actor.OutputHandler.Send(
                "The effects applied by this spell are no longer exclusive, and will stack rather than overwrite.");
        }

        return true;
    }

    private bool BuildingCommandThreshold(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                $"What would you like to set as the minimum threshold needed for success on the casting check? The valid values are {Enum.GetValues<Outcome>().Except(new List<Outcome> { Outcome.None, Outcome.NotTested }).Select(x => x.DescribeColour()).ListToString()}.");
            return false;
        }

        if (!command.SafeRemainingArgument.TryParseEnum<Outcome>(out Outcome outcome) ||
            outcome.In(Outcome.None, Outcome.NotTested))
        {
            actor.OutputHandler.Send(
                $"That is not a valid outcome. The valid values are {Enum.GetValues<Outcome>().Except(new List<Outcome> { Outcome.None, Outcome.NotTested }).Select(x => x.DescribeColour()).ListToString()}.");
            return false;
        }

        MinimumSuccessThreshold = outcome;
        Changed = true;
        actor.OutputHandler.Send(
            $"The casting test for this spell will now require a minimum threshold of {outcome.DescribeColour()} to be considered a successful cast.");
        return true;
    }

    private bool BuildingCommandResist(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "You must either specify 'none' to make this spell have no resist check, or specify a trait to be used for the resistance check.");
            return false;
        }

        if (command.PeekSpeech().EqualToAny("none", "clear", "delete"))
        {
            OpposedDifficulty = null;
            OpposedTrait = null;
            Changed = true;
            actor.OutputHandler.Send("This spell will no longer afford its targets a resistance check.");
            return false;
        }

        ITraitDefinition trait = Gameworld.Traits.GetByIdOrName(command.PopSpeech());
        if (trait == null)
        {
            actor.OutputHandler.Send("There is no such trait.");
            return false;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send("You must specify a difficulty for the target's resistance check.");
            return false;
        }

        if (!command.SafeRemainingArgument.TryParseEnum<Difficulty>(out Difficulty difficutly))
        {
            actor.OutputHandler.Send(
                "That is not a valid difficulty. Please see SHOW DIFFICULTIES for a list of difficulties.");
            return false;
        }

        OpposedTrait = trait;
        OpposedDifficulty = difficutly;
        Changed = true;
        actor.OutputHandler.Send(
            $"This spell will now have its targets make a {difficutly.Describe().ColourValue()} check with the {trait.Name.ColourName()} trait.");
        return true;
    }

    private bool BuildingCommandDifficulty(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What difficulty do you want to set for the casting roll?");
            return false;
        }

        if (!command.SafeRemainingArgument.TryParseEnum<Difficulty>(out Difficulty difficulty))
        {
            actor.OutputHandler.Send(
                "That is not a valid difficulty. See SHOW DIFFICULTIES for a list of difficulties.");
            return false;
        }

        CastingDifficulty = difficulty;
        Changed = true;
        actor.OutputHandler.Send($"It will now be {difficulty.Describe().ColourValue()} to cast this spell.");
        return true;
    }

    private bool BuildingCommandTrait(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which trait do you want to use for the check for casting this spell?");
            return false;
        }

        ITraitDefinition trait = Gameworld.Traits.GetByIdOrName(command.SafeRemainingArgument);
        if (trait == null)
        {
            actor.OutputHandler.Send("There is no such trait.");
            return false;
        }

        CastingTrait = trait;
        Changed = true;
        actor.OutputHandler.Send($"This spell will now use the {trait.Name.ColourValue()} trait for casting checks.");
        return true;
    }

    private bool BuildingCommandTargetEmoteFlags(ICharacter actor, StringStack command)
    {
        OutputFlags flags = OutputFlags.Normal;
        while (!command.IsFinished)
        {
            if (!command.PopSpeech().TryParseEnum<OutputFlags>(out OutputFlags flag))
            {
                actor.OutputHandler.Send(
                    $"Unfortunately {command.Last.ColourName()} is not a valid output flag. The valid flags are {OutputFlags.Normal.GetSingleFlags().Select(x => x.DescribeEnum().ColourName()).ListToString()}.");
            }

            flags |= flag;
        }

        Changed = true;
        TargetEmoteFlags = flags;
        actor.OutputHandler.Send(
            $"The target emote will now have the following flags: {flags.DescribeEnum(colour: Telnet.Cyan)}.");
        return true;
    }

    private bool BuildingCommandEmoteFlags(ICharacter actor, StringStack command)
    {
        OutputFlags flags = OutputFlags.Normal;
        while (!command.IsFinished)
        {
            if (!command.PopSpeech().TryParseEnum<OutputFlags>(out OutputFlags flag))
            {
                actor.OutputHandler.Send(
                    $"Unfortunately {command.Last.ColourName()} is not a valid output flag. The valid flags are {OutputFlags.Normal.GetSingleFlags().Select(x => x.DescribeEnum().ColourName()).ListToString()}.");
            }

            flags |= flag;
        }

        Changed = true;
        CastingEmoteFlags = flags;
        actor.OutputHandler.Send(
            $"The casting emote will now have the following flags: {flags.DescribeEnum(colour: Telnet.Cyan)}.");
        return true;
    }

    private bool BuildingCommandDuration(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "Which trait expression do you want to use to determine the duration of this spell's effect?");
            return false;
        }

        ITraitExpression expression = Gameworld.TraitExpressions.GetByIdOrName(command.SafeRemainingArgument);
        if (expression == null)
        {
            actor.OutputHandler.Send("That is not a valid trait expression.");
            return false;
        }

        EffectDurationExpression = expression;
        actor.OutputHandler.Send(
            $"This spell will now use expression #{expression.Id} {expression.Name.ColourName()} ({expression.OriginalFormulaText.ColourCommand()}) to determine duration.");
        Changed = true;
        return true;
    }

    private bool BuildingCommandTargetResistEmote(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What do you want to set the target resist emote to?");
            return false;
        }

        Emote emote = new(command.SafeRemainingArgument, new DummyPerceiver(), new DummyPerceivable(),
            new DummyPerceivable());
        if (!emote.Valid)
        {
            actor.OutputHandler.Send(emote.ErrorMessage);
            return false;
        }

        TargetResistedEmote = command.SafeRemainingArgument;
        Changed = true;
        actor.OutputHandler.Send(
            $"This spell will now have the following target resist emote:\n{CastingEmote.ColourCommand()}\nNote: $0 is the caster, $1 is the target (if applicable)");
        return true;
    }

    private bool BuildingCommandFailCastEmote(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What do you want to set the fail casting emote to?");
            return false;
        }

        Emote emote = new(command.SafeRemainingArgument, new DummyPerceiver(), new DummyPerceivable(),
            new DummyPerceivable());
        if (!emote.Valid)
        {
            actor.OutputHandler.Send(emote.ErrorMessage);
            return false;
        }

        FailCastingEmote = command.SafeRemainingArgument;
        Changed = true;
        actor.OutputHandler.Send(
            $"This spell will now have the following fail casting emote:\n{CastingEmote.ColourCommand()}\nNote: $0 is the caster, $1 is the target (if applicable)");
        return true;
    }

    private bool BuildingCommandTargetEmote(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What do you want to set the target emote to?");
            return false;
        }

        Emote emote = new(command.SafeRemainingArgument, new DummyPerceiver(), new DummyPerceivable(),
            new DummyPerceivable());
        if (!emote.Valid)
        {
            actor.OutputHandler.Send(emote.ErrorMessage);
            return false;
        }

        TargetEmote = command.SafeRemainingArgument;
        Changed = true;
        actor.OutputHandler.Send(
            $"This spell will now have the following target emote:\n{CastingEmote.ColourCommand()}\nNote: $0 is the caster, $1 is the target (if applicable)");
        return true;
    }

    private bool BuildingCommandTargetNullEmote(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What do you want to set the emote for when a target cannot be found to?");
            return false;
        }

        Emote emote = new(command.SafeRemainingArgument, new DummyPerceiver(), new DummyPerceivable());
        if (!emote.Valid)
        {
            actor.OutputHandler.Send(emote.ErrorMessage);
            return false;
        }

        TargetNullEmote = command.SafeRemainingArgument;
        Changed = true;
        actor.OutputHandler.Send(
            $"This spell will now have the following target null emote:\n{CastingEmote.ColourCommand()}\nNote: $0 is the caster");
        return true;
    }

    private bool BuildingCommandCastEmote(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What do you want to set the casting emote to?");
            return false;
        }

        Emote emote = new(command.SafeRemainingArgument, new DummyPerceiver(), new DummyPerceivable(),
            new DummyPerceivable());
        if (!emote.Valid)
        {
            actor.OutputHandler.Send(emote.ErrorMessage);
            return false;
        }

        CastingEmote = command.SafeRemainingArgument;
        Changed = true;
        actor.OutputHandler.Send(
            $"This spell will now have the following casting emote:\n{CastingEmote.ColourCommand()}\nNote: $0 is the caster, $1 is the target (if applicable)");
        return true;
    }

    private bool BuildingCommandCost(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which magic resource do you want to change the cost for?");
            return false;
        }

        IMagicResource resource = Gameworld.MagicResources.GetByIdOrName(command.PopSpeech());
        if (resource == null)
        {
            actor.OutputHandler.Send("There is no such magic resource.");
            return false;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                $"You must either specify a trait expression for the cost of this resource, or use {"remove".ColourCommand()} to remove the existing cost.");
            return false;
        }

        if (command.SafeRemainingArgument.EqualTo("remove"))
        {
            _castingCosts.Remove(resource);
            Changed = true;
            actor.OutputHandler.Send(
                $"It will no longer cost any {resource.Name.Pluralise().ColourValue()} to cast this spell.");
            return true;
        }

        ITraitExpression expression = Gameworld.TraitExpressions.GetByIdOrName(command.SafeRemainingArgument);
        if (expression == null)
        {
            actor.OutputHandler.Send("There is no such trait expression.");
            return false;
        }

        _castingCosts[resource] = expression;
        Changed = true;
        actor.OutputHandler.Send(
            $"This spell will now cost {resource.Name.ColourValue()}, determined by the expression {expression.Name.ColourName()} ({expression.OriginalFormulaText.ColourCommand()})");
        return true;
    }

    private bool BuildingCommandPlan(ICharacter actor, StringStack command)
    {
        switch (command.PopSpeech().ToLowerInvariant())
        {
            case "optional":
                if (!int.TryParse(command.PopSpeech(), out var optionalNumber) || optionalNumber < 1 ||
                    InventoryPlanTemplate.Phases.First().Actions.ElementAtOrDefault(optionalNumber - 1) is not GameItems.Inventory.Plans.InventoryPlanActionConsume optionalMaterial)
                { actor.OutputHandler.Send("Select a material requirement number."); return false; }
                var optionalValue = command.PopSpeech();
                if (!command.IsFinished || optionalValue.ToLowerInvariant() is not ("on" or "off"))
                { actor.OutputHandler.Send("Use plan optional <number> on|off."); return false; }
                optionalMaterial.OptionalForCasting = optionalValue.EqualTo("on"); Changed = true;
                actor.OutputHandler.Send("Optional casting material policy updated."); return true;
            case "required":
                if (!int.TryParse(command.PopSpeech(), out var actionNumber) || actionNumber < 1 ||
                    InventoryPlanTemplate.Phases.First().Actions.ElementAtOrDefault(actionNumber - 1) is not GameItems.Inventory.Plans.InventoryPlanActionConsume conditional)
                { actor.OutputHandler.Send("Select a consumed material requirement number."); return false; }
                var progText = command.PopSpeech();
                var requirementProg = progText.EqualTo("none") ? null : Gameworld.FutureProgs.GetByIdOrName(progText);
                if (!command.IsFinished || !progText.EqualTo("none") && (requirementProg is null ||
                    requirementProg.ReturnType != ProgVariableTypes.Boolean || !requirementProg.MatchesParameters([ProgVariableTypes.Character])))
                { actor.OutputHandler.Send("Use plan required <number> <boolean(character) prog>|none. True requires the material."); return false; }
                conditional.CastRequiredProgId = requirementProg?.Id ?? 0; Changed = true;
                actor.OutputHandler.Send("Material casting policy updated."); return true;
            case "grade":
                if (!int.TryParse(command.PopSpeech(), out var number) || number < 1 ||
                    InventoryPlanTemplate.Phases.First().Actions.ElementAtOrDefault(number - 1) is not GameItems.Inventory.Plans.InventoryPlanActionConsume material)
                { actor.OutputHandler.Send("Select a consumed material requirement number."); return false; }
                var gradeText = command.PopSpeech();
                int? requiredGrade = null;
                if (!gradeText.EqualTo("all"))
                {
                    if (!int.TryParse(gradeText, out var selectedGrade) || selectedGrade is < 1 or > 7)
                    { actor.OutputHandler.Send("Use plan grade <number> <grade 1-7>|all."); return false; }
                    requiredGrade = selectedGrade;
                }
                if (!command.IsFinished) return false;
                material.ConfigureRequiredGrade(requiredGrade); Changed = true;
                actor.OutputHandler.Send("Material grade condition updated."); return true;
            case "carried":
                return BuildingCommandPlanSelection(actor, command, false);
            case "ranks":
                return BuildingCommandPlanSelection(actor, command, true);
            case "add":
            case "new":
            case "create":
                return BuildingCommandPlanAdd(actor, command);
            case "remove":
            case "rem":
            case "delete":
            case "del":
                return BuildingCommandPlanDelete(actor, command);
        }

        actor.OutputHandler.Send("Use plan add, remove, required <number> <prog>|none, optional <number> on|off, carried <number> on|off, or ranks <number> <offset> <rank tags>|none.");
        return false;
    }

    private bool BuildingCommandPlanSelection(ICharacter actor, StringStack command, bool ranks)
    {
        if (!int.TryParse(command.PopSpeech(), out var number) || number < 1 ||
            InventoryPlanTemplate.Phases.First().Actions.ElementAtOrDefault(number - 1) is not
                GameItems.Inventory.Plans.InventoryPlanActionConsume action)
        {
            actor.OutputHandler.Send("Select the number of a consumed material requirement.");
            return false;
        }

        var value = command.PopSpeech();
        if (!ranks)
        {
            if (!command.IsFinished || value.ToLowerInvariant() is not ("on" or "off"))
            {
                actor.OutputHandler.Send("Use plan carried <number> on|off.");
                return false;
            }

            action.CarriedOnly = value.EqualTo("on");
        }
        else if (value.EqualTo("none") && command.IsFinished)
        {
            action.ClearGradeRanks();
        }
        else
        {
            if (!int.TryParse(value, out var offset))
            {
                actor.OutputHandler.Send("Use plan ranks <number> <offset -6..0> <rank zero tag> ... <highest rank tag>, or none.");
                return false;
            }

            var tags = new List<ITag>();
            while (!command.IsFinished)
            {
                var tag = Gameworld.Tags.GetByIdOrName(command.PopSpeech());
                if (tag is null)
                {
                    actor.OutputHandler.Send("Every rank must name an existing tag. Quote names containing spaces.");
                    return false;
                }

                tags.Add(tag);
            }

            try { action.ConfigureGradeRanks(offset, tags); }
            catch (Exception ex) when (ex is FormatException or InvalidOperationException)
            {
                actor.OutputHandler.Send(ex.Message);
                return false;
            }
        }

        Changed = true;
        actor.OutputHandler.Send($"Material selection updated: {action.Describe(actor)}");
        return true;
    }

    private bool BuildingCommandPlanDelete(ICharacter actor, StringStack command)
    {
        int count = InventoryPlanTemplate.Phases.First().Actions.Count();
        if (count == 0)
        {
            actor.OutputHandler.Send(
                "There are not currently any material requirements on this spell for you to remove.");
            return false;
        }

        if (command.IsFinished || !int.TryParse(command.SafeRemainingArgument, out int value))
        {
            actor.OutputHandler.Send(
                "You must specify the number of a material requirement that you wish to remove.");
            return false;
        }

        if (value < 1 || value > count)
        {
            actor.OutputHandler.Send(
                $"You must enter a number between {1.ToString("N0", actor).ColourValue()} and {count.ToString("N0", actor).ColourValue()}.");
            return false;
        }

        IInventoryPlanAction action = InventoryPlanTemplate.Phases.First().Actions.ElementAt(value - 1);
        InventoryPlanTemplate.Phases.First().RemoveAction(action);
        Changed = true;
        actor.OutputHandler.Send(
            $"You remove the {value.ToOrdinal().ColourValue()} material requirement:\n{action.Describe(actor)}");
        return true;
    }

    private bool BuildingCommandPlanAdd(ICharacter actor, StringStack command)
    {
        IInventoryPlanAction action = GameItems.Inventory.Plans.InventoryPlanTemplate.ParseActionFromBuilderInput(actor, command);
        if (action is null)
        {
            return false;
        }

        InventoryPlanTemplate.Phases.First().AddAction(action);
        actor.OutputHandler.Send(
            $"You add the following new material requirement to the spell:\n{action.Describe(actor)}");
        Changed = true;
        return true;
    }

    private bool BuildingCommandEffect(ICharacter actor, StringStack command)
    {
        switch (command.PopSpeech().ToLowerInvariant())
        {
            case "add":
            case "new":
            case "create":
                return BuildingCommandEffectAdd(actor, command);
            case "remove":
            case "rem":
            case "delete":
            case "del":
                return BuildingCommandEffectDelete(actor, command);
        }

        if (string.IsNullOrEmpty(command.Last) || !int.TryParse(command.Last, out int value))
        {
            actor.OutputHandler.Send(
                "You must specify ADD, REMOVE, or the # of a spell effect that you want to edit.");
            return false;
        }

        if (_spellEffects.Count == 0)
        {
            actor.OutputHandler.Send(
                "There are not currently any spell effects on this spell for you to edit. You must add one first.");
            return false;
        }

        if (value < 1 || value > _spellEffects.Count)
        {
            actor.OutputHandler.Send(
                $"You must enter a number between {1.ToString("N0", actor).ColourValue()} and {_spellEffects.Count.ToString("N0", actor).ColourValue()}.");
            return false;
        }

        IMagicSpellEffectTemplate effect = _spellEffects[value - 1];
        return effect.BuildingCommand(actor, command);
    }

    private bool BuildingCommandEffectDelete(ICharacter actor, StringStack command)
    {
        if (_spellEffects.Count == 0)
        {
            actor.OutputHandler.Send(
                "There are not currently any spell effects on this spell for you to remove.");
            return false;
        }

        if (command.IsFinished || !int.TryParse(command.SafeRemainingArgument, out int value))
        {
            actor.OutputHandler.Send(
                "You must specify the number of a spell effect that you wish to remove.");
            return false;
        }

        if (value < 1 || value > _spellEffects.Count)
        {
            actor.OutputHandler.Send(
                $"You must enter a number between {1.ToString("N0", actor).ColourValue()} and {_spellEffects.Count.ToString("N0", actor).ColourValue()}.");
            return false;
        }

        IMagicSpellEffectTemplate effect = _spellEffects[value - 1];
        _spellEffects.RemoveAt(value - 1);
        Changed = true;
        actor.OutputHandler.Send(
            $"You remove the {value.ToOrdinal().ColourValue()} spell effect: {effect.Show(actor)}");
        return true;
    }

    private bool BuildingCommandEffectAdd(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                $"Which effect type do you want to set up for this spell?\nThe valid options are: {SpellEffectFactory.MagicEffectTypes.Select(x => x.ColourValue()).ListToString()}.");
            return false;
        }

        (IMagicSpellEffectTemplate effect, string error) = SpellEffectFactory.LoadEffectFromBuilderInput(command.PopSpeech(), command, this);
        if (effect == null)
        {
            actor.OutputHandler.Send(error);
            return false;
        }

        _spellEffects.Add(effect);
        Changed = true;
        actor.OutputHandler.Send(
            $"The {Name.Colour(School.PowerListColour)} spell now has the following effect (#{_spellEffects.Count.ToString("N0", actor)}):\n{effect.Show(actor)}");
        return true;
    }

    private bool BuildingCommandBlurb(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What blurb do you want to give this spell for the spells list?");
            return false;
        }

        Blurb = command.SafeRemainingArgument.Trim().ProperSentences();
        actor.OutputHandler.Send(
            $"You set the blurb for the {_name.Colour(School.PowerListColour)} spell to {Blurb.ColourCommand()}.");
        Changed = true;
        return true;
    }

    private bool BuildingCommandTriggerNew(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                $"Which trigger type do you want to set up for this spell?\nThe valid options are: {SpellTriggerFactory.MagicTriggerTypes.Select(x => x.ColourValue()).ListToString()}.");
            return false;
        }

        (IMagicTrigger trigger, string error) = SpellTriggerFactory.LoadTriggerFromBuilderInput(command.PopSpeech(), command, this);
        if (trigger == null)
        {
            actor.OutputHandler.Send(error);
            return false;
        }

        Trigger = trigger;
        Changed = true;
        actor.OutputHandler.Send(
            $"The {Name.Colour(School.PowerListColour)} spell now has the following trigger:\n{trigger.Show(actor)}");
        return true;
    }

    private bool BuildingCommandTrigger(ICharacter actor, StringStack command)
    {
        switch (command.PopSpeech().ToLowerInvariant())
        {
            case "new":
                return BuildingCommandTriggerNew(actor, command);
            case "set":
                if (Trigger == null)
                {
                    actor.OutputHandler.Send(
                        "There is no magic trigger set up for this spell. Use MAGIC SPELL SET TRIGGER NEW to create a new one.");
                    return false;
                }

                return Trigger.BuildingCommand(actor, command);
            default:
                actor.OutputHandler.Send(
                    "You must either specify new (to create a new trigger) or set (to edit the properties of the existing one).");
                return false;
        }
    }

    private bool BuildingCommandName(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What new name do you want to give to this spell?");
            return false;
        }

        string name = command.SafeRemainingArgument.ToLowerInvariant().TitleCase();
        if (Gameworld.MagicSpells.Where(x => x.School == School).Any(x => x.Name.EqualTo(name)))
        {
            actor.OutputHandler.Send(
                "There is already a spell for that magic school with that name. Names must be unique per school.");
            return false;
        }

        actor.OutputHandler.Send(
            $"You rename the magic spell {_name.Colour(School.PowerListColour)} to {name.Colour(School.PowerListColour)}.");
        _name = name;
        Changed = true;
        return true;
    }

    private bool BuildingCommandDescription(ICharacter actor)
    {
        if (!string.IsNullOrEmpty(Description))
        {
            actor.OutputHandler.Send("Replacing:\n" + Description.Wrap(actor.InnerLineFormatLength, "\t"));
        }

        actor.OutputHandler.Send("Enter the description in the editor below.");
        actor.EditorMode(BuildingCommandDescPost, BuildingCommandDescCancel, 1.0, Description);
        return true;
    }

    private void BuildingCommandDescCancel(IOutputHandler handler, object[] parameters)
    {
        handler.Send("You decide not to change the description.");
    }

    private void BuildingCommandDescPost(string description, IOutputHandler handler, object[] parameters)
    {
        Description = description.Trim().ProperSentences();
        Changed = true;
        handler.Send(
            $"You set the description for the spell {Name.Colour(School.PowerListColour)} to:\n\n{Description.Wrap(80, "\t")}");
    }

    private bool BuildingCommandSchool(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which school would you like to change this spell to belong to?");
            return false;
        }

        IMagicSchool school = long.TryParse(command.SafeRemainingArgument, out long value)
            ? Gameworld.MagicSchools.Get(value)
            : Gameworld.MagicSchools.GetByName(command.SafeRemainingArgument);
        if (school == null)
        {
            actor.OutputHandler.Send("There is no such magic school.");
            return false;
        }

        if (Gameworld.MagicSpells.Where(x => x.School == school).Any(x => x.Name.EqualTo(Name)))
        {
            actor.OutputHandler.Send(
                $"The {school.Name.ColourName()} school of magic already has a spell named {Name.Colour(school.PowerListColour)}, and names must be unique per school.");
            return false;
        }

        School = school;
        Changed = true;
        actor.OutputHandler.Send(
            $"The {Name.Colour(School.PowerListColour)} spell now belongs to the {School.Name.ColourName()} school.");
        return true;
    }

    private bool BuildingCommandProg(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "Which prog would you like to use to control whether a character knows this spell?");
            return false;
        }

        IFutureProg prog = Gameworld.FutureProgs.GetByIdOrName(command.SafeRemainingArgument);
        if (prog == null)
        {
            actor.OutputHandler.Send("There is no such prog.");
            return false;
        }

        if (!prog.ReturnType.CompatibleWith(ProgVariableTypes.Boolean))
        {
            actor.OutputHandler.Send(
                $"The prog that you supply must have a return type of {ProgVariableTypes.Boolean.Describe().ColourName()}, whereas {prog.MXPClickableFunctionName()} returns {prog.ReturnType.Describe().ColourName()}.");
            return false;
        }

        if (!prog.MatchesParameters(new List<ProgVariableTypes> { ProgVariableTypes.Character }) &&
            !prog.MatchesParameters(new List<ProgVariableTypes>
                { ProgVariableTypes.Character, ProgVariableTypes.MagicSpell }))
        {
            actor.OutputHandler.Send(
                $"The prog that you supply must accept a single character parameter, or a character and a spell, whereas {prog.MXPClickableFunctionName()} does not.");
            return false;
        }

        SpellKnownProg = prog;
        Changed = true;
        actor.OutputHandler.Send(
            $"The {Name.Colour(School.PowerListColour)} spell now uses the {prog.MXPClickableFunctionName()} prog to determine whether a character knows it.");
        return true;
    }

    private bool BuildingCommandExclusiveDelay(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "What do you want to be the exclusive delay for this spell, in seconds?\nThe exclusive delay means that all other spells are blocked for the duration after casting.\nUsing 0 disables the exclusive delay.");
            return false;
        }

        if (!double.TryParse(command.SafeRemainingArgument, out double value) || value < 0.0)
        {
            actor.OutputHandler.Send(
                "You must enter a valid number of seconds to block all other spell-casting after using this spell, or 0 to not block.");
            return false;
        }

        ExclusiveDelay = TimeSpan.FromSeconds(value);
        Changed = true;
        actor.OutputHandler.Send(
            $"This spell will now block all spell-casting for {ExclusiveDelay.Describe().ColourValue()} after using this spell.");
        return true;
    }

    private bool BuildingCommandNonExclusiveDelay(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "What do you want to be the non-exclusive delay for this spell, in seconds?\nThe non-exclusive delay means that all other spells in the same school are blocked for the duration after casting.\nUsing 0 disables the non-exclusive delay.");
            return false;
        }

        if (!double.TryParse(command.SafeRemainingArgument, out double value) || value < 0.0)
        {
            actor.OutputHandler.Send(
                "You must enter a valid number of seconds to block all other spell-casting from the same school after using this spell, or 0 to not block.");
            return false;
        }

        NonExclusiveDelay = TimeSpan.FromSeconds(value);
        Changed = true;
        actor.OutputHandler.Send(
            $"This spell will now block all spell-casting from the same school for {NonExclusiveDelay.Describe().ColourValue()} after using this spell.");
        return true;
    }

    public string Show(ICharacter actor)
    {
        StringBuilder sb = new();
        sb.AppendLine($"Magic Spell #{Id.ToString("N0", actor)} - {Name}".GetLineWithTitleInner(actor, School.PowerListColour, Telnet.BoldWhite));
        sb.AppendLine();
        sb.AppendLine($"Blurb: {Blurb.ColourCommand()}");
        sb.AppendLine($"School: {School.Name.Colour(School.PowerListColour)}");
		sb.AppendLine($"Base Spell Level: {SpellLevel.ToString("N0", actor).ColourValue()}; Scrolls Enabled: {ScrollInscriptionAllowed.ToColouredString()}");
		foreach (var error in ScrollSpellCompatibility.Errors(this)) sb.AppendLine($"Scroll compatibility: {error.ColourError()}");
        sb.AppendLine($"Exclusive Delay: {ExclusiveDelay.Describe().ColourValue()}");
        sb.AppendLine($"Non-Exclusive Delay: {NonExclusiveDelay.Describe().ColourValue()}");
        sb.AppendLine($"Known Prog: {SpellKnownProg?.MXPClickableFunctionNameWithId() ?? "None".Colour(Telnet.Red)}");
        sb.AppendLine(
            $"Effect Duration Expression: {(EffectDurationExpression is not null ? $"#{EffectDurationExpression.Id.ToString("N0", actor)} {EffectDurationExpression.Name.ColourName()} ({EffectDurationExpression.OriginalFormulaText.ColourCommand()})" : "None".Colour(Telnet.Red))}");
        sb.AppendLine($"Casting Trait: {CastingTrait?.Name.ColourValue() ?? "None".Colour(Telnet.Red)}");
        sb.AppendLine($"Casting Difficulty: {CastingDifficulty.Describe().ColourValue()}");
        sb.AppendLine($"Casting Threshold: {MinimumSuccessThreshold.DescribeColour()}");
        sb.AppendLine($"Resisting Trait: {OpposedTrait?.Name.ColourValue() ?? "None".Colour(Telnet.Red)}");
        sb.AppendLine($"Resisting Difficulty: {OpposedDifficulty?.Describe().ColourValue() ?? "N/A".ColourCommand()}");
        sb.AppendLine();
        sb.AppendLine($"Casting Emote: {CastingEmote?.ColourCommand() ?? ""}");
        sb.AppendLine($"Fail Casting Emote: {FailCastingEmote?.ColourCommand() ?? ""}");
        sb.AppendLine($"Emote Flags: {CastingEmoteFlags.DescribeEnum(colour: Telnet.Green)}");
        sb.AppendLine($"Target Emote: {TargetEmote?.ColourCommand() ?? ""}");
        sb.AppendLine($"Target Resisted Emote: {TargetResistedEmote?.ColourCommand() ?? ""}");
        sb.AppendLine($"Target Emote Flags: {TargetEmoteFlags.DescribeEnum(colour: Telnet.Green)}");
        sb.AppendLine($"Target Null Emote: {TargetNullEmote?.ColourCommand() ?? ""}");
        sb.AppendLine();
        sb.AppendLine($"Trigger: {Trigger?.Show(actor) ?? "None".Colour(Telnet.Red)}");
		AppendGradeShow(sb, actor);
        sb.AppendLine();
        sb.AppendLine("Description:");
        sb.AppendLine();
        sb.AppendLine(Description.SubstituteANSIColour().Wrap(actor.InnerLineFormatLength, "\t"));
        sb.AppendLine();
		AppendSpellEffectSection(sb, actor, "Effects", SpellEffects, School.PowerListColour);
        sb.AppendLine();
		AppendSpellEffectSection(sb, actor, "Caster Effects", CasterSpellEffects, School.PowerListColour);

        sb.AppendLine();
        sb.AppendLine("Casting Costs:");
        sb.AppendLine();
        int i = 0;
        if (_castingCosts.Any())
        {
            foreach ((IMagicResource resource, ITraitExpression formula) in _castingCosts)
            {
                sb.AppendLine($"\t{resource.Name.ColourValue()}: {formula.OriginalFormulaText.ColourCommand()}");
            }
        }
        else
        {
            sb.AppendLine("\tNone");
        }

        sb.AppendLine();
        i = 0;
        sb.AppendLine("Material Requirements:");
        sb.AppendLine();
        if (InventoryPlanTemplate.Phases.First().Actions.Any())
        {
            foreach (IInventoryPlanAction action in InventoryPlanTemplate.Phases.First().Actions)
            {
                sb.AppendLine($"\t{(++i).ToString("N0", actor)}) {action.Describe(actor)}");
            }
        }
        else
        {
            sb.AppendLine("\tNone");
        }

        if (!ReadyForGame)
        {
            sb.AppendLine();
            sb.AppendLine($"Building Error: {WhyNotReadyForGame(actor).ColourError()}");
        }

        return sb.ToString();
    }

	private static void AppendSpellEffectSection(StringBuilder sb, ICharacter actor, string title,
		IEnumerable<IMagicSpellEffectTemplate> effects, ANSIColour rulerColour)
	{
		sb.AppendLine(title.GetLineWithTitleInner(actor, rulerColour, Telnet.BoldWhite));
		var effectList = effects.ToList();
		if (effectList.Count == 0)
		{
			sb.AppendLine("\tNone");
			return;
		}

		for (var i = 0; i < effectList.Count; i++)
		{
			AppendSpellEffectEntry(sb, actor, i + 1, effectList[i].Show(actor));
			if (i < effectList.Count - 1)
			{
				sb.AppendLine();
			}
		}
	}

	internal static void AppendSpellEffectEntry(StringBuilder sb, ICharacter actor, int effectNumber,
		string effectDescription)
	{
		var lines = (effectDescription ?? "Unknown".ColourError())
			.SubstituteANSIColour()
			.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None)
			.Where(x => !string.IsNullOrWhiteSpace(x))
			.ToList();
		if (lines.Count == 0)
		{
			lines.Add("Unknown".ColourError());
		}

		sb.AppendLine($"\t{effectNumber.ToString("N0", actor)}) {lines[0].Trim()}");
		foreach (var line in lines.Skip(1))
		{
			sb.AppendLine(line.Trim().Wrap(actor.InnerLineFormatLength, "\t   "));
		}
	}

    #endregion

    #region Implementation of IMagicSpell

    public IFutureProg SpellKnownProg { get; set; }
	public int SpellLevel { get; set; }
	public bool ScrollInscriptionAllowed { get; set; }
    public IMagicSchool School { get; set; }
    public string Description { get; set; }
    public string Blurb { get; set; }
    public TimeSpan ExclusiveDelay { get; set; }
    public TimeSpan NonExclusiveDelay { get; set; }
    public ITraitDefinition CastingTrait { get; set; }
    public Difficulty CastingDifficulty { get; set; }
    public bool AppliedEffectsAreExclusive { get; set; }
    [CanBeNull] public ITraitDefinition OpposedTrait { get; set; }
    public Outcome MinimumSuccessThreshold { get; set; }
    public Difficulty? OpposedDifficulty { get; set; }
    public ITraitExpression EffectDurationExpression { get; set; }

    public IInventoryPlanTemplate InventoryPlanTemplate { get; set; }

    public IMagicTrigger Trigger { get; set; }

    private readonly List<IMagicSpellEffectTemplate> _spellEffects = new();
    public IEnumerable<IMagicSpellEffectTemplate> SpellEffects => _spellEffects;

    private readonly List<IMagicSpellEffectTemplate> _casterSpellEffects = new();
    public IEnumerable<IMagicSpellEffectTemplate> CasterSpellEffects => _casterSpellEffects;

    private readonly Dictionary<IMagicResource, ITraitExpression> _castingCosts = new();

    public string CastingEmote { get; set; }
    public string FailCastingEmote { get; set; }
    public string TargetEmote { get; set; }
    public string TargetResistedEmote { get; set; }
    public string TargetNullEmote { get; set; }
    public OutputFlags CastingEmoteFlags { get; set; }
    public OutputFlags TargetEmoteFlags { get; set; }

	internal string InfluenceScale { get; }

    public bool CharacterKnowsSpell(ICharacter magician)
    {
		if (InfluenceScale is not null) return HasLegacyRoute(magician);
		if (Trigger is SpellTriggers.AttackHitTrigger or SpellTriggers.SubstanceTrigger) return false;
		return HasLegacyRoute(magician) || (magician is not null &&
			(Gameworld.MagicCasting?.Acquisition(magician, Id) is not null ||
			 magician.Capabilities.OfType<IMagicCastingCapability>().Any(x =>
				 x.CastingPolicy is { Enabled: true, Patron: not null } && Casting.PatronMagicService.HasSpell(magician, x, Id)) ||
			 VancianMagicService.For(Gameworld).KnowsThroughVancian(magician, this)));
	}

	public bool HasLegacyRoute(ICharacter magician)
	{
        if (magician is null || SpellKnownProg is null)
        {
            return false;
        }

        if (magician.Capabilities.Where(x => x is not IVancianMagicCapability && x is not IMagicCastingCapability { HasCastingPolicy: true }).All(x => x.School != School))
        {
            return false;
        }

		return SpellKnownProg.Execute<bool?>(magician, this) == true &&
		       (InfluenceScale is null || Gameworld.Influences is MudSharp.RPG.Influences.InfluenceService service &&
		        service.KnowsPractice(magician, this));
    }

    public bool CharacterCanCast(ICharacter magician, IPerceivable target)
    {
        if (Trigger is not ICastMagicTrigger castTrigger)
        {
            return false;
        }

        return Enum.GetValues<SpellPower>()
                   .Where(x => x >= castTrigger.MinimumPower && x <= castTrigger.MaximumPower)
                   .Any(x => CharacterCanCast(magician, target, x));
    }

    public bool CharacterCanCast(ICharacter magician, IPerceivable target, SpellPower power)
    {
        if (magician is null || !ReadyForGame || !CharacterKnowsSpell(magician))
        {
            return false;
        }
		if (SpellPowerInvocation.RoomDenial(magician, this, target is null ? [] : [target]) is not null) return false;
		var legacy = HasLegacyRoute(magician);

        if (Trigger is not ICastMagicTrigger castTrigger ||
            power < castTrigger.MinimumPower ||
            power > castTrigger.MaximumPower)
        {
            return false;
        }

        if (magician.CombinedEffectsOfType<MagicSpellLockout>().Any(x => x.Applies(School)))
        {
            return false;
        }

		if (InfluenceScale is not null)
			return Gameworld.Influences is MudSharp.RPG.Influences.InfluenceService serviceReserve &&
			       serviceReserve.CanPractise(magician, this, target);

		bool CanAfford(SpellNumericalContext? context)
		{
			foreach (var (resource, expression) in _castingCosts)
			{
				var values = new (string, object)[] { ("power", (int)power), ("self", magician == target ? 1 : 0) };
				var cost = context is null
					? expression.EvaluateWith(magician, CastingTrait, TraitBonusContext.SpellCost, values)
					: context.Evaluate($"cost/{resource.Id}", expression, magician, CastingTrait, TraitBonusContext.SpellCost, values);
				if ((context is not null && (!double.IsFinite(cost) || cost < 0)) || !InvocationResourcePayment.CanAfford(magician, resource, cost)) return false;
			}
			return true;
		}
		if (legacy)
		{
			if (!CanAfford(null)) return false;
		}
		else
		{
			var service = VancianMagicService.For(Gameworld);
			try
			{
				if (!service.AvailableRoutes(magician, this, power).Any(route => CanAfford(new SpellNumericalContext(
					SpellLevel, route.Availability.CastingLevel, service.CasterLevel(magician, route.Capability),
					power, route.Capability.ReliableOutcome, false)))) return false;
			}
			catch { return false; }
		}

        if (InventoryPlanTemplate is null ||
            InventoryPlanTemplate.CreatePlan(magician).PlanIsFeasible() != InventoryPlanFeasibility.Feasible)
        {
            return false;
        }

        if (target is null && SpellEffects.Any(x => x.RequiresTarget))
        {
            return false;
        }

        return true;
    }

    public void CastSpell(ICharacter magician, IPerceivable target, SpellPower power,
        params SpellAdditionalParameter[] additionalParameters)
    {
		if (SpellTargetCapture.Intercept(magician, this, target, power, additionalParameters)) return;
		if (Trigger is ICastMagicTrigger && !HasLegacyRoute(magician) && SpellPowerInvocation.For(magician, this) is null &&
			(magician.Capabilities.Any(x => x is IMagicCastingCapability { HasCastingPolicy: true }) || GradeProfile is not null))
		{
			magician.OutputHandler.Send("Select an acquired, admitted and paid casting route with grade and optional via capability.");
			return;
		}
		if (Trigger is ICastMagicTrigger &&
		    magician.Capabilities.Any(x => x is IVancianMagicCapability && x.School.Id == School.Id) &&
		    !HasLegacyRoute(magician) &&
		    SpellPowerInvocation.For(magician, this) is null)
		{
			magician.OutputHandler.Send($"Use {School.SchoolVerb} vancian <capability> cast <repertoire> <allowance> \"{Name}\" <ordinal|next|atwill> [targets] to select a paid route.");
			return;
		}
		CastSpellCore(magician, target, power, null, additionalParameters);
	}

	internal void CastVancian(ICharacter magician, IPerceivable? target, SpellPower power, SpellInvocationContext invocation, SpellAdditionalParameter[] parameters)
		=> CastSpellCore(magician, target, power, invocation, parameters);

    private void CastSpellCore(ICharacter magician, IPerceivable target, SpellPower power,
		SpellInvocationContext? invocation, params SpellAdditionalParameter[] additionalParameters)
	{
		var substanceActivation = invocation?.Source == SpellInvocationSource.SubstanceActivation;
		if (SpellPowerInvocation.RoomDenial(magician, this,
			(target is null ? Enumerable.Empty<IPerceivable>() : new[] { target })
			.Concat(additionalParameters.Select(x => x.Item).OfType<IPerceivable>())) is { } environmentDenial)
		{
			magician.OutputHandler.Send(environmentDenial);
			return;
		}
		if (!substanceActivation && magician.CombinedEffectsOfType<MudSharp.Effects.Interfaces.IMindImpairmentEffect>().Any(x => x.Applies())) { magician.Send("Your impaired mind cannot form a spell."); return; }
		var bindingTargets = target is PerceivableGroup group ? group.Members.ToArray() : target is null ? Array.Empty<IPerceivable>() : new[] { target };
		if (!substanceActivation && magician.Body.DirectWornItems.SelectMany(x => x.Components).OfType<MudSharp.GameItems.Interfaces.IConditionalBindingItem>().Any(x => x.InterceptSpell(magician, this, bindingTargets)))
		{
			magician.Send("Your binding prevents that spell.");
			return;
		}
		if (InfluenceScale is not null)
		{
			if (invocation is null && SpellPowerInvocation.For(magician, this) is null &&
			    Gameworld.Influences is MudSharp.RPG.Influences.InfluenceService service &&
			    CharacterCanCast(magician, target, power))
				service.BeginPractice(magician, this, target);
			else magician.OutputHandler.Send("You cannot do that now.");
			return;
		}
		if (GradeProfile?.Area?.ChainLightning is not null &&
			(invocation?.Source != SpellInvocationSource.ConfiguredCasting || invocation.Configured is null))
		{
			magician.OutputHandler.Send("This chain spell requires its native area casting route."); return;
		}
		if (Gameworld.MagicCasting?.QuarantineReason(magician, Id, CastingTrait?.Id) is { } quarantine)
		{
			magician.OutputHandler.Send(quarantine.ColourError()); return;
		}
        if (!substanceActivation && magician.CombinedEffectsOfType<MagicSpellLockout>().Any(x => x.Applies(School)))
        {
            magician.OutputHandler.Send(
                $"You are currently locked out from casting {School.SchoolAdjective.Colour(School.PowerListColour)} spells.");
            return;
        }

        List<(IMagicResource Resource, double Cost)> realCosts = new();
		foreach ((IMagicResource resource, ITraitExpression expression) in invocation?.Source is SpellInvocationSource.ScrollActivation or SpellInvocationSource.ConfiguredCasting or SpellInvocationSource.SubstanceActivation ? [] : _castingCosts)
        {
            double cost = expression.EvaluateWith(magician, CastingTrait, TraitBonusContext.SpellCost,
                ("power", (int)power), ("self", magician == target ? 1 : 0));
			if (invocation is not null && (!double.IsFinite(cost) || cost < 0))
			{
				magician.OutputHandler.Send("That spell has an invalid resource cost; nothing was spent.");
				return;
			}
            if (!InvocationResourcePayment.CanAfford(magician, resource, cost))
            {
                magician.OutputHandler.Send(
                    $"You do not have enough {resource.Name.Pluralise().ColourValue()} to cast that spell.");
                return;
            }

            realCosts.Add((resource, cost));
        }

        try { BindInvocationInputs(magician, target, additionalParameters); }
        catch (InvalidOperationException error) { magician.OutputHandler.Send(error.Message.ColourError()); return; }
        IInventoryPlan plan = (invocation?.Source is SpellInvocationSource.ScrollActivation or SpellInvocationSource.SubstanceActivation
			? new InventoryPlanTemplate(Gameworld, [new InventoryPlanPhaseTemplate(1, [])]) : InventoryPlanTemplate).CreatePlan(magician);
        switch (plan.PlanIsFeasible())
        {
            case InventoryPlanFeasibility.Feasible:
                break;
            case InventoryPlanFeasibility.NotFeasibleNotEnoughHands:
                magician.OutputHandler.Send(
                    "You do not have enough free hands to manipulate material components to cast that spell.");
                return;
            case InventoryPlanFeasibility.NotFeasibleNotEnoughWielders:
                magician.OutputHandler.Send(
                    "You do not have enough free hands to wield material components to cast that spell.");
                return;
            case InventoryPlanFeasibility.NotFeasibleMissingItems:
                magician.OutputHandler.Send(
                    "You are missing material components to cast that spell.");
                return;
            default:
                throw new ArgumentOutOfRangeException();
        }
		var inputIds = plan.PeekPlanResults().SelectMany(x => new[] { x.PrimaryTarget?.Id, x.SecondaryTarget?.Id })
			.Where(x => x.HasValue).Select(x => x!.Value).Distinct().ToArray();
		if (Gameworld.MagicCasting?.QuarantineReason(magician, itemIds: inputIds) is { } inputQuarantine)
		{ magician.OutputHandler.Send(inputQuarantine.ColourError()); return; }
		foreach (var resourceId in _castingCosts.Keys.Select(x => x.Id))
			if (Gameworld.MagicCasting?.QuarantineReason(magician, reserveId: resourceId) is { } resourceQuarantine)
			{ magician.OutputHandler.Send(resourceQuarantine.ColourError()); return; }
		if (invocation?.Configured is { } preflight && preflight.Payments.Any(x => !InvocationResourcePayment.CanAfford(x.Holder, x.Resource, x.Amount)))
		{ magician.OutputHandler.Send("The current balance cannot fund this invocation."); return; }

        if (target is null && SpellEffects.Any(x => x.RequiresTarget))
        {
            magician.OutputHandler.Send(new EmoteOutput(new Emote(TargetNullEmote, magician, magician)));
            return;
        }

		var lifetimeAdmissions = new Dictionary<IPerceivable, LifetimeAdmission>(ReferenceEqualityComparer.Instance);
		try
		{
			if (LifetimeConfigurationError is { } lifetimeError) throw new InvalidOperationException(lifetimeError);
			var recipients = target is PerceivableGroup lifetimeGroup ? lifetimeGroup.Members : target is null ? [] : new[] { target };
			foreach (var recipient in recipients)
				if (CaptureLifetimeAdmission(magician, recipient, _spellEffects, power) is { } admission) lifetimeAdmissions.Add(recipient, admission);
			if (target is ICharacter && !lifetimeAdmissions.ContainsKey(magician) &&
				CaptureLifetimeAdmission(magician, magician, _spellEffects, power) is { } reflectedAdmission)
				lifetimeAdmissions.Add(magician, reflectedAdmission);
			if (CaptureLifetimeAdmission(magician, magician, _casterSpellEffects, power) is { } casterAdmission) lifetimeAdmissions.Add(magician, casterAdmission);
			PrepareEmotionalInvocation(magician, target, power);
		}
		catch (Exception error)
		{
			magician.OutputHandler.Send(error.Message.ColourError()); return;
		}

		var paymentDeclined = false;
		void Pay()
		{
			ConfirmPendingLifetimeAdmissions();
			ConfirmPendingEmotionalAdmissions();
			if (invocation?.Configured is { } configured)
			{
				foreach (var payment in configured.Payments)
					if (!InvocationResourcePayment.TryPay(payment.Holder, payment.Resource, payment.Amount)) throw new InvalidOperationException("A revalidated casting payment was declined.");
				configured.BeforeMaterials?.Invoke();
			}
			foreach ((IMagicResource resource, double cost) in realCosts)
				if (!InvocationResourcePayment.TryPay(magician, resource, cost))
				{
					paymentDeclined = true;
					return;
				}
			plan.ExecuteWholePlan();
			if (invocation?.Configured is not null) plan.FinalisePlan();
		}
		if (invocation is not null)
		{
			_pendingLifetimeAdmissions = lifetimeAdmissions;
			if (!invocation.Commit(Pay)) return;
			invocation.Status = MagicInvocationStatus.Failed;
		}
		else { _pendingLifetimeAdmissions = lifetimeAdmissions; Pay(); }
		if (paymentDeclined)
		{
			magician.OutputHandler.Send("The current balance cannot fund this invocation.");
			return;
		}
		var powerInvocation = SpellPowerInvocation.For(magician, this);
		powerInvocation?.Complete(MagicInvocationStatus.Failed);
		if (!substanceActivation)
		{
			PsychometricRecorder.Record(magician, ImpressionKind.Magic, "the casting of a spell", target, School.Id, directItemOnly: powerInvocation is not null);
			if (OpposedTrait is not null) magician.RemoveAllEffects<AttentionSuppressionEffect>(fireRemovalAction: true);
			CrimeExtensions.CheckPossibleCrimeAllAuthorities(magician,
			powerInvocation?.Power.IsPsionic == true ? CrimeTypes.UnlawfulUseOfPsionics : CrimeTypes.UnlawfulUseOfMagic,
			null, null, Name);
		}

        if (!substanceActivation && ExclusiveDelay > TimeSpan.Zero)
        {
            magician.AddEffect(new MagicSpellLockout(magician, Enumerable.Empty<IMagicSchool>()), ExclusiveDelay);
        }

        if (!substanceActivation && NonExclusiveDelay > TimeSpan.Zero)
        {
            magician.AddEffect(new MagicSpellLockout(magician, new List<IMagicSchool> { School }), NonExclusiveDelay);
        }
		invocation?.Configured?.AfterCommit?.Invoke();

        ICheck check = Gameworld.GetCheck(CheckType.CastSpellCheck);
        ICheck resistCheck = Gameworld.GetCheck(CheckType.ResistMagicSpellCheck);
		Dictionary<Difficulty, CheckOutcome> result = invocation?.Configured?.FixedOutcome is { } fixedOutcome
			? Enum.GetValues<Difficulty>().ToDictionary(x => x, _ => CheckOutcome.SimpleOutcome(CheckType.CastSpellCheck, fixedOutcome))
			: invocation is null || invocation.Configured is not null
				? PerformCastCheck()
				: Enum.GetValues<Difficulty>().ToDictionary(x => x, _ => CheckOutcome.SimpleOutcome(CheckType.CastSpellCheck, invocation.Outcome));
		if (invocation?.Configured is { } checkedInvocation) checkedInvocation.CheckResult = result[CastingDifficulty];
        if ((invocation is null || invocation.Configured is not null) && result[CastingDifficulty].Outcome < MinimumSuccessThreshold)
        {
            magician.OutputHandler.Handle(new EmoteOutput(new Emote(FailCastingEmote, magician, magician, target),
                flags: CastingEmoteFlags));
            return;
        }
		Dictionary<Difficulty, CheckOutcome> PerformCastCheck()
		{
			using var suppression = invocation?.Configured is null ? null : new CheckImprovementScope(magician);
			return check.CheckAgainstAllDifficulties(magician, CastingDifficulty, CastingTrait, target);
		}

		if (!substanceActivation)
			magician.OutputHandler.Handle(new EmoteOutput(new Emote(CastingEmote, magician, magician, target),
				flags: CastingEmoteFlags));
		TimeSpan duration = TimeSpan.Zero;
		if (EffectDurationExpression is not null)
		{
			try
			{
            duration =
                TimeSpan.FromSeconds(
					EffectDurationExpression.EvaluateWith(magician, CastingTrait, TraitBonusContext.SpellDuration,
						("degrees", result[CastingDifficulty].CheckDegrees()),
						("success", result[CastingDifficulty].SuccessDegrees()),
						("power", (int)power)));
			}
			catch (Exception ex) when (_spellEffects.OfType<SpellEffects.RejuvenateLandEffect>().Any())
			{
				magician.OutputHandler.Send($"No rejuvenation treatment was established: invalid spell duration ({ex.Message}).".ColourError());
				return;
			}
		}

		OpposedOutcome baseOutcome = new(result[CastingDifficulty].Outcome, Outcome.NotTested);
		bool allowReflection = Trigger.TargetTypes == "character" || Trigger is SpellTriggers.CastingTriggerCharacter { CanTargetItems: true };

		using var capacityChanges = new SpellCapacityBatch();
		var rejuvenatedRooms = new HashSet<long>();
		var parentsAppliedThisCast = new HashSet<MagicSpellParent>(ReferenceEqualityComparer.Instance);
		bool ApplySpellEffect(IPerceivable effectTarget, IEnumerable<IMagicSpellEffectTemplate> effects,
			OpposedOutcomeDegree effectOutcome, bool echoTarget = false, bool intended = false, Func<bool>? stillEligible = null)
		{
			if (SpellPowerInvocation.RoomDenial(magician, this, [effectTarget]) is not null) return false;
			if (stillEligible?.Invoke() == false) return false;
			var templates = effects.ToArray();
			var prepared = new Dictionary<IMagicSpellEffectTemplate, IMagicSpellEffectApplication>();
			if (templates.OfType<SpellEffects.RejuvenateLandEffect>().Count() > 1)
			{
				magician.OutputHandler.Send("No treatment was established: duplicate rejuvenateland entries are forbidden.".ColourError());
				return false;
			}
			if (templates.OfType<SpellEffects.RejuvenateLandEffect>().Any() && effectTarget is IRoom room && !rejuvenatedRooms.Add(room.Id)) return true;
			foreach (var template in templates)
			{
				if (template is not IMagicSpellEffectAdmission admission) continue;
				if (!admission.TryPrepareApplication(magician, effectTarget, effectOutcome, power, duration, out var application, out var error))
				{
					magician.OutputHandler.Send($"No treatment was established: {error}".ColourError());
					return false;
				}
				prepared.Add(template, application!);
			}
			if (echoTarget && !string.IsNullOrEmpty(TargetEmote))
				effectTarget.OutputHandler.Handle(new EmoteOutput(new Emote(TargetEmote, magician, magician, effectTarget), flags: TargetEmoteFlags));
			if (stillEligible?.Invoke() == false) return false;
			capacityChanges.Include(effectTarget);
			var hasLifetimePolicy = templates.OfType<IMagicSpellEffectLifetimePolicy>().Any(x => x.LifetimePolicy is not null);
			if (hasLifetimePolicy && !lifetimeAdmissions.ContainsKey(effectTarget))
				throw new InvalidOperationException("The accumulated detection recipient was not admitted before payment.");
			var lifetime = hasLifetimePolicy ? ResolveLifetime(lifetimeAdmissions.GetValueOrDefault(effectTarget), parentsAppliedThisCast) : null;
			MagicSpellParent head = new(effectTarget, this, magician, lifetime?.Power ?? power, effectOutcome)
			{
				ResolvedDuration = lifetime?.Duration ?? duration,
				LifetimeState = lifetime is null ? null : new(lifetime.Admission.Policy, lifetime.Grade)
			};
			var lifetimeOperationApplied = false;
			var ordinaryChildren = new List<IMagicSpellEffect>();
			bool OrdinaryChildStillAttached() => ordinaryChildren.Any(child =>
				head.SpellEffects.Contains(child) && effectTarget.Effects.Contains(child));
			var resolvedAny = templates.Length == 0;
			try
			{
				foreach (IMagicSpellEffectTemplate effect in templates)
				{
					if (stillEligible?.Invoke() == false) break;
					resolvedAny = true;
					IMagicSpellEffect? child;
					var operationReported = false;
					if (prepared.TryGetValue(effect, out var application))
					{
						if (invocation?.Configured is { } reporting && application is IMagicSpellEffectApplicationOperation operation)
						{
							operationReported = true;
							var report = operation.Apply(head);
							child = report.Effect;
							if (intended && report.Status == MagicEffectOperationStatus.Applied)
							{
								if (lifetime is null) reporting.AppliedIntendedOperation = true;
								else lifetimeOperationApplied = true;
							}
						}
						else child = application.Create(head);
					}
					else if (invocation?.Configured is { } reporting && effect is IMagicSpellEffectOperation operation)
					{
						operationReported = true;
						var report = operation.Apply(magician, effectTarget, effectOutcome, power, head, additionalParameters);
						child = report.Effect;
						if (intended && report.Status == MagicEffectOperationStatus.Applied)
						{
							if (lifetime is null) reporting.AppliedIntendedOperation = true;
							else lifetimeOperationApplied = true;
						}
					}
					else child = effect.GetOrApplyEffect(magician, effectTarget, effectOutcome, power, head, additionalParameters);
					if (child == null)
					{
						continue;
					}

					head.AddSpellEffect(child);
					effectTarget.AddEffect(child);
					if (intended && !operationReported) ordinaryChildren.Add(child);
				}
			}
			catch (Exception applicationError)
			{
				try { FinaliseParent(false); }
				catch (Exception parentError)
				{
					throw new AggregateException("Spell partial application and parent lifetime finalisation failed.", applicationError, parentError);
				}
				throw;
			}
			FinaliseParent();

			void FinaliseParent(bool applicationComplete = true)
			{
				if (lifetime is not null)
				{
					var changed = FinaliseLifetimeParent(head, lifetime, parentsAppliedThisCast, applicationComplete);
					if (changed && (lifetimeOperationApplied || applicationComplete && OrdinaryChildStillAttached()) &&
					    invocation?.Configured is { } reporting) reporting.AppliedIntendedOperation = true;
					return;
				}
				if (resolvedAny && AppliedEffectsAreExclusive && !(templates.Length == 0 && HasCasterLifetimePolicy))
					effectTarget.RemoveAllEffects<MagicSpellParent>(x => x.Spell.Id == Id && !parentsAppliedThisCast.Contains(x), fireRemovalAction: true);
				if (head.SpellEffects.Any())
				{
					effectTarget.AddEffect(head, duration);
					parentsAppliedThisCast.Add(head);
					if (applicationComplete && effectTarget.Effects.Contains(head) && OrdinaryChildStillAttached() &&
					    invocation?.Configured is { } reporting)
						reporting.AppliedIntendedOperation = true;
				}
			}
			return resolvedAny;
		}

		void EchoInterdiction(IPerceivable originalTarget, MagicInterdictionResult interdiction, bool reflected)
		{
			magician.OutputHandler.Send(
				reflected
					? $"A ward on {interdiction.Owner.HowSeen(magician, flags: PerceiveIgnoreFlags.IgnoreCanSee)} reflects your spell back on you."
					: $"A ward on {interdiction.Owner.HowSeen(magician, flags: PerceiveIgnoreFlags.IgnoreCanSee)} blocks your spell.");

			if (originalTarget is not ICharacter targetCharacter || targetCharacter == magician)
			{
				return;
			}

			if (!ReferenceEquals(interdiction.Owner, targetCharacter))
			{
				return;
			}

			targetCharacter.OutputHandler.Send(
				reflected
					? "Your ward reflects the magic back at its source."
					: "Your ward turns the magic aside.");
		}

		bool TargetResisted(IPerceivable spellTarget, out OpposedOutcome outcome, bool reflected = false,
			ITraitDefinition? sourceSaveTrait = null, Difficulty? sourceSaveDifficulty = null)
		{
			outcome = baseOutcome;
			var trait = sourceSaveTrait ?? OpposedTrait;
			var difficulty = sourceSaveDifficulty ?? OpposedDifficulty ?? Difficulty.Normal;
			if (trait is null || spellTarget is not ICharacter tch || (tch == magician && !reflected && sourceSaveTrait is null && !substanceActivation))
			{
				return false;
			}

			Dictionary<Difficulty, CheckOutcome> resist =
				resistCheck.CheckAgainstAllDifficulties(tch, difficulty, trait, magician);
			outcome = new OpposedOutcome(result, resist, CastingDifficulty, difficulty);
			if (outcome.Outcome != OpposedOutcomeDirection.Opponent)
			{
				return false;
			}

			if (!string.IsNullOrEmpty(TargetResistedEmote))
			{
				tch.OutputHandler.Handle(new EmoteOutput(
					new Emote(TargetResistedEmote, magician, magician, tch), flags: TargetEmoteFlags));
			}

			return true;
		}

		bool TargetWasRejected(IPerceivable originalTarget, bool mayReflect, ConfiguredAreaApplication? area = null)
		{
			if (area?.StillEligible() == false) return true;
			MagicInterdictionResult? interdiction =
				MagicInterdictionHelper.GetInterdiction(magician, originalTarget, School, mayReflect,
					_spellEffects.OfType<IMagicInterdictionTagProvider>().SelectMany(x => x.MagicInterdictionTags),
					additionalParameters);
			bool reflected = interdiction?.Mode == MagicInterdictionMode.Reflect && originalTarget is ICharacter &&
			                 originalTarget != magician;
			IPerceivable actualTarget = reflected ? magician : originalTarget;
			// The paid, admitted reflection spends the exact captured ward before output/application callbacks.
			// Stale authority holds this recipient; it must not become unprotected ordinary damage.
			if (reflected && !MagicInterdictionHelper.TryCommitReflection(interdiction!)) return true;

			if (interdiction is not null && !reflected)
			{
				EchoInterdiction(originalTarget, interdiction, false);
				return true;
			}
			if (EmotionalTemplate is { } emotional)
			{
				if (interdiction is not null) EchoInterdiction(originalTarget, interdiction, true);
				if (!string.IsNullOrEmpty(TargetEmote))
					actualTarget.OutputHandler.Handle(new EmoteOutput(new Emote(TargetEmote, magician, magician, actualTarget), flags: TargetEmoteFlags));
				if (reflected && interdiction!.Use?.IsCurrent == false) return true;
				var phase = BeginEmotionalResolution(magician, (ICharacter)actualTarget);
				var sourceOutcome = baseOutcome;
				var saved = phase.Recipient.Counter.Continue && emotional.Kind == Emotions.EmotionalSpellKind.Calm &&
					TargetResisted(actualTarget, out sourceOutcome, reflected, phase.Selection.Trait,
						emotional.Profile!.SaveDifficulty(phase.Recipient.Counter.RemainingIncomingGrade));
				var report = CompleteEmotionalResolution(phase, saved, sourceOutcome.Degree);
				if (!reflected && report.Status == MagicEffectOperationStatus.Applied && invocation?.Configured is { } reporting)
					reporting.AppliedIntendedOperation = true;
				return report.Status == MagicEffectOperationStatus.Rejected;
			}

			if (TargetResisted(actualTarget, out OpposedOutcome outcome, reflected))
			{
				return true;
			}

			if (interdiction is not null)
			{
				EchoInterdiction(originalTarget, interdiction, true);
			}
			if (reflected && interdiction!.Use?.IsCurrent == false) return true;
			using var damageScope = area is null ? null : new SpellAreaDamageScope(magician, actualTarget, this,
				area.DamageMultiplier, area.SharedDamage);
			Func<bool>? applicationFence = reflected && interdiction!.Use is { } committedUse
				? () => committedUse.IsCurrent && area?.StillEligible() != false
				: area is null ? null : area.StillEligible;
			return !ApplySpellEffect(actualTarget, _spellEffects, outcome.Degree, true, !reflected, applicationFence);
		}

		if (target is PerceivableGroup pg)
		{
			var groupHasMembers = false;
			var groupHasResolvedTarget = false;
			var areaApplications = invocation?.Configured?.AreaApplications;
			if (areaApplications is not null)
			{
				foreach (var application in areaApplications)
				{
					groupHasMembers = true;
					groupHasResolvedTarget |= !TargetWasRejected(application.Target, false, application);
				}
			}
			else
			{
				foreach (IPerceivable individual in pg.Members)
				{
					groupHasMembers = true;
					groupHasResolvedTarget |= !TargetWasRejected(individual, false);
				}
			}

			if (groupHasMembers && !groupHasResolvedTarget)
			{
				return;
			}
		}
		else if (target is ICharacter tch && tch != magician)
		{
			if (TargetWasRejected(tch, allowReflection))
			{
				return;
			}
		}
		else if (target is not null)
		{
			if (TargetWasRejected(target, false))
			{
				return;
			}
		}

		if (_casterSpellEffects.Any())
		{
			ApplySpellEffect(magician, _casterSpellEffects, OpposedOutcomeDegree.None);
		}
		powerInvocation?.Complete(MagicInvocationStatus.Succeeded);
		if (invocation is not null) invocation.Status = MagicInvocationStatus.Succeeded;
	}

	/// <summary>
	/// Resolves a prepared magical trap payload. This deliberately bypasses the casting action, material
	/// components, resource cost and caster lockout: those costs belong to laying the trap. It retains the
	/// spell's normal effects, target resistance, duration expression and persistent parent-effect model.
	/// </summary>
	public void ResolveTriggeredSpell(ICharacter magician, IPerceivable target, SpellPower power)
		=> ResolvePreparedSpell(magician, target, power, CheckOutcome.SimpleOutcome(CheckType.CastSpellCheck, Outcome.Pass));

	public void ResolveAttackSpell(ICharacter magician, IPerceivable target, SpellPower power, CheckOutcome attackOutcome)
	{
		if (!attackOutcome.IsPass() || Trigger is not SpellTriggers.AttackHitTrigger trigger ||
		    (trigger.TargetsItems ? target is not GameItems.IGameItem : target is not ICharacter)) return;
		ResolvePreparedSpell(magician, target, power, attackOutcome, true);
	}

	private void ResolvePreparedSpell(ICharacter magician, IPerceivable target, SpellPower power, CheckOutcome attackOutcome, bool attackPayload = false)
	{
		if (InfluenceScale is not null) return;
		using var capacityChanges = new SpellCapacityBatch();
		if (EmotionalTemplate is not null) throw new InvalidOperationException(MudSharp.Magic.SpellEffects.SourceEmotionalEffect.RuntimeIntegrationError);
		if (LifetimeConfigurationError is { } lifetimeError) throw new InvalidOperationException(lifetimeError);
		var lifetimeParents = new HashSet<MagicSpellParent>(ReferenceEqualityComparer.Instance);
		if (target is null && _spellEffects.Any(x => x.RequiresTarget))
		{
			return;
		}
		var targetLifetimeAdmission = target is null ? null : CaptureLifetimeAdmission(magician, target, _spellEffects, power);
		var casterLifetimeAdmission = CaptureLifetimeAdmission(magician, magician, _casterSpellEffects, power);

		var duration = TimeSpan.Zero;
		if (EffectDurationExpression is not null)
		{
			duration = TimeSpan.FromSeconds(
				EffectDurationExpression.EvaluateWith(magician, CastingTrait, TraitBonusContext.SpellDuration,
					("degrees", attackPayload ? Math.Max(1, attackOutcome.SuccessDegrees()) : 1), ("success", 1), ("power", (int)power)));
		}

		var effectOutcome = attackPayload ? new OpposedOutcome(attackOutcome, Outcome.NotTested).Degree : OpposedOutcomeDegree.None;
		if (OpposedTrait is not null && target is ICharacter targetCharacter && targetCharacter != magician)
		{
			var resistance = Gameworld.GetCheck(CheckType.ResistMagicSpellCheck)
				.CheckAgainstAllDifficulties(targetCharacter, OpposedDifficulty ?? Difficulty.Normal, OpposedTrait, magician);
			var opposed = new OpposedOutcome(attackOutcome, resistance[OpposedDifficulty ?? Difficulty.Normal].Outcome);
			if (opposed.Outcome == OpposedOutcomeDirection.Opponent)
			{
				if (!string.IsNullOrEmpty(TargetResistedEmote))
				{
					targetCharacter.OutputHandler.Handle(new EmoteOutput(
						new Emote(TargetResistedEmote, magician, magician, targetCharacter), flags: TargetEmoteFlags));
				}

				return;
			}

			effectOutcome = opposed.Degree;
		}

		if (target is not null)
		{
			if (!string.IsNullOrEmpty(TargetEmote))
			{
				target.OutputHandler.Handle(new EmoteOutput(
					new Emote(TargetEmote, magician, magician, target), flags: TargetEmoteFlags));
			}

			capacityChanges.Include(target);
			var lifetime = ResolveLifetime(targetLifetimeAdmission, lifetimeParents);
			var head = new MagicSpellParent(target, this, magician, lifetime?.Power ?? power, effectOutcome)
			{
				ResolvedDuration = lifetime?.Duration ?? TimeSpan.Zero,
				LifetimeState = lifetime is null ? null : new(lifetime.Admission.Policy, lifetime.Grade)
			};
			foreach (var effect in _spellEffects)
			{
				var child = effect.GetOrApplyEffect(magician, target, effectOutcome, power, head, []);
				if (child is null)
				{
					continue;
				}

				if (lifetime is null) { target.AddEffect(child); head.AddSpellEffect(child); }
				else
				{
					head.AddSpellEffect(child);
					try { target.AddEffect(child); }
					catch
					{
						if (!target.Effects.Contains(child)) head.RemoveSpellEffect(child);
						FinaliseLifetimeParent(head, lifetime, lifetimeParents, false);
						throw;
					}
				}
			}

			if (lifetime is not null)
			{
				FinaliseLifetimeParent(head, lifetime, lifetimeParents, true);
			}
			else if (AppliedEffectsAreExclusive && (_spellEffects.Any() || !HasCasterLifetimePolicy))
			{
				target.RemoveAllEffects<MagicSpellParent>(x => x.Spell.Id == Id, fireRemovalAction: true);
			}

			if (lifetime is null && head.SpellEffects.Any())
			{
				target.AddEffect(head, duration);
			}
		}

		if (!_casterSpellEffects.Any())
		{
			return;
		}

		capacityChanges.Include(magician);
		var casterOutcome = attackPayload ? new OpposedOutcome(attackOutcome, Outcome.NotTested).Degree : OpposedOutcomeDegree.None;
		var casterLifetime = ResolveLifetime(casterLifetimeAdmission, lifetimeParents);
		var casterHead = new MagicSpellParent(magician, this, magician, casterLifetime?.Power ?? power, casterOutcome)
		{
			ResolvedDuration = casterLifetime?.Duration ?? TimeSpan.Zero,
			LifetimeState = casterLifetime is null ? null : new(casterLifetime.Admission.Policy, casterLifetime.Grade)
		};
		foreach (var effect in _casterSpellEffects)
		{
			var child = effect.GetOrApplyEffect(magician, magician, casterOutcome, power, casterHead, []);
			if (child is null)
			{
				continue;
			}

			if (casterLifetime is null) { magician.AddEffect(child); casterHead.AddSpellEffect(child); }
			else
			{
				casterHead.AddSpellEffect(child);
				try { magician.AddEffect(child); }
				catch
				{
					if (!magician.Effects.Contains(child)) casterHead.RemoveSpellEffect(child);
					FinaliseLifetimeParent(casterHead, casterLifetime, lifetimeParents, false);
					throw;
				}
			}
		}

		if (casterLifetime is not null) FinaliseLifetimeParent(casterHead, casterLifetime, lifetimeParents, true);
		else if (casterHead.SpellEffects.Any())
		{
			magician.AddEffect(casterHead, duration);
		}
	}

    public bool ReadyForGame =>
		(InfluenceScale is null || !string.IsNullOrWhiteSpace(InfluenceScale) && SpellKnownProg is not null &&
		 !ScrollInscriptionAllowed && GradeProfile is null && _castingCosts.Count == 0 &&
		 _spellEffects.Count == 0 && _casterSpellEffects.Count == 0 &&
		 Trigger is ICastMagicTrigger fixedTrigger && fixedTrigger.MinimumPower == fixedTrigger.MaximumPower) &&
		LifetimeConfigurationError is null &&
        TargetFilterConfigurationError is null &&
        GradeConfigurationErrors().Count == 0 &&
        Trigger != null &&
		_spellEffects.OfType<SpellEffects.RejuvenateLandEffect>().Count() <= 1 &&
		!_casterSpellEffects.OfType<SpellEffects.RejuvenateLandEffect>().Any() &&
		_spellEffects.OfType<SpellEffects.RejuvenateLandEffect>().All(x => x.DefinitionError is null) &&
        (Trigger is SpellTriggers.AttackHitTrigger or SpellTriggers.SubstanceTrigger || !string.IsNullOrEmpty(CastingEmote)) &&
        (Trigger.TriggerYieldsTarget || _spellEffects.All(x => !x.RequiresTarget)) &&
        (!Trigger.TriggerMayFailToYieldTarget || !string.IsNullOrEmpty(TargetNullEmote)) &&
        (Trigger is SpellTriggers.SubstanceTrigger || EffectDurationExpression != null || _spellEffects.Concat(_casterSpellEffects).All(x => x.IsInstantaneous)) &&
        _spellEffects.All(x => x.IsCompatibleWithTrigger(Trigger)) &&
        (Trigger is SpellTriggers.SubstanceTrigger || CastingTrait != null);

    public string WhyNotReadyForGame(ICharacter builder)
    {
		if (LifetimeConfigurationError is { } lifetimeError) return lifetimeError;
		if (TargetFilterConfigurationError is { } filterError) return filterError;
		if (GradeConfigurationErrors().FirstOrDefault() is { } gradeError) return gradeError;
		if (_spellEffects.OfType<SpellEffects.RejuvenateLandEffect>().Count() > 1 || _casterSpellEffects.OfType<SpellEffects.RejuvenateLandEffect>().Any())
			return "rejuvenateland permits one target effect and cannot be a caster-side effect.";
		if (_spellEffects.OfType<SpellEffects.RejuvenateLandEffect>().Select(x => x.DefinitionError).FirstOrDefault(x => x is not null) is { } repairError)
			return repairError;

        if (Trigger == null)
        {
            return "every spell much have a trigger set.";
        }

        if (Trigger is not SpellTriggers.AttackHitTrigger and not SpellTriggers.SubstanceTrigger && string.IsNullOrEmpty(CastingEmote))
        {
            return "every spell must have a casting emote.";
        }

        if (!Trigger.TriggerYieldsTarget && _spellEffects.Any(x => x.RequiresTarget))
        {
            return
                "at least one of the spell effects requires a target, but the spell trigger does not supply one.";
        }

        if (Trigger.TriggerMayFailToYieldTarget && string.IsNullOrEmpty(TargetNullEmote))
        {
            return "the trigger may fail to yield a target, and you have no target null emote set.";
        }

        if (Trigger is not SpellTriggers.SubstanceTrigger && EffectDurationExpression == null && _spellEffects.Concat(_casterSpellEffects).Any(x => !x.IsInstantaneous))
        {
            return
                "there is no effect duration expression set, and at least one of the spell effects is not instantaneous.";
        }

        foreach (IMagicSpellEffectTemplate effect in _spellEffects)
        {
            if (!effect.IsCompatibleWithTrigger(Trigger))
            {
                return $"the {effect.Show(builder)} effect is not compatible with the {Trigger.Show(builder)} trigger.";
            }
        }

        if (Trigger is not SpellTriggers.SubstanceTrigger && CastingTrait == null)
        {
            return "every spell must have a casting trait.";
        }

        throw new ApplicationException("Got to the end of MagicSpell.WhyNotReadyForGame without finding an error.");
    }

    public string ShowPlayerHelp(ICharacter actor) => ShowPlayerHelp(actor, null);

	internal string ShowPlayerHelp(ICharacter actor, IVancianMagicCapability? capability)
    {
        StringBuilder sb = new();
        sb.AppendLine($"{Name.Colour(School.PowerListColour)}");
		sb.AppendLine($"Base spell level: {SpellLevel.ToString("N0", actor).ColourValue()}");
        sb.AppendLine($"Blurb: {Blurb.ColourCommand()}");
        sb.AppendLine($"Exclusive Effects: {AppliedEffectsAreExclusive.ToColouredString()}");
        sb.AppendLine();
        sb.AppendLine("Description:");
        sb.AppendLine();
        sb.AppendLine(Description.Wrap(actor.InnerLineFormatLength, "\t"));
		AppendCastingCostHelp(actor, sb, capability);

        if (InventoryPlanTemplate.Phases.First().Actions.Any())
        {
            sb.AppendLine();
            sb.AppendLine("Material Requirements:");
            foreach (IInventoryPlanAction action in InventoryPlanTemplate.Phases.First().Actions)
            {
                sb.AppendLine($"\t{action.Describe(actor)}");
            }
        }

        sb.AppendLine();
        sb.AppendLine($"Trigger: {Trigger.ShowPlayer(actor).ColourCommand()}");
        return sb.ToString();
    }

    #endregion

    #region Implementation of IFutureProgVariable

    public ProgVariableTypes Type => ProgVariableTypes.MagicSpell;
    public object GetObject => this;

    public IProgVariable GetProperty(string property)
    {
        switch (property.ToLowerInvariant())
        {
            case "spelllevel":
                return new NumberVariable(SpellLevel);
            case "scrollallowed":
                return new BooleanVariable(ScrollInscriptionAllowed);
            case "name":
                return new TextVariable(Name);
            case "id":
                return new NumberVariable(Id);
            case "description":
                return new TextVariable(Description);
            case "school":
                return School;
            case "exclusivedelay":
                return new TimeSpanVariable(ExclusiveDelay);
            case "nonexclusivedelay":
                return new TimeSpanVariable(NonExclusiveDelay);
            case "castingtrait":
                return CastingTrait;
            case "opposedtrait":
                return OpposedTrait;
        }

        throw new ApplicationException("Invalid property requested in MagicSpell.GetProperty");
    }

    private static IReadOnlyDictionary<string, ProgVariableTypes> DotReferenceHandler()
    {
        return new Dictionary<string, ProgVariableTypes>(StringComparer.InvariantCultureIgnoreCase)
        {
            { "spelllevel", ProgVariableTypes.Number },
            { "scrollallowed", ProgVariableTypes.Boolean },
            { "name", ProgVariableTypes.Text },
            { "id", ProgVariableTypes.Number },
            { "description", ProgVariableTypes.Text },
            { "school", ProgVariableTypes.MagicSchool },
            { "exclusivedelay", ProgVariableTypes.TimeSpan },
            { "nonexclusivedelay", ProgVariableTypes.TimeSpan },
            { "castingtrait", ProgVariableTypes.Trait },
            { "opposedtrait", ProgVariableTypes.Trait }
        };
    }

    private static IReadOnlyDictionary<string, string> DotReferenceHelp()
    {
        return new Dictionary<string, string>(StringComparer.InvariantCultureIgnoreCase)
        {
            { "spelllevel", "The spell's non-negative base spell level; zero is a real level." },
            { "scrollallowed", "Whether the spell currently permits scroll inscription and activation." },
            { "name", "The name of the spell" },
            { "id", "The Id of the spell" },
            { "description", "The description of the spell as seen in spellinfo" },
            { "school", "The MagicSchool to which this spell belongs" },
            { "exclusivedelay", "The lock-out timer to all other spells when cast" },
            { "nonexclusivedelay", "The lock-out timer to spells in the same school when cast" },
            { "castingtrait", "The trait that this spell uses to cast in checks" },
            { "opposedtrait", "If set, the trait rolled by those opposing this spell. Can be null." }
        };
    }

    public static void RegisterFutureProgCompiler()
    {
        ProgVariable.RegisterDotReferenceCompileInfo(ProgVariableTypes.MagicSpell, DotReferenceHandler(),
            DotReferenceHelp());
    }

    #endregion
}
