using MudSharp.Body;
using MudSharp.Body.Grouping;
using MudSharp.Body.Traits;
using MudSharp.Body.Traits.Improvement;
using MudSharp.Body.Traits.Subtypes;
using MudSharp.Character.Heritage;
using MudSharp.CharacterCreation;
using MudSharp.CharacterCreation.Resources;
using MudSharp.Combat;
using MudSharp.Commands.Modules;
using MudSharp.Commands.Trees;
using MudSharp.Community;
using MudSharp.Construction.Autobuilder;
using MudSharp.Database;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Property;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Form.Audio;
using MudSharp.Form.Audio.HearingProfiles;
using MudSharp.Form.Colour;
using MudSharp.Framework.Revision;
using MudSharp.Framework.Units;
using MudSharp.Health;
using MudSharp.Magic;
using MudSharp.Magic.Capabilities;
using MudSharp.Magic.Generators;
using MudSharp.Magic.Powers;
using MudSharp.Magic.Resources;
using MudSharp.NPC;
using MudSharp.NPC.AI;
using MudSharp.NPC.Templates;
using MudSharp.Planes;
using MudSharp.RPG.Checks;
using MudSharp.RPG.Dreams;
using MudSharp.RPG.Hints;
using Newtonsoft.Json.Linq;
using System.Numerics;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using AuctionHouse = MudSharp.Economy.Auctions.AuctionHouse;
using Bank = MudSharp.Economy.Banking.Bank;
using ChargenAdvice = MudSharp.CharacterCreation.ChargenAdvice;
using Dream = MudSharp.RPG.Dreams.Dream;
using MagicSpell = MudSharp.Magic.MagicSpell;
using NPCSpawner = MudSharp.NPC.NPCSpawner;
using Property = MudSharp.Economy.Property.Property;

namespace MudSharp.Commands.Helpers;



public partial class EditableItemHelper
{
    public static EditableItemHelper RaceHelper { get; } = new()
    {
        ItemName = "Race",
        ItemNamePlural = "Races",
        SetEditableItemAction = (actor, item) =>
        {
            actor.RemoveAllEffects<BuilderEditingEffect<IRace>>();
            if (item == null)
            {
                return;
            }

            actor.AddEffect(new BuilderEditingEffect<IRace>(actor) { EditingItem = (IRace)item });
        },
        GetEditableItemFunc = actor =>
            actor.CombinedEffectsOfType<BuilderEditingEffect<IRace>>().FirstOrDefault()?.EditingItem,
        GetAllEditableItems = actor => actor.Gameworld.Races.ToList(),
        GetEditableItemByIdFunc = (actor, id) => actor.Gameworld.Races.Get(id),
        GetEditableItemByIdOrNameFunc = (actor, input) => actor.Gameworld.Races.GetByIdOrName(input),
        AddItemToGameWorldAction = item => item.Gameworld.Add((IRace)item),
        CastToType = typeof(IRace),
        EditableNewAction = (actor, input) =>
        {
            if (input.IsFinished)
            {
                actor.OutputHandler.Send("You must specify a name for your race.");
                return;
            }

            string name = input.PopSpeech().TitleCase();
            if (actor.Gameworld.Races.Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send($"There is already a race called {name.ColourName()}. Names must be unique.");
                return;
            }

            if (input.IsFinished)
            {
                actor.OutputHandler.Send("You must specify a body prototype for your new race.");
                return;
            }

            IBodyPrototype body = actor.Gameworld.BodyPrototypes.GetByIdOrName(input.PopSpeech());
            if (body is null)
            {
                actor.OutputHandler.Send("There is no such body prototype.");
                return;
            }

            IRace parent = null;
            if (!input.IsFinished)
            {
                parent = actor.Gameworld.Races.GetByIdOrName(input.SafeRemainingArgument);
                if (parent is null)
                {
                    actor.OutputHandler.Send("There is no such race to set as the parent race of your new race.");
                    return;
                }
            }

            Race race = new(actor.Gameworld, name, body, parent);
            actor.Gameworld.Add(race);
            actor.RemoveAllEffects<BuilderEditingEffect<IRace>>();
            actor.AddEffect(new BuilderEditingEffect<IRace>(actor) { EditingItem = race });
            Ethnicity newEthnicity = new(actor.Gameworld, race, name);
            actor.Gameworld.Add(newEthnicity);
            actor.RemoveAllEffects<BuilderEditingEffect<IEthnicity>>();
            actor.AddEffect(new BuilderEditingEffect<IEthnicity>(actor) { EditingItem = newEthnicity });
            actor.OutputHandler.Send($"You create a new race called {name.ColourName()}{(parent is not null ? $" as a child race of {parent.Name.ColourName()}" : "")}, which you are now editing.\nAlso created a new ethnicity with the same name for that race, which you are also editing.");

        },
        EditableCloneAction = (actor, input) =>
        {
            if (input.IsFinished)
            {
                actor.OutputHandler.Send("Which race do you want to clone?");
                return;
            }

            IRace parent = actor.Gameworld.Races.GetByIdOrName(input.PopSpeech());
            if (parent is null)
            {
                actor.OutputHandler.Send("There is no such race for you to clone.");
                return;
            }

            if (input.IsFinished)
            {
                actor.OutputHandler.Send("You must specify a name for your race.");
                return;
            }

            string name = input.SafeRemainingArgument.TitleCase();
            if (actor.Gameworld.Races.Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send($"There is already a race called {name.ColourName()}. Names must be unique.");
                return;
            }

            IRace race = parent.Clone(name);
            actor.Gameworld.Add(race);
            actor.RemoveAllEffects<BuilderEditingEffect<IRace>>();
            actor.AddEffect(new BuilderEditingEffect<IRace>(actor) { EditingItem = race });
            Ethnicity newEthnicity = new(actor.Gameworld, race, name);
            actor.Gameworld.Add(newEthnicity);
            actor.RemoveAllEffects<BuilderEditingEffect<IEthnicity>>();
            actor.AddEffect(new BuilderEditingEffect<IEthnicity>(actor) { EditingItem = newEthnicity });
            actor.OutputHandler.Send(
                $"You clone the race {parent.Name.ColourName()} into a new race called {name.ColourName()}, which you are now editing.\nAlso created a new ethnicity for the new race, which you are now editing.");
        },

        GetListTableHeaderFunc = character => new List<string>
        {
            "Id",
            "Name",
            "Parent",
            "Breathing",
            "Swims",
            "Climbs",
            "Body",
            "# Ethnicities"
        },

        GetListTableContentsFunc = (character, protos) => from proto in protos.OfType<IRace>()
                                                          select new List<string>
                                                          {
                                                              proto.Id.ToString("N0", character),
                                                              proto.Name,
                                                              proto.ParentRace?.Name ?? "",
                                                              proto.BreathingStrategy.Name.TitleCase(),
                                                              proto.CanSwim.ToString(),
                                                              proto.CanClimb.ToString(),
                                                              proto.BaseBody.Name,
                                                              character.Gameworld.Ethnicities.Count(x => proto.SameRace(x.ParentRace)).ToString("N0", character).MXPSend($"ethnicity list {proto.Name}")
                                                          },

        CustomSearch = (protos, keyword, gameworld) =>
        {
            if (keyword.Length > 1 && keyword[0] == '+')
            {
                keyword = keyword[1..];
                return protos
                       .Cast<IRace>()
                       .Where(x =>
                           x.Name.Contains(keyword, StringComparison.InvariantCultureIgnoreCase) ||
                           x.Description.Contains(keyword))
                       .Cast<IEditableItem>()
                       .ToList();
            }

            if (keyword.Length > 1 && keyword[0] == '-')
            {
                keyword = keyword[1..];
                return protos
                       .Cast<IRace>()
                       .Where(x =>
                           !x.Name.Contains(keyword, StringComparison.InvariantCultureIgnoreCase) &&
                           !x.Description.Contains(keyword))
                       .Cast<IEditableItem>()
                       .ToList();
            }

            IRace race = gameworld.Races.GetByIdOrName(keyword);
            if (race is not null)
            {
                return protos
                       .Cast<IRace>()
                       .Where(x => x.ParentRace?.SameRace(race) == true)
                       .Cast<IEditableItem>()
                       .ToList();
            }

            return protos;
        },
        GetEditHeader = item => $"Race #{item.Id:N0} ({item.Name})",
        DefaultCommandHelp = HeritageBuilderModule.RaceHelp
    };

    public static EditableItemHelper BodypartShapeHelper { get; } = new()
    {
        ItemName = "Bodypart Shape",
        ItemNamePlural = "Bodypart Shapes",
        SetEditableItemAction = (actor, item) =>
        {
            actor.RemoveAllEffects<BuilderEditingEffect<IBodypartShape>>();
            if (item == null)
            {
                return;
            }

            actor.AddEffect(new BuilderEditingEffect<IBodypartShape>(actor) { EditingItem = (IBodypartShape)item });
        },
        GetEditableItemFunc = actor =>
            actor.CombinedEffectsOfType<BuilderEditingEffect<IBodypartShape>>().FirstOrDefault()?.EditingItem,
        GetAllEditableItems = actor => actor.Gameworld.BodypartShapes.ToList(),
        GetEditableItemByIdFunc = (actor, id) => actor.Gameworld.BodypartShapes.Get(id),
        GetEditableItemByIdOrNameFunc = (actor, input) => actor.Gameworld.BodypartShapes.GetByIdOrName(input),
        AddItemToGameWorldAction = item => item.Gameworld.Add((IBodypartShape)item),
        CastToType = typeof(IBodypartShape),
        EditableNewAction = (actor, input) =>
        {
            if (input.IsFinished)
            {
                actor.OutputHandler.Send("You must specify a name for your bodypart shape.");
                return;
            }

            string name = input.PopSpeech().TitleCase();
            if (actor.Gameworld.BodypartShapes.Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send(
                    $"There is already a bodypart shape called {name.ColourName()}. Names must be unique.");
                return;
            }

            BodypartShape shape = new(actor.Gameworld, name);
            actor.Gameworld.Add(shape);
            actor.RemoveAllEffects<BuilderEditingEffect<IBodypartShape>>();
            actor.AddEffect(new BuilderEditingEffect<IBodypartShape>(actor) { EditingItem = shape });
            actor.OutputHandler.Send(
                $"You create a new bodypart shape called {name.ColourName()}, which you are now editing.");
        },
        EditableCloneAction = (actor, input) =>
        {
            actor.OutputHandler.Send("Cloning is not supported for bodypart shapes.");
        },

        GetListTableHeaderFunc = character => new List<string>
        {
            "Id",
            "Name"
        },

        GetListTableContentsFunc = (character, protos) => from proto in protos.OfType<IBodypartShape>()
                                                          select new List<string>
                                                          {
                                                              proto.Id.ToString("N0", character),
                                                              proto.Name
                                                          },

        CustomSearch = null,
        GetEditHeader = item => $"Bodypart Shape #{item.Id:N0} ({item.Name})",
        DefaultCommandHelp = BuilderModule.BodypartShapesHelp
    };

    public static EditableItemHelper BodypartGroupHelper { get; } = new()
    {
        ItemName = "Bodypart Group",
        ItemNamePlural = "Bodypart Group",
        SetEditableItemAction = (actor, item) =>
        {
            actor.RemoveAllEffects<BuilderEditingEffect<IBodypartGroupDescriber>>();
            if (item == null)
            {
                return;
            }

            actor.AddEffect(new BuilderEditingEffect<IBodypartGroupDescriber>(actor) { EditingItem = (IBodypartGroupDescriber)item });
        },
        GetEditableItemFunc = actor =>
            actor.CombinedEffectsOfType<BuilderEditingEffect<IBodypartGroupDescriber>>().FirstOrDefault()?.EditingItem,
        GetAllEditableItems = actor => actor.Gameworld.BodypartGroupDescriptionRules.ToList(),
        GetEditableItemByIdFunc = (actor, id) => actor.Gameworld.BodypartGroupDescriptionRules.Get(id),
        GetEditableItemByIdOrNameFunc = (actor, input) => actor.Gameworld.BodypartGroupDescriptionRules.GetByIdOrName(input),
        AddItemToGameWorldAction = item => item.Gameworld.Add((IBodypartGroupDescriber)item),
        CastToType = typeof(IBodypartGroupDescriber),
        NameSetCommandAliases = new[] { "describedas", "desc", "description" },
        EditableNewAction = (actor, input) =>
        {
            bool direct = false;
            switch (input.PopForSwitch())
            {
                case "direct":
                    direct = true;
                    break;
                case "shape":
                    break;
                default:
                    actor.OutputHandler.Send("Do you want to create a #3direct#0 or #3shape#0 bodypart describer?".SubstituteANSIColour());
                    return;
            }

            if (input.IsFinished)
            {
                actor.OutputHandler.Send("Which body should this describer be made for?");
                return;
            }

            IBodyPrototype body = actor.Gameworld.BodyPrototypes.GetByIdOrName(input.PopSpeech());
            if (body is null)
            {
                actor.OutputHandler.Send($"There is no body identified by the text {input.Last.ColourCommand()}.");
                return;
            }

            if (input.IsFinished)
            {
                actor.OutputHandler.Send("You must specify a name for your bodypart shape.");
                return;
            }

            string name = input.SafeRemainingArgument.TitleCase();

            IBodypartGroupDescriber shape = direct ?
                (IBodypartGroupDescriber)new BodypartGroupIDDescriber(actor.Gameworld, name, body) :
                (IBodypartGroupDescriber)new BodypartGroupShapeDescriber(actor.Gameworld, name, body);
            actor.Gameworld.Add(shape);
            actor.RemoveAllEffects<BuilderEditingEffect<IBodypartGroupDescriber>>();
            actor.AddEffect(new BuilderEditingEffect<IBodypartGroupDescriber>(actor) { EditingItem = shape });
            actor.OutputHandler.Send($"You create a new bodypart group described called {name.ColourName()}, which you are now editing.");
        },
        EditableCloneAction = (actor, input) =>
        {
            if (input.IsFinished)
            {
                actor.OutputHandler.Send("Which bodypart group describer do you want to clone?");
                return;
            }

            IBodypartGroupDescriber group = actor.Gameworld.BodypartGroupDescriptionRules.GetByIdOrName(input.SafeRemainingArgument);
            if (group is null)
            {
                actor.OutputHandler.Send($"There is no such bodypart group describer identified by text {input.SafeRemainingArgument.ColourCommand()}.");
                return;
            }

            IBodypartGroupDescriber clone = group.Clone();
            actor.Gameworld.Add(clone);
            actor.RemoveAllEffects<BuilderEditingEffect<IBodypartGroupDescriber>>();
            actor.AddEffect(new BuilderEditingEffect<IBodypartGroupDescriber>(actor) { EditingItem = clone });
            actor.OutputHandler.Send($"You clone bodypart group {group.Name.ColourName()} to a duplicate group, which you are now editing.");
        },

        GetListTableHeaderFunc = character => new List<string>
        {
            "Id",
            "Name",
            "Type",
            "Body",
            "Comment"
        },

        GetListTableContentsFunc = (character, protos) => from proto in protos.OfType<IBodypartGroupDescriber>()
                                                          select new List<string>
                                                          {
                                                              proto.Id.ToString("N0", character),
                                                              proto.Name,
                                                              proto is BodypartGroupIDDescriber ? "Direct" : "Shape",
                                                              proto.BodyPrototype.Name,
                                                              proto.Comment
                                                          },

        CustomSearch = (protos, keyword, gameworld) =>
        {
            IBodyPrototype body = gameworld.BodyPrototypes.GetByIdOrName(keyword);
            if (body is null)
            {
                return protos;
            }

            return protos.OfType<IBodypartGroupDescriber>().Where(x => body.CountsAs(x.BodyPrototype)).ToList<IEditableItem>();
        },
        GetEditHeader = item => $"Bodypart Group Describer #{item.Id:N0} ({item.Name})",
        DefaultCommandHelp = BuilderModule.BodypartGroupHelp
    };

