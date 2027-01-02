using C5;
using MudSharp.Accounts;
using MudSharp.Communication.Language;
using MudSharp.Database;
using MudSharp.Economy.Currency;
using MudSharp.Effects.Concrete;
using MudSharp.Form.Characteristics;
using MudSharp.Form.Material;
using MudSharp.Framework.Revision;
using MudSharp.Framework.Scheduling;
using MudSharp.Framework.Units;
using MudSharp.FutureProg;
using MudSharp.FutureProg.Variables;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Prototypes;
using MudSharp.Health;
using MudSharp.Models;
using MudSharp.OpenAI;
using MudSharp.Planes;
using EditableItem = MudSharp.Framework.Revision.EditableItem;

#nullable enable
#nullable disable warnings

namespace MudSharp.GameItems;

public class GameItemProto : EditableItem, IGameItemProto, IEditableUniqueName
{
    public List<IFutureProg> OnLoadProgs = new();

    public GameItemProto(MudSharp.Models.GameItemProto proto, IFuturemud gameworld)
        : base(proto.EditableItem)
    {
        LoadFromDatabase(proto, gameworld);
    }

    public GameItemProto(IFuturemud gameworld, IAccount originator, string name = null, bool isReadOnly = false, bool doNotAddHoldable = false)
        : base(originator)
    {
        using (new FMDB())
        {
            var id = gameworld.ItemProtos.NextID();
            name = string.IsNullOrWhiteSpace(name) ? $"object {id}" : name;
            Models.GameItemProto dbproto = new()
            {
                Id = id,
                RevisionNumber = RevisionNumber,
                MaterialId = 0, // TODO
                Keywords = "new object",
                Name = name,
                UniqueName = null,
                BuilderNotes = null,
                Size = (int)SizeCategory.Normal,
                Weight = 1.0,
                IsHiddenFromPlayers = false,
                PreserveRegisterVariables = false,
                PlanarData = PlanarPresenceDefinition.DefaultMaterial(gameworld).SaveToXml().ToString()
            };
            dbproto.MaterialId = 0;
            dbproto.ReadOnly = isReadOnly;
            dbproto.BaseItemQuality = (int)ItemQuality.Standard;
            dbproto.MorphEmote = "$0 $?1|morphs into $1|decays into nothing|$.";

            dbproto.ShortDescription = "a new object";
            dbproto.FullDescription = "A new object that should not be loaded into the game.";

            if (!doNotAddHoldable && gameworld.GetStaticBool("AutomaticHoldableItemProtos"))
            {
                IGameItemComponentProto holdable = gameworld.ItemComponentProtos.First(x => x is HoldableGameItemComponentProto);
                dbproto.GameItemProtosGameItemComponentProtos.Add(new GameItemProtosGameItemComponentProtos
                {
                    GameItemProto = dbproto,
                    GameItemComponentProtoId = holdable.Id,
                    GameItemComponentRevision = holdable.RevisionNumber
                });
            }

            dbproto.EditableItem = new Models.EditableItem
            {
                BuilderAccountId = BuilderAccountID,
                BuilderDate = BuilderDate,
                RevisionStatus = (int)Status
            };
            FMDB.Context.EditableItems.Add(dbproto.EditableItem);
            FMDB.Context.GameItemProtos.Add(dbproto);
            FMDB.Context.SaveChanges();

            LoadFromDatabase(dbproto, gameworld);
        }
    }

	internal static GameItemProto CreatePlayingCard(IFuturemud gameworld)
	{
		// The short and full descriptions are decorated per instance. Do not expose faces as public keywords.
		return new GameItemProto(gameworld, null!, "card", isReadOnly: true)
		{
			_keywords = new Lazy<List<string>>(() => ["card", "playing"]),
			ShortDescription = "a playing card",
			FullDescription = "A single stiff playing card.",
			Size = SizeCategory.Tiny,
			Weight = PlayingCardWeight(gameworld),
			Material = gameworld.Materials.GetByName("paper"),
			Changed = true
		};
	}

	internal static double PlayingCardWeight(IFuturemud gameworld)
	{
		// System item prototypes are created before LoadUnits. Use the same setting as UnitManager.
		var kilograms = gameworld.GetStaticConfiguration("BaseWeightUOMToKilograms")?.GetDouble() ?? 0.0;
		return kilograms > 0.0 && double.IsFinite(0.002 / kilograms) ? 0.002 / kilograms : 0.0;
	}

    protected override IEnumerable<IEditableRevisableItem> GetAllSameId()
    {
        return Gameworld.ItemProtos.GetAll(Id);
    }

    public static IGameItemGroup TooManyItemsGroup { get; set; }
    public static IHealthStrategy DefaultItemHealthStrategy { get; set; }
    public string ShortDescription { get; private set; }
    public string? UniqueName { get; private set; }

    void IEditableUniqueName.SetUniqueNameFromValidatedBulkRename(string? uniqueName)
    {
        SetUniqueNameFromValidatedBulkRename(uniqueName);
    }

    internal void SetUniqueNameFromValidatedBulkRename(string? uniqueName)
    {
        var normalisedName = GameItemProtoLookupExtensions.NormaliseUniqueName(uniqueName);
        if (string.Equals(UniqueName, normalisedName, StringComparison.Ordinal))
        {
            return;
        }

        UniqueName = normalisedName;
        Changed = true;
    }
    public string? BuilderNotes { get; private set; }
    public string FullDescription { get; private set; }
    public decimal CostInBaseCurrency { get; private set; }
    public bool IsHiddenFromPlayers { get; private set; }
    public bool PreventManualLoad => Components.Any(x => x.PreventManualLoad);

    public bool PreserveRegisterVariables { get; private set; }
    public PlanarPresenceDefinition BasePlanarPresence { get; private set; }

    private readonly
        List<(IFutureProg Prog, string? ShortDescription, string? FullDescription, string? FullDescriptionAddendum)>
        _extraDescriptions = new();

    public IEnumerable<(IFutureProg Prog, string? ShortDescription, string? FullDescription, string?
        FullDescriptionAddendum)> ExtraDescriptions => _extraDescriptions;

    private bool _extraDescriptionsChanged;

    public bool ExtraDescriptionsChanged
    {
        get => _extraDescriptionsChanged;
        set
        {
            _extraDescriptionsChanged = value;
            if (value)
            {
                Changed = true;
            }
        }
    }

    public override string FrameworkItemType => "GameItemProto";

    public ProgVariableTypes Type => ProgVariableTypes.ItemPrototype;
    public object GetObject => this;

    public IProgVariable GetProperty(string property)
    {
        return property.ToLowerInvariant() switch
        {
            "id" => new NumberVariable(Id),
            "name" => new TextVariable(Name),
            "uniquename" => new TextVariable(UniqueName ?? string.Empty),
            "status" => new TextVariable(Status.DescribeEnum()),
            "revision" => new NumberVariable(RevisionNumber),
            "shortdesc" => new TextVariable(ShortDescription),
            "fulldesc" => new TextVariable(FullDescription),
            "material" => Material is null ? new NullVariable(ProgVariableTypes.Solid) : Material,
            "weight" => new NumberVariable((decimal)Weight),
            "preventmanualload" => new BooleanVariable(PreventManualLoad),
            _ => throw new NotSupportedException($"Unsupported item prototype property {property}.")
        };
    }

    public static void RegisterFutureProgCompiler()
    {
        ProgVariable.RegisterDotReferenceCompileInfo(ProgVariableTypes.ItemPrototype,
            new Dictionary<string, ProgVariableTypes>(StringComparer.InvariantCultureIgnoreCase)
            {
                ["id"] = ProgVariableTypes.Number,
                ["name"] = ProgVariableTypes.Text,
                ["uniquename"] = ProgVariableTypes.Text,
                ["status"] = ProgVariableTypes.Text,
                ["revision"] = ProgVariableTypes.Number,
                ["shortdesc"] = ProgVariableTypes.Text,
                ["fulldesc"] = ProgVariableTypes.Text,
                ["material"] = ProgVariableTypes.Solid,
                ["weight"] = ProgVariableTypes.Number,
                ["preventmanualload"] = ProgVariableTypes.Boolean
            },
            new Dictionary<string, string>(StringComparer.InvariantCultureIgnoreCase)
            {
                ["id"] = "The stable item-prototype identity.",
                ["name"] = "The builder-authored noun.",
                ["uniquename"] = "The optional unique lookup name.",
                ["status"] = "The revision status.",
                ["revision"] = "The revision number.",
                ["shortdesc"] = "The short description used for newly loaded items.",
                ["fulldesc"] = "The full description used for newly loaded items.",
                ["material"] = "The default solid material.",
                ["weight"] = "The default item weight.",
                ["preventmanualload"] = "Whether this prototype rejects direct manual or prog loading."
            });
    }

	private RecognitionRule _recognition;
	public IRecognitionRule Recognition => _recognition;

    public override string Show(ICharacter actor)
    {
        StringBuilder sb = new();
        int maxRevision = Gameworld.ItemProtos.GetAll(Id).Max(x => x.RevisionNumber);
        sb.AppendLine($"Item Prototype #{Id.ToString("N0", actor)} - Revision {RevisionNumber.ToString("N0", actor)} / {maxRevision.ToString("N0", actor)}".GetLineWithTitle(actor, Telnet.Cyan, Telnet.BoldWhite));
        sb.AppendLine($"Status: {Status.DescribeColour()}");
        sb.AppendLine($"Unique Name: {(string.IsNullOrEmpty(UniqueName) ? "None".ColourCommand() : UniqueName.ColourValue())}");
        sb.AppendLine($"Noun: {Name.Proper().ColourValue()}");
        sb.AppendLine($"Short Description: {ShortDescription.ColourObject()}");
        if (_recognition is not null) sb.AppendLine(_recognition.Show(actor));
        if (OverridesLongDescription)
        {
            sb.AppendLineFormat(actor, "Long Description: {0}", LongDescription.Proper().ColourObject());
        }
        else
        {
            sb.AppendLine($"Long Description: {"Default".ColourCommand()}");
        }

        sb.AppendLine($"Preserve Register Variables: {PreserveRegisterVariables.ToColouredString()}");
        sb.AppendLine($"Prevent Manual Load: {PreventManualLoad.ToColouredString()}");
        sb.AppendLine($"Permit Player Skins: {PermitPlayerSkins.ToColouredString()}");
        sb.AppendLine($"Hidden From Players: {IsHiddenFromPlayers.ToColouredString()}");
        sb.AppendLine($"Planar Presence: {BasePlanarPresence.Describe(Gameworld).ColourValue()}");
        sb.AppendLine($"Item Group: {(ItemGroup is null ? "Default".ColourCommand() : $"{ItemGroup.Name.ColourValue()} ({ItemGroup.Id.ToString("N0", actor)})".ColourValue())}");
        if (_onDestroyedGameItemProto != 0)
        {
            sb.AppendLineFormat(actor, "Destroyed Item: {0}",
                _onDestroyedGameItemProto.ToString("N0", actor).ColourValue());
        }

        if (_healthStrategy == null)
        {
            sb.AppendLine($"Health Strategy: {"Default".ColourCommand()}");
        }
        else
        {
            sb.AppendLine(
                $"Health Strategy: {_healthStrategy.Name.ColourValue()} (#{_healthStrategy.Id.ToString("N0", actor)})");
        }

        if (Morphs)
        {
            sb.AppendLine(
                $"It morphs into {(_onMorphGameItemProto == 0 ? "nothing".Colour(Telnet.Red) : $"Item Proto {_onMorphGameItemProto} ({Gameworld.ItemProtos.Get(_onMorphGameItemProto)?.ShortDescription.Colour(Telnet.BoldWhite) ?? "nothing".Colour(Telnet.Red)})")} after {MorphTimeSpan.Describe(actor)} with the emote: {MorphEmote.Colour(Telnet.Cyan)}.");
        }
		sb.AppendLine($"Refrigeration-Sensitive Morph: {RefrigerationSensitive.ToColouredString()}");

        sb.AppendLine($"Size: {Size.Describe().ColourValue()}");
        sb.AppendLine(
            $"Weight: {Gameworld.UnitManager.DescribeMostSignificantExact(Weight, UnitType.Mass, actor).ColourValue()}");
        sb.AppendLine(
            $"Material: {(Material != null ? Material.Name.ColourValue() : "None".Colour(Telnet.Red))}");

        sb.AppendLine($"Base Quality: {BaseItemQuality.Describe().Colour(Telnet.Green)}");
        sb.AppendLine($"Base Cost: {actor.Currency?.Describe(CostInBaseCurrency / actor.Currency.BaseCurrencyToGlobalBaseCurrencyConversion, CurrencyDescriptionPatternType.ShortDecimal).ColourValue() ?? CostInBaseCurrency.ToString("N", actor).ColourValue()}");
        sb.AppendLine();
        sb.AppendLine("Full Description:");
        sb.AppendLine();
        sb.AppendLine(FullDescription.Wrap(actor.InnerLineFormatLength, "  "));
        sb.AppendLine();
        sb.AppendLine("Builder Comment:");
        sb.AppendLine();
        sb.AppendLine(string.IsNullOrWhiteSpace(BuilderNotes)
            ? "\tNone".ColourName()
            : BuilderNotes.Wrap(actor.InnerLineFormatLength, "  "));
        sb.AppendLine();
        sb.AppendLine("Tags:");
        if (Tags.Any())
        {
            sb.AppendLine();
            foreach (ITag tag in Tags)
            {
                sb.AppendLine($"\t{tag.FullName.ColourName()}");
            }
        }
        else
        {
            sb.AppendLine("\n\tNone".ColourName());
        }

        sb.AppendLine();
        sb.AppendLine("Components:");
        sb.AppendLine();
        if (Components.Any())
        {
            foreach (IGameItemComponentProto component in _components)
            {
                sb.AppendLine($"\t{component.EditHeader()}");
            }
        }
        else
        {
            sb.AppendLine("\tNone");
        }

        var missingRequirements = GameItemComponentPrototypeRequirements.FindMissingRequirements(_components);
        if (missingRequirements.Any())
        {
            sb.AppendLine();
            sb.AppendLine("Component Composition Warnings:".ColourError());
            foreach (var requirement in missingRequirements)
            {
                sb.AppendLine($"\t{DescribeMissingComponentRequirement(requirement)}".ColourError());
            }
        }

        if (ExtraDescriptions.Any())
        {
            sb.AppendLine();
            sb.AppendLine("Extra Descriptions:");
            int count = 1;
            foreach ((IFutureProg Prog, string ShortDescription, string FullDescription, string FullDescriptionAddendum) desc in ExtraDescriptions)
            {
                sb.AppendLine();
                sb.AppendLine(
                    $"\t#{count++.ToString("N0", actor)} - Applicability Prog {desc.Prog.MXPClickableFunctionNameWithId()}");
                sb.AppendLine(
                    $"\t\tShort Description: {desc.ShortDescription?.SubstituteANSIColour().ColourIncludingReset(CustomColour ?? Telnet.Green) ?? "None".Colour(Telnet.Red)}");
                sb.AppendLine(
                    $"\t\tDescription Addendum: {desc.FullDescriptionAddendum?.SubstituteANSIColour() ?? "None".Colour(Telnet.Red)}");
                sb.AppendLine(
                    $"\t\tFull Description:\n\n{desc.FullDescription?.SubstituteANSIColour().Wrap(actor.InnerLineFormatLength, "\t\t\t") ?? "None".Colour(Telnet.Red)}");
            }
        }

        if (OnLoadProgs.Any())
        {
            sb.AppendLine();
            sb.AppendLine("On Load Progs".Colour(Telnet.Cyan));
            foreach (IFutureProg prog in OnLoadProgs)
            {
                sb.AppendLine($"\t{prog.MXPClickableFunctionNameWithId()}");
            }
        }

        if (DefaultVariables.Any())
        {
            sb.AppendLine();
            sb.AppendLine("Default Register Values".Colour(Telnet.Cyan));
            foreach (KeyValuePair<string, string> item in DefaultVariables)
            {
                sb.AppendLineFormat("\t({0}) {1} = {2}",
                    Gameworld.VariableRegister.GetType(ProgVariableTypes.Item, item.Key).Describe()
                             .Colour(Telnet.Cyan),
                    item.Key.Colour(Telnet.Yellow),
                    item.Value);
            }
        }

        return sb.ToString();
    }