    public static EditableItemHelper ShieldTypeHelper { get; } = new()
    {
        ItemName = "Shield Type",
        ItemNamePlural = "Shield Types",
        SetEditableItemAction = (actor, item) =>
        {
            actor.RemoveAllEffects<BuilderEditingEffect<IShieldType>>();
            if (item == null)
            {
                return;
            }

            actor.AddEffect(new BuilderEditingEffect<IShieldType>(actor) { EditingItem = (IShieldType)item });
        },
        GetEditableItemFunc = actor =>
            actor.CombinedEffectsOfType<BuilderEditingEffect<IShieldType>>().FirstOrDefault()?.EditingItem,
        GetAllEditableItems = actor => actor.Gameworld.ShieldTypes.ToList(),
        GetEditableItemByIdFunc = (actor, id) => actor.Gameworld.ShieldTypes.Get(id),
        GetEditableItemByIdOrNameFunc = (actor, input) => actor.Gameworld.ShieldTypes.GetByIdOrName(input),
        AddItemToGameWorldAction = item => item.Gameworld.Add((IShieldType)item),
        CastToType = typeof(IShieldType),
        EditableNewAction = (actor, input) =>
        {
            if (input.IsFinished)
            {
                actor.OutputHandler.Send("You must specify a name for your shield type.");
                return;
            }

            string name = input.PopSpeech().TitleCase();
            if (actor.Gameworld.ShieldTypes.Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send(
                    $"There is already a shield type called {name.ColourName()}. Names must be unique.");
                return;
            }

            if (input.IsFinished)
            {
                actor.OutputHandler.Send($"Which skill or trait should this shield use for blocking?");
                return;
            }

            ITraitDefinition trait = actor.Gameworld.Traits.GetByIdOrName(input.PopSpeech());
            if (trait is null)
            {
                actor.OutputHandler.Send($"The text {input.Last.ColourCommand()} is not a valid skill or trait.");
                return;
            }

            if (input.IsFinished)
            {
                actor.OutputHandler.Send("Which armour type should this shield use?");
                return;
            }

            IArmourType armour = actor.Gameworld.ArmourTypes.GetByIdOrName(input.SafeRemainingArgument);
            if (armour is null)
            {
                actor.OutputHandler.Send($"There is no armour type identified by the text {input.SafeRemainingArgument.ColourCommand()}.");
                return;
            }

            ShieldType shield = new(actor.Gameworld, name, trait, armour);
            actor.Gameworld.Add(shield);
            actor.RemoveAllEffects<BuilderEditingEffect<IShieldType>>();
            actor.AddEffect(new BuilderEditingEffect<IShieldType>(actor) { EditingItem = shield });
            actor.OutputHandler.Send($"You create a new shield type called {name.ColourName()}, which you are now editing.");
        },
        EditableCloneAction = (actor, input) =>
        {
            if (input.IsFinished)
            {
                actor.OutputHandler.Send("Which shield type would you like to clone?");
                return;
            }

            IShieldType target = actor.Gameworld.ShieldTypes.GetByIdOrName(input.PopSpeech());
            if (target is null)
            {
                actor.OutputHandler.Send("There is no such shield type to clone.");
                return;
            }

            if (input.IsFinished)
            {
                actor.OutputHandler.Send("What name would you like to give to the cloned shield type?");
                return;
            }

            string name = input.SafeRemainingArgument.TitleCase();
            if (actor.Gameworld.ShieldTypes.Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send(
                    $"There is already a shield type called {name.ColourName()}. Names must be unique.");
                return;
            }

            IShieldType clone = target.Clone(name);
            actor.Gameworld.Add(clone);
            actor.RemoveAllEffects<BuilderEditingEffect<IShieldType>>();
            actor.AddEffect(new BuilderEditingEffect<IShieldType>(actor) { EditingItem = clone });
            actor.OutputHandler.Send($"You create a cloned shield type from {target.Name.ColourName()} called {name.ColourName()}, which you are now editing.");
        },

        GetListTableHeaderFunc = character => new List<string>
        {
            "Id",
            "Name",
            "Trait",
            "Bonus",
            "Stamina",
            "Armour"
        },

        GetListTableContentsFunc = (character, protos) => from proto in protos.OfType<IShieldType>()
                                                          select new List<string>
                                                          {
                                                              proto.Id.ToString("N0", character),
                                                              proto.Name,
                                                              proto.BlockTrait.Name,
                                                              proto.BlockBonus.ToBonusString(character),
                                                              proto.StaminaPerBlock.ToStringN2Colour(character),
                                                              proto.EffectiveArmourType?.Name ?? "",
                                                          },

        CustomSearch = null,
        GetEditHeader = item => $"Shield Type #{item.Id:N0} ({item.Name})",
        DefaultCommandHelp = CombatBuilderModule.ShieldTypeHelp
    };

    public static EditableItemHelper RangedWeaponTypeHelper { get; } = new()
    {
        ItemName = "Ranged Weapon Type",
        ItemNamePlural = "Ranged Weapon Types",
        SetEditableItemAction = (actor, item) =>
        {
            actor.RemoveAllEffects<BuilderEditingEffect<IRangedWeaponType>>();
            if (item == null)
            {
                return;
            }

            actor.AddEffect(new BuilderEditingEffect<IRangedWeaponType>(actor) { EditingItem = (IRangedWeaponType)item });
        },
        GetEditableItemFunc = actor =>
            actor.CombinedEffectsOfType<BuilderEditingEffect<IRangedWeaponType>>().FirstOrDefault()?.EditingItem,
        GetAllEditableItems = actor => actor.Gameworld.RangedWeaponTypes.ToList(),
        GetEditableItemByIdFunc = (actor, id) => actor.Gameworld.RangedWeaponTypes.Get(id),
        GetEditableItemByIdOrNameFunc = (actor, input) => actor.Gameworld.RangedWeaponTypes.GetByIdOrName(input),
        AddItemToGameWorldAction = item => item.Gameworld.Add((IRangedWeaponType)item),
        CastToType = typeof(IRangedWeaponType),
        EditableNewAction = (actor, input) =>
        {
            if (input.IsFinished)
            {
                actor.OutputHandler.Send("You must specify a name for your ranged weapon type.");
                return;
            }

            string name = input.PopSpeech().TitleCase();
            if (actor.Gameworld.RangedWeaponTypes.Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send(
                    $"There is already a ranged weapon type called {name.ColourName()}. Names must be unique.");
                return;
            }

            if (input.IsFinished)
            {
                actor.OutputHandler.Send($"Which ranged weapon type do you want this to be? The options are {Enum.GetValues<RangedWeaponType>().ListToColouredString()}.");
                return;
            }

            if (!input.PopSpeech().TryParseEnum<RangedWeaponType>(out RangedWeaponType type))
            {
                actor.OutputHandler.Send($"The text {input.Last.ColourCommand()} is not a valid ranged weapon type. The options are {Enum.GetValues<RangedWeaponType>().ListToColouredString()}.");
                return;
            }

            if (input.IsFinished)
            {
                actor.OutputHandler.Send("Which skill do you want to use to operate that weapon?");
                return;
            }

            ITraitDefinition skill = actor.Gameworld.Traits.GetByIdOrName(input.SafeRemainingArgument);
            if (skill is null)
            {
                actor.OutputHandler.Send($"There is no skill or trait identified by the text {input.SafeRemainingArgument.ColourCommand()}.");
                return;
            }

            RangedWeaponTypeDefinition weapon = new(actor.Gameworld, name, type, skill);
            actor.Gameworld.Add(weapon);
            actor.RemoveAllEffects<BuilderEditingEffect<IRangedWeaponType>>();
            actor.AddEffect(new BuilderEditingEffect<IRangedWeaponType>(actor) { EditingItem = weapon });
            actor.OutputHandler.Send($"You create a new ranged weapon type called {name.ColourName()}, which you are now editing.");
        },
        EditableCloneAction = (actor, input) =>
        {
            if (input.IsFinished)
            {
                actor.OutputHandler.Send("Which ranged weapon type would you like to clone?");
                return;
            }

            IRangedWeaponType target = actor.Gameworld.RangedWeaponTypes.GetByIdOrName(input.PopSpeech());
            if (target is null)
            {
                actor.OutputHandler.Send("There is no such ranged weapon type to clone.");
                return;
            }

            if (input.IsFinished)
            {
                actor.OutputHandler.Send("What name would you like to give to the cloned ranged weapon type?");
                return;
            }

            string name = input.SafeRemainingArgument.TitleCase();
            if (actor.Gameworld.RangedWeaponTypes.Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send(
                    $"There is already a ranged weapon type called {name.ColourName()}. Names must be unique.");
                return;
            }

            IRangedWeaponType clone = target.Clone(name);
            actor.Gameworld.Add(clone);
            actor.RemoveAllEffects<BuilderEditingEffect<IRangedWeaponType>>();
            actor.AddEffect(new BuilderEditingEffect<IRangedWeaponType>(actor) { EditingItem = clone });
            actor.OutputHandler.Send($"You create a cloned ranged weapon type from {target.Name.ColourName()} called {name.ColourName()}, which you are now editing.");
        },

        GetListTableHeaderFunc = character => new List<string>
        {
            "Id",
            "Name",
            "Class",
            "Type",
            "Ammunition",
            "Fire Trait",
        },

        GetListTableContentsFunc = (character, protos) => from proto in protos.OfType<IRangedWeaponType>()
                                                          select new List<string>
                                                          {
                                                              proto.Id.ToString("N0", character),
                                                              proto.Name,
                                                              proto.Classification.Describe(),
                                                              proto.RangedWeaponType.DescribeEnum(),
                                                              proto.SpecificAmmunitionGrade,
                                                              proto.FireTrait.Name
                                                          },

        CustomSearch = null,
        GetEditHeader = item => $"Ranged Weapon Type #{item.Id:N0} ({item.Name})",
        DefaultCommandHelp = CombatBuilderModule.RangedWeaponTypeHelp
    };

    public static EditableItemHelper WeaponTypeHelper { get; } = new()
    {
        ItemName = "Weapon Type",
        ItemNamePlural = "Weapon Types",
        SetEditableItemAction = (actor, item) =>
        {
            actor.RemoveAllEffects<BuilderEditingEffect<IWeaponType>>();
            if (item == null)
            {
                return;
            }

            actor.AddEffect(new BuilderEditingEffect<IWeaponType>(actor) { EditingItem = (IWeaponType)item });
        },
        GetEditableItemFunc = actor =>
            actor.CombinedEffectsOfType<BuilderEditingEffect<IWeaponType>>().FirstOrDefault()?.EditingItem,
        GetAllEditableItems = actor => actor.Gameworld.WeaponTypes.ToList(),
        GetEditableItemByIdFunc = (actor, id) => actor.Gameworld.WeaponTypes.Get(id),
        GetEditableItemByIdOrNameFunc = (actor, input) => actor.Gameworld.WeaponTypes.GetByIdOrName(input),
        AddItemToGameWorldAction = item => item.Gameworld.Add((IWeaponType)item),
        CastToType = typeof(IWeaponType),
        EditableNewAction = (actor, input) =>
        {
            if (input.IsFinished)
            {
                actor.OutputHandler.Send("You must specify a name for your weapon type.");
                return;
            }

            string name = input.PopSpeech().TitleCase();
            if (actor.Gameworld.WeaponTypes.Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send(
                    $"There is already an weapon type called {name.ColourName()}. Names must be unique.");
                return;
            }

            WeaponType weapon = new(actor.Gameworld, name);
            actor.Gameworld.Add(weapon);
            actor.RemoveAllEffects<BuilderEditingEffect<IWeaponType>>();
            actor.AddEffect(new BuilderEditingEffect<IWeaponType>(actor) { EditingItem = weapon });

            using (new FMDB())
            {
                Models.GameItemComponentProto dbcomp = new()
                {
                    Id = actor.Gameworld.ItemComponentProtos.NextID(),
                    RevisionNumber = 0,
                    Name = $"Weapon_{name.CollapseString()}",
                    Description = $"Turns an item into weapon type \"{name}\"",
                    EditableItem = new Models.EditableItem
                    {
                        BuilderAccountId = actor.Account.Id,
                        RevisionStatus = (int)RevisionStatus.Current,
                        RevisionNumber = 0,
                        BuilderDate = DateTime.UtcNow,
                        BuilderComment = "System generated"
                    },
                    Type = "MeleeWeapon",
                    Definition = $"<Definition><WeaponType>{weapon.Id}</WeaponType></Definition>"
                };
                FMDB.Context.GameItemComponentProtos.Add(dbcomp);
                FMDB.Context.SaveChanges();
                GameItems.IGameItemComponentProto comp = actor.Gameworld.GameItemComponentManager.GetProto(dbcomp, actor.Gameworld);
                actor.Gameworld.Add(comp);
                actor.OutputHandler.Send(
                    $"You create a new weapon type called {name.ColourName()}, which you are now editing.\nAlso created a matching item component to add to items called {comp.Name.ColourName()} with Id #{comp.Id.ToString("N0", actor)}.");
            }
        },
        EditableCloneAction = (actor, input) =>
        {
            if (input.IsFinished)
            {
                actor.OutputHandler.Send("Which weapon type would you like to clone?");
                return;
            }

            IWeaponType target = actor.Gameworld.WeaponTypes.GetByIdOrName(input.PopSpeech());
            if (target is null)
            {
                actor.OutputHandler.Send("There is no such weapon type to clone.");
                return;
            }

            if (input.IsFinished)
            {
                actor.OutputHandler.Send("What name would you like to give to the cloned weapon type?");
                return;
            }

            string name = input.SafeRemainingArgument.TitleCase();
            if (actor.Gameworld.WeaponTypes.Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send(
                    $"There is already an weapon type called {name.ColourName()}. Names must be unique.");
                return;
            }

            IWeaponType clone = target.Clone(name);
            actor.Gameworld.Add(clone);
            actor.RemoveAllEffects<BuilderEditingEffect<IWeaponType>>();
            actor.AddEffect(new BuilderEditingEffect<IWeaponType>(actor) { EditingItem = clone });
            using (new FMDB())
            {
                Models.GameItemComponentProto dbcomp = new()
                {
                    Id = actor.Gameworld.ItemComponentProtos.NextID(),
                    RevisionNumber = 0,
                    Name = $"Weapon_{clone.Name.CollapseString()}",
                    Description = $"Turns an item into weapon type \"{clone.Name}\"",
                    EditableItem = new Models.EditableItem
                    {
                        BuilderAccountId = actor.Account.Id,
                        RevisionStatus = (int)RevisionStatus.Current,
                        RevisionNumber = 0,
                        BuilderDate = DateTime.UtcNow,
                        BuilderComment = "System generated"
                    },
                    Type = "MeleeWeapon",
                    Definition = $"<Definition><WeaponType>{clone.Id}</WeaponType></Definition>"
                };
                FMDB.Context.GameItemComponentProtos.Add(dbcomp);
                FMDB.Context.SaveChanges();
                GameItems.IGameItemComponentProto comp = actor.Gameworld.GameItemComponentManager.GetProto(dbcomp, actor.Gameworld);
                actor.Gameworld.Add(comp);
                actor.OutputHandler.Send(
                    $"You create a cloned weapon type from {target.Name.ColourName()} called {name.ColourName()}, which you are now editing.\nAlso created a matching item component to add to items called {comp.Name.ColourName()} with Id #{comp.Id.ToString("N0", actor)}.");
            }
        },

        GetListTableHeaderFunc = character => new List<string>
        {
            "Id",
            "Name",
            "Class",
            "Attack",
            "Parry",
            "Parry Bonus",
            "Reach",
            "# Attacks"
        },

        GetListTableContentsFunc = (character, protos) => from proto in protos.OfType<IWeaponType>()
                                                          select new List<string>
                                                          {
                                                              proto.Id.ToString("N0", character),
                                                              proto.Name,
                                                              proto.Classification.Describe(),
                                                              proto.AttackTrait?.Name ?? "None",
                                                              proto.ParryTrait?.Name ?? "None",
                                                              proto.ParryBonus.ToBonusString(),
                                                              proto.Reach.ToString("N0", character),
                                                              proto.Attacks.Count().ToString("N0", character)
                                                          },

        CustomSearch = null,
        GetEditHeader = item => $"Weapon Type #{item.Id:N0} ({item.Name})",
        DefaultCommandHelp = CombatBuilderModule.WeaponTypeHelp
    };

    public static EditableItemHelper AmmunitionTypeHelper { get; } = new()
    {
        ItemName = "Ammunition Type",
        ItemNamePlural = "Ammunition Types",
        SetEditableItemAction = (actor, item) =>
        {
            actor.RemoveAllEffects<BuilderEditingEffect<IAmmunitionType>>();
            if (item == null)
            {
                return;
            }

            actor.AddEffect(new BuilderEditingEffect<IAmmunitionType>(actor) { EditingItem = (IAmmunitionType)item });
        },
        GetEditableItemFunc = actor =>
            actor.CombinedEffectsOfType<BuilderEditingEffect<IAmmunitionType>>().FirstOrDefault()?.EditingItem,
        GetAllEditableItems = actor => actor.Gameworld.AmmunitionTypes.ToList(),
        GetEditableItemByIdFunc = (actor, id) => actor.Gameworld.AmmunitionTypes.Get(id),
        GetEditableItemByIdOrNameFunc = (actor, input) => actor.Gameworld.AmmunitionTypes.GetByIdOrName(input),
        AddItemToGameWorldAction = item => item.Gameworld.Add((IAmmunitionType)item),
        CastToType = typeof(IAmmunitionType),
        EditableNewAction = (actor, input) =>
        {
            if (input.IsFinished)
            {
                actor.OutputHandler.Send("You must specify a name for your ammunition type.");
                return;
            }

            string name = input.PopSpeech().TitleCase();
            if (actor.Gameworld.AmmunitionTypes.Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send(
                    $"There is already an ammunition type called {name.ColourName()}. Names must be unique.");
                return;
            }

            if (input.IsFinished)
            {
                actor.OutputHandler.Send(
                    $"Which ranged weapon type do you want this ammunition to be set for by default? The valid options are {Enum.GetValues<RangedWeaponType>().Select(x => x.Describe().ColourName()).ListToString()}.");
                return;
            }

            if (!input.SafeRemainingArgument.TryParseEnum<RangedWeaponType>(out RangedWeaponType value))
            {
                actor.OutputHandler.Send(
                    $"This is not a valid ranged weapon type. The valid values are {Enum.GetValues<RangedWeaponType>().Select(x => x.Describe().ColourName()).ListToString()}.");
                return;
            }

            AmmunitionType ammo = new(actor.Gameworld, name, value);
            actor.Gameworld.Add(ammo);
            actor.RemoveAllEffects<BuilderEditingEffect<IAmmunitionType>>();
            actor.AddEffect(new BuilderEditingEffect<IAmmunitionType>(actor) { EditingItem = ammo });

            using (new FMDB())
            {
                Models.GameItemComponentProto dbcomp = new()
                {
                    Id = actor.Gameworld.ItemComponentProtos.NextID(),
                    RevisionNumber = 0,
                    Name = $"Ammo_{name.CollapseString()}",
                    Description = $"Turns an item into ammo type \"{name}\"",
                    EditableItem = new Models.EditableItem
                    {
                        BuilderAccountId = actor.Account.Id,
                        RevisionStatus = (int)RevisionStatus.Current,
                        RevisionNumber = 0,
                        BuilderDate = DateTime.UtcNow,
                        BuilderComment = "System generated"
                    },
                    Type = "Ammunition",
                    Definition = $"<Definition><AmmoType>{ammo.Id}</AmmoType></Definition>"
                };
                FMDB.Context.GameItemComponentProtos.Add(dbcomp);
                FMDB.Context.SaveChanges();
                GameItems.IGameItemComponentProto comp = actor.Gameworld.GameItemComponentManager.GetProto(dbcomp, actor.Gameworld);
                actor.Gameworld.Add(comp);
                actor.OutputHandler.Send(
                    $"You create a new ammunition type called {name.ColourName()} for {value.Describe().ColourValue()} weapons, which you are now editing.\nAlso created a matching item component to add to items called {comp.Name.ColourName()} with Id #{comp.Id.ToString("N0", actor)}.");
            }
        },
        EditableCloneAction = (actor, input) =>
        {
            if (input.IsFinished)
            {
                actor.OutputHandler.Send("Which ammunition type would you like to clone?");
                return;
            }

            IAmmunitionType target = actor.Gameworld.AmmunitionTypes.GetByIdOrName(input.PopSpeech());
            if (target is null)
            {
                actor.OutputHandler.Send("There is no such ammunition type to clone.");
                return;
            }

            if (input.IsFinished)
            {
                actor.OutputHandler.Send("What name would you like to give to the cloned ammunition type?");
                return;
            }

            string name = input.SafeRemainingArgument.TitleCase();
            if (actor.Gameworld.AmmunitionTypes.Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send(
                    $"There is already an ammunition type called {name.ColourName()}. Names must be unique.");
                return;
            }

            IAmmunitionType clone = target.Clone(name);
            actor.Gameworld.Add(clone);
            actor.RemoveAllEffects<BuilderEditingEffect<IAmmunitionType>>();
            actor.AddEffect(new BuilderEditingEffect<IAmmunitionType>(actor) { EditingItem = clone });
            using (new FMDB())
            {
                Models.GameItemComponentProto dbcomp = new()
                {
                    Id = actor.Gameworld.ItemComponentProtos.NextID(),
                    RevisionNumber = 0,
                    Name = $"Ammo_{clone.Name.CollapseString()}",
                    Description = $"Turns an item into ammo type \"{clone.Name}\"",
                    EditableItem = new Models.EditableItem
                    {
                        BuilderAccountId = actor.Account.Id,
                        RevisionStatus = (int)RevisionStatus.Current,
                        RevisionNumber = 0,
                        BuilderDate = DateTime.UtcNow,
                        BuilderComment = "System generated"
                    },
                    Type = "Ammunition",
                    Definition = $"<Definition><AmmoType>{clone.Id}</AmmoType></Definition>"
                };
                FMDB.Context.GameItemComponentProtos.Add(dbcomp);
                FMDB.Context.SaveChanges();
                GameItems.IGameItemComponentProto comp = actor.Gameworld.GameItemComponentManager.GetProto(dbcomp, actor.Gameworld);
                actor.Gameworld.Add(comp);
                actor.OutputHandler.Send(
                    $"You create a cloned ammunition type from {target.Name.ColourName()} called {name.ColourName()}, which you are now editing.\nAlso created a matching item component to add to items called {comp.Name.ColourName()} with Id #{comp.Id.ToString("N0", actor)}.");
            }
        },

        GetListTableHeaderFunc = character => new List<string>
        {
            "Id",
            "Name",
            "Grade",
            "Types",
            "Accuracy",
            "Damage Type",
            "Damage"
        },

        GetListTableContentsFunc = (character, protos) => from proto in protos.OfType<IAmmunitionType>()
                                                          select new List<string>
                                                          {
                                                              proto.Id.ToString("N0", character),
                                                              proto.Name,
                                                              proto.SpecificType,
                                                              proto.RangedWeaponTypes.Select(x => x.Describe())
                                                                   .ListToCommaSeparatedValues(", "),
                                                              proto.BaseAccuracy.ToBonusString(),
                                                              proto.DamageProfile.DamageType.Describe(),
                                                              proto.DamageProfile.DamageExpression.Formula
                                                                   .OriginalExpression
                                                          },

        CustomSearch = null,
        GetEditHeader = item => $"Ammunition Type #{item.Id:N0} ({item.Name})",
        DefaultCommandHelp = CombatBuilderModule.AmmunitionHelp
    };

    public static EditableItemHelper RangedCoverHelper { get; } = new()
    {
        ItemName = "Ranged Cover",
        ItemNamePlural = "Ranged Covers",
        SetEditableItemAction = (actor, item) =>
        {
            actor.RemoveAllEffects<BuilderEditingEffect<IRangedCover>>();
            if (item == null)
            {
                return;
            }

            actor.AddEffect(new BuilderEditingEffect<IRangedCover>(actor) { EditingItem = (IRangedCover)item });
        },
        GetEditableItemFunc = actor =>
                actor.CombinedEffectsOfType<BuilderEditingEffect<IRangedCover>>().FirstOrDefault()?.EditingItem,
        GetAllEditableItems = actor => actor.Gameworld.RangedCovers.ToList(),
        GetEditableItemByIdFunc = (actor, id) => actor.Gameworld.RangedCovers.Get(id),
        GetEditableItemByIdOrNameFunc = (actor, input) => actor.Gameworld.RangedCovers.GetByIdOrName(input),
        AddItemToGameWorldAction = item => item.Gameworld.Add((IRangedCover)item),
        CastToType = typeof(IRangedCover),
        EditableNewAction = (actor, input) =>
        {
            if (input.IsFinished)
            {
                actor.OutputHandler.Send("You must specify a name for your ranged cover.");
                return;
            }

            string name = input.PopSpeech().TitleCase();
            if (actor.Gameworld.RangedCovers.Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send($"There is already a ranged cover called {name.ColourName()}. Names must be unique.");
                return;
            }

            RangedCover cover = new(actor.Gameworld, name);
            actor.Gameworld.Add(cover);
            actor.RemoveAllEffects<BuilderEditingEffect<IRangedCover>>();
            actor.AddEffect(new BuilderEditingEffect<IRangedCover>(actor) { EditingItem = cover });
            actor.OutputHandler.Send($"You create a new ranged cover called {name.ColourName()}, which you are now editing.");
        },
        EditableCloneAction = (actor, input) =>
        {
            if (input.IsFinished)
            {
                actor.OutputHandler.Send("Which cover do you want to clone?");
                return;
            }

            IRangedCover template = actor.Gameworld.RangedCovers.GetByIdOrName(input.PopSpeech());
            if (template is null)
            {
                actor.OutputHandler.Send("There is no such ranged cover.");
                return;
            }

            if (input.IsFinished)
            {
                actor.OutputHandler.Send("What name will the new cover have?");
                return;
            }

            string name = input.SafeRemainingArgument.TitleCase();
            if (actor.Gameworld.RangedCovers.Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send($"There is already a ranged cover called {name.ColourName()}. Names must be unique.");
                return;
            }

            RangedCover cover = new((RangedCover)template, name);
            actor.Gameworld.Add(cover);
            actor.RemoveAllEffects<BuilderEditingEffect<IRangedCover>>();
            actor.AddEffect(new BuilderEditingEffect<IRangedCover>(actor) { EditingItem = cover });
            actor.OutputHandler.Send($"You clone a new ranged cover called {name.ColourName()} from {template.Name.ColourName()}, which you are now editing.");
        },

        GetListTableHeaderFunc = character => new List<string>
                {
                        "Id",
                        "Name",
                        "Type",
                        "Extent",
                        "Max#",
                        "Message"
                },

        GetListTableContentsFunc = (character, protos) => from proto in protos.OfType<IRangedCover>()
                                                          select new List<string>
                        {
                                proto.Id.ToString("N0", character),
                                proto.Name,
                                proto.CoverType.Describe(),
                                proto.CoverExtent.Describe(),
                                proto.MaximumSimultaneousCovers.ToString("N0", character),
                                proto.DescriptionString
                        },

        CustomSearch = null,
        GetEditHeader = item => $"Ranged Cover #{item.Id:N0} ({item.Name})",
        DefaultCommandHelp = CombatBuilderModule.RangedCoverHelp
    };