    public IEnumerable<IGameItem> CreateNew<T>(ICharacter loader, IGameItemSkin skin, int quantity, T variables) where T : IEnumerable<(ICharacteristicDefinition Definition, ICharacteristicValue Value)>
    {
        return CreateNew(loader, skin, quantity, variables, true);
    }

    public IEnumerable<IGameItem> CreateNew<T>(ICharacter loader, IGameItemSkin skin, int quantity, T variables,
        bool executeOnLoadProgs) where T : IEnumerable<(ICharacteristicDefinition Definition, ICharacteristicValue Value)>
    {
        List<IGameItem> items = new();
        StackableGameItemComponentProto stackableProto = GetItemType<StackableGameItemComponentProto>();
        if (stackableProto is null && quantity > 1)
        {
            if (quantity > 10)
            {
                quantity = 10;
            }

            for (int i = 0; i < quantity; i++)
            {
                items.Add(CreateNew(loader, skin, 1, variables, executeOnLoadProgs).First());
            }

            return items;
        }

        GameItem newItem = new(this, loader, BaseItemQuality);
        items.Add(newItem);
        newItem.Skin = skin;
        VariableGameItemComponentProto varProto = GetItemType<VariableGameItemComponentProto>();
        IVariable variable = newItem.GetItemType<IVariable>();
        if (varProto is not null)
        {
            foreach (ICharacteristicDefinition characteristic in variable.CharacteristicDefinitions)
            {
                ICharacteristicValue value = variables.FirstOrDefault(x => x.Definition == characteristic).Value;
                if (value is not null)
                {
                    variable.SetCharacteristic(characteristic, value);
                }
                else
                {
                    variable.SetRandom(characteristic);
                }
            }
        }

        IStackable stackable = newItem.GetItemType<IStackable>();
        stackable?.Quantity = quantity;

        if (executeOnLoadProgs)
        {
            ExecuteOnLoadProgs(newItem, loader);
        }

        return items;
    }

    public void ExecuteOnLoadProgs(IGameItem item, ICharacter? loader)
    {
        foreach (IFutureProg prog in OnLoadProgs)
        {
            prog.Execute(item, loader);
        }
    }

    public IEnumerable<IGameItem> CreateNew(ICharacter loader, IGameItemSkin skin, int quantity, string loadString)
    {
		// Resolve fitting before allocating items, including when there is no variable component.
		var normalisedSizing = WearableSizing.NormaliseLoadArguments(loadString, loader, Gameworld, this);
		if (WearableSizing.HasLoadArguments(normalisedSizing) && GetItemType<WearableGameItemComponentProto>() is null)
			throw new ArgumentException("Sizing arguments require a wearable item.", nameof(loadString));
        List<IGameItem> items = new();
        StackableGameItemComponentProto stackableProto = GetItemType<StackableGameItemComponentProto>();
        if (stackableProto is null && quantity > 1)
        {
            if (quantity > 10)
            {
                quantity = 10;
            }

            for (int i = 0; i < quantity; i++)
            {
                items.Add(CreateNew(loader, skin, 1, normalisedSizing).First());
            }

            return items;
        }

        GameItem newItem = new(this, loader, BaseItemQuality);
        items.Add(newItem);
        newItem.Skin = skin;
		WearableSizing.ApplyLoadArguments(newItem, normalisedSizing, loader);
        VariableGameItemComponentProto varProto = GetItemType<VariableGameItemComponentProto>();
        IVariable variable = newItem.GetItemType<IVariable>();
        if (varProto is not null)
        {
            Dictionary<ICharacteristicDefinition, ICharacteristicValue> variables = varProto.GetValuesFromString(WearableSizing.RemoveLoadArguments(loadString));
            foreach (ICharacteristicDefinition characteristic in variable.CharacteristicDefinitions)
            {
                if (variables.TryGetValue(characteristic, out ICharacteristicValue value))
                {
                    variable.SetCharacteristic(characteristic, value);
                }
                else
                {
                    variable.SetRandom(characteristic);
                }
            }
        }

        IStackable stackable = newItem.GetItemType<IStackable>();
        stackable?.Quantity = quantity;

        foreach (IFutureProg prog in OnLoadProgs)
        {
            prog.Execute(newItem, loader);
        }

        return items;
    }

    public IGameItem CreateNew(ICharacter? loader = null)
    {
        GameItem newItem = new(this, loader, BaseItemQuality);
        foreach (IFutureProg prog in OnLoadProgs)
        {
            if (
                prog.MatchesParameters(new[]
                    { ProgVariableTypes.Item, ProgVariableTypes.Character }))
            {
                prog.Execute(newItem, loader);
            }
            else if (prog.MatchesParameters(new[]
                     {
                         ProgVariableTypes.Item
                     }))
            {
                prog.Execute(newItem);
            }
            else
            {
                Console.WriteLine("Warning: OnLoadProg {0} #{1:N0} did not match correct paramaters.",
                    prog.FunctionName, prog.Id);
            }
        }

        return newItem;
    }

    public override IEditableRevisableItem CreateNewRevision(ICharacter initiator)
    {
        using (new FMDB())
        {
            Models.GameItemProto dbnew = new()
            {
                Id = Id,
                RevisionNumber =
                    FMDB.Context.GameItemProtos.Where(x => x.Id == Id)
                        .Select(x => x.RevisionNumber)
                        .AsEnumerable()
                        .DefaultIfEmpty(0)
                        .Max() +
                    1,
                Keywords = Keywords.ListToString(separator: " ",
                    conjunction: ""),
                MaterialId = Material?.Id ?? 0,
                EditableItemId = 0,
                Name = Name.Proper(),
                UniqueName = UniqueName,
                BuilderNotes = BuilderNotes,
                Size = (int)Size,
                Weight = Weight,
                ReadOnly = false,
                LongDescription = LongDescription,
                BaseItemQuality = (int)BaseItemQuality,
                MorphTimeSeconds = (int)MorphTimeSpan.TotalSeconds,
				RefrigerationSensitive = RefrigerationSensitive,
                ItemGroupId = ItemGroup?.Id,
                OnDestroyedGameItemProtoId = _onDestroyedGameItemProto == 0
                    ? null
                    : _onDestroyedGameItemProto,
                HealthStrategyId = HealthStrategy?.Id,
                FullDescription = FullDescription,
                ShortDescription = ShortDescription,
                MorphEmote = MorphEmote,
                PermitPlayerSkins = PermitPlayerSkins,
                MorphGameItemProtoId = _onMorphGameItemProto != 0
                    ? _onMorphGameItemProto
                    : default(long?),
                CustomColour = CustomColour?.Name.ToLowerInvariant() ?? "",
                HighPriority = HighPriority,
                CostInBaseCurrency = CostInBaseCurrency,
                IsHiddenFromPlayers = IsHiddenFromPlayers,
                PreserveRegisterVariables = PreserveRegisterVariables,
                RecognitionData = _recognition?.Save(),
                PlanarData = BasePlanarPresence.SaveToXml().ToString()
            };

            foreach (ITag tag in Tags)
            {
                dbnew.GameItemProtosTags.Add(new GameItemProtosTags { GameItemProto = dbnew, TagId = tag.Id });
            }

            dbnew.EditableItem = new Models.EditableItem();
            FMDB.Context.EditableItems.Add(dbnew.EditableItem);
            dbnew.EditableItem.BuilderDate = DateTime.UtcNow;
            dbnew.EditableItem.RevisionNumber = dbnew.RevisionNumber;
            dbnew.EditableItem.BuilderAccountId = initiator.Account.Id;
            dbnew.EditableItem.RevisionStatus = (int)RevisionStatus.UnderDesign;

            foreach (IGameItemComponentProto component in _components)
            {
                Models.GameItemComponentProto dbcomponent = FMDB.Context.GameItemComponentProtos.Find(component.Id, component.RevisionNumber);
                if (dbnew.GameItemProtosGameItemComponentProtos.Any(x =>
                        x.GameItemComponentProtoId == component.Id &&
                        x.GameItemComponentRevision == component.RevisionNumber))
                {
                    continue;
                }

                dbnew.GameItemProtosGameItemComponentProtos.Add(new GameItemProtosGameItemComponentProtos
                {
                    GameItemProto = dbnew,
                    GameItemComponentProtoId = component.Id,
                    GameItemComponentRevision = component.RevisionNumber
                });
            }

            foreach (KeyValuePair<string, string> item in DefaultVariables)
            {
                GameItemProtosDefaultVariable dbvar = new()
                {
                    VariableName = item.Key,
                    VariableValue = item.Value
                };
                dbnew.GameItemProtosDefaultVariables.Add(dbvar);
            }

            int order = 0;
            foreach ((IFutureProg Prog, string ShortDescription, string FullDescription, string FullDescriptionAddendum) item in ExtraDescriptions)
            {
                dbnew.ExtraDescriptions.Add(new GameItemProtoExtraDescription
                {
                    ApplicabilityProgId = item.Prog.Id,
                    ShortDescription = item.ShortDescription,
                    FullDescription = item.FullDescription,
                    FullDescriptionAddendum = item.FullDescriptionAddendum,
                    Priority = order++
                });
            }

            foreach (IFutureProg prog in OnLoadProgs)
            {
                Models.FutureProg dbprog = FMDB.Context.FutureProgs.Find(prog.Id);
                if (dbprog != null)
                {
                    dbnew.GameItemProtosOnLoadProgs.Add(new GameItemProtosOnLoadProgs
                    { GameItemProto = dbnew, FutureProgId = prog.Id });
                }
            }

            FMDB.Context.GameItemProtos.Add(dbnew);
            FMDB.Context.SaveChanges();

            return new GameItemProto(dbnew, Gameworld);
        }
    }

    public IGameItemProto Clone(ICharacter builder)
    {
        return CloneWithName(builder, Name.Proper());
    }

    internal IGameItemProto CloneWithName(ICharacter builder, string name)
    {
        using (new FMDB())
        {
            Models.GameItemProto dbnew = new()
            {
                Id = Gameworld.ItemProtos.NextID(),
                RevisionNumber = 0,
                Keywords = Keywords.ListToString(separator: " ",
                    conjunction: ""),
                MaterialId = Material?.Id ?? 0,
                Name = name,
                UniqueName = null,
                BuilderNotes = BuilderNotes,
                Size = (int)Size,
                Weight = Weight,
                ReadOnly = ReadOnly,
                LongDescription = LongDescription,
                BaseItemQuality = (int)BaseItemQuality,
                MorphTimeSeconds = (int)MorphTimeSpan.TotalSeconds,
				RefrigerationSensitive = RefrigerationSensitive,
                MorphEmote = MorphEmote,
                ShortDescription = ShortDescription,
                FullDescription = FullDescription,
                PermitPlayerSkins = PermitPlayerSkins,
                MorphGameItemProtoId = _onMorphGameItemProto != 0
                    ? _onMorphGameItemProto
                    : default(long?),
                CustomColour = CustomColour?.Name.ToLowerInvariant() ?? "",
                HighPriority = HighPriority,
                ItemGroupId = ItemGroup?.Id,
                HealthStrategyId = HealthStrategy?.Id,
                CostInBaseCurrency = CostInBaseCurrency,
                IsHiddenFromPlayers = IsHiddenFromPlayers,
                PreserveRegisterVariables = PreserveRegisterVariables,
                RecognitionData = _recognition?.Save(),
                PlanarData = BasePlanarPresence.SaveToXml().ToString()
            };

            foreach (ITag tag in Tags)
            {
                dbnew.GameItemProtosTags.Add(new GameItemProtosTags { GameItemProto = dbnew, TagId = tag.Id });
            }

            dbnew.EditableItem = new Models.EditableItem();
            FMDB.Context.EditableItems.Add(dbnew.EditableItem);
            dbnew.EditableItem.BuilderDate = DateTime.UtcNow;
            dbnew.EditableItem.RevisionNumber = dbnew.RevisionNumber;
            dbnew.EditableItem.BuilderAccountId = builder.Account.Id;
            dbnew.EditableItem.RevisionStatus = (int)RevisionStatus.UnderDesign;

            foreach (IGameItemComponentProto component in _components)
            {
                if (dbnew.GameItemProtosGameItemComponentProtos.Any(x =>
                        x.GameItemComponentProtoId == component.Id &&
                        x.GameItemComponentRevision == component.RevisionNumber))
                {
                    continue;
                }

                dbnew.GameItemProtosGameItemComponentProtos.Add(new GameItemProtosGameItemComponentProtos
                {
                    GameItemProto = dbnew,
                    GameItemComponentProtoId = component.Id,
                    GameItemComponentRevision = component.RevisionNumber
                });
            }

            foreach (KeyValuePair<string, string> item in DefaultVariables)
            {
                GameItemProtosDefaultVariable dbvar = new()
                {
                    VariableName = item.Key,
                    VariableValue = item.Value
                };
                dbnew.GameItemProtosDefaultVariables.Add(dbvar);
            }

            int order = 0;
            foreach ((IFutureProg Prog, string ShortDescription, string FullDescription, string FullDescriptionAddendum) item in ExtraDescriptions)
            {
                dbnew.ExtraDescriptions.Add(new GameItemProtoExtraDescription
                {
                    ApplicabilityProgId = item.Prog.Id,
                    ShortDescription = item.ShortDescription,
                    FullDescription = item.FullDescription,
                    FullDescriptionAddendum = item.FullDescriptionAddendum,
                    Priority = order++
                });
            }

            foreach (IFutureProg prog in OnLoadProgs)
            {
                Models.FutureProg dbprog = FMDB.Context.FutureProgs.Find(prog.Id);
                if (dbprog != null)
                {
                    dbnew.GameItemProtosOnLoadProgs.Add(new GameItemProtosOnLoadProgs
                    { GameItemProto = dbnew, FutureProgId = prog.Id });
                }
            }

            FMDB.Context.GameItemProtos.Add(dbnew);
            FMDB.Context.SaveChanges();
            return new GameItemProto(dbnew, Gameworld);
        }
    }

    public override string EditHeader()
    {
        return $"Item Proto #{Id}r{RevisionNumber} ({ShortDescription})";
    }

    public string EditHeaderColour(ICharacter voyeur)
    {
        return $"Item Proto #{Id.ToString("N0", voyeur)}r{RevisionNumber.ToString("N0", voyeur)} ({ShortDescription.Colour(CustomColour ?? Telnet.Green)})";
    }

    public override bool CanSubmit()
    {
        return Material != null &&
               GameItemProtoLookupExtensions.IsValidUniqueName(UniqueName) &&
               Gameworld.ItemProtos.GetActiveUniqueNameConflict(UniqueName, Id) is null &&
               !GameItemComponentPrototypeExclusivity.FindConflicts(_components).Any() &&
               !GameItemComponentPrototypeRequirements.FindMissingRequirements(_components).Any() &&
               TreatmentGameItemComponentProto.CompositionError(_components) is null &&
               PowerSocketConfigurationError() is null &&
               ImplantPowerPlantConfigurationError() is null;
    }

    public override string WhyCannotSubmit()
    {
        if (Material == null)
        {
            return "You must first set a material.";
        }

        if (!GameItemProtoLookupExtensions.IsValidUniqueName(UniqueName))
        {
            return "The unique name cannot be entirely numeric, because numeric item prototype input is reserved for IDs.";
        }

        var uniqueNameConflict = Gameworld.ItemProtos.GetActiveUniqueNameConflict(UniqueName, Id);
        if (uniqueNameConflict is not null)
        {
            return
                $"The unique name {UniqueName!.ColourCommand()} is already used by {uniqueNameConflict.EditHeaderColour(null)}.";
        }

        var conflict = GameItemComponentPrototypeExclusivity.FindConflicts(_components).FirstOrDefault();
        if (conflict is not null)
        {
            return DescribeExclusiveComponentConflict(conflict);
        }

        var missingRequirement =
            GameItemComponentPrototypeRequirements.FindMissingRequirements(_components).FirstOrDefault();
        if (missingRequirement is not null)
        {
            return DescribeMissingComponentRequirement(missingRequirement);
        }

        return TreatmentGameItemComponentProto.CompositionError(_components) ??
               PowerSocketConfigurationError() ?? ImplantPowerPlantConfigurationError() ?? base.WhyCannotSubmit();
    }

    private string? PowerSocketConfigurationError()
    {
        if (!_components.OfType<PowerSocketGameItemComponentProto>().Any()) return null;
        var count = _components.OfType<IPrimaryPowerProducerPrototype>().Count();
        return count == 1 ? null : $"A power socket requires exactly one primary power producer on the same item (found {count}).";
    }

    private string? ImplantPowerPlantConfigurationError()
    {
        if (!_components.OfType<ImplantPowerPlantGameItemComponentProto>().Any()) return null;
        if (_components.OfType<IImplantPowerSupplyPrototype>().Any())
        {
            return "An implant power plant cannot use an implant-routed power supply on the same item.";
        }

        var primaryProducerCount = _components.OfType<IPrimaryPowerProducerPrototype>().Count();
        var powerSupplyCount = _components.OfType<PowerSupplyGameItemComponentProto>().Count();
        var count = primaryProducerCount + powerSupplyCount;
        if (count != 1)
        {
            return $"An implant power plant requires exactly one primary power producer or PowerSupply component on the same item (found {count}).";
        }

        if (powerSupplyCount == 1 && primaryProducerCount == 0 &&
            !_components.OfType<IConnectableItemProto>().SelectMany(x => x.Connections).Any(x => x.Powered))
        {
            return "A PowerSupply-based implant power plant needs a powered connector port. Add a powered port before submitting.";
        }

        return null;
    }

    private void LoadFromDatabase(MudSharp.Models.GameItemProto proto, IFuturemud gameworld)
    {
        Gameworld = gameworld;
        _id = proto.Id;
        _name = proto.Name;
        UniqueName = GameItemProtoLookupExtensions.NormaliseUniqueName(proto.UniqueName);
        BuilderNotes = string.IsNullOrWhiteSpace(proto.BuilderNotes) ? null : proto.BuilderNotes;
        _keywords = new Lazy<List<string>>(() => (from keyword in proto.Keywords.Split(' ') select keyword).ToList());
        foreach (GameItemProtosGameItemComponentProtos component in proto.GameItemProtosGameItemComponentProtos)
        {
            _components.Add(Gameworld.ItemComponentProtos.Get(component.GameItemComponentProtoId,
                component.GameItemComponentRevision));
        }

        ShortDescription = proto.ShortDescription;
        FullDescription = proto.FullDescription;
        LongDescription = proto.LongDescription;
        PermitPlayerSkins = proto.PermitPlayerSkins;
        Size = (SizeCategory)proto.Size;
        Weight = proto.Weight;
        _readOnly = proto.ReadOnly;
        Material = Gameworld.Materials.Get(proto.MaterialId);
        BaseItemQuality = (ItemQuality)proto.BaseItemQuality;
        ItemGroup = gameworld.ItemGroups.Get(proto.ItemGroupId ?? 0);
        HighPriority = proto.HighPriority;
        CustomColour = Telnet.GetColour(proto.CustomColour ?? string.Empty);
        CostInBaseCurrency = proto.CostInBaseCurrency;
        IsHiddenFromPlayers = proto.IsHiddenFromPlayers;
        PreserveRegisterVariables = proto.PreserveRegisterVariables;
        _recognition = RecognitionRule.Load(Gameworld, proto.RecognitionData);
        BasePlanarPresence = PlanarPresenceDefinition.FromXml(proto.PlanarData, Gameworld);
        _onDestroyedGameItemProto = proto.OnDestroyedGameItemProtoId ?? 0;
        _healthStrategy = Gameworld.HealthStrategies.Get(proto.HealthStrategyId ?? 0) ??
                          Gameworld.HealthStrategies.FirstOrDefault(
                              x => x.OwnerType == HealthStrategyOwnerType.GameItem);

        foreach (GameItemProtosTags tag in proto.GameItemProtosTags)
        {
            _tags.Add(Gameworld.Tags.Get(tag.TagId));
        }

        foreach (GameItemProtosDefaultVariable item in proto.GameItemProtosDefaultVariables)
        {
            _defaultVariables[item.VariableName] = item.VariableValue;
        }

        foreach (GameItemProtoExtraDescription item in proto.ExtraDescriptions.OrderBy(x => x.Priority))
        {
            _extraDescriptions.Add((Gameworld.FutureProgs.Get(item.ApplicabilityProgId), item.ShortDescription,
                item.FullDescription, item.FullDescriptionAddendum));
        }

        foreach (GameItemProtosOnLoadProgs prog in proto.GameItemProtosOnLoadProgs)
        {
            IFutureProg fprog = Gameworld.FutureProgs.Get(prog.FutureProgId);
            if (fprog == null ||
                (!fprog.MatchesParameters(new[] { ProgVariableTypes.Item, ProgVariableTypes.Character }) &&
                 !fprog.MatchesParameters(new[] { ProgVariableTypes.Item })))
            {
                Console.WriteLine("Warning: OnLoadProg didn't match the right parameters and was skipped over.");
                continue;
            }

            OnLoadProgs.Add(fprog);
        }

        Morphs = proto.MorphTimeSeconds > 0;
        MorphTimeSpan = TimeSpan.FromSeconds(proto.MorphTimeSeconds);
		RefrigerationSensitive = proto.RefrigerationSensitive;
        MorphEmote = proto.MorphEmote;
        _onMorphGameItemProto = proto.MorphGameItemProtoId ?? 0;
    }

    #region ISaveable Members

    public override void Save()
    {
        using (new FMDB())
        {
            Models.GameItemProto dbproto = FMDB.Context.GameItemProtos.Find(Id, RevisionNumber);
            dbproto.Keywords = Keywords.ListToString(separator: " ", conjunction: "");
            dbproto.Name = Name.Proper();
            dbproto.UniqueName = UniqueName;
            dbproto.BuilderNotes = BuilderNotes;
            dbproto.Weight = Weight;
            dbproto.ShortDescription = ShortDescription;
            dbproto.FullDescription = FullDescription;
            dbproto.PermitPlayerSkins = PermitPlayerSkins;
            dbproto.Size = (int)Size;
            dbproto.MaterialId = Material?.Id ?? 0;
            dbproto.LongDescription = string.IsNullOrEmpty(LongDescription) ? default : LongDescription;
            dbproto.ItemGroupId = ItemGroup?.Id;
            dbproto.HealthStrategyId = _healthStrategy?.Id;
            dbproto.BaseItemQuality = (int)BaseItemQuality;
            dbproto.HighPriority = HighPriority;
            dbproto.CustomColour = CustomColour?.Name.ToLowerInvariant() ?? "";
            dbproto.CostInBaseCurrency = CostInBaseCurrency;
            dbproto.IsHiddenFromPlayers = IsHiddenFromPlayers;
            dbproto.PreserveRegisterVariables = PreserveRegisterVariables;
            dbproto.RecognitionData = _recognition?.Save();
            dbproto.PlanarData = BasePlanarPresence.SaveToXml().ToString();
            dbproto.OnDestroyedGameItemProtoId = _onDestroyedGameItemProto != 0
                ? _onDestroyedGameItemProto
                : default;

            FMDB.Context.GameItemProtosGameItemComponentProtos.RemoveRange(
                dbproto.GameItemProtosGameItemComponentProtos);
            foreach (IGameItemComponentProto component in _components)
            {
                dbproto.GameItemProtosGameItemComponentProtos.Add(new GameItemProtosGameItemComponentProtos
                {
                    GameItemComponentProtoId = component.Id,
                    GameItemComponentRevision = component.RevisionNumber,
                    GameItemProto = dbproto
                });
            }

            if (_statusChanged)
            {
                Save(dbproto.EditableItem);
            }

            if (TagsChanged)
            {
                FMDB.Context.GameItemProtosTags.RemoveRange(dbproto.GameItemProtosTags);
                foreach (ITag tag in Tags)
                {
                    dbproto.GameItemProtosTags.Add(new GameItemProtosTags { GameItemProto = dbproto, TagId = tag.Id });
                }

                _tagsChanged = false;
            }

            FMDB.Context.GameItemProtosDefaultVariables.RemoveRange(dbproto.GameItemProtosDefaultVariables);
            foreach (KeyValuePair<string, string> item in DefaultVariables)
            {
                GameItemProtosDefaultVariable dbvar = new()
                {
                    VariableName = item.Key,
                    VariableValue = item.Value
                };
                dbproto.GameItemProtosDefaultVariables.Add(dbvar);
            }

            if (ExtraDescriptionsChanged)
            {
                FMDB.Context.GameItemProtoExtraDescriptions.RemoveRange(dbproto.ExtraDescriptions);
                int order = 0;
                foreach ((IFutureProg Prog, string ShortDescription, string FullDescription, string FullDescriptionAddendum) item in ExtraDescriptions)
                {
                    dbproto.ExtraDescriptions.Add(new GameItemProtoExtraDescription
                    {
                        ApplicabilityProgId = item.Prog.Id,
                        ShortDescription = item.ShortDescription,
                        FullDescription = item.FullDescription,
                        FullDescriptionAddendum = item.FullDescriptionAddendum,
                        Priority = order++
                    });
                }

                ExtraDescriptionsChanged = false;
            }

            FMDB.Context.GameItemProtosOnLoadProgs.RemoveRange(dbproto.GameItemProtosOnLoadProgs);
            foreach (IFutureProg item in OnLoadProgs)
            {
                Models.FutureProg dbprog = FMDB.Context.FutureProgs.Find(item.Id);
                if (dbprog != null)
                {
                    dbproto.GameItemProtosOnLoadProgs.Add(new GameItemProtosOnLoadProgs
                    { GameItemProto = dbproto, FutureProgId = item.Id });
                }
            }

            dbproto.MorphTimeSeconds = (int)MorphTimeSpan.TotalSeconds;
			dbproto.RefrigerationSensitive = RefrigerationSensitive;
            dbproto.MorphGameItemProtoId = _onMorphGameItemProto;
            dbproto.MorphEmote = MorphEmote;
            FMDB.Context.SaveChanges();
        }

        Changed = false;
    }