    public static EditableItemHelper ArmourTypeHelper { get; } = new()
    {
        ItemName = "Armour Type",
        ItemNamePlural = "Armour Types",
        SetEditableItemAction = (actor, item) =>
        {
            actor.RemoveAllEffects<BuilderEditingEffect<IArmourType>>();
            if (item == null)
            {
                return;
            }

            actor.AddEffect(new BuilderEditingEffect<IArmourType>(actor) { EditingItem = (IArmourType)item });
        },
        GetEditableItemFunc = actor =>
            actor.CombinedEffectsOfType<BuilderEditingEffect<IArmourType>>().FirstOrDefault()?.EditingItem,
        GetAllEditableItems = actor => actor.Gameworld.ArmourTypes.ToList(),
        GetEditableItemByIdFunc = (actor, id) => actor.Gameworld.ArmourTypes.Get(id),
        GetEditableItemByIdOrNameFunc = (actor, input) => actor.Gameworld.ArmourTypes.GetByIdOrName(input),
        AddItemToGameWorldAction = item => item.Gameworld.Add((IArmourType)item),
        CastToType = typeof(IArmourType),
        EditableNewAction = (actor, input) =>
        {
            if (input.IsFinished)
            {
                actor.OutputHandler.Send("You must specify a name for your armour type.");
                return;
            }

            string name = input.PopSpeech().TitleCase();
            if (actor.Gameworld.ArmourTypes.Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send(
                    $"There is already an armour type called {name.ColourName()}. Names must be unique.");
                return;
            }

            ArmourType armour = new(actor.Gameworld, name);
            actor.Gameworld.Add(armour);
            actor.RemoveAllEffects<BuilderEditingEffect<IArmourType>>();
            actor.AddEffect(new BuilderEditingEffect<IArmourType>(actor) { EditingItem = armour });

            using (new FMDB())
            {
                Models.GameItemComponentProto dbcomp = new()
                {
                    Id = actor.Gameworld.ItemComponentProtos.NextID(),
                    RevisionNumber = 0,
                    Name = $"Armour_{name.CollapseString()}",
                    Description = $"Turns an item into armour type \"{name}\"",
                    EditableItem = new Models.EditableItem
                    {
                        BuilderAccountId = actor.Account.Id,
                        RevisionStatus = (int)RevisionStatus.Current,
                        RevisionNumber = 0,
                        BuilderDate = DateTime.UtcNow,
                        BuilderComment = "System generated"
                    },
                    Type = "Armour",
                    Definition = $"<Definition><ArmourType>{armour.Id}</ArmourType></Definition>"
                };
                FMDB.Context.GameItemComponentProtos.Add(dbcomp);
                FMDB.Context.SaveChanges();
                GameItems.IGameItemComponentProto comp = actor.Gameworld.GameItemComponentManager.GetProto(dbcomp, actor.Gameworld);
                actor.Gameworld.Add(comp);
                actor.OutputHandler.Send(
                    $"You create a new armour type called {name.ColourName()}, which you are now editing.\nAlso created a matching item component to add to items called {comp.Name.ColourName()} with Id #{comp.Id.ToString("N0", actor)}.");
            }
        },
        EditableCloneAction = (actor, input) =>
        {
            if (input.IsFinished)
            {
                actor.OutputHandler.Send("Which armour type would you like to clone?");
                return;
            }

            IArmourType target = actor.Gameworld.ArmourTypes.GetByIdOrName(input.PopSpeech());
            if (target is null)
            {
                actor.OutputHandler.Send("There is no such armour type to clone.");
                return;
            }

            if (input.IsFinished)
            {
                actor.OutputHandler.Send("What name would you like to give to the cloned armour type?");
                return;
            }

            string name = input.SafeRemainingArgument.TitleCase();
            if (actor.Gameworld.ArmourTypes.Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send(
                    $"There is already an armour type called {name.ColourName()}. Names must be unique.");
                return;
            }

            IArmourType clone = target.Clone(name);
            actor.Gameworld.Add(clone);
            actor.RemoveAllEffects<BuilderEditingEffect<IArmourType>>();
            actor.AddEffect(new BuilderEditingEffect<IArmourType>(actor) { EditingItem = clone });
            using (new FMDB())
            {
                Models.GameItemComponentProto dbcomp = new()
                {
                    Id = actor.Gameworld.ItemComponentProtos.NextID(),
                    RevisionNumber = 0,
                    Name = $"Armour_{name.CollapseString()}",
                    Description = $"Turns an item into armour type \"{name}\"",
                    EditableItem = new Models.EditableItem
                    {
                        BuilderAccountId = actor.Account.Id,
                        RevisionStatus = (int)RevisionStatus.Current,
                        RevisionNumber = 0,
                        BuilderDate = DateTime.UtcNow,
                        BuilderComment = "System generated"
                    },
                    Type = "Armour",
                    Definition = $"<Definition><ArmourType>{clone.Id}</ArmourType></Definition>"
                };
                FMDB.Context.GameItemComponentProtos.Add(dbcomp);
                FMDB.Context.SaveChanges();
                GameItems.IGameItemComponentProto comp = actor.Gameworld.GameItemComponentManager.GetProto(dbcomp, actor.Gameworld);
                actor.Gameworld.Add(comp);
                actor.OutputHandler.Send(
                    $"You create a cloned armour type from {target.Name.ColourName()} called {name.ColourName()}, which you are now editing.\nAlso created a matching item component to add to items called {comp.Name.ColourName()} with Id #{comp.Id.ToString("N0", actor)}.");
            }
        },

        GetListTableHeaderFunc = character => new List<string>
        {
            "Id",
            "Name",
            "Min Pen",
            "Penalty",
            "Stack Penalty"
        },

        GetListTableContentsFunc = (character, protos) => from proto in protos.OfType<IArmourType>()
                                                          select new List<string>
                                                          {
                                                              proto.Id.ToString("N0", character),
                                                              proto.Name,
                                                              proto.MinimumPenetrationDegree.DescribeColour(),
                                                              proto.BaseDifficultyBonus.ToBonusString(character),
                                                              proto.StackedDifficultyBonus.ToBonusString(character)
                                                          },

        CustomSearch = null,
        GetEditHeader = item => $"Armour Type #{item.Id:N0} ({item.Name})",
        DefaultCommandHelp = CombatBuilderModule.ArmourTypeHelp
    };

    public static EditableItemHelper AttributeHelper { get; } = new()
    {
        ItemName = "Attribute",
        ItemNamePlural = "Attributes",
        SetEditableItemAction = (actor, item) =>
        {
            actor.RemoveAllEffects<BuilderEditingEffect<IAttributeDefinition>>();
            if (item == null)
            {
                return;
            }

            actor.AddEffect(new BuilderEditingEffect<IAttributeDefinition>(actor) { EditingItem = (IAttributeDefinition)item });
        },
        GetEditableItemFunc = actor =>
            actor.CombinedEffectsOfType<BuilderEditingEffect<IAttributeDefinition>>().FirstOrDefault()?.EditingItem,
        GetAllEditableItems = actor => actor.Gameworld.Traits.OfType<IAttributeDefinition>().ToList(),
        GetEditableItemByIdFunc = (actor, id) => actor.Gameworld.Traits.OfType<IAttributeDefinition>().Get(id),
        GetEditableItemByIdOrNameFunc = (actor, input) => actor.Gameworld.Traits.OfType<IAttributeDefinition>().GetByIdOrName(input),
        AddItemToGameWorldAction = item => item.Gameworld.Add((IAttributeDefinition)item),
        CastToType = typeof(IAttributeDefinition),
        EditableNewAction = (actor, input) =>
        {
            bool simple = true;
            switch (input.PopForSwitch())
            {
                case "simple":
                    break;
                case "derived":
                    simple = false;
                    break;
                default:
                    actor.OutputHandler.Send("You must specify #3simple#0 or #3derived#0 for your attribute type.");
                    return;
            }

            if (input.IsFinished)
            {
                actor.OutputHandler.Send("You must specify a name for your attribute.");
                return;
            }

            string name = input.PopSpeech().TitleCase();
            if (actor.Gameworld.Traits.OfType<IAttributeDefinition>().Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send(
                    $"There is already an attribute called {name.ColourName()}. Names must be unique.");
                return;
            }

            if (input.IsFinished)
            {
                actor.OutputHandler.Send("You must specify an alias for your attribute.");
                return;
            }

            string alias = input.PopSpeech().TitleCase();
            if (actor.Gameworld.Traits.OfType<IAttributeDefinition>().Any(x => x.Alias.EqualTo(alias)))
            {
                actor.OutputHandler.Send(
                    $"There is already an attribute with an alias of {alias.ColourName()}. Aliases must be unique.");
                return;
            }

            IAttributeDefinition attribute = simple ? (IAttributeDefinition)new AttributeDefinition(actor.Gameworld, name, alias) : new DerivedAttributeDefinition(actor.Gameworld, name, alias);
            actor.Gameworld.Add(attribute);
            actor.RemoveAllEffects<BuilderEditingEffect<IAttributeDefinition>>();
            actor.AddEffect(new BuilderEditingEffect<IAttributeDefinition>(actor) { EditingItem = attribute });
            actor.OutputHandler.Send($"You create a new attribute called {name.ColourName()} ({alias.ColourValue()}), which you are now editing.");
        },
        EditableCloneAction = (actor, input) =>
        {
            if (input.IsFinished)
            {
                actor.OutputHandler.Send("Which attribute would you like to clone?");
                return;
            }

            IAttributeDefinition target = actor.Gameworld.Traits.OfType<IAttributeDefinition>().GetByIdOrName(input.PopSpeech());
            if (target is null)
            {
                actor.OutputHandler.Send("There is no such attribute to clone.");
                return;
            }

            if (input.IsFinished)
            {
                actor.OutputHandler.Send("You must specify a name for your attribute.");
                return;
            }

            string name = input.PopSpeech().TitleCase();
            if (actor.Gameworld.Traits.OfType<IAttributeDefinition>().Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send(
                    $"There is already an attribute called {name.ColourName()}. Names must be unique.");
                return;
            }

            if (input.IsFinished)
            {
                actor.OutputHandler.Send("You must specify an alias for your attribute.");
                return;
            }

            string alias = input.PopSpeech().TitleCase();
            if (actor.Gameworld.Traits.OfType<IAttributeDefinition>().Any(x => x.Alias.EqualTo(alias)))
            {
                actor.OutputHandler.Send(
                    $"There is already an attribute with an alias of {alias.ColourName()}. Aliases must be unique.");
                return;
            }

            IAttributeDefinition clone = target.Clone(name, alias);
            actor.Gameworld.Add(clone);
            actor.RemoveAllEffects<BuilderEditingEffect<IAttributeDefinition>>();
            actor.AddEffect(new BuilderEditingEffect<IAttributeDefinition>(actor) { EditingItem = clone });
            actor.OutputHandler.Send($"You clone the attribute {target.Name.ColourName()} into a new attribute called {name.ColourName()} ({alias.ColourValue()}), which you are now editing.");
        },

        GetListTableHeaderFunc = character => new List<string>
        {
            "Id",
            "Name",
            "Alias",
            "Group",
            "Sub",
            "Score",
            "Attributes"
        },

        GetListTableContentsFunc = (character, protos) => from proto in protos.OfType<IAttributeDefinition>()
                                                          select new List<string>
                                                          {
                                                              proto.Id.ToString("N0", character),
                                                              proto.Name,
                                                              proto.Alias,
                                                              proto.Group,
                                                              proto.DisplayAsSubAttribute.ToColouredString(),
                                                              proto.ShowInScoreCommand.ToColouredString(),
                                                              proto.ShowInAttributeCommand.ToColouredString()
                                                          },

        CustomSearch = null,
        GetEditHeader = item => $"Attribute #{item.Id:N0} ({item.Name})",
        DefaultCommandHelp = BuilderModule.AttributeCommandHelp
    };

    public static EditableItemHelper NPCSpawnerHelper { get; } = new()
    {
        ItemName = "NPC Spawner",
        ItemNamePlural = "NPC Spawners",
        SetEditableItemAction = (actor, item) =>
        {
            actor.RemoveAllEffects<BuilderEditingEffect<INPCSpawner>>();
            if (item == null)
            {
                return;
            }

            actor.AddEffect(new BuilderEditingEffect<INPCSpawner>(actor) { EditingItem = (INPCSpawner)item });
        },
        GetEditableItemFunc = actor =>
            actor.CombinedEffectsOfType<BuilderEditingEffect<INPCSpawner>>().FirstOrDefault()?.EditingItem,
        GetAllEditableItems = actor => actor.Gameworld.NPCSpawners.ToList(),
        GetEditableItemByIdFunc = (actor, id) => actor.Gameworld.NPCSpawners.Get(id),
        GetEditableItemByIdOrNameFunc = (actor, input) => actor.Gameworld.NPCSpawners.GetByIdOrName(input),
        AddItemToGameWorldAction = item => item.Gameworld.Add((INPCSpawner)item),
        CastToType = typeof(INPCSpawner),
        EditableNewAction = (actor, input) =>
        {
            if (input.IsFinished)
            {
                actor.OutputHandler.Send("You must specify a name for your NPC Spawner.");
                return;
            }

            string name = input.SafeRemainingArgument.TitleCase();
            if (actor.Gameworld.NPCSpawners.Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send(
                    $"There is already an NPC Spawner called {name.ColourName()}. Names must be unique.");
                return;
            }

            NPCSpawner spawner = new(actor.Gameworld, name);
            actor.Gameworld.Add(spawner);
            actor.RemoveAllEffects<BuilderEditingEffect<INPCSpawner>>();
            actor.AddEffect(new BuilderEditingEffect<INPCSpawner>(actor) { EditingItem = spawner });
            actor.OutputHandler.Send(
                $"You create a new NPC Spawner called {name.ColourName()}, which you are now editing.");
        },
        EditableCloneAction = (actor, input) =>
        {
            if (input.IsFinished)
            {
                actor.OutputHandler.Send("Which NPC Spawner would you like to clone?");
                return;
            }

            INPCSpawner target = actor.Gameworld.NPCSpawners.GetByIdOrName(input.SafeRemainingArgument);
            if (target is not NPCSpawner npcTarget)
            {
                actor.OutputHandler.Send("There is no such NPC Spawner to clone.");
                return;
            }

            if (input.IsFinished)
            {
                actor.OutputHandler.Send("What name would you like to give to the cloned NPC Spawner?");
                return;
            }

            string name = input.SafeRemainingArgument.TitleCase();
            if (actor.Gameworld.NPCSpawners.Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send(
                    $"There is already an NPC Spawner called {name.ColourName()}. Names must be unique.");
                return;
            }

            NPCSpawner clone = new(npcTarget, name);
            actor.Gameworld.Add(clone);
            actor.RemoveAllEffects<BuilderEditingEffect<INPCSpawner>>();
            actor.AddEffect(new BuilderEditingEffect<INPCSpawner>(actor) { EditingItem = clone });
            actor.OutputHandler.Send(
                $"You create a cloned NPC Spawner from {target.Name.ColourName()} called {clone.Name.ColourName()}, which you are now editing.");
        },

        GetListTableHeaderFunc = character => new List<string>
        {
            "Id",
            "Name",
            "Active"
        },

        GetListTableContentsFunc = (character, protos) => from proto in protos.OfType<INPCSpawner>()
                                                          select new List<string>
                                                          {
                                                              proto.Id.ToString("N0", character),
                                                              proto.Name,
                                                              proto.IsActive.ToColouredString()
                                                          },

        CustomSearch = null,
        GetEditHeader = item => $"NPC Spawner #{item.Id:N0} ({item.Name})",
        DefaultCommandHelp = NPCBuilderModule.NPCSpawnerHelp
    };

    public static EditableItemHelper AreaBuilder { get; } = new()
    {
        ItemName = "Autobuilder Area",
        ItemNamePlural = "Autobuilder Areas",
        SetEditableItemAction = (actor, item) =>
        {
            actor.RemoveAllEffects<BuilderEditingEffect<IAutobuilderArea>>();
            if (item == null)
            {
                return;
            }

            actor.AddEffect(new BuilderEditingEffect<IAutobuilderArea>(actor) { EditingItem = (IAutobuilderArea)item });
        },
        GetEditableItemFunc = actor =>
            actor.CombinedEffectsOfType<BuilderEditingEffect<IAutobuilderArea>>().FirstOrDefault()?.EditingItem,
        GetAllEditableItems = actor => actor.Gameworld.AutobuilderAreas.ToList(),
        GetEditableItemByIdFunc = (actor, id) => actor.Gameworld.AutobuilderAreas.Get(id),
        GetEditableItemByIdOrNameFunc = (actor, input) => actor.Gameworld.AutobuilderAreas.GetByIdOrName(input),
        AddItemToGameWorldAction = item => item.Gameworld.Add((IAutobuilderArea)item),
        CastToType = typeof(IAutobuilderArea),
        EditableNewAction = (actor, input) =>
        {
            if (input.IsFinished)
            {
                actor.OutputHandler.Send("You must specify a name for your new area template.");
                return;
            }

            string name = input.PopSpeech().TitleCase();

            if (actor.Gameworld.AutobuilderAreas.Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send(
                    "There is already an autobuilder area template with that name. Names must be unique.");
                return;
            }

            if (input.IsFinished)
            {
                actor.OutputHandler.Send(
                    $"What type of autobuilder area template would you like to create? The valid options are {AutobuilderFactory.AreaLoaderTypes.Select(x => x.ColourName()).ListToString()}.");
                return;
            }

            IAutobuilderArea item = AutobuilderFactory.LoadAreaFromBuilder(actor.Gameworld, input.SafeRemainingArgument, name);
            if (item == null)
            {
                actor.OutputHandler.Send(
                    $"That is not a valid area template type. The valid options are {AutobuilderFactory.AreaLoaderTypes.Select(x => x.ColourName()).ListToString()}.");
                return;
            }

            actor.Gameworld.Add(item);
            actor.RemoveAllEffects<BuilderEditingEffect<IAutobuilderArea>>();
            actor.AddEffect(new BuilderEditingEffect<IAutobuilderArea>(actor) { EditingItem = item });
            actor.OutputHandler.Send(
                $"You create a new autobuilder area template called {name.ColourValue()}, which you are now editing.");
        },
        EditableCloneAction = (actor, input) =>
        {
            if (input.IsFinished)
            {
                actor.OutputHandler.Send("Which autobuilder area template do you want to clone?");
                return;
            }

            IAutobuilderArea template = actor.Gameworld.AutobuilderAreas.GetByIdOrName(input.PopSpeech());
            if (template == null)
            {
                actor.OutputHandler.Send("There is no such autobuilder area template.");
                return;
            }

            if (input.IsFinished)
            {
                actor.OutputHandler.Send("You must specify a name for your new autobuilder area template.");
                return;
            }

            string name = input.SafeRemainingArgument;
            if (actor.Gameworld.AutobuilderAreas.Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send(
                    $"There is already an autobuilder area template with that name. Names must be unique.");
                return;
            }

            IAutobuilderArea clone = template.Clone(name);
            actor.Gameworld.Add(clone);
            actor.RemoveAllEffects<BuilderEditingEffect<IAutobuilderArea>>();
            actor.AddEffect(new BuilderEditingEffect<IAutobuilderArea>(actor) { EditingItem = clone });
            actor.OutputHandler.Send(
                $"You clone the autobuilder area template {template.Name.ColourValue()} to a new template called {clone.Name.ColourValue()}, which you are now editing.");
        },

        GetListTableHeaderFunc = character => new List<string>
        {
            "Id",
            "Name",
            "Blurb"
        },

        GetListTableContentsFunc = (character, protos) => from proto in protos.OfType<IAutobuilderArea>()
                                                          select new List<string>
                                                          {
                                                              proto.Id.ToString("N0", character),
                                                              proto.Name,
                                                              proto.ShowCommandByLine
                                                          },

        CustomSearch = null,

        DefaultCommandHelp = RoomBuilderModule.AutoAreaHelpText,

        GetEditHeader = item => $"Autobuilder Area Template #{item.Id:N0} ({item.Name})"
    };

    public static EditableItemHelper RoomBuilder { get; } = new()
    {
        ItemName = "Autobuilder Room",
        ItemNamePlural = "Autobuilder Rooms",
        SetEditableItemAction = (actor, item) =>
        {
            actor.RemoveAllEffects<BuilderEditingEffect<IAutobuilderRoom>>();
            if (item == null)
            {
                return;
            }

            actor.AddEffect(new BuilderEditingEffect<IAutobuilderRoom>(actor) { EditingItem = (IAutobuilderRoom)item });
        },
        GetEditableItemFunc = actor =>
            actor.CombinedEffectsOfType<BuilderEditingEffect<IAutobuilderRoom>>().FirstOrDefault()?.EditingItem,
        GetAllEditableItems = actor => actor.Gameworld.AutobuilderRooms.ToList(),
        GetEditableItemByIdFunc = (actor, id) => actor.Gameworld.AutobuilderRooms.Get(id),
        GetEditableItemByIdOrNameFunc = (actor, input) => actor.Gameworld.AutobuilderRooms.GetByIdOrName(input),
        AddItemToGameWorldAction = item => item.Gameworld.Add((IAutobuilderRoom)item),
        CastToType = typeof(IAutobuilderRoom),
        EditableNewAction = (actor, input) =>
        {
            if (input.IsFinished)
            {
                actor.OutputHandler.Send("You must specify a name for your new room template.");
                return;
            }

            string name = input.PopSpeech().TitleCase();

            if (actor.Gameworld.AutobuilderRooms.Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send(
                    "There is already an autobuilder room template with that name. Names must be unique.");
                return;
            }

            if (input.IsFinished)
            {
                actor.OutputHandler.Send(
                    $"What type of autobuilder room template would you like to create? The valid options are {AutobuilderFactory.RoomLoaderTypes.Select(x => x.ColourName()).ListToString()}.");
                return;
            }

            IAutobuilderRoom item = AutobuilderFactory.LoadRoomFromBuilder(actor.Gameworld, input.SafeRemainingArgument, name);
            if (item == null)
            {
                actor.OutputHandler.Send(
                    $"That is not a valid room template type. The valid options are {AutobuilderFactory.RoomLoaderTypes.Select(x => x.ColourName()).ListToString()}.");
                return;
            }

            actor.Gameworld.Add(item);
            actor.RemoveAllEffects<BuilderEditingEffect<IAutobuilderRoom>>();
            actor.AddEffect(new BuilderEditingEffect<IAutobuilderRoom>(actor) { EditingItem = item });
            actor.OutputHandler.Send(
                $"You create a new autobuilder room template called {name.ColourValue()}, which you are now editing.");
        },
        EditableCloneAction = (actor, input) =>
        {
            if (input.IsFinished)
            {
                actor.OutputHandler.Send("Which autobuilder room template do you want to clone?");
                return;
            }

            IAutobuilderRoom template = actor.Gameworld.AutobuilderRooms.GetByIdOrName(input.PopSpeech());
            if (template == null)
            {
                actor.OutputHandler.Send("There is no such autobuilder room template.");
                return;
            }

            if (input.IsFinished)
            {
                actor.OutputHandler.Send("You must specify a name for your new autobuilder room template.");
                return;
            }

            string name = input.SafeRemainingArgument;
            if (actor.Gameworld.AutobuilderRooms.Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send(
                    $"There is already an autobuilder room template with that name. Names must be unique.");
                return;
            }

            IAutobuilderRoom clone = template.Clone(name);
            actor.Gameworld.Add(clone);
            actor.RemoveAllEffects<BuilderEditingEffect<IAutobuilderRoom>>();
            actor.AddEffect(new BuilderEditingEffect<IAutobuilderRoom>(actor) { EditingItem = clone });
            actor.OutputHandler.Send(
                $"You clone the autobuilder room template {template.Name.ColourValue()} to a new template called {clone.Name.ColourValue()}, which you are now editing.");
        },

        GetListTableHeaderFunc = character => new List<string>
        {
            "Id",
            "Name",
            "Blurb"
        },

        GetListTableContentsFunc = (character, protos) => from proto in protos.OfType<IAutobuilderRoom>()
                                                          select new List<string>
                                                          {
                                                              proto.Id.ToString("N0", character),
                                                              proto.Name,
                                                              proto.ShowCommandByline
                                                          },

        CustomSearch = null,

        DefaultCommandHelp = RoomBuilderModule.AutoRoomHelpText,

        GetEditHeader = item => $"Autobuilder Room Template #{item.Id:N0} ({item.Name})"
    };

    public static EditableItemHelper DreamHelper { get; } = new()
    {
        ItemName = "Dream",
        ItemNamePlural = "Dreams",
        SetEditableItemAction = (actor, item) =>
        {
            actor.RemoveAllEffects<BuilderEditingEffect<IDream>>();
            if (item == null)
            {
                return;
            }

            actor.AddEffect(new BuilderEditingEffect<IDream>(actor) { EditingItem = (IDream)item });
        },
        GetEditableItemFunc = actor =>
            actor.CombinedEffectsOfType<BuilderEditingEffect<IDream>>().FirstOrDefault()?.EditingItem,
        GetAllEditableItems = actor => actor.Gameworld.Dreams.ToList(),
        GetEditableItemByIdFunc = (actor, id) => actor.Gameworld.Dreams.Get(id),
        GetEditableItemByIdOrNameFunc = (actor, input) => actor.Gameworld.Dreams.GetByIdOrName(input),
        AddItemToGameWorldAction = item => item.Gameworld.Add((IDream)item),
        CastToType = typeof(IDream),
        EditableNewAction = (actor, input) =>
        {
            if (input.IsFinished)
            {
                actor.OutputHandler.Send("You must specify a name for your new dream.");
                return;
            }

            string name = input.PopSpeech().TitleCase();

            if (actor.Gameworld.Dreams.Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send(
                    "There is already an dream with that name. Names must be unique.");
                return;
            }

            Dream item = new(name, actor.Gameworld);

            actor.Gameworld.Add(item);
            actor.RemoveAllEffects<BuilderEditingEffect<IDream>>();
            actor.AddEffect(new BuilderEditingEffect<IDream>(actor) { EditingItem = item });
            actor.OutputHandler.Send(
                $"You create a new dream called {name.ColourValue()}, which you are now editing.");
        },
        EditableCloneAction = (actor, input) =>
        {
            if (input.IsFinished)
            {
                actor.OutputHandler.Send("Which dream do you want to clone?");
                return;
            }

            IDream template = actor.Gameworld.Dreams.GetByIdOrName(input.PopSpeech());
            if (template == null)
            {
                actor.OutputHandler.Send("There is no such dream.");
                return;
            }

            if (input.IsFinished)
            {
                actor.OutputHandler.Send("You must specify a name for your new dream.");
                return;
            }

            string name = input.SafeRemainingArgument;
            if (actor.Gameworld.Dreams.Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send($"There is already a dream with that name. Names must be unique.");
                return;
            }

            IDream clone = template.Clone(name);
            actor.Gameworld.Add(clone);
            actor.RemoveAllEffects<BuilderEditingEffect<IDream>>();
            actor.AddEffect(new BuilderEditingEffect<IDream>(actor) { EditingItem = clone });
            actor.OutputHandler.Send(
                $"You clone the dream {template.Name.ColourValue()} to a new dream called {clone.Name.ColourValue()}, which you are now editing.");
        },

        GetListTableHeaderFunc = character => new List<string>
        {
            "Id",
            "Name",
            "CanDream",
            "Length",
            "Once"
        },

        GetListTableContentsFunc = (character, protos) => from proto in protos.OfType<IDream>()
                                                          select new List<string>
                                                          {
                                                              proto.Id.ToString("N0", character),
                                                              proto.Name,
                                                              proto.CanDreamProg?.MXPClickableFunctionName() ??
                                                              "Manual Only",
                                                              TimeSpan.FromSeconds(
                                                                          proto.DreamStages.Sum(x => x.WaitSeconds))
                                                                      .Describe(character),
                                                              proto.OnceOnly.ToColouredString()
                                                          },

        CustomSearch = null,

        DefaultCommandHelp = BuilderModule.DreamHelpText,

        GetEditHeader = item => $"Dream #{item.Id:N0} ({item.Name})"
    };