    #endregion

    public override string ToString()
    {
        return $"GameItemProto {Id}r{RevisionNumber} - {ShortDescription}";
    }

    #region IGameItemProto Members

    private IHealthStrategy _healthStrategy;

    public IHealthStrategy HealthStrategy
    {
        get => _healthStrategy ?? DefaultItemHealthStrategy;
        private set
        {
            _healthStrategy = value;
            Changed = true;
        }
    }

    private long _onDestroyedGameItemProto;

    public IGameItem LoadDestroyedItem(IGameItem originalItem)
    {
		if (originalItem.SpellCreationOrigin?.IsTemporary == true) return null;
		if (originalItem.GetItemType<ICorpse>() is not null && Gameworld.SpellOwnedCorpseAnimations?.IsBorrowedCorpse(originalItem.Id) == true) return null;
        if (_onDestroyedGameItemProto == 0)
        {
            return null;
        }

        IGameItemProto proto = Gameworld.ItemProtos.Get(_onDestroyedGameItemProto);
        if (proto == null || proto.Status != RevisionStatus.Current)
        {
            return null;
        }

        IGameItem newItem = proto.CreateNew();
        TreatmentGameItemComponent.EmptyAddedMedication(newItem.Components);
        newItem.RoomLayer = originalItem.RoomLayer;

        if (PreserveRegisterVariables)
        {
            foreach (Tuple<string, ProgVariableTypes> variable in Gameworld.VariableRegister.AllVariables(ProgVariableTypes.Item))
            {
                Gameworld.VariableRegister.SetValue(newItem, variable.Item1, Gameworld.VariableRegister.GetValue(originalItem, variable.Item1));
            }
        }

        return newItem;
    }

    private long _onMorphGameItemProto;
    public string MorphEmote { get; set; }
    public bool Morphs { get; set; }
	public long? MorphTargetId => _onMorphGameItemProto > 0 ? _onMorphGameItemProto : null;
    public TimeSpan MorphTimeSpan { get; set; }
	public bool RefrigerationSensitive { get; set; }

    public IGameItem LoadMorphedItem(IGameItem originalItem)
    {
		if (originalItem.SpellCreationOrigin?.IsTemporary == true) return null;
		if (originalItem.GetItemType<ICorpse>() is not null && Gameworld.SpellOwnedCorpseAnimations?.IsBorrowedCorpse(originalItem.Id) == true) return null;
        if (_onMorphGameItemProto == 0)
        {
            return null;
        }

        IGameItemProto proto = Gameworld.ItemProtos.Get(_onMorphGameItemProto);
        if (proto == null || proto.Status != RevisionStatus.Current)
        {
            return null;
        }

        IGameItem newItem = proto.CreateNew();
        TreatmentGameItemComponent.EmptyAddedMedication(newItem.Components);
        newItem.RoomLayer = originalItem.RoomLayer;

        if (PreserveRegisterVariables)
        {
            foreach (Tuple<string, ProgVariableTypes> variable in Gameworld.VariableRegister.AllVariables(ProgVariableTypes.Item))
            {
                Gameworld.VariableRegister.SetValue(newItem, variable.Item1, Gameworld.VariableRegister.GetValue(originalItem, variable.Item1));
            }
        }

        return newItem;
    }

    public bool CheckForComponentPrototypeUpdates()
    {
        MudSharp.Models.GameItemProto dbitem = null;
        bool updated = false;
        foreach (IGameItemComponentProto comp in _components.ToList())
        {
            if (comp.Status.In(RevisionStatus.Obsolete, RevisionStatus.Revised))
            {
                IGameItemComponentProto newProto =
                    Gameworld.ItemComponentProtos.FirstOrDefault(
                        x => x.Id == comp.Id && x.Status == RevisionStatus.Current);
                if (newProto == null)
                {
                    return false;
                }

                if (dbitem == null)
                {
                    dbitem = FMDB.Context.GameItemProtos.Find(Id, RevisionNumber);
                }

                GameItemProtosGameItemComponentProtos protoToRemove =
                    dbitem.GameItemProtosGameItemComponentProtos.FirstOrDefault(x =>
                        x.GameItemComponentProtoId == comp.Id);
                dbitem.GameItemProtosGameItemComponentProtos.Remove(protoToRemove);
                dbitem.GameItemProtosGameItemComponentProtos.Add(new GameItemProtosGameItemComponentProtos
                {
                    GameItemProto = dbitem,
                    GameItemComponentProtoId = newProto.Id,
                    GameItemComponentRevision = newProto.RevisionNumber
                });
                _components.Remove(comp);
                _components.Add(newProto);
                updated = true;
            }
        }

        return updated;
    }

    private readonly List<IGameItemComponentProto> _components = new();

    public IEnumerable<IGameItemComponentProto> Components => _components;

    public void AddComponent(IGameItemComponentProto component)
    {
        _components.Add(component);
        Changed = true;
    }

    public bool IsItemType<T>() where T : IGameItemComponentProto
    {
        return _components.OfType<T>().Any();
    }

    public T GetItemType<T>() where T : IGameItemComponentProto
    {
        return _components.OfType<T>().FirstOrDefault();
    }

    public bool OverridesLongDescription => !string.IsNullOrEmpty(LongDescription);

    public string LongDescription { get; set; }

    public ItemQuality BaseItemQuality { get; protected set; }

    public SizeCategory Size { get; protected set; }

    public double Weight { get; set; }

    private bool _readOnly;

    public override bool ReadOnly
    {
        get => _readOnly;
        set
        {
            _readOnly = value;
            Changed = true;
        }
    }

    public ISolid Material { get; private set; }

    private readonly Dictionary<string, string> _defaultVariables = new();

    public IReadOnlyDictionary<string, string> DefaultVariables => _defaultVariables;

    private IGameItemGroup _itemGroup;

    public IGameItemGroup ItemGroup
    {
        get => _itemGroup;
        set
        {
            _itemGroup?.OnDelete -= ItemGroupOnOnDelete;

            _itemGroup = value;
            _itemGroup?.OnDelete += ItemGroupOnOnDelete;
        }
    }

    private void ItemGroupOnOnDelete(object sender, EventArgs e)
    {
        _itemGroup = null;
        Changed = true;
    }

    public bool HighPriority { get; protected set; }

    public ANSIColour CustomColour { get; protected set; }

    public bool PermitPlayerSkins { get; protected set; }

    #endregion

    #region Building Commands