    public static EditableItemHelper AIHelper { get; } = new()
    {
        ItemName = "AI",
        ItemNamePlural = "AIs",
        SetEditableItemAction = (actor, item) =>
        {
            actor.RemoveAllEffects<BuilderEditingEffect<IArtificialIntelligence>>();
            if (item == null)
            {
                return;
            }

            actor.AddEffect(new BuilderEditingEffect<IArtificialIntelligence>(actor) { EditingItem = (IArtificialIntelligence)item });
        },
        GetEditableItemFunc = actor =>
            actor.CombinedEffectsOfType<BuilderEditingEffect<IArtificialIntelligence>>().FirstOrDefault()?.EditingItem,
        GetAllEditableItems = actor => actor.Gameworld.AIs.ToList(),
        GetEditableItemByIdFunc = (actor, id) => actor.Gameworld.AIs.Get(id),
        GetEditableItemByIdOrNameFunc = (actor, input) => actor.Gameworld.AIs.GetByIdOrName(input),
        AddItemToGameWorldAction = item => item.Gameworld.Add((IArtificialIntelligence)item),
        CastToType = typeof(IArtificialIntelligence),
        EditableNewAction = (actor, input) =>
        {
            IArtificialIntelligence newItem = ArtificialIntelligenceBase.LoadFromBuilderInput(actor, input);
            if (newItem is null)
            {
                return;
            }

            actor.Gameworld.Add(newItem);
            actor.RemoveAllEffects<BuilderEditingEffect<IArtificialIntelligence>>();
            actor.AddEffect(new BuilderEditingEffect<IArtificialIntelligence>(actor) { EditingItem = newItem });
            actor.OutputHandler.Send($"You create a new artificial intelligence of type {newItem.AIType.ColourCommand()} called {newItem.Name.ColourName()} with ID #{newItem.Id.ToString("N0", actor).ColourValue()}, which you are now editing.");
        },
        EditableCloneAction = (actor, input) =>
        {
            if (input.IsFinished)
            {
                actor.OutputHandler.Send("Which AI do you want to clone?");
                return;
            }

            IArtificialIntelligence ai = actor.Gameworld.AIs.GetByIdOrName(input.PopSpeech());
            if (ai == null)
            {
                actor.OutputHandler.Send("There is no such AI.");
                return;
            }

            if (ArtificialIntelligenceBase.GetCreationBlockReason(ai.AIType) is { } reason)
            {
                actor.OutputHandler.Send(reason);
                return;
            }

            if (input.IsFinished)
            {
                actor.OutputHandler.Send("You must specify a name for your new cloned AI.");
                return;
            }

            string name = input.SafeRemainingArgument.TitleCase();
            if (actor.Gameworld.AIs.Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send(
                    $"There is already an AI with that name. Names must be unique.");
                return;
            }

            IArtificialIntelligence newAI = ai.Clone(name);
            actor.Gameworld.Add(newAI);
            actor.RemoveAllEffects<BuilderEditingEffect<IArtificialIntelligence>>();
            actor.AddEffect(new BuilderEditingEffect<IArtificialIntelligence>(actor) { EditingItem = newAI });
            actor.OutputHandler.Send(
                $"You clone the AI {ai.Name.ColourName()} into a new AI called {newAI.Name.ColourName()} with ID #{newAI.Id.ToString("N0", actor).ColourValue()}, which you are now editing.");
        },

        GetListTableHeaderFunc = character => new List<string>
        {
            "Id",
            "Name",
            "Type",
            "Templates",
            "Instances"
        },

        GetListTableContentsFunc = (character, protos) => from proto in protos.OfType<IArtificialIntelligence>()
                                                          let templates = proto.Gameworld.NpcTemplates.GetAllApprovedOrMostRecent().Count(x => x.ArtificialIntelligences.Contains(proto))
                                                          let instances = proto.Gameworld.NPCs.OfType<INPC>().Count(x => x.AIs.Contains(proto))
                                                          select new List<string>
                                                          {
                                                              proto.Id.ToString("N0", character),
                                                              proto.Name,
                                                              proto.AIType,
                                                              templates.ToString("N0", character).MXPSend($"npc list *{proto.Id}", "View the specific NPC Templates"),
                                                              instances.ToString("N0", character).MXPSend($"ai npclist {proto.Id}", "View the specific instances")
                                                          },

        CustomSearch = null,

        DefaultCommandHelp = NPCBuilderModule.AIHelp,

        GetEditHeader = item => $"Artificial Intelligence #{item.Id:N0} ({item.Name})"
    };

    public static EditableItemHelper ChargenResourceHelper { get; } = new()
    {
        ItemName = "Chargen Resource",
        ItemNamePlural = "Chargen Resources",
        SetEditableItemAction = (actor, item) =>
        {
            actor.RemoveAllEffects<BuilderEditingEffect<IChargenResource>>();
            if (item == null)
            {
                return;
            }

            actor.AddEffect(new BuilderEditingEffect<IChargenResource>(actor) { EditingItem = (IChargenResource)item });
        },
        GetEditableItemFunc = actor =>
            actor.CombinedEffectsOfType<BuilderEditingEffect<IChargenResource>>().FirstOrDefault()?.EditingItem,
        GetAllEditableItems = actor => actor.Gameworld.ChargenResources.ToList(),
        GetEditableItemByIdFunc = (actor, id) => actor.Gameworld.ChargenResources.Get(id),
        GetEditableItemByIdOrNameFunc = (actor, input) => actor.Gameworld.ChargenResources.GetByIdOrName(input),
        AddItemToGameWorldAction = item => item.Gameworld.Add((IChargenResource)item),
        CastToType = typeof(IChargenResource),
        EditableNewAction = (actor, input) =>
        {
            if (input.IsFinished)
            {
                actor.OutputHandler.Send($"Which type of chargen resource do you want to make? The valid choices are {ChargenResourceBase.BuilderTypesAvailable.ListToColouredString()}.");
                return;
            }

            string type = input.PopSpeech().ToLowerInvariant();
            if (!ChargenResourceBase.BuilderTypesAvailable.Contains(type))
            {
                actor.OutputHandler.Send($"The text {type.ColourCommand()} is not a valid chargen resource type. The valid choices are {ChargenResourceBase.BuilderTypesAvailable.ListToColouredString()}.");
                return;
            }

            if (input.IsFinished)
            {
                actor.OutputHandler.Send("What name do you want to give to this resource?");
                return;
            }

            string name = input.PopSpeech().TitleCase();
            if (actor.Gameworld.ChargenResources.Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send($"There is already a chargen resource called {name.ColourValue()}. Names must be unique.");
                return;
            }

            if (input.IsFinished)
            {
                actor.OutputHandler.Send("What plural name do you want to give to the resource?");
                return;
            }

            string plural = input.PopSpeech().TitleCase();

            if (input.IsFinished)
            {
                actor.OutputHandler.Send("What alias do you want to give to the resource?");
                return;
            }

            string alias = input.PopSpeech().ToLowerInvariant();
            if (actor.Gameworld.ChargenResources.Any(x => x.Alias.EqualTo(alias)))
            {
                actor.OutputHandler.Send($"There is already a chargen resource with an alias of {alias.ColourValue()}. Aliases must be unique.");
                return;
            }

            IChargenResource newItem = ChargenResourceBase.LoadFromBuilderInput(actor.Gameworld, type, name, plural, alias);
            if (newItem is null)
            {
                return;
            }

            actor.Gameworld.Add(newItem);
            actor.RemoveAllEffects<BuilderEditingEffect<IChargenResource>>();
            actor.AddEffect(new BuilderEditingEffect<IChargenResource>(actor) { EditingItem = newItem });
            actor.OutputHandler.Send($"You create a new chargen resource of type {type.ColourCommand()} called {newItem.Name.ColourName()} with ID #{newItem.Id.ToString("N0", actor).ColourValue()}, which you are now editing.");
        },
        EditableCloneAction = (actor, input) =>
        {
            actor.OutputHandler.Send("Cloning is not supported for chargen resources.");
        },

        GetListTableHeaderFunc = character => new List<string>
        {
            "Id",
            "Name",
            "Plural",
            "Alias",
            "Type",
            "Permission",
            "Time Between"
        },

        GetListTableContentsFunc = (character, protos) => from proto in protos.OfType<IChargenResource>()
                                                          select new List<string>
                                                          {
                                                              proto.Id.ToString("N0", character),
                                                              proto.Name,
                                                              proto.PluralName,
                                                              proto.Alias,
                                                              proto.TypeName,
                                                              proto.PermissionLevelRequiredToAward.DescribeEnum(),
                                                              proto.MinimumTimeBetweenAwards.DescribePreciseBrief(character)
                                                          },

        CustomSearch = null,

        DefaultCommandHelp = ChargenModule.ChargenResourceHelp,

        GetEditHeader = item => $"Chargen Resource #{item.Id:N0} ({item.Name})"
    };

    public static EditableItemHelper DrugHelper = new()
    {
        ItemName = "Drug",
        ItemNamePlural = "Drugs",
        SetEditableItemAction = (actor, item) =>
        {
            actor.RemoveAllEffects<BuilderEditingEffect<IDrug>>();
            if (item == null)
            {
                return;
            }

            actor.AddEffect(new BuilderEditingEffect<IDrug>(actor) { EditingItem = (IDrug)item });
        },
        GetEditableItemFunc = actor =>
            actor.CombinedEffectsOfType<BuilderEditingEffect<IDrug>>().FirstOrDefault()?.EditingItem,
        GetAllEditableItems = actor => actor.Gameworld.Drugs.ToList(),
        GetEditableItemByIdFunc = (actor, id) => actor.Gameworld.Drugs.Get(id),
        GetEditableItemByIdOrNameFunc = (actor, input) => actor.Gameworld.Drugs.GetByIdOrName(input),
        AddItemToGameWorldAction = item => item.Gameworld.Add((IDrug)item),
        CastToType = typeof(IDrug),
        EditableNewAction = (actor, input) =>
        {
            if (input.IsFinished)
            {
                actor.OutputHandler.Send("You must specify a name for your new drug.");
                return;
            }

            string name = input.PopSpeech().TitleCase();

            if (actor.Gameworld.Drugs.Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send(
                    "There is already a drug with that name. Names must be unique.");
                return;
            }

            Drug drug = new(actor.Gameworld, name);
            actor.Gameworld.Add(drug);
            actor.RemoveAllEffects<BuilderEditingEffect<IDrug>>();
            actor.AddEffect(new BuilderEditingEffect<IDrug>(actor) { EditingItem = drug });
            actor.OutputHandler.Send($"You create a new drug called {name.ColourValue()}, which you are now editing.");
        },
        EditableCloneAction = (actor, input) =>
        {
            if (input.IsFinished)
            {
                actor.OutputHandler.Send("Which drug do you want to clone?");
                return;
            }

            IDrug drug = actor.Gameworld.Drugs.GetByIdOrName(input.PopSpeech());
            if (drug == null)
            {
                actor.OutputHandler.Send("There is no such drug.");
                return;
            }

            if (input.IsFinished)
            {
                actor.OutputHandler.Send("You must specify a name for your new drug.");
                return;
            }

            string name = input.SafeRemainingArgument;
            if (actor.Gameworld.Drugs.Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send($"There is already a drug with that name. Names must be unique.");
                return;
            }

            IDrug clone = drug.Clone(name);
            actor.Gameworld.Add(clone);
            actor.RemoveAllEffects<BuilderEditingEffect<IDrug>>();
            actor.AddEffect(new BuilderEditingEffect<IDrug>(actor) { EditingItem = clone });
            actor.OutputHandler.Send(
                $"You clone the drug {drug.Name.ColourValue()} to a new drug called {clone.Name.ColourValue()}, which you are now editing.");
        },

        GetListTableHeaderFunc = character => new List<string>
        {
            "Id",
            "Name",
            "Vectors",
            "Intensity",
            "Metabolism",
            "Effects"
        },

        GetListTableContentsFunc = (character, protos) => from proto in protos.OfType<IDrug>()
                                                          select new List<string>
                                                          {
                                                              proto.Id.ToString("N0", character),
                                                              proto.Name,
                                                              proto.DrugVectors.Describe(),
                                                              proto.IntensityPerGram.ToStringP2Colour(character),
                                                              proto.RelativeMetabolisationRate.ToStringP2Colour(character),
                                                              proto.DrugTypes.ListToColouredString()
                                                          },

        CustomSearch = (protos, keyword, gameworld) =>
        {
            if (keyword.Length > 1)
            {
                string key1 = keyword[1..];
                switch (keyword[0])
                {
                    case '*':
                        return protos
                               .OfType<IDrug>()
                               .Where(x => x.DrugTypes.Any(x => x.DescribeEnum().EqualTo(key1)))
                               .Cast<IEditableItem>()
                               .ToList();
                }
            }
            return protos;
        },

        DefaultCommandHelp = BuilderModule.DrugsHelp,

        GetEditHeader = item => $"Drug #{item.Id:N0} ({item.Name})"
    };

    public static EditableItemHelper ImproverHelper = new()
    {
        ItemName = "Improver",
        ItemNamePlural = "Improvers",
        SetEditableItemAction = (actor, item) =>
        {
            actor.RemoveAllEffects<BuilderEditingEffect<IImprovementModel>>();
            if (item == null)
            {
                return;
            }

            actor.AddEffect(new BuilderEditingEffect<IImprovementModel>(actor) { EditingItem = (IImprovementModel)item });
        },
        GetEditableItemFunc = actor =>
            actor.CombinedEffectsOfType<BuilderEditingEffect<IImprovementModel>>().FirstOrDefault()?.EditingItem,
        GetAllEditableItems = actor => actor.Gameworld.ImprovementModels.ToList(),
        GetEditableItemByIdFunc = (actor, id) => actor.Gameworld.ImprovementModels.Get(id),
        GetEditableItemByIdOrNameFunc = (actor, input) => actor.Gameworld.ImprovementModels.GetByIdOrName(input),
        AddItemToGameWorldAction = item => item.Gameworld.Add((IImprovementModel)item),
        CastToType = typeof(IImprovementModel),
        EditableNewAction = (actor, input) =>
        {
            if (input.IsFinished)
            {
                actor.OutputHandler.Send("Which type of improver do you want to create? The types that can be created are #3classic#0, #3branching#0, and #3theoretical#0.".SubstituteANSIColour());
                return;
            }

            string type = input.PopSpeech();

            if (input.IsFinished)
            {
                actor.OutputHandler.Send("You must specify a name for your new improver.");
                return;
            }

            string name = input.PopSpeech().TitleCase();

            if (actor.Gameworld.ImprovementModels.Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send(
                    "There is already an improver with that name. Names must be unique.");
                return;
            }

            IImprovementModel newModel = null;

            switch (type.ToLowerInvariant())
            {
                case "classic":
                    newModel = new ClassicImprovement(actor.Gameworld, name);
                    break;
                case "branching":
                case "branch":
                    newModel = new BranchingImprover(actor.Gameworld, name);
                    break;
                case "theoretical":
                case "theory":
                case "practical":
                    newModel = new TheoreticalImprovementModel(actor.Gameworld, name);
                    break;
                default:
                    actor.OutputHandler.Send($"Unfortunately #3{type}#0 is not a valid type of improver. The types that can be created are #3classic#0, #3branching#0, and #3theoretical#0.".SubstituteANSIColour());
                    return;
            }

            actor.Gameworld.Add(newModel);
            actor.RemoveAllEffects<BuilderEditingEffect<IImprovementModel>>();
            actor.AddEffect(new BuilderEditingEffect<IImprovementModel>(actor) { EditingItem = newModel });
            actor.OutputHandler.Send($"You create a new improver of type {type.ColourCommand()} called {name.ColourValue()}, which you are now editing.");
        },
        EditableCloneAction = (actor, input) =>
        {
            if (input.IsFinished)
            {
                actor.OutputHandler.Send("Which improver do you want to clone?");
                return;
            }

            IImprovementModel improver = actor.Gameworld.ImprovementModels.GetByIdOrName(input.PopSpeech());
            if (improver == null)
            {
                actor.OutputHandler.Send("There is no such improver.");
                return;
            }

            if (input.IsFinished)
            {
                actor.OutputHandler.Send("You must specify a name for your new improver.");
                return;
            }

            string name = input.SafeRemainingArgument;
            if (actor.Gameworld.ImprovementModels.Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send($"There is already an improver with that name. Names must be unique.");
                return;
            }

            IImprovementModel clone = improver.Clone(name);
            if (clone is null)
            {
                actor.OutputHandler.Send($"You cannot clone improvers of the same type as {improver.Name.ColourName()}.");
                return;
            }

            actor.Gameworld.Add(clone);
            actor.RemoveAllEffects<BuilderEditingEffect<IImprovementModel>>();
            actor.AddEffect(new BuilderEditingEffect<IImprovementModel>(actor) { EditingItem = clone });
            actor.OutputHandler.Send(
                $"You clone the improver {improver.Name.ColourValue()} to a new improver called {clone.Name.ColourValue()}, which you are now editing.");
        },

        GetListTableHeaderFunc = character => new List<string>
        {
            "Id",
            "Name",
            "Type",
        },

        GetListTableContentsFunc = (character, protos) => from proto in protos.OfType<IImprovementModel>()
                                                          select new List<string>
                                                          {
                                                              proto.Id.ToString("N0", character),
                                                              proto.Name,
                                                              proto.ImproverType
                                                          },

        CustomSearch = null,

        DefaultCommandHelp = BuilderModule.ImproverHelpText,

        GetEditHeader = item => $"Improver #{item.Id:N0} ({item.Name})"
    };