    public override bool BuildingCommand(ICharacter actor, StringStack command)
    {
        string subCommand = command.PopForSwitch();
        switch (subCommand)
        {
			case "recognition":
				return RecognitionRule.Edit(actor, command, _recognition, rule =>
				{
					_recognition = rule;
					Changed = true;
				}, item: true);
            case "hidden":
                return BuildingCommandHidden(actor);
            case "skinnable":
            case "canskin":
            case "skin":
                return BuildingCommandSkinnable(actor);
            case "priority":
                return BuildingCommandPriority(actor, command);
            case "cost":
                return BuildingCommandCost(actor, command);
            case "colour":
            case "color":
                return BuildingCommandColour(actor, command);
            case "submit":
                return BuildingCommandSubmit(actor, command);
            case "sdesc":
                return BuildingCommandSDesc(actor, command);
            case "unique":
            case "uniquename":
            case "key":
                return BuildingCommandUniqueName(actor, command);
            case "comment":
            case "notes":
            case "buildercomment":
            case "buildernotes":
                return BuildingCommandBuilderNotes(actor, command);
            case "ldesc":
                return BuildingCommandLDesc(actor, command);
            case "name":
            case "noun":
                return BuildingCommandName(actor, command);
            case "description":
            case "desc":
                return BuildingCommandDesc(actor, command);
            case "suggestdesc":
                return BuildingCommandSuggestDesc(actor, command);
            case "keywords":
            case "keys":
                return BuildingCommandKeywords(actor, command);
            case "detach":
            case "remove":
                return BuildingCommandDetach(actor, command);
            case "attach":
            case "add":
                return BuildingCommandAttach(actor, command);
            case "size":
                return BuildingCommandSize(actor, command);
            case "weight":
                return BuildingCommandWeight(actor, command);
            case "material":
                return BuildingCommandMaterial(actor, command);
            case "register":
                return BuildingCommandRegister(actor, command);
            case "itemgroup":
            case "group":
                return BuildingCommandItemGroup(actor, command);
            case "destroyed":
                return BuildingCommandDestroyed(actor, command);
            case "strategy":
                return BuildingCommandStrategy(actor, command);
            case "onload":
                return BuildingCommandOnLoadProg(actor, command);
            case "tag":
                return BuildingCommandTag(actor, command);
            case "untag":
                return BuildingCommandUntag(actor, command);
            case "quality":
                return BuildingCommandQuality(actor, command);
            case "morph":
                return BuildingCommandMorph(actor, command);
			case "refrigeration":
			case "refrigerated":
			case "refrigerationsensitive":
				return BuildingCommandRefrigeration(actor);
            case "extra":
                return BuildingCommandExtra(actor, command);
            case "preserve":
            case "preserveregister":
            case "preservevariables":
            case "preserveregistervariables":
                return BuildingCommandPreserveRegisterVariable(actor);
            case "plane":
            case "planar":
            case "corporeality":
                return BuildingCommandPlanar(actor, command);
            default:
                actor.OutputHandler.Send(@"You can use the following options with the ITEM SET command:

	#3add <id|name>#0 - adds the specified component to this item
	#3remove <id|name>#0 - removes the specified component from this item
	#3unique <name>#0 - sets a unique lookup name for this item template
	#3unique clear#0 - clears the unique lookup name
	#3comment <text>#0 - overwrites the builder comment for this item template
	#3comment append [<text>]#0 - appends to the builder comment, using an editor if no text is supplied
	#3comment edit#0 - edits the builder comment in an editor
	#3comment clear#0 - clears the builder comment
	#3noun <noun>#0 - sets the primary noun for this item. Single word only.
	#3sdesc <sdesc>#0 - sets the short description (e.g. a solid iron sword)
	#3ldesc <ldesc>#0 - sets an overrided long description (in room) for this item
	#3ldesc none#0 - clears an overrided long description
	#3desc#0 - drops you into an editor to enter the full description (when looked at)
	#3suggestdesc [<optional extra context>]#0 - asks your GPT model to suggest a description
	#3size <size>#0 - sets the item size
	#3weight <weight>#0 - sets the item weight
	#3material <material>#0 - sets the item material
	#3quality <quality>#0 - sets the base item quality
	#3cost <cost>#0 - sets the base item cost
	#3tag <tag>#0 - adds the specified tag to this item
	#3untag <tag>#0 - removes the specified tag from this item
	#3priority#0 - toggles this item being high priority, which means appearing at the top of the item list in the room
	#3colour <ansi colour>#0 - overrides the default green colour for this item
	#3colour none#0 - resets the item colour to the default
	#3onload <prog>#0 - toggles a particular prog to run when the item is loaded
	#3canskin#0 - toggles whether players can make skins for this item
	#3preserve#0 - toggles preserving register variables on morph or destroyed item loading
	#3planar default|corporeal|noncorporeal|xml ...#0 - sets the item prototype's planar defaults
	#3register <variable name> <default value>#0 - sets a default value for a register variable for this item
	#3register delete <variable name>#0 - deletes a default value for a register variable
	#3morph <item##|unique name|none> <seconds> [<emote>]#0 - sets item morph information. The 'none' value makes the item disappear.
	#3morph clear#0 - clears any morph info for this item
	#3refrigeration#0 - toggles whether refrigeration changes this item's morph timer
	#3hidden#0 - toggles this item being hidden from players in information/searching commands
	#3group <id|name>#0 - sets this item's item group (for in-room grouping)
	#3group none#0 - clears this item's item group
	#3destroyed <id>#0 - sets an item to load up in-place of this item when it is destroyed
	#3destroyed none#0 - clears a destroyed item setting
	#3strategy <id|name>#0 - sets a custom health strategy for this item
	#3strategy none#0 - sets the item to use the default item health strategy
	#3recognition#0 - configure recognition conditions, descriptions and craft tags (type recognition for help)
	#3extra add <prog>#0 - adds a new extra description slot with a specified prog
	#3extra remove <which##>#0 - removes the specified numbered extra description
	#3extra swap <first##> <second##>#0 - swaps the evaluation order of two extra descriptions
	#3extra <which##> sdesc <sdesc>#0 - sets the short description for the extra description
	#3extra <which##> clear sdesc#0 - clears the short description for the extra description
	#3extra <which##> desc <desc>#0 - sets the full description for the extra description
	#3extra <which##> clear desc#0 - clears the full description for the extra description
	#3extra <which##> addendum <text>#0 - sets an addendum text for the full description
	#3extra <which##> clear addendum#0 - clears the addendum text for the full description".SubstituteANSIColour());
                return true;
        }
    }

    private bool BuildingCommandPlanar(ICharacter actor, StringStack command)
    {
        switch (command.PopSpeech().ToLowerInvariant())
        {
            case "default":
            case "clear":
            case "prime":
                BasePlanarPresence = PlanarPresenceDefinition.DefaultMaterial(Gameworld);
                Changed = true;
                actor.OutputHandler.Send($"This item prototype will now use default {Gameworld.DefaultPlane.Name.ColourName()} corporeality.");
                return true;
            case "corporeal":
                {
                    IPlane plane = command.IsFinished ? Gameworld.DefaultPlane : Gameworld.Planes.GetByIdOrName(command.SafeRemainingArgument);
                    if (plane is null)
                    {
                        actor.OutputHandler.Send("There is no such plane.");
                        return false;
                    }

                    BasePlanarPresence = PlanarPresenceDefinition.DefaultMaterial(plane.Id);
                    Changed = true;
                    actor.OutputHandler.Send($"This item prototype is now corporeal on {plane.Name.ColourName()}.");
                    return true;
                }
            case "noncorporeal":
            case "incorporeal":
                {
                    var token = command.IsFinished ? string.Empty : command.PopSpeech();
                    var visibleToDefault = command.SafeRemainingArgument.EqualToAny("visible", "manifest", "seen", "visibletodefault");
                    IPlane plane = string.IsNullOrWhiteSpace(token)
                        ? Gameworld.DefaultPlane
                        : Gameworld.Planes.GetByIdOrName(token);
                    if (plane is null)
                    {
                        actor.OutputHandler.Send("There is no such plane.");
                        return false;
                    }

                    BasePlanarPresence = PlanarPresenceDefinition.NonCorporeal(plane, visibleToDefault);
                    Changed = true;
                    actor.OutputHandler.Send($"This item prototype is now non-corporeal on {plane.Name.ColourName()}.");
                    return true;
                }
            case "xml":
                if (command.IsFinished)
                {
                    actor.OutputHandler.Send("What XML planar definition do you want to use?");
                    return false;
                }

                BasePlanarPresence = PlanarPresenceDefinition.FromXml(command.SafeRemainingArgument, Gameworld);
                Changed = true;
                actor.OutputHandler.Send("You set the planar definition from XML.");
                return true;
        }

        actor.OutputHandler.Send(@"You can use:

	#3planar default#0 - restores ordinary default corporeality
	#3planar corporeal [plane]#0 - makes this prototype corporeal on a plane
	#3planar noncorporeal [plane] [visible]#0 - makes this prototype non-corporeal
	#3planar xml <xml>#0 - sets a raw planar XML definition".SubstituteANSIColour());
        return false;
    }

    private bool BuildingCommandPreserveRegisterVariable(ICharacter actor)
    {
        PreserveRegisterVariables = !PreserveRegisterVariables;
        Changed = true;
        actor.OutputHandler.Send($"This item will {PreserveRegisterVariables.NowNoLonger()}");
        return true;
    }

    private bool BuildingCommandHidden(ICharacter actor)
    {
        IsHiddenFromPlayers = !IsHiddenFromPlayers;
        Changed = true;
        actor.OutputHandler.Send($"This item is {IsHiddenFromPlayers.ToColouredString()} hidden from players in information commands.");
        return true;
    }

    private bool BuildingCommandSkinnable(ICharacter actor)
    {
        PermitPlayerSkins = !PermitPlayerSkins;
        Changed = true;
        actor.OutputHandler.Send(
            $"This item will {PermitPlayerSkins.NowNoLonger()} permit players to create skins for it.");
        return true;
    }

    private bool BuildingCommandCost(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What should be the base cost of this item?");
            return false;
        }

        if (actor.Currency is null)
        {
            actor.OutputHandler.Send(
                "You must set a currency with the CURRENCY SET command before using this building command.");
            return false;
        }

        if (!actor.Currency.TryGetBaseCurrency(command.SafeRemainingArgument, out decimal amount) || amount < 0.0M)
        {
            actor.OutputHandler.Send($"That is not a valid amount of {actor.Currency.Name.ColourValue()}.");
            return false;
        }

        CostInBaseCurrency = amount * actor.Currency.BaseCurrencyToGlobalBaseCurrencyConversion;
        Changed = true;
        actor.OutputHandler.Send($"This item will now have a base cost of {actor.Currency.Describe(amount, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}.");
        return true;
    }

    private bool BuildingCommandSuggestDesc(ICharacter actor, StringStack command)
    {

        StringBuilder sb = new();
        sb.AppendLine(Futuremud.Games.First().GetStaticString("GPT_ItemSuggestionPrompt"));
        sb.AppendLine();
        sb.AppendLine($"The item that you are describing has a brief description of \"{ShortDescription}\". It is made mostly out of {Material?.Name ?? "an unknown material"}. Its quality is {BaseItemQuality.DescribeEnum(true)}, and it weighs {Gameworld.UnitManager.Describe(Weight, UnitType.Mass, "metric")} (but don't refer to the specific number in the description, though you can describe the weight in other non-numeric terms). It's {Size.DescribeEnum(true)} relative to a person.");
        sb.AppendLine();
        if (Tags.Any())
        {
            sb.AppendLine($"It has been tagged with the following prompts:");
            foreach (ITag tag in Tags)
            {
                sb.AppendLine($"\t{tag.FullName}");
            }
        }

        VariableGameItemComponentProto vp = _components.OfType<VariableGameItemComponentProto>().FirstOrDefault();
        if (vp is not null)
        {
            sb.AppendLine();
            sb.AppendLine($"When the engine uses this item it will substitute values for a few variables. In the description that you write, you should use only the pattern of the variable rather than any of its actual values. For example, if there is a variable called $colour then you should use that variable to refer to the colour of the item rather than writing in an actual colour. If there are multiple similar variables you can decide what part of each item each of the variables refer to. Each variation has a plain, basic and fancy variety - they refer to the same underlying variable but present the text in a different format. The following variables (and some examples of what the engine may render them as, so you can match your grammar to their usage) are available:");
            foreach (ICharacteristicDefinition variable in vp.CharacteristicDefinitions)
            {
                ICharacteristicProfile profile = vp.ProfileFor(variable);
                List<ICharacteristicValue> random = new()
                {
                    profile.GetRandomCharacteristic(),
                    profile.GetRandomCharacteristic(),
                    profile.GetRandomCharacteristic(),
                    profile.GetRandomCharacteristic(),
                    profile.GetRandomCharacteristic(),
                    profile.GetRandomCharacteristic(),
                    profile.GetRandomCharacteristic(),
                    profile.GetRandomCharacteristic(),
                    profile.GetRandomCharacteristic(),
                    profile.GetRandomCharacteristic(),
                    profile.GetRandomCharacteristic(),
                    profile.GetRandomCharacteristic(),
                };
                sb.AppendLine($"\t${variable.Pattern.TransformRegexIntoPattern()} - Examples: {random.Select(x => x.GetValue).ListToString()}");
            }

            sb.AppendLine("You should use each variable at least once in the description.");
            sb.AppendLine("Your response should only use characters from the ISO-8859-1 page (i.e. Latin1).");
            sb.AppendLine(@"The engine uses a special markup language for displaying written text while respecting the languages and scripts a character knows. You do not need to include written text on the item description unless it makes sense, but if you do, it must use this markup text.
Written Text: writing{language,script,style=...,colour=...,skill|minskill}{text if you understand}{text if you cant}");
            sb.AppendLine();
			sb.AppendLine("The valid languages are as follows: ");
			sb.AppendLine(actor.Gameworld.Languages.Where(x => x.Name != "Admin Speech").Select(x => x.Name).ListToString());
			sb.AppendLine();
			sb.AppendLine("The valid scripts are as follows:");
			sb.AppendLine(actor.Gameworld.Scripts.Select(x => x.Name).ListToString());
			sb.AppendLine();
			sb.AppendLine("The valid writing styles are as follows:");
			sb.AppendLine(Enum.GetValues<WritingStyleDescriptors>().Select(x => x.DescribeEnum()).ListToString());
			sb.AppendLine();
			var exampleLanguage = actor.Gameworld.Languages.FirstOrDefault(x => x.Name != "Admin Speech");
			var exampleScript = actor.Gameworld.Scripts.FirstOrDefault(x => x.DesignedLanguages.Contains(exampleLanguage));
			if (exampleLanguage is not null && exampleScript is not null && exampleLanguage.LinkedTrait.Decorator.OrderedDescriptorsWithThresholds.Any())
			{
				sb.AppendLine("Language skill levels are as follows:");
				sb.AppendLine(exampleLanguage.LinkedTrait.Decorator.OrderedDescriptorsWithThresholds.Select(x => $">{x.Value}={x.Descriptor}").ListToString());
				sb.AppendLine();
				sb.AppendLine($@"Examples of how to use writing labels:
writing{{{exampleLanguage.Name},{exampleScript.Name},style=machine print}}{{neat little words written across its back label: ""Do not use this medicine if you are pregnant or plan to become pregnant. Do not drink alcoholic beverages while taking this medicine. Immediately report bleeding or bruising to your doctor. DOSAGE INSTRUCTIONS: Do not exceed one tablet per four hour period. Do not exceed 3 tablets per twelve hour period.""}}{{There is writing printed on this bottle, but you can' read it.}}
writing{{{exampleLanguage.Name},{exampleScript.Name},style=childish,minskill=30}}{{The sign reads ""Keep Out.""}}{{There is writing on the sign, but you can't understand it.}}");
				sb.AppendLine();
			}
		}

        if (!command.IsFinished)
        {
            sb.AppendLine();
            sb.AppendLine(command.SafeRemainingArgument);
        }

        void GPTCallback(string text)
        {
            string[] descriptions = text.Split('#', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            StringBuilder sb = new();
            sb.AppendLine($"Your GPT Model has made the following suggestions for descriptions for item {ShortDescription.ColourObject()}:");
            int i = 1;
            foreach (string desc in descriptions)
            {
                sb.AppendLine();
                sb.AppendLine($"Suggestion {i++.ToString("N0", actor)}".GetLineWithTitle(actor, Telnet.Cyan, Telnet.BoldWhite));
                sb.AppendLine();
                sb.AppendLine(desc.Wrap(actor.InnerLineFormatLength, "\t"));
            }

            sb.AppendLine();
            sb.AppendLine($"You can apply one of these by using the syntax {"accept desc <n>".Colour(Telnet.Cyan)}, such as {"accept desc 1".Colour(Telnet.Cyan)}.");
            actor.OutputHandler.Send(sb.ToString());
            actor.AddEffect(new Accept(actor, new GenericProposal
            {
                DescriptionString = "Applying a GPT Description suggestion",
                AcceptAction = text =>
                {
                    if (!int.TryParse(text, out int value) || value < 1 || value > descriptions.Length)
                    {
                        actor.OutputHandler.Send("You did not specify a valid description. If you still want to use the descriptions, you'll have to copy them in manually.");
                        return;
                    }

                    FullDescription = descriptions[value - 1];
                    Changed = true;
                    actor.OutputHandler.Send($"You set the description of this item based on the {value.ToOrdinal()} suggestion.");
                },
                RejectAction = text => { actor.OutputHandler.Send("You decide not to use any of the suggestions."); },
                ExpireAction = () => { actor.OutputHandler.Send("You decide not to use any of the suggestions."); },
                Keywords = new List<string> { "description", "suggestion" }
            }), TimeSpan.FromSeconds(120));
        }

        switch (actor.Gameworld.GetStaticConfiguration("DescSuggestionAIModel").ToLowerInvariant())
        {
            case "openai":
                string descModel = actor.Gameworld.GetStaticConfiguration("GPT_DescSuggestion_Model");
                if (!OpenAIHandler.MakeGPTRequest(actor.Gameworld, sb.ToString(), actor.Gameworld.GetStaticString("GPT_ItemSuggestionFinalWord"), GPTCallback, descModel,
						error => actor.OutputHandler.Send(error.ColourError())))
                {
                    actor.OutputHandler.Send("Your GPT Model is not set up correctly, so you cannot get any suggestions.");
                    return false;
                }
                break;
            case "anthropic":
                string anthropicModel = Futuremud.Games.First().GetStaticConfiguration("AnthropicDefaultModel");
                if (!OpenAIHandler.MakeAnthropicRequest(sb.ToString(), actor.Gameworld.GetStaticString("GPT_ItemSuggestionFinalWord"), GPTCallback, anthropicModel))
                {
                    actor.OutputHandler.Send("Your Anthropic Model is not set up correctly, so you cannot get any suggestions.");
                    return false;
                }
                break;
            default:
                actor.OutputHandler.Send($"The value of the #3DescSuggestionAIModel#0 static configuration must be either #3openai#0 or #3anthropic#0.");
                return false;
        }

        actor.OutputHandler.Send("You send your request off to the GPT Model.");
        return true;
    }

    private bool BuildingCommandExtra(ICharacter actor, StringStack command)
    {
        switch (command.PopSpeech().ToLowerInvariant())
        {
            case "add":
            case "new":
            case "create":
                return BuildingCommandExtraAdd(actor, command);
            case "remove":
            case "rem":
            case "delete":
            case "del":
                return BuildingCommandExtraRemove(actor, command);
            case "swap":
                return BuildingCommandExtraSwap(actor, command);
        }

        if (!int.TryParse(command.Last, out int value))
        {
            actor.OutputHandler.Send(@"The correct syntax for this command is as follows:

	add <prog> - adds a new extra description slot with a specified prog
	remove <which#> - removes the specified numbered extra description
	swap <first#> <second#> - swaps the evaluation order of two extra descriptions
	<which#> sdesc <sdesc> - sets the short description for the extra description
	<which#> clear sdesc - clears the short description for the extra description
	<which#> desc <desc> - sets the full description for the extra description
	<which#> clear desc - clears the full description for the extra description
	<which#> addendum <text> - sets an addendum text for the full description
	<which#> clear addenudm - clears the addendum text for the full description");
            return false;
        }

        if (value < 1 || value > _extraDescriptions.Count)
        {
            if (!_extraDescriptions.Any())
            {
                actor.OutputHandler.Send("There aren't any extra descriptions for you to edit.");
                return false;
            }

            if (_extraDescriptions.Count == 1)
            {
                actor.OutputHandler.Send(
                    "There is only a single extra description so please use an index of 1 to target this item.");
                return false;
            }

            actor.OutputHandler.Send(
                $"You must enter a number between {1.ToString("N0", actor).ColourValue()} and {_extraDescriptions.Count.ToString("N0", actor).ColourValue()} for the index.");
            return false;
        }

        switch (command.PopSpeech().ToLowerInvariant())
        {
            case "sdesc":
            case "short":
            case "short desc":
            case "short description":
            case "short_desc":
            case "short_description":
            case "shortdesc":
            case "shortdescription":
                if (command.IsFinished)
                {
                    actor.OutputHandler.Send(
                        "What do you want to set the short description for that extra description slot to?");
                    return false;
                }

                (IFutureProg Prog, string ShortDescription, string FullDescription, string FullDescriptionAddendum) old = _extraDescriptions[value - 1];
                _extraDescriptions[value - 1] = (old.Prog, command.SafeRemainingArgument, old.FullDescription,
                    old.FullDescriptionAddendum);
                ExtraDescriptionsChanged = true;
                actor.OutputHandler.Send(
                    $"You change the short description of the {value.ToOrdinal().ColourValue()} extra description to {command.SafeRemainingArgument.Colour(CustomColour ?? Telnet.Green)}.");
                return true;
            case "desc":
            case "description":
            case "fdesc":
            case "fdescription":
            case "fulldesc":
            case "full":
            case "fulldescription":
            case "full description":
            case "full_description":
            case "full desc":
            case "full_desc":
                if (command.IsFinished)
                {
                    actor.OutputHandler.Send(
                        "What do you want to set the full description for that extra description slot to?");
                    return false;
                }

                old = _extraDescriptions[value - 1];
                _extraDescriptions[value - 1] = (old.Prog, old.ShortDescription,
                    command.SafeRemainingArgument.ProperSentences().Fullstop(), old.FullDescriptionAddendum);
                ExtraDescriptionsChanged = true;
                actor.OutputHandler.Send(
                    $"You change the full description of the {value.ToOrdinal().ColourValue()} extra description to:\n\n{command.SafeRemainingArgument.Fullstop().ProperSentences().SubstituteANSIColour().Wrap(actor.InnerLineFormatLength, "\t")}");
                return true;
            case "addendum":
                if (command.IsFinished)
                {
                    actor.OutputHandler.Send(
                        "What do you want to set the description addendum for that extra description slot to?");
                    return false;
                }

                old = _extraDescriptions[value - 1];
                _extraDescriptions[value - 1] = (old.Prog, old.ShortDescription, old.FullDescription,
                    command.SafeRemainingArgument);
                ExtraDescriptionsChanged = true;
                actor.OutputHandler.Send(
                    $"You change the description addendum of the {value.ToOrdinal().ColourValue()} extra description to: \n\n{command.SafeRemainingArgument}");
                return true;
            case "prog":
                if (command.IsFinished)
                {
                    actor.OutputHandler.Send(
                        "Which prog do you want to use to control whether this extra description appears?");
                    return false;
                }

                IFutureProg prog = long.TryParse(command.PopSpeech(), out long progid)
                    ? Gameworld.FutureProgs.Get(progid)
                    : Gameworld.FutureProgs.GetByName(command.Last);
                if (prog == null)
                {
                    actor.OutputHandler.Send("There is no such prog.");
                    return false;
                }

                if (!prog.ReturnType.CompatibleWith(ProgVariableTypes.Boolean))
                {
                    actor.OutputHandler.Send(
                        $"You must specify a prog that returns a boolean value, whereas {prog.MXPClickableFunctionName()} does not.");
                    return false;
                }

                if (!prog.MatchesParameters(new List<ProgVariableTypes> { ProgVariableTypes.Character }))
                {
                    actor.OutputHandler.Send(
                        $"You must specify a prog that accepts a single character as a parameter, whereas {prog.MXPClickableFunctionName()} does not.");
                    return false;
                }

                old = _extraDescriptions[value - 1];
                _extraDescriptions[value - 1] = (prog, old.ShortDescription, old.FullDescription,
                    old.FullDescriptionAddendum);
                ExtraDescriptionsChanged = true;
                actor.OutputHandler.Send(
                    $"You change the applicability prog of the {value.ToOrdinal().ColourValue()} extra description to {prog.MXPClickableFunctionNameWithId()}.");
                return true;
            case "clear":
                if (command.IsFinished)
                {
                    actor.OutputHandler.Send(
                        $"Which element of the extra description do you want to clear? You can specify {new[] { "sdesc", "desc", "addendum" }.Select(x => x.ColourValue()).ListToString(conjunction: "or ")}.");
                    return false;
                }

                switch (command.SafeRemainingArgument.ToLowerInvariant())
                {
                    case "sdesc":
                        old = _extraDescriptions[value - 1];
                        _extraDescriptions[value - 1] =
                            (old.Prog, null, old.FullDescription, old.FullDescriptionAddendum);
                        ExtraDescriptionsChanged = true;
                        actor.OutputHandler.Send(
                            $"You clear the short description of the {value.ToOrdinal().ColourValue()} extra description.");
                        return true;
                    case "desc":
                    case "fdesc":
                        old = _extraDescriptions[value - 1];
                        _extraDescriptions[value - 1] =
                            (old.Prog, old.ShortDescription, null, old.FullDescriptionAddendum);
                        ExtraDescriptionsChanged = true;
                        actor.OutputHandler.Send(
                            $"You clear the full description of the {value.ToOrdinal().ColourValue()} extra description.");
                        return true;
                    case "addendum":
                        old = _extraDescriptions[value - 1];
                        _extraDescriptions[value - 1] = (old.Prog, old.ShortDescription, old.FullDescription, null);
                        ExtraDescriptionsChanged = true;
                        actor.OutputHandler.Send(
                            $"You clear the description addendum of the {value.ToOrdinal().ColourValue()} extra description.");
                        return true;
                }

                actor.OutputHandler.Send(
                    $"That is not a valid element of the extra description to clear. You can specify {new[] { "sdesc", "desc", "addendum" }.Select(x => x.ColourValue()).ListToString(conjunction: "or ")}.");
                return false;
        }

        return true;
    }

    private bool BuildingCommandExtraSwap(ICharacter actor, StringStack command)
    {
        if (_extraDescriptions.Count < 2)
        {
            actor.OutputHandler.Send("There must be at least 2 extra descriptions before you can swap them.");
            return false;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What is the index of the first extra description whose order you want to swap?");
            return false;
        }

        if (!int.TryParse(command.PopSpeech(), out int index1) || index1 < 1 || index1 > _extraDescriptions.Count)
        {
            actor.OutputHandler.Send(
                $"The first index is not valid. You must supply a number between {1.ToString("N0", actor).ColourValue()} and {_extraDescriptions.Count.ToString("N0", actor).ColourValue()}.");
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What is the index of the second extra description whose order you want to swap?");
            return false;
        }

        if (!int.TryParse(command.PopSpeech(), out int index2) || index2 < 1 || index2 > _extraDescriptions.Count)
        {
            actor.OutputHandler.Send(
                $"The second index is not valid. You must supply a number between {1.ToString("N0", actor).ColourValue()} and {_extraDescriptions.Count.ToString("N0", actor).ColourValue()}.");
        }

        if (index1 == index2)
        {
            actor.OutputHandler.Send("You cannot swap an element with itself.");
            return false;
        }

        _extraDescriptions.SwapByIndex(index1 - 1, index2 - 1);
        ExtraDescriptionsChanged = true;
        actor.OutputHandler.Send(
            $"You swap the order of the {index1.ToOrdinal().ColourValue()} and {index2.ToOrdinal().ColourValue()} extra descriptions.");
        return true;
    }

    private bool BuildingCommandExtraRemove(ICharacter actor, StringStack command)
    {
        if (_extraDescriptions.Count == 0)
        {
            actor.OutputHandler.Send("There aren't any extra descriptions for you to remove.");
            return false;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What is the index of the extra description that you want to remove?");
            return false;
        }

        if (!int.TryParse(command.SafeRemainingArgument, out int value) || value < 1 ||
            value > _extraDescriptions.Count)
        {
            actor.OutputHandler.Send(
                $"That is not a valid extra descripion. You must specify a value between {1.ToString("N0", actor).ColourValue()} and {_extraDescriptions.Count.ToString("N0", actor).ColourValue()}.");
            return false;
        }

        _extraDescriptions.RemoveAt(value - 1);
        ExtraDescriptionsChanged = true;
        actor.OutputHandler.Send($"You delete the {value.ToOrdinal().ColourValue()} extra description.");
        return true;
    }

    private bool BuildingCommandExtraAdd(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("You must specify a prog to control the applicability of that extra description.");
            return false;
        }

        IFutureProg prog = long.TryParse(command.PopSpeech(), out long progid)
            ? Gameworld.FutureProgs.Get(progid)
            : Gameworld.FutureProgs.GetByName(command.Last);
        if (prog == null)
        {
            actor.OutputHandler.Send("There is no such prog.");
            return false;
        }

        if (!prog.ReturnType.CompatibleWith(ProgVariableTypes.Boolean))
        {
            actor.OutputHandler.Send(
                $"You must specify a prog that returns a boolean value, whereas {prog.MXPClickableFunctionName()} does not.");
            return false;
        }

        if (!prog.MatchesParameters(new List<ProgVariableTypes> { ProgVariableTypes.Character }))
        {
            actor.OutputHandler.Send(
                $"You must specify a prog that accepts a single character as a parameter, whereas {prog.MXPClickableFunctionName()} does not.");
            return false;
        }

        _extraDescriptions.Add((prog, null, null, null));
        ExtraDescriptionsChanged = true;
        actor.OutputHandler.Send(
            $"You add a new extra description at position {_extraDescriptions.Count.ToString("N0", actor).ColourValue()}, controlled by the {prog.MXPClickableFunctionNameWithId()} prog.");
        return true;
    }

    private bool BuildingCommandPriority(ICharacter actor, StringStack command)
    {
        if (HighPriority)
        {
            actor.Send("This item is no longer high priority in terms of ordering in rooms.");
            HighPriority = false;
            Changed = true;
            return true;
        }

        actor.Send("This item is now high priority in terms of ordering in rooms and will appear before other items.");
        HighPriority = true;
        Changed = true;
        return true;
    }

    private bool BuildingCommandColour(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.Send("You must either specify a telnet colour or 'none' to set it to none.");
            return false;
        }

        if (command.Peek().EqualTo("none"))
        {
            CustomColour = null;
            Changed = true;
            actor.Send("This item will no longer have a custom colour, and will use the default item colour instead.");
            return true;
        }

        ANSIColour colour = Telnet.GetColour(command.SafeRemainingArgument);
        if (colour == null)
        {
            actor.Send(
                "There is no such colour. Valid colours are red, yellow, green, blue, cyan, magenta, white and the bold versions of these.");
            return false;
        }

        CustomColour = colour;
        Changed = true;
        actor.Send(
            $"This item will now appear in the custom colour {command.SafeRemainingArgument.Colour(CustomColour)}.");
        return true;
    }

    private bool BuildingCommandQuality(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.Send($"What item quality do you want to assign to this prototype by default? Please see {"show itemquality".MXPSend("show itemquality")} for a list of item qualities.");
            return false;
        }

        if (!GameItemEnumExtensions.TryParseQuality(command.SafeRemainingArgument, out ItemQuality quality))
        {
            actor.Send(
                $"That is not a valid item quality. Please see {"show itemquality".MXPSend("show itemquality")} for a list of item qualities.");
            return false;
        }

        BaseItemQuality = quality;
        actor.Send($"This item will now have a base quality of {BaseItemQuality.Describe().Colour(Telnet.Green)}.");
        Changed = true;
        return true;
    }

    private bool BuildingCommandTag(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.Send("What tag do you want to add to this item prototype?");
            return false;
        }

        List<ITag> matchedtags = actor.Gameworld.Tags.FindMatchingTags(command.SafeRemainingArgument);
        if (matchedtags.Count == 0)
        {
            actor.OutputHandler.Send("There is no such tag.");
            return false;
        }

        if (matchedtags.Count > 1)
        {
            actor.OutputHandler.Send(
                $"Your text matched multiple tags. Please specify one of the following tags:\n\n{matchedtags.Select(x => $"\t[{x.Id.ToString("N0", actor)}] {x.FullName.ColourName()}").ListToLines()}");
            return false;
        }

        ITag tag = matchedtags.Single();

        if (!CanAddTag(tag))
        {
            actor.OutputHandler.Send(
                $"You cannot add the {tag.FullName.Colour(Telnet.Cyan)} tag to this item prototype.");
            return false;
        }

        AddTag(tag);
        actor.OutputHandler.Send($"You add the {tag.FullName.Colour(Telnet.Cyan)} tag to this item prototype.");
        return true;
    }

    private bool BuildingCommandUntag(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.Send("What tag do you want to remove from this item prototype?");
            return false;
        }

        List<ITag> matchedtags = actor.Gameworld.Tags.FindMatchingTags(command.SafeRemainingArgument);
        if (matchedtags.Count == 0)
        {
            actor.OutputHandler.Send("There is no such tag.");
            return false;
        }

        if (matchedtags.Count > 1)
        {
            actor.OutputHandler.Send(
                $"Your text matched multiple tags. Please specify one of the following tags:\n\n{matchedtags.Select(x => $"\t[{x.Id.ToString("N0", actor)}] {x.FullName.ColourName()}").ListToLines()}");
            return false;
        }

        ITag tag = matchedtags.Single();

        if (!Tags.Contains(tag))
        {
            actor.Send($"This prototype does not have the {tag.FullName.Colour(Telnet.Cyan)} tag.");
            return false;
        }

        RemoveTag(tag);
        actor.Send($"You remove the {tag.FullName.Colour(Telnet.Cyan)} tag from this item prototype.");
        return true;
    }

    private bool BuildingCommandStrategy(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.Send(
                "You must either specify a health strategy to set for this item, or use {0} to remove an existing one.",
                "none".Colour(Telnet.Yellow));
            return false;
        }

        if (command.PopSpeech().Equals("none", StringComparison.InvariantCultureIgnoreCase))
        {
            _healthStrategy = DefaultItemHealthStrategy;
            Changed = true;
            actor.Send("This item will now use the default health strategy for items.");
            return false;
        }

        IHealthStrategy strategy = long.TryParse(command.Last, out long value)
            ? Gameworld.HealthStrategies.Get(value)
            : Gameworld.HealthStrategies.GetByName(command.Last);
        if (strategy == null)
        {
            actor.Send("There is no such health strategy for you to use.");
            return false;
        }

        if (strategy.OwnerType != HealthStrategyOwnerType.GameItem)
        {
            actor.Send("That strategy is not able to be used for items. Please select another");
            return false;
        }

        _healthStrategy = strategy;
        Changed = true;
        actor.Send("This item will now use the {0} (#{1:N0}) health strategy.", HealthStrategy.Name,
            HealthStrategy.Id);
        return true;
    }

    private bool BuildingCommandOnLoadProg(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.Send(
                "You must specify the id or function name of a prog you wish to toggle being executed OnLoad.");
            return false;
        }

        if (command.PeekSpeech().Equals("clear", StringComparison.InvariantCultureIgnoreCase))
        {
            OnLoadProgs.Clear();
            Changed = true;
            actor.Send("You clear all OnLoad progs from this item proto.");
            return true;
        }

        IFutureProg prog = long.TryParse(command.PopSpeech(), out long value)
            ? Gameworld.FutureProgs.Get(value)
            : Gameworld.FutureProgs.GetByName(command.Last);
        if (prog == null)
        {
            actor.Send("There is no such prog for you to toggle OnLoad.");
            return false;
        }

        if (!prog.MatchesParameters(new[] { ProgVariableTypes.Item, ProgVariableTypes.Character }) &&
            !prog.MatchesParameters(new[] { ProgVariableTypes.Item }))
        {
            actor.Send(
                "Only progs that accept a single Item or a Character and and Item as parameters can be used for OnLoad progs.");
            return false;
        }

        if (OnLoadProgs.Contains(prog))
        {
            OnLoadProgs.Remove(prog);
            actor.Send(
                "You remove prog {0} #{1:N0} from this item proto. It will no longer execute when the item is loaded.",
                prog.FunctionName, prog.Id);
            Changed = true;
            return true;
        }

        OnLoadProgs.Add(prog);
        actor.Send("You add prog {0} #{1:N0} to this item proto. It will now execute when the item is loaded.",
            prog.FunctionName, prog.Id);
        Changed = true;
        return true;
    }

    private bool BuildingCommandDestroyed(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.Send(
                "You must either specify another item prototype to be loaded when this item is destroyed, or use {0} to remove an existing one.",
                "none".Colour(Telnet.Yellow));
            return false;
        }

        if (command.PopSpeech().EqualToAny("clear", "none", "delete"))
        {
            _onDestroyedGameItemProto = 0;
            Changed = true;
            actor.Send("This item will no longer load any other item when destroyed.");
            return true;
        }

        IGameItemProto item = Gameworld.ItemProtos.GetByIdOrUniqueNameOrName(command.Last);
        if (item == null)
        {
            actor.Send("There is no item proto like that which you can set as a destroyed item for another item.");
            return false;
        }

        if (item.Status != RevisionStatus.Current)
        {
            actor.Send("Only approved prototypes can be used as destroyed items.");
            return false;
        }

        _onDestroyedGameItemProto = item.Id;
        Changed = true;
        actor.Send("When destroyed, this item will now become item {0} (#{1:N0})", item.Name, item.Id);
        return true;
    }

    private bool BuildingCommandItemGroup(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.Send(
                "Which item group do you want to assign this item to? You can use {0} to remove an existing group.",
                "item set itemgroup delete".Colour(Telnet.Yellow));
            return false;
        }

        string text = command.PopSpeech();
        if (text.EqualToAny("clear", "none", "delete"))
        {
            if (ItemGroup == null)
            {
                actor.Send("This item does not have an item group to delete.");
                return false;
            }


            ItemGroup = null;
            Changed = true;
            actor.Send("You clear the item group from this item.");
            return true;
        }

        IGameItemGroup itemgroup = long.TryParse(text, out long value)
            ? actor.Gameworld.ItemGroups.Get(value)
            : actor.Gameworld.ItemGroups.FirstOrDefault(
                x => x.Name.Equals(text, StringComparison.InvariantCultureIgnoreCase));

        if (itemgroup == null)
        {
            actor.Send("There is no such item group.");
            return false;
        }

        ItemGroup = itemgroup;
        Changed = true;
        actor.Send("This item now belongs to the {0} item group (ID #{1:N0})", itemgroup.Name, itemgroup.Id);
        return true;
    }