    public static EditableItemHelper ColourHelper = new()
    {
        ItemName = "Colour",
        ItemNamePlural = "Colours",
        SetEditableItemAction = (actor, item) =>
        {
            actor.RemoveAllEffects<BuilderEditingEffect<IColour>>();
            if (item == null)
            {
                return;
            }

            actor.AddEffect(new BuilderEditingEffect<IColour>(actor) { EditingItem = (IColour)item });
        },
        GetEditableItemFunc = actor =>
            actor.CombinedEffectsOfType<BuilderEditingEffect<IColour>>().FirstOrDefault()?.EditingItem,
        GetAllEditableItems = actor => actor.Gameworld.Colours.ToList(),
        GetEditableItemByIdFunc = (actor, id) => actor.Gameworld.Colours.Get(id),
        GetEditableItemByIdOrNameFunc = (actor, input) => actor.Gameworld.Colours.GetByIdOrName(input),
        AddItemToGameWorldAction = item => item.Gameworld.Add((IColour)item),
        CastToType = typeof(IColour),
        EditableNewAction = (actor, input) =>
        {
            if (input.IsFinished)
            {
                actor.OutputHandler.Send("You must specify a name for your new colour.");
                return;
            }

            string name = input.PopSpeech().ToLowerInvariant();
            if (actor.Gameworld.Colours.Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send($"There is already a colour called {name.ColourValue()}. Names must be unique.");
                return;
            }

            if (input.IsFinished)
            {
                actor.OutputHandler.Send($"Which basic colour should represent this colour? The choices are {Enum.GetValues<BasicColour>().ListToColouredString()}.");
                return;
            }

            if (!input.SafeRemainingArgument.TryParseEnum<BasicColour>(out BasicColour value))
            {
                actor.OutputHandler.Send($"The text {input.SafeRemainingArgument.ColourCommand()} is not a valid colour. The choices are {Enum.GetValues<BasicColour>().ListToColouredString()}.");
                return;
            }

            Colour colour = new(actor.Gameworld, name, value);
            actor.Gameworld.Add(colour);
            actor.RemoveAllEffects<BuilderEditingEffect<IColour>>();
            actor.AddEffect(new BuilderEditingEffect<IColour>(actor) { EditingItem = colour });
            actor.OutputHandler.Send($"You create a new colour called {name.ColourValue()}, which you are now editing.");
        },
        EditableCloneAction = (actor, input) =>
        {
            if (input.IsFinished)
            {
                actor.OutputHandler.Send("Which colour do you want to clone?");
                return;
            }

            IColour colour = actor.Gameworld.Colours.GetByIdOrName(input.PopSpeech());
            if (colour == null)
            {
                actor.OutputHandler.Send("There is no such colour model.");
                return;
            }

            if (input.IsFinished)
            {
                actor.OutputHandler.Send("You must specify a name for your new colour.");
                return;
            }

            string name = input.PopSpeech().ToLowerInvariant();
            if (actor.Gameworld.Colours.Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send($"There is already a colour called {name.ColourValue()}. Names must be unique.");
                return;
            }

            IColour clone = colour.Clone(name);

            actor.Gameworld.Add(clone);
            actor.RemoveAllEffects<BuilderEditingEffect<IColour>>();
            actor.AddEffect(new BuilderEditingEffect<IColour>(actor) { EditingItem = clone });
            actor.OutputHandler.Send($"You clone the colour {colour.Name.ColourValue()} to a new one called {clone.Name.ColourValue()}, which you are now editing.");
        },

        GetListTableHeaderFunc = character => new List<string>
        {
            "Id",
            "Name",
            "Basic",
            "Red",
            "Green",
            "Blue",
            "ANSI",
            "Fancy"
        },

        GetListTableContentsFunc = (character, protos) => from proto in protos.OfType<IColour>()
                                                          select new List<string>
                                                          {
                                                              proto.Id.ToString("N0", character),
                                                              proto.Name,
                                                              proto.Basic.Describe(),
                                                              proto.Red.ToStringN0(character),
                                                              proto.Green.ToStringN0(character),
                                                              proto.Blue.ToStringN0(character),
                                                              proto.Name.Colour(proto.Red, proto.Green, proto.Blue),
                                                              proto.Fancy
                                                          },

        CustomSearch = null,

        DefaultCommandHelp = BuilderModule.ColourCommandHelp,

        GetEditHeader = item => $"Colour #{item.Id:N0} ({item.Name})"
    };

    public static EditableItemHelper UnitOfMeasureHelper = new()
    {
        ItemName = "Unit of Measure",
        ItemNamePlural = "Units of Measure",
        SetEditableItemAction = (actor, item) =>
        {
            actor.RemoveAllEffects<BuilderEditingEffect<IUnit>>();
            if (item == null)
            {
                return;
            }

            actor.AddEffect(new BuilderEditingEffect<IUnit>(actor) { EditingItem = (IUnit)item });
        },
        GetEditableItemFunc = actor =>
            actor.CombinedEffectsOfType<BuilderEditingEffect<IUnit>>().FirstOrDefault()?.EditingItem,
        GetAllEditableItems = actor => actor.Gameworld.UnitManager.Units.ToList(),
        GetEditableItemByIdFunc = (actor, id) => actor.Gameworld.UnitManager.Units.Get(id),
        GetEditableItemByIdOrNameFunc = (actor, input) => actor.Gameworld.UnitManager.Units.GetByIdOrName(input),
        AddItemToGameWorldAction = item => item.Gameworld.UnitManager.AddUnit((IUnit)item),
        CastToType = typeof(IUnit),
        NameScopeKeyFunc = item =>
        {
            var unit = (IUnit)item;
			return (unit.System ?? string.Empty, unit.Type);
        },
        EditableNewAction = (actor, input) =>
        {
            if (input.IsFinished)
            {
                actor.OutputHandler.Send("Which system do you want to make your new unit for?");
                return;
            }

            string system = input.PopSpeech().TitleCase();

            if (input.IsFinished)
            {
                actor.OutputHandler.Send($"Which type of unit do you want to create? Valid options are {Enum.GetValues<UnitType>().ListToColouredString()}.");
                return;
            }

            if (!input.PopSpeech().TryParseEnum<UnitType>(out UnitType type))
            {
                actor.OutputHandler.Send($"The text {input.Last.ColourCommand()} is not a valid unit type. Valid options are {Enum.GetValues<UnitType>().ListToColouredString()}.");
                return;
            }

            if (input.IsFinished)
            {
                actor.OutputHandler.Send($"What multiplier should the new unit have relative to the engine base unit?");
                return;
            }

            if (!double.TryParse(input.PopSpeech(), out double multiplier))
            {
                actor.OutputHandler.Send($"The text {input.Last.ColourCommand()} is not a valid number.");
                return;
            }


            if (input.IsFinished)
            {
                actor.OutputHandler.Send("You must specify a name for your new unit.");
                return;
            }

            string name = input.PopSpeech().ToLowerInvariant();

            if (input.IsFinished)
            {
                actor.OutputHandler.Send("What should the primary abbreviation of your new unit be?");
                return;
            }

            string abbreviation = input.SafeRemainingArgument;

            if (actor.Gameworld.UnitManager.Units.Any(x => x.System.EqualTo(system) && x.Type == type && x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send($"There is already a unit for the {system.ColourName()} system of type {type.DescribeEnum().ColourValue()} with the name {name.ColourCommand()}. Names must be unique.");
                return;
            }

            Unit unit = new(actor.Gameworld, name, system, abbreviation, type, multiplier);
            actor.Gameworld.UnitManager.AddUnit(unit);
            actor.Gameworld.UnitManager.RecalculateAllUnits();
            actor.RemoveAllEffects<BuilderEditingEffect<IUnit>>();
            actor.AddEffect(new BuilderEditingEffect<IUnit>(actor) { EditingItem = unit });
            actor.OutputHandler.Send($"You create a new unit for the {system.ColourName()} system of type {type.DescribeEnum().ColourValue()} called {name.ColourValue()}, which you are now editing.");
        },
        EditableCloneAction = (actor, input) =>
        {
            if (input.IsFinished)
            {
                actor.OutputHandler.Send("Which unit do you want to clone?");
                return;
            }

            IUnit unit = actor.Gameworld.UnitManager.Units.GetByIdOrName(input.PopSpeech());
            if (unit == null)
            {
                actor.OutputHandler.Send("There is no such height/weight model.");
                return;
            }

            if (input.IsFinished)
            {
                actor.OutputHandler.Send("You must specify a name for your new unit.");
                return;
            }

            string name = input.PopSpeech().ToLowerInvariant();

            if (input.IsFinished)
            {
                actor.OutputHandler.Send("What should the primary abbreviation of your new unit be?");
                return;
            }

            string abbreviation = input.SafeRemainingArgument;
            if (actor.Gameworld.UnitManager.Units.Any(x => x.System.EqualTo(unit.System) && x.Type == unit.Type && x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send($"There is already a unit for the {unit.System.ColourName()} system of type {unit.Type.DescribeEnum().ColourValue()} with the name {name.ColourCommand()}. Names must be unique.");
                return;
            }

            IUnit clone = unit.Clone(name, abbreviation);

            actor.Gameworld.UnitManager.AddUnit(clone);
            actor.Gameworld.UnitManager.RecalculateAllUnits();
            actor.RemoveAllEffects<BuilderEditingEffect<IUnit>>();
            actor.AddEffect(new BuilderEditingEffect<IUnit>(actor) { EditingItem = clone });
            actor.OutputHandler.Send($"You clone the unit {unit.Name.ColourValue()} to a new one called {clone.Name.ColourValue()}, which you are now editing.");
        },

        GetListTableHeaderFunc = character => new List<string>
        {
            "Id",
            "Name",
            "Primary",
            "Type",
            "System",
            "Multiplier",
            "Pre-Offset",
            "Post-Offset",
            "Describer",
            "Last"
        },

        GetListTableContentsFunc = (character, protos) => from proto in protos.OfType<IUnit>()
                                                          select new List<string>
                                                          {
                                                              proto.Id.ToString("N0", character),
                                                              proto.Name,
                                                              proto.PrimaryAbbreviation,
                                                              proto.Type.DescribeEnum(),
                                                              proto.System,
                                                              proto.MultiplierFromBase.ToString("N", character),
                                                              proto.PreMultiplierOffsetFrombase.ToString("N", character),
                                                              proto.PostMultiplierOffsetFrombase.ToString("N", character),
                                                              proto.DescriberUnit.ToColouredString(),
                                                              proto.LastDescriber.ToColouredString()
                                                          },

        CustomSearch = null,

        DefaultCommandHelp = BuilderModule.UnitHelpText,

        GetEditHeader = item => $"Unit #{item.Id:N0} ({item.Name})"
    };

    public static EditableItemHelper HeightWeightModelHelper = new()
    {
        ItemName = "Height/Weight Model",
        ItemNamePlural = "Height/Weight Models",
        SetEditableItemAction = (actor, item) =>
        {
            actor.RemoveAllEffects<BuilderEditingEffect<IHeightWeightModel>>();
            if (item == null)
            {
                return;
            }

            actor.AddEffect(new BuilderEditingEffect<IHeightWeightModel>(actor) { EditingItem = (IHeightWeightModel)item });
        },
        GetEditableItemFunc = actor =>
            actor.CombinedEffectsOfType<BuilderEditingEffect<IHeightWeightModel>>().FirstOrDefault()?.EditingItem,
        GetAllEditableItems = actor => actor.Gameworld.HeightWeightModels.ToList(),
        GetEditableItemByIdFunc = (actor, id) => actor.Gameworld.HeightWeightModels.Get(id),
        GetEditableItemByIdOrNameFunc = (actor, input) => actor.Gameworld.HeightWeightModels.GetByIdOrName(input),
        AddItemToGameWorldAction = item => item.Gameworld.Add((IHeightWeightModel)item),
        CastToType = typeof(IHeightWeightModel),
        EditableNewAction = (actor, input) =>
        {
            if (input.IsFinished)
            {
                actor.OutputHandler.Send("You must specify a name for your new height/weight model.");
                return;
            }

            string name = input.PopSpeech().TitleCase();

            if (actor.Gameworld.HeightWeightModels.Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send($"There is already a height/weight model with the name {name.ColourName()}. Names must be unique.");
                return;
            }

            HeightWeightModel newModel = new(actor.Gameworld, name);

            actor.Gameworld.Add(newModel);
            actor.RemoveAllEffects<BuilderEditingEffect<IHeightWeightModel>>();
            actor.AddEffect(new BuilderEditingEffect<IHeightWeightModel>(actor) { EditingItem = newModel });
            actor.OutputHandler.Send($"You create a new height/weight model called {name.ColourValue()}, which you are now editing.");
        },
        EditableCloneAction = (actor, input) =>
        {
            if (input.IsFinished)
            {
                actor.OutputHandler.Send("Which height/weight model do you want to clone?");
                return;
            }

            IHeightWeightModel hwModel = actor.Gameworld.HeightWeightModels.GetByIdOrName(input.PopSpeech());
            if (hwModel == null)
            {
                actor.OutputHandler.Send("There is no such height/weight model.");
                return;
            }

            if (input.IsFinished)
            {
                actor.OutputHandler.Send("You must specify a name for your new height/weight model.");
                return;
            }

            string name = input.SafeRemainingArgument;
            if (actor.Gameworld.HeightWeightModels.Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send($"There is already a height/weight model with the name {name.ColourName()}. Names must be unique.");
                return;
            }

            IHeightWeightModel clone = hwModel.Clone(name);
            if (clone is null)
            {
                actor.OutputHandler.Send($"You cannot clone improvers of the same type as {hwModel.Name.ColourName()}.");
                return;
            }

            actor.Gameworld.Add(clone);
            actor.RemoveAllEffects<BuilderEditingEffect<IHeightWeightModel>>();
            actor.AddEffect(new BuilderEditingEffect<IHeightWeightModel>(actor) { EditingItem = clone });
            actor.OutputHandler.Send($"You clone the height/weight model {hwModel.Name.ColourValue()} to a new one called {clone.Name.ColourValue()}, which you are now editing.");
        },

        GetListTableHeaderFunc = character => new List<string>
        {
            "Id",
            "Name",
            "Mean Height",
            "Std Dev Height",
            "Mean BMI",
            "Std Dev BMI",
            "Mean Weight",
            "Std Dev Weight"
        },

        GetListTableContentsFunc = (character, protos) => from proto in protos.OfType<IHeightWeightModel>()
                                                          select new List<string>
                                                          {
                                                              proto.Id.ToString("N0", character),
                                                              proto.Name,
                                                              character.Gameworld.UnitManager.DescribeBrief(proto.MeanHeight, UnitType.Length, character),
                                                              character.Gameworld.UnitManager.DescribeBrief(proto.StandardDeviationHeight, UnitType.Length, character),
                                                              proto.MeanWeight is not null & proto.StandardDeviationWeight is not null ? "" : character.Gameworld.UnitManager.DescribeBrief(proto.MeanBMI, UnitType.BMI, character),
                                                              proto.MeanWeight is not null & proto.StandardDeviationWeight is not null ? "" : character.Gameworld.UnitManager.DescribeBrief(proto.StandardDeviationBMI, UnitType.BMI, character),
                                                              proto.MeanWeight is not null & proto.StandardDeviationWeight is not null ? character.Gameworld.UnitManager.DescribeBrief(proto.MeanWeight.Value, UnitType.Mass, character) : "",
                                                              proto.MeanWeight is not null & proto.StandardDeviationWeight is not null ? character.Gameworld.UnitManager.DescribeBrief(proto.StandardDeviationWeight.Value, UnitType.Mass, character)  : ""
                                                          },

        CustomSearch = null,

        DefaultCommandHelp = BuilderModule.HeightWeightModelHelp,

        GetEditHeader = item => $"Height/Weight Model #{item.Id:N0} ({item.Name})"
    };

    public static EditableItemHelper PlaneHelper { get; } = new()
    {
        ItemName = "Plane",
        DefaultListOrder = items => items.Cast<IPlane>().OrderBy(x => x.DisplayOrder).ThenBy(x => x.Id),
        ItemNamePlural = "Planes",
        SetEditableItemAction = (actor, item) =>
        {
            actor.RemoveAllEffects<BuilderEditingEffect<IPlane>>();
            if (item == null)
            {
                return;
            }

            actor.AddEffect(new BuilderEditingEffect<IPlane>(actor) { EditingItem = (IPlane)item });
        },
        GetEditableItemFunc = actor => actor.CombinedEffectsOfType<BuilderEditingEffect<IPlane>>().FirstOrDefault()?.EditingItem,
        GetAllEditableItems = actor => actor.Gameworld.Planes.OrderBy(x => x.DisplayOrder).ThenBy(x => x.Id).ToList(),
        GetEditableItemByIdFunc = (actor, id) => actor.Gameworld.Planes.Get(id),
        GetEditableItemByIdOrNameFunc = (actor, input) => actor.Gameworld.Planes.GetByIdOrName(input),
        AddItemToGameWorldAction = item => item.Gameworld.Add((IPlane)item),
        CastToType = typeof(IPlane),
        EditableNewAction = (actor, input) =>
        {
            if (input.IsFinished)
            {
                actor.OutputHandler.Send("What name do you want to give to the new plane?");
                return;
            }

            string name = input.SafeRemainingArgument.TitleCase();
            if (actor.Gameworld.Planes.Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send($"There is already a plane called {name.ColourName()}.");
                return;
            }

            var plane = new MudSharp.Planes.Plane(actor.Gameworld, name);
            actor.Gameworld.Add(plane);
            actor.RemoveAllEffects<BuilderEditingEffect<IPlane>>();
            actor.AddEffect(new BuilderEditingEffect<IPlane>(actor) { EditingItem = plane });
            actor.OutputHandler.Send($"You create a new plane called {name.ColourName()}, which you are now editing.");
        },
        GetListTableHeaderFunc = character => new List<string> { "Id", "Name", "Default?", "Order", "Aliases" },
        GetListTableContentsFunc = (character, protos) => from proto in protos.OfType<IPlane>()
                                                          orderby proto.DisplayOrder, proto.Id
                                                          select new List<string>
                                                          {
                                                              proto.Id.ToString("N0", character),
                                                              proto.Name,
                                                              proto.IsDefault.ToColouredString(),
                                                              proto.DisplayOrder.ToString("N0", character),
                                                              proto.Aliases.ListToString()
                                                          },
        CustomSearch = (protos, keyword, gameworld) =>
            protos.OfType<IPlane>()
                  .Where(x =>
                      x.Name.Contains(keyword, StringComparison.InvariantCultureIgnoreCase) ||
                      x.Aliases.Any(y => y.Contains(keyword, StringComparison.InvariantCultureIgnoreCase)) ||
                      x.Description.Contains(keyword, StringComparison.InvariantCultureIgnoreCase))
                  .Cast<IEditableItem>()
                  .ToList(),
        DefaultCommandHelp = BuilderModule.PlaneHelpText,
        GetEditHeader = item => $"Plane #{item.Id:N0} ({item.Name})"
    };

    public static EditableItemHelper HearingProfileHelper { get; } = new()
    {
        ItemName = "Hearing Profile",
        ItemNamePlural = "Hearing Profiles",
        SetEditableItemAction = (actor, item) =>
        {
            actor.RemoveAllEffects<BuilderEditingEffect<IHearingProfile>>();
            if (item == null)
            {
                return;
            }

            actor.AddEffect(new BuilderEditingEffect<IHearingProfile>(actor) { EditingItem = (IHearingProfile)item });
        },
        GetEditableItemFunc = actor => actor.CombinedEffectsOfType<BuilderEditingEffect<IHearingProfile>>().FirstOrDefault()?.EditingItem,
        GetAllEditableItems = actor => actor.Gameworld.HearingProfiles.ToList(),
        GetEditableItemByIdFunc = (actor, id) => actor.Gameworld.HearingProfiles.Get(id),
        GetEditableItemByIdOrNameFunc = (actor, input) => actor.Gameworld.HearingProfiles.GetByIdOrName(input),
        AddItemToGameWorldAction = item => item.Gameworld.Add((IHearingProfile)item),
        CastToType = typeof(IHearingProfile),
        EditableNewAction = (actor, input) =>
        {
            if (input.CountRemainingArguments() < 2)
            {
                actor.OutputHandler.Send("You must specify a type (simple|temporal|timeofday|weekday|weekdaytimeofday) and a name.");
                return;
            }

            string type = input.PopSpeech().ToLowerInvariant();
            string name = input.SafeRemainingArgument.TitleCase();
            if (actor.Gameworld.HearingProfiles.Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send($"There is already a hearing profile called {name.ColourName()}.");
                return;
            }

            HearingProfile profile = type switch
            {
                "simple" => new SimpleHearingProfile(actor.Gameworld, name),
                "temporal" => new TemporalHearingProfile(actor.Gameworld, name),
                "timeofday" => new TimeOfDayHearingProfile(actor.Gameworld, name),
                "weekday" => new WeekdayHearingProfile(actor.Gameworld, name),
                "weekdaytimeofday" => new WeekdayTimeOfDayHearingProfile(actor.Gameworld, name),
                "weekdaytime" => new WeekdayTimeOfDayHearingProfile(actor.Gameworld, name),
                _ => null
            };

            if (profile == null)
            {
                actor.OutputHandler.Send("The type must be simple, temporal, timeofday, weekday or weekdaytimeofday.");
                return;
            }

            actor.Gameworld.Add(profile);
            actor.RemoveAllEffects<BuilderEditingEffect<IHearingProfile>>();
            actor.AddEffect(new BuilderEditingEffect<IHearingProfile>(actor) { EditingItem = profile });
            actor.OutputHandler.Send($"You create a new {type} hearing profile called {name.ColourValue()}, which you are now editing.");
        },
        EditableCloneAction = (actor, input) =>
        {
            if (input.IsFinished)
            {
                actor.OutputHandler.Send("Which hearing profile do you want to clone?");
                return;
            }

            HearingProfile profile = actor.Gameworld.HearingProfiles.GetByIdOrName(input.PopSpeech()) as HearingProfile;
            if (profile is null)
            {
                actor.OutputHandler.Send($"There is no hearing profile identified by the text {input.Last.ColourCommand()}.");
                return;
            }

            if (input.IsFinished)
            {
                actor.OutputHandler.Send("You must specify a name for your new hearing profile.");
                return;
            }

            string name = input.SafeRemainingArgument.TitleCase();
            if (actor.Gameworld.HearingProfiles.Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send($"There is already a hearing profile called {name.ColourName()}.");
                return;
            }

            HearingProfile clone = profile.Clone(name);
            actor.Gameworld.Add(clone);
            actor.RemoveAllEffects<BuilderEditingEffect<IHearingProfile>>();
            actor.AddEffect(new BuilderEditingEffect<IHearingProfile>(actor) { EditingItem = clone });
            actor.OutputHandler.Send(
                $"You clone a new hearing profile called {clone.Name.ColourName()} from {profile.Name.ColourName()}, which you are now editing.");
        },
        GetListTableHeaderFunc = character => new List<string> { "Id", "Name", "Type", "Survey Description" },
        GetListTableContentsFunc = (character, protos) => from proto in protos.OfType<IHearingProfile>()
                                                          select new List<string>
                                                          {
                                                              proto.Id.ToString("N0", character),
                                                              proto.Name,
                                                              (proto as HearingProfile)?.Type ?? "",
                                                              proto.SurveyDescription ?? ""
                                                          },
        CustomSearch = (protos, keyword, gameworld) =>
        {
            return protos
                   .OfType<IHearingProfile>()
                   .Where(x =>
                       x.Name.Contains(keyword, StringComparison.InvariantCultureIgnoreCase) ||
                       ((x as HearingProfile)?.Type.Contains(keyword, StringComparison.InvariantCultureIgnoreCase) ??
                        false) ||
                       (x.SurveyDescription?.Contains(keyword, StringComparison.InvariantCultureIgnoreCase) ?? false))
                   .Cast<IEditableItem>()
                   .ToList();
        },
        DefaultCommandHelp = BuilderModule.HearingProfileHelpText,
        GetEditHeader = item => $"Hearing Profile #{item.Id:N0} ({item.Name})"
    };

    internal BuilderCapabilities Capabilities => new(EditableNewAction is not null, EditableCloneAction is not null, EditableDeleteAction is not null, CustomSearch is not null, false);

    internal Func<IEnumerable<IEditableItem>, IEnumerable<IEditableItem>> DefaultListOrder { get; private set; } = items => items.OrderBy(x => x.Id);

    public string ItemName { get; private set; }
    public string ItemNamePlural { get; private set; }
    public Func<IEditableItem, string> GetEditHeader { get; private set; }
    public Action<ICharacter, IEditableItem> SetEditableItemAction { get; private set; }
    public Func<ICharacter, IEditableItem> GetEditableItemFunc { get; private set; }
    public Action<ICharacter, StringStack> EditableNewAction { get; private set; }
    public Action<ICharacter, StringStack> EditableCloneAction { get; private set; }
    public Func<ICharacter, long, IEditableItem> GetEditableItemByIdFunc { get; private set; }
    public Func<ICharacter, string, IEditableItem> GetEditableItemByIdOrNameFunc { get; private set; }
    public Func<ICharacter, IEnumerable<IEditableItem>> GetAllEditableItems { get; private set; }
    public Action<IEditableItem> AddItemToGameWorldAction { get; private set; }
	public Action<ICharacter, IEditableItem> EditableDeleteAction { get; private set; }

    public Func<ICharacter, IEnumerable<IEditableItem>, IEnumerable<IEnumerable<string>>> GetListTableContentsFunc
    {
        get;
        private set;
    }

    public Func<ICharacter, IEnumerable<string>> GetListTableHeaderFunc { get; private set; }
    public Func<List<IEditableItem>, string, IFuturemud, List<IEditableItem>> CustomSearch { get; private set; }
    public Type CastToType { get; private set; }
    public string DefaultCommandHelp { get; private set; }

    /// <summary>
    /// The root command keyword used when generic builder output needs to describe this helper.
    /// Helpers without a more precise configured keyword use their item name.
    /// </summary>
    public string CommandName { get; private set; }

    /// <summary>
    /// The <c>set</c> subcommand that changes this helper's <see cref="IFrameworkItem.Name"/> value.
    /// </summary>
    public string NameSetCommand { get; private set; } = "name";

    /// <summary>
    /// Additional <c>set</c> subcommands that write the same <see cref="IFrameworkItem.Name"/> value.
    /// </summary>
    public IReadOnlyCollection<string> NameSetCommandAliases { get; private set; } = Array.Empty<string>();

    /// <summary>
    /// Selects the natural namespace in which names must remain unique. A null key means the whole helper catalogue.
    /// </summary>
    public Func<IEditableItem, object> NameScopeKeyFunc { get; private set; } = _ => null;

    /// <summary>
    /// Normalises and validates a proposed name before collision validation. The default delegates to a
    /// FrameworkItem implementation, while helpers can supply a specialised rule where required.
    /// </summary>
    internal Func<IEditableItem, string, EditableItemNameValidationResult> NameNormalisationFunc { get; private set; } =
        DefaultNormaliseNameForBulkRename;

    /// <summary>
    /// Applies a pre-validated generic name change. The default supports normal FrameworkItem-backed editable items.
    /// </summary>
    public Action<IEditableItem, string> SetNameFromValidatedBulkRenameAction { get; private set; } =
        DefaultSetNameFromValidatedBulkRename;

    internal bool IsNameSetCommand(string command)
    {
        return command.EqualTo(NameSetCommand) || NameSetCommandAliases.Any(x => x.EqualTo(command));
    }

    internal EditableItemNameValidationResult TryNormaliseNameForBulkRename(IEditableItem item,
        string proposedName)
    {
        return NameNormalisationFunc(item, proposedName);
    }

    private static EditableItemNameValidationResult DefaultNormaliseNameForBulkRename(IEditableItem item,
        string proposedName)
    {
        if (item is not MudSharp.Framework.FrameworkItem frameworkItem)
        {
            return EditableItemNameValidationResult.Failure(
                $"{item.FrameworkItemType} #{item.Id} does not support generic name renaming.");
        }

        return frameworkItem.TryNormaliseNameForBulkRename(proposedName, out var normalisedName, out var error)
            ? EditableItemNameValidationResult.Success(normalisedName)
            : EditableItemNameValidationResult.Failure(error);
    }

    private static void DefaultSetNameFromValidatedBulkRename(IEditableItem item, string name)
    {
        if (item is not MudSharp.Framework.FrameworkItem frameworkItem)
        {
            throw new InvalidOperationException(
                $"{item.FrameworkItemType} #{item.Id} does not support generic name renaming.");
        }

        frameworkItem.SetNameFromValidatedBulkRename(name);
    }
}