    private bool BuildingCommandLDesc(ICharacter actor, StringStack command)
    {
        if (command.IsFinished || command.Peek().EqualToAny("clear", "none", "delete"))
        {
            LongDescription = "";
            Changed = true;
            actor.Send(
                "You clear the long description from this item. It will now use the default long description.");
            return true;
        }

        LongDescription = command.SafeRemainingArgument;
        Changed = true;
        actor.Send("You set the long description for this item to: {0}", LongDescription.Proper().ColourObject());
        return true;
    }

    private bool BuildingCommandMaterial(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.Send("What material do you want this item to have?");
            return false;
        }

        ISolid material = Gameworld.Materials.GetByIdOrName(command.SafeRemainingArgument);
        if (material == null)
        {
            actor.Send("There is no such material.");
            return false;
        }

        Material = material;
        Changed = true;
        actor.Send("This item is now made primarily from {0}.", material.Name.TitleCase().Colour(Telnet.Green));
        return true;
    }

    private bool BuildingCommandSize(ICharacter actor, StringStack command)
    {
        string cmd = command.PopSpeech().ToLowerInvariant();
        if (cmd.Length == 0)
        {
            actor.OutputHandler.Send("What size do you want to set this item to?");
            return false;
        }

        IEnumerable<SizeCategory> size = Enum.GetValues(typeof(SizeCategory)).OfType<SizeCategory>();
        SizeCategory target;
        SizeCategory[] itemSizeCategories = size as SizeCategory[] ?? size.ToArray();
        if (itemSizeCategories.Any(x => x.Describe().ToLowerInvariant().StartsWith(cmd, StringComparison.Ordinal)))
        {
            target = itemSizeCategories.FirstOrDefault(x =>
                x.Describe().ToLowerInvariant().StartsWith(cmd, StringComparison.Ordinal));
        }
        else
        {
            actor.OutputHandler.Send(
                $"That is not a valid item size. See {"show itemsizes".Colour(Telnet.Yellow)} for a correct list.");
            return false;
        }

        Size = target;
        Changed = true;
        actor.OutputHandler.Send("You set the size of this object to " + target.Describe() + ".");
        return true;
    }

    private bool BuildingCommandWeight(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("You must specify a weight to set for this item.");
            return false;
        }

        double result = Gameworld.UnitManager.GetBaseUnits(command.SafeRemainingArgument, UnitType.Mass, out bool success);
        if (!success)
        {
            actor.OutputHandler.Send("That is not a valid weight.");
            return false;
        }

        Weight = result;
        actor.OutputHandler.Send(
            $"You set the weight of this item to {Gameworld.UnitManager.Describe(Weight, UnitType.Mass, actor).ColourValue()}.");
        Changed = true;
        return true;
    }

    private bool BuildingCommandName(ICharacter actor, StringStack command)
    {
        string cmd = command.SafeRemainingArgument ?? "";
        if (cmd.Length == 0)
        {
            actor.OutputHandler.Send("You must specify a noun for this item.");
            return false;
        }

        _name = cmd;
        Changed = true;
        actor.OutputHandler.Send("You set the noun for " + EditHeader() + " to " + cmd);
        return true;
    }

    internal override bool TryNormaliseNameForBulkRename(string proposedName, out string normalisedName,
        out string error)
    {
        normalisedName = proposedName.Trim();
        if (string.IsNullOrWhiteSpace(normalisedName))
        {
            error = "Item prototype nouns cannot be blank.";
            return false;
        }

        error = string.Empty;
        return true;
    }

    private bool BuildingCommandUniqueName(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What unique name do you want to set for this item prototype?");
            return false;
        }

        var uniqueName = GameItemProtoLookupExtensions.NormaliseUniqueName(command.SafeRemainingArgument);
        if (uniqueName is null || uniqueName.EqualToAny("none", "clear", "delete", "remove"))
        {
            SetUniqueNameFromValidatedBulkRename(null);
            actor.OutputHandler.Send("This item prototype no longer has a unique lookup name.");
            return true;
        }

        if (!GameItemProtoLookupExtensions.IsValidUniqueName(uniqueName))
        {
            actor.OutputHandler.Send("Unique names cannot be entirely numeric, because numeric item prototype input is reserved for IDs.");
            return false;
        }

        var conflict = Gameworld.ItemProtos.GetActiveUniqueNameConflict(uniqueName, Id);
        if (conflict is not null)
        {
            actor.OutputHandler.Send(
                $"The unique name {uniqueName.ColourCommand()} is already used by {conflict.EditHeaderColour(actor)}.");
            return false;
        }

        SetUniqueNameFromValidatedBulkRename(uniqueName);
        actor.OutputHandler.Send($"This item prototype can now be looked up by the unique name {UniqueName.ColourCommand()}.");
        return true;
    }

    private bool BuildingCommandBuilderNotes(ICharacter actor, StringStack command)
    {
        var subCommand = command.PopSpeech();
        if (subCommand.Length == 0)
        {
            actor.OutputHandler.Send("Do you want to set, append, edit or clear the builder comment?");
            return false;
        }

        switch (subCommand.ToLowerInvariant())
        {
            case "clear":
            case "none":
            case "delete":
            case "remove":
                BuilderNotes = null;
                Changed = true;
                actor.OutputHandler.Send("You clear the builder comment for this item prototype.");
                return true;
            case "edit":
                actor.OutputHandler.Send("Enter the builder comment in the editor below.");
                actor.EditorMode(BuildingCommandBuilderNotesPost, BuildingCommandBuilderNotesCancel, 1.0,
                    BuilderNotes, suppliedArguments: [false]);
                return true;
            case "append":
                if (command.IsFinished)
                {
                    actor.OutputHandler.Send("Enter the text to append to the builder comment in the editor below.");
                    actor.EditorMode(BuildingCommandBuilderNotesPost, BuildingCommandBuilderNotesCancel, 1.0,
                        null, suppliedArguments: [true]);
                    return true;
                }

                AppendBuilderNotes(command.SafeRemainingArgument);
                actor.OutputHandler.Send("You append to the builder comment for this item prototype.");
                return true;
        }

        var text = command.IsFinished ? subCommand : $"{subCommand} {command.SafeRemainingArgument}";
        BuilderNotes = string.IsNullOrWhiteSpace(text) ? null : text.Trim();
        Changed = true;
        actor.OutputHandler.Send("You set the builder comment for this item prototype.");
        return true;
    }

    private void BuildingCommandBuilderNotesPost(string text, IOutputHandler handler, object[] arguments)
    {
        var append = (bool)arguments[0];
        if (append)
        {
            AppendBuilderNotes(text);
            handler.Send("You append to the builder comment for this item prototype.");
            return;
        }

        BuilderNotes = string.IsNullOrWhiteSpace(text) ? null : text.Trim();
        Changed = true;
        handler.Send("You set the builder comment for this item prototype.");
    }

    private void BuildingCommandBuilderNotesCancel(IOutputHandler handler, object[] arguments)
    {
        handler.Send("You decide not to change the builder comment.");
    }

    private void AppendBuilderNotes(string text)
    {
        var trimmed = text.Trim();
        if (trimmed.Length == 0)
        {
            return;
        }

        BuilderNotes = string.IsNullOrWhiteSpace(BuilderNotes)
            ? trimmed
            : $"{BuilderNotes.TrimEnd()}\n{trimmed}";
        Changed = true;
    }

    private bool BuildingCommandKeywords(ICharacter actor, StringStack command)
    {
        if (command.SafeRemainingArgument.Length == 0)
        {
            actor.OutputHandler.Send("You must specify keywords for this item.");
            return false;
        }

        _keywords =
            new Lazy<List<string>>(
                () => (from keyword in command.SafeRemainingArgument.Split(' ') select keyword.Trim()).ToList());
        actor.OutputHandler.Send("You set the keywords for " + EditHeader() + " to " +
                                 Keywords.Select(x => x.Colour(Telnet.Cyan)).ListToString() + ".");
        Changed = true;
        return true;
    }

    private void BuildingCommandDescPost(string description, IOutputHandler handler, object[] arguments)
    {
        FullDescription = description.Trim();
        Changed = true;
        handler.Send("You set the description for " + EditHeader() + " to:\n\n" + FullDescription.Wrap(80, "\t"));
    }

    private void BuildingCommandDescCancel(IOutputHandler handler, object[] arguments)
    {
        handler.Send("You decide not to change the description.");
    }

    private bool BuildingCommandDesc(ICharacter actor, StringStack command)
    {
        StringBuilder sb = new();
        if (!string.IsNullOrEmpty(FullDescription))
        {
            sb.AppendLine("Replacing:\n");
            sb.AppendLine(FullDescription.ProperSentences().Wrap(actor.InnerLineFormatLength, "\t"));
            sb.AppendLine();
        }

        sb.AppendLine("Enter the description in the editor below.");
        sb.AppendLine();
        sb.AppendLine("You can use the following markup options in this description:");
        sb.AppendLine("\t@material - will be replaced with this item's material".ColourCommand());
        sb.AppendLine("\t@matdesc - will be replaced with this item's material description".ColourCommand());
        sb.AppendLine(
            "\twriting{language,script,style=...,colour=...,minskill}{text if you can understand}{text if you cant}"
                .ColourCommand());
        sb.AppendLine("\tcheck{trait,minvalue}{text if the trait is >= value}{text if not}".ColourCommand());
        VariableGameItemComponentProto variableComp = GetItemType<VariableGameItemComponentProto>();
        if (variableComp != null)
        {
            foreach (ICharacteristicDefinition variable in variableComp.CharacteristicDefinitions)
            {
                var pattern = variable.Pattern.TransformRegexIntoPattern();
                sb.AppendLine($"\t${pattern} / ${pattern}fancy / ${pattern}basic"
                    .ColourCommand());
            }
        }

        actor.OutputHandler.Send(sb.ToString());
        actor.EditorMode(BuildingCommandDescPost, BuildingCommandDescCancel, 1.0);
        return true;
    }

    private bool BuildingCommandSubmit(ICharacter actor, StringStack command)
    {
        if (Status != RevisionStatus.UnderDesign)
        {
            actor.OutputHandler.Send("You can only submit items in the Under Design status for review.");
            return false;
        }

        if (!CanSubmit())
        {
            actor.OutputHandler.Send(WhyCannotSubmit());
            return false;
        }

        ChangeStatus(RevisionStatus.PendingRevision, command.SafeRemainingArgument, actor.Account);
        actor.OutputHandler.Send(
            $"You submit Item Prototype #{Id.ToString("N0", actor)} Revision {RevisionNumber.ToString("N0", actor)} for review.");
        Changed = true;
        return true;
    }

    private bool BuildingCommandSDesc(ICharacter actor, StringStack command)
    {
        if (command.SafeRemainingArgument.Length == 0)
        {
            actor.OutputHandler.Send("You must specify a short description for this item.");
            return false;
        }

        ShortDescription = command.SafeRemainingArgument.Trim();
        Changed = true;
        SetKeywordsFromSDesc(ShortDescription);
        actor.OutputHandler.Send(
            $"You set the short description for Item Prototype #{Id.ToString("N0", actor)} Revision {RevisionNumber.ToString("N0", actor)} to {ShortDescription.ColourObject()}.");
        return true;
    }

    private bool BuildingCommandDetach(ICharacter actor, StringStack command)
    {
        string subCommand = command.SafeRemainingArgument;
        if (subCommand.Length == 0)
        {
            actor.OutputHandler.Send("Which Item Component do you wish to deatch?");
            return false;
        }

        if (subCommand.Equals("all", StringComparison.InvariantCultureIgnoreCase))
        {
            _components.Clear();
            actor.OutputHandler.Send("You remove all components from Item Prototype #" + Id + " Revision " +
                                     RevisionNumber + ".");
            Changed = true;
            return true;
        }

        IGameItemComponentProto component = long.TryParse(subCommand, out long value)
            ? _components.FirstOrDefault(x => x.Id == value)
            : _components.FirstOrDefault(x => x.Name.Equals(subCommand, StringComparison.InvariantCultureIgnoreCase));
        if (component == null)
        {
            actor.OutputHandler.Send("There is no such component for you to detach.");
            return false;
        }

        _components.Remove(component);
        actor.OutputHandler.Send("You remove the " + component.Name.Colour(Telnet.Cyan) +
                                 " component from Item Prototype #" + Id + " Revision " + RevisionNumber + ".");
        WarnAboutMissingComponentRequirements(actor);
        Changed = true;
        return true;
    }

    private bool BuildingCommandAttach(ICharacter actor, StringStack command)
    {
        string subCommand = command.SafeRemainingArgument;
        IGameItemComponentProto component = null;
        component = !long.TryParse(subCommand, out long number)
            ? Gameworld.ItemComponentProtos.GetByName(subCommand, true)
            : Gameworld.ItemComponentProtos.Get(number);


        if (component == null)
        {
            actor.OutputHandler.Send("There is no such component prototype.");
            return false;
        }

        if (component.Status != RevisionStatus.Current)
        {
            actor.OutputHandler.Send("That component prototype is not current and approved for use.");
            return false;
        }

        if (_components.Contains(component))
        {
            actor.OutputHandler.Send("This Item already contains that component.");
            return false;
        }

        if (component.PreventManualLoad)
        {
            actor.OutputHandler.Send(
                $"This component can only be used by the engine internally, not in manual building.");
            return false;
        }

        if (TreatmentGameItemComponentProto.CompositionError(_components.Append(component)) is { } error)
        {
            actor.OutputHandler.Send(error);
            return false;
        }

        if (!GameItemComponentPrototypeExclusivity.CanAddComponent(_components, component, out var conflict))
        {
            actor.OutputHandler.Send(DescribeExclusiveComponentConflict(conflict!));
            return false;
        }

        _components.Add(component);
        actor.OutputHandler.Send(
            $"You attach the {component.Name.Proper().Colour(Telnet.Cyan)} component to Item Prototype #{Id.ToString("N0", actor)} Revision {RevisionNumber.ToString("N0", actor)}.");
        WarnAboutMissingComponentRequirements(actor);
        Changed = true;
        return true;
    }

    private static string DescribeExclusiveComponentConflict(GameItemComponentPrototypeConflict conflict)
    {
		if (conflict.Reason is not null) return conflict.Reason;
        var capability = conflict.Capability.Name;
        if (capability.Length > 1 && capability[0] == 'I' && char.IsUpper(capability[1]))
        {
            capability = capability[1..];
        }

        return
            $"The {conflict.Candidate.Name.ColourName()} component cannot be used with the {conflict.Existing.Name.ColourName()} component because both provide the exclusive {capability.SplitCamelCase().ColourName()} item capability.";
    }

    private void WarnAboutMissingComponentRequirements(ICharacter actor)
    {
        var missingRequirements = GameItemComponentPrototypeRequirements.FindMissingRequirements(_components);
        if (!missingRequirements.Any())
        {
            return;
        }

        actor.OutputHandler.Send(
            $"{"Warning:".Colour(Telnet.Yellow)} This item prototype has incomplete component composition:\n{string.Join("\n", missingRequirements.Select(x => $"\t{DescribeMissingComponentRequirement(x)}"))}");
    }

    private static string DescribeMissingComponentRequirement(
        MissingGameItemComponentPrototypeRequirement missingRequirement)
    {
        var capability =
            GameItemComponentPrototypeRequirements.DescribeComponentCapability(
                missingRequirement.Requirement.Capability);
        var reason = string.IsNullOrWhiteSpace(missingRequirement.Requirement.Reason)
            ? string.Empty
            : $" because {missingRequirement.Requirement.Reason}";
        return
            $"The {missingRequirement.RequiringComponent.Name.ColourName()} component requires another component providing the {capability.ColourName()} item capability{reason}.";
    }

    private bool BuildingCommandRegister(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.Send("You can either delete an existing variable, or set a value for one.");
            return false;
        }

        if (command.Peek().Equals("delete", StringComparison.InvariantCultureIgnoreCase))
        {
            return BuildingCommandRegisterDelete(actor, command);
        }

        string variableName = command.PopSpeech();
        ProgVariableTypes variableType = Gameworld.VariableRegister.GetType(ProgVariableTypes.Item, variableName);
        if (variableType == ProgVariableTypes.Error)
        {
            actor.Send("There is no GameItem variable called {0} - you will need to register it first.",
                variableName);
            return false;
        }

        if (!ProgVariableTypes.ValueType.CompatibleWith(variableType))
        {
            actor.Send("Only value type variables can be given default values for Game Items.");
            return false;
        }

        if (command.IsFinished)
        {
            actor.Send(
                "What value do you want to set for this variable?\nNote: To delete the variable, use {0} instead",
                "item set register delete <variable>".Colour(Telnet.Yellow));
            return false;
        }

        if (!Gameworld.VariableRegister.ValidValueType(variableType, command.SafeRemainingArgument))
        {
            actor.Send("That is not a valid value for the {0} variable type.", variableType.Describe());
            return false;
        }

        _defaultVariables[variableName.ToLowerInvariant()] = command.SafeRemainingArgument;
        Changed = true;
        actor.Send("You set the default register value {0} for this item to {1}.", variableName.Colour(Telnet.Cyan),
            command.SafeRemainingArgument.Colour(Telnet.Green));
        return true;
    }

    private bool BuildingCommandRegisterDelete(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.Send("Which default register value do you want to delete for this item?");
            return false;
        }

        string whichVariable = command.PopSpeech().ToLowerInvariant();
        if (!_defaultVariables.ContainsKey(whichVariable))
        {
            actor.Send("This item does not have a default register value of {0}.", whichVariable);
            return false;
        }

        _defaultVariables.Remove(whichVariable);
        Changed = true;
        actor.Send("You delete the default register value for {0}. It will now use the system-wide default.",
            whichVariable);
        return true;
    }

    private bool BuildingCommandMorph(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.Send(
                    $"Correct syntax is {"item set morph clear".Colour(Telnet.Yellow)} or {"item set morph <item#/unique name/none> <seconds> [<emote>]".Colour(Telnet.Yellow)}.");
            return false;
        }

        if (command.Peek().EqualTo("clear"))
        {
            Morphs = false;
            MorphEmote = "$0 $?1|morphs into $1|decays into nothing|$.";
            MorphTimeSpan = TimeSpan.Zero;
            _onMorphGameItemProto = 0;
            Changed = true;
            actor.Send("This item will no longer morph.");
            return true;
        }

        long value = 0L;
        if (command.Peek().EqualTo("none"))
        {
            command.PopSpeech();
            if (Morphs && _onMorphGameItemProto > 0 && command.IsFinished)
            {
                _onMorphGameItemProto = 0;
                Changed = true;
                actor.Send(
                    "This item will now simply disappear rather than morphing when it reaches its morph timer.");
                return false;
            }
        }
        else
        {
            var morphText = command.PopSpeech();
            var morphProto = Gameworld.ItemProtos.GetByIdOrUniqueNameOrName(morphText);
            if (morphProto is null)
            {
                actor.Send("There is no such item prototype for this item to morph into.");
                return false;
            }

            value = morphProto.Id;
        }

        if (command.IsFinished)
        {
            if (!Morphs)
            {
                actor.Send("How long should it be before this item morphs?");
                return false;
            }

            _onMorphGameItemProto = value;
            Changed = true;
            actor.Send(
                $"This item will now morph into item prototype #{_onMorphGameItemProto} ({Gameworld.ItemProtos.Get(_onMorphGameItemProto).ShortDescription.ColourObject()}) when it morphs.");
            return true;
        }

        if (!double.TryParse(command.PopSpeech(), out double seconds))
        {
            actor.Send("You must enter a number of seconds before this item morphs.");
            return false;
        }

        if (seconds <= 0)
        {
            actor.Send("The number of seconds must be positive and greater than zero.");
            return false;
        }

        Morphs = true;
        MorphTimeSpan = TimeSpan.FromSeconds(seconds);
        _onMorphGameItemProto = value;
        Changed = true;

        if (command.IsFinished)
        {
            actor.Send(
                $"This item will now morph after {MorphTimeSpan.Describe()} into {(_onMorphGameItemProto == 0 ? "nothing" : $"item prototype #{_onMorphGameItemProto} ({Gameworld.ItemProtos.Get(_onMorphGameItemProto).ShortDescription.ColourObject()})")}.");
            return true;
        }

        MorphEmote = command.RemainingArgument;
        actor.Send(
            $"This item will now morph after {MorphTimeSpan.Describe()} into {(_onMorphGameItemProto == 0 ? "nothing" : $"item prototype #{_onMorphGameItemProto} ({Gameworld.ItemProtos.Get(_onMorphGameItemProto).ShortDescription.ColourObject()})")} with the emote: {MorphEmote.Colour(Telnet.Yellow)}.");
        return true;
    }

	private bool BuildingCommandRefrigeration(ICharacter actor)
	{
		RefrigerationSensitive = !RefrigerationSensitive;
		Changed = true;
		actor.Send($"This item's morph timer is {RefrigerationSensitive.ToColouredString()} for refrigeration sensitivity.");
		return true;
	}

    #endregion

    #region IHaveTags Members

    private bool _tagsChanged;

    private bool TagsChanged
    {
        get => _tagsChanged;
        set
        {
            if (!_tagsChanged && value)
            {
                Changed = true;
            }

            _tagsChanged = value;
        }
    }

    private readonly List<ITag> _tags = new();
    public IEnumerable<ITag> Tags => _tags;

    private bool CanAddTag(ITag tag)
    {
        return Tags.All(x => !x.IsA(tag) && !tag.IsA(x));
    }

    public bool AddTag(ITag tag)
    {
        if (!CanAddTag(tag))
        {
            return false;
        }

        _tags.Add(tag);
        TagsChanged = true;
        return true;
    }

    public bool RemoveTag(ITag tag)
    {
        _tags.Remove(tag);
        TagsChanged = true;
        return true;
    }

    public bool IsA(ITag tag)
    {
        return tag != null ? Tags.Any(x => x.IsA(tag)) : true;
    }

    #endregion
}
