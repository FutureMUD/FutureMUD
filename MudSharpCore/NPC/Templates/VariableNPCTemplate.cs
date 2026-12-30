using MoreLinq;
using MudSharp.Accounts;
using MudSharp.Body;
using MudSharp.Body.Disfigurements;
using MudSharp.Body.Traits;
using MudSharp.Body.Traits.Subtypes;
using MudSharp.Character.Heritage;
using MudSharp.Character.Name;
using MudSharp.CharacterCreation;
using MudSharp.CharacterCreation.Roles;
using MudSharp.Communication.Language;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Form.Characteristics;
using MudSharp.Framework.Revision;
using MudSharp.Models;
using MudSharp.NPC.AI;
using MudSharp.RPG.Knowledge;
using MudSharp.RPG.Merits;
using MudSharp.TimeAndDate.Date;
using System.Collections;

namespace MudSharp.NPC.Templates;

public class VariableNPCTemplate : NPCTemplateBase
{
	private long? _nativeLanguageId;
	private int? _skillGroupSeed;
	private GeneratedOptionalSkillPolicy _optionalSkillGroupPolicy;
	private ChargenSkillClaims _savedSkillGroupClaims = new();

	public void ConfigureSkillGroups(int? seed, GeneratedOptionalSkillPolicy optionalPolicy)
	{
		_skillGroupSeed = seed;
		_optionalSkillGroupPolicy = optionalPolicy;
		_savedSkillGroupClaims = new();
		Changed = true;
	}

	internal void ApplySkillGroupsToGeneratedTemplate(SimpleCharacterTemplate template)
	{
		if (!_skillGroupSeed.HasValue) return;
		var claims = GeneratedSkillGroupAdapter.Apply(template, _skillGroupSeed.Value, _optionalSkillGroupPolicy, _savedSkillGroupClaims);
		if (!XNode.DeepEquals(claims.Save(), _savedSkillGroupClaims.Save())) Changed = true;
		_savedSkillGroupClaims = claims;
	}
    private readonly List<(Gender Value, int Weight)> _genderChances = new();

    private readonly Dictionary<Gender, IHeightWeightModel> _heightWeightModels =
        new();

    private readonly Dictionary<Gender, IRandomNameProfile> _nameProfiles =
        new();

    private readonly List<IAttributeDefinition> _priorityAttributeDefinitions = new();
    private readonly List<IChargenRole> _roles = new();
    private readonly List<VariableSkillTemplate> _skillTemplates = new();
    private int? _attributeTotal;
    private ICulture _culture;
    private IEthnicity _ethnicity;
    private IEntityDescriptionPattern _fdescPattern;
    private int _maximumAge;
    private int _minimumAge;
    private IRace _race;
    private IEntityDescriptionPattern _sdescPattern;
    private readonly List<(IKnowledge Knowledge, double Chance)> _knowledgeChances = new();
    private int _numberMerits = 0;
    private int _numberFlaws = 0;
    private int _numberQuirks = 0;
    private readonly List<ICharacterMerit> _validMerits = new();
    private readonly List<IAccent> _validAccents = new();

    public VariableNPCTemplate(NpcTemplate template, IFuturemud gameworld) : base(template, gameworld)
    {
        LoadFromXml(XElement.Parse(template.Definition));
    }

    public VariableNPCTemplate(IFuturemud gameworld, IAccount originator)
        : base(gameworld, originator, "Variable")
    {
        using (new FMDB())
        {
            NpcTemplate dbitem = FMDB.Context.NpcTemplates.Find(Id, RevisionNumber);
            dbitem.Definition = SaveDefinition();
            FMDB.Context.SaveChanges();
            _id = dbitem.Id;
            RevisionNumber = 0;
        }
    }

    public override INPCTemplate Clone(ICharacter builder)
    {
        return CloneWithName(builder, Name);
    }

    internal INPCTemplate CloneWithName(ICharacter builder, string name)
    {
        using (new FMDB())
        {
            NpcTemplate dbnew = new()
            {
                Id = Gameworld.NpcTemplates.NextID(),
                RevisionNumber = 0,
                Name = name,
                UniqueName = null,
                BuilderNotes = BuilderNotes,
                Type = "Variable",
                Definition = SaveDefinition()
            };
            foreach (IArtificialIntelligence item in ArtificialIntelligences)
            {
                dbnew.NpctemplatesArtificalIntelligences.Add(new NpcTemplatesArtificalIntelligences
                { Npctemplate = dbnew, AiId = item.Id });
            }

            dbnew.EditableItem = new Models.EditableItem();
            FMDB.Context.EditableItems.Add(dbnew.EditableItem);
            dbnew.EditableItem.BuilderDate = DateTime.UtcNow;
            dbnew.EditableItem.RevisionNumber = dbnew.RevisionNumber;
            dbnew.EditableItem.BuilderAccountId = builder.Account.Id;
            dbnew.EditableItem.RevisionStatus = (int)RevisionStatus.UnderDesign;
            FMDB.Context.NpcTemplates.Add(dbnew);
            FMDB.Context.SaveChanges();

            return new VariableNPCTemplate(dbnew, Gameworld);
        }
    }

    public override string NPCTemplateType => "Variable";

    public override string ReferenceDescription(IPerceiver voyeur)
    {
        return $"{Name} (#{Id.ToString("N0", voyeur)}r{RevisionNumber.ToString("N0", voyeur)})".ColourCharacter();
    }

    public override string FrameworkItemType => "VariableNPCTemplate";

    internal static INameCulture ResolveAutomaticNameCulture(ICulture culture, IEthnicity ethnicity, Gender gender)
    {
        return ethnicity?.NameCultureForGender(gender) ?? culture?.NameCultureForGender(gender);
    }

    internal static IRandomNameProfile ResolveAutomaticNameProfile(ICulture culture, IEthnicity ethnicity, Gender gender)
    {
        INameCulture nameCulture = ResolveAutomaticNameCulture(culture, ethnicity, gender);
        return nameCulture?.RandomNameProfiles
                          .Where(x => x.IsReady && x.IsCompatibleGender(gender))
                          .GetRandomElement();
    }

    private void RefreshAutomaticNameProfiles()
    {
        foreach (Gender gender in _nameProfiles.Keys.Where(x => _genderChances.All(y => y.Value != x)).ToList())
        {
            _nameProfiles.Remove(gender);
        }

        if (_culture == null)
        {
            return;
        }

        foreach ((Gender Value, int Weight) gender in _genderChances)
        {
            IRandomNameProfile profile = ResolveAutomaticNameProfile(_culture, _ethnicity, gender.Value);
            if (profile == null)
            {
                _nameProfiles.Remove(gender.Value);
                continue;
            }

            _nameProfiles[gender.Value] = profile;
        }
    }

    private void LoadFromXml(XElement root)
    {
		_nativeLanguageId = (long?)root.Element("NativeLanguage");
		_skillGroupSeed = (int?)root.Element("SkillGroupSeed");
		_optionalSkillGroupPolicy = (GeneratedOptionalSkillPolicy)((int?)root.Element("OptionalSkillGroupPolicy") ?? 0);
		_savedSkillGroupClaims = ChargenSkillClaims.Load(root.Element("SkillClaims"));
        XElement element = root.Element("GenderChances");
        foreach (XElement sub in element.Elements("GenderChance"))
        {
            _genderChances.Add((Gendering.Get(sub.Attribute("Gender").Value).Enum,
                int.Parse(sub.Attribute("Chance").Value)));
        }

        element = root.Element("NameProfiles");
        foreach (XElement sub in element.Elements("NameProfile"))
        {
            _nameProfiles.Add(Gendering.Get(sub.Attribute("Gender").Value).Enum,
                Gameworld.NameCultures.Get(long.Parse(sub.Attribute("Culture").Value))
                         .RandomNameProfiles.FirstOrDefault(x => x.Id == int.Parse(sub.Attribute("Profile").Value)));
        }

        element = root.Element("Race");
        long raceID = long.Parse(element.Value);
        _race = raceID == 0 ? null : Gameworld.Races.Get(raceID);

        element = root.Element("Culture");
        long cultureID = long.Parse(element.Value);
        _culture = cultureID == 0 ? null : Gameworld.Cultures.Get(cultureID);

        element = root.Element("Ethnicity");
        long ethnicityID = long.Parse(element.Value);
        _ethnicity = ethnicityID == 0 ? null : Gameworld.Ethnicities.Get(ethnicityID);

        element = root.Element("HeightWeightModels");
        if (element != null)
        {
            foreach (XElement item in element.Elements("HeightWeightModel"))
            {
                _heightWeightModels[Gendering.Get(item.Attribute("Gender").Value).Enum] =
                    Gameworld.HeightWeightModels.Get(long.Parse(item.Attribute("Model").Value));
            }
        }

        element = root.Element("MinimumAge");
        _minimumAge = int.Parse(element.Value);
        element = root.Element("MaximumAge");
        _maximumAge = int.Parse(element.Value);

        element = root.Element("AttributeTotal");
        int attributeTotal = int.Parse(element.Value);
        _attributeTotal = attributeTotal == 0 ? (int?)null : attributeTotal;

        element = root.Element("SDescPattern");
        long patternID = long.Parse(element.Value);
        _sdescPattern = patternID == 0 ? null : Gameworld.EntityDescriptionPatterns.Get(patternID);

        element = root.Element("FDescPattern");
        patternID = long.Parse(element.Value);
        _fdescPattern = patternID == 0 ? null : Gameworld.EntityDescriptionPatterns.Get(patternID);

        element = root.Element("PriorityAttributes");
        foreach (XElement sub in element.Elements("Attribute"))
        {
            _priorityAttributeDefinitions.Add((IAttributeDefinition)Gameworld.Traits.Get(long.Parse(sub.Value)));
        }

        element = root.Element("Skills");
        foreach (XElement sub in element.Elements("Skill"))
        {
			_skillTemplates.Add(VariableSkillTemplate.LoadFromXml(sub, id => Gameworld.Traits.Get(id)));
        }

        element = root.Element("Roles");
        if (element != null)
        {
            foreach (XElement item in element.Elements("Role"))
            {
                _roles.Add(Gameworld.Roles.Get(long.Parse(item.Value)));
            }
        }

        element = root.Element("Merits");
        if (element is not null)
        {
            _numberMerits = int.Parse(element.Attribute("nummerits").Value);
            _numberFlaws = int.Parse(element.Attribute("numflaws").Value);
            _numberQuirks = int.Parse(element.Attribute("numquirks").Value);
            foreach (XElement sub in element.Elements("Merit"))
            {
                if (Gameworld.Merits.Get(long.Parse(sub.Value)) is ICharacterMerit merit)
                {
                    _validMerits.Add(merit);
                }
            }
        }

        element = root.Element("Knowledges");
        if (element is not null)
        {
            foreach (XElement sub in element.Elements("Knowledge"))
            {
                IKnowledge knowledge = Gameworld.Knowledges.Get(long.Parse(sub.Attribute("which").Value));
                if (knowledge is null)
                {
                    continue;
                }

                _knowledgeChances.Add((knowledge, double.Parse(sub.Attribute("chance").Value)));
            }
        }

        element = root.Element("Accents");
        if (element is not null)
        {
            foreach (XElement item in element.Elements("Accent"))
            {
                _validAccents.AddNotNull(Gameworld.Accents.Get(long.Parse(item.Value)));
            }
        }
    }

    private string SaveDefinition()
    {
        return
			new XElement("Definition", new XElement("NativeLanguage", _nativeLanguageId ?? 0),
                new XElement("OnLoadProg", OnLoadProg?.Id ?? 0),
                new XElement("HealthStrategy", HealthStrategy?.Id ?? 0L),
                new XElement("DefaultCombatSetting", DefaultCombatSetting?.Id ?? 0L),
                new XElement("DeadNpcCleanup", CleanupPolicy),
                SaveTemplateLoadAdditions(),
                new XElement("GenderChances", new object[]
                {
                    from item in _genderChances
                    select
                        new XElement("GenderChance", new XAttribute("Gender", item.Value),
                            new XAttribute("Chance", item.Weight))
                }), new XElement("NameProfiles", new object[]
                {
                    from item in _nameProfiles
                    select
                        new XElement("NameProfile", new XAttribute("Gender", item.Key),
                            new XAttribute("Culture", item.Value.Culture.Id), new XAttribute("Profile", item.Value.Id))
                }), new XElement("Race", _race?.Id ?? 0),
                new XElement("Culture", _culture?.Id ?? 0),
                new XElement("Ethnicity", _ethnicity?.Id ?? 0),
                new XElement("MinimumAge", _minimumAge), new XElement("MaximumAge", _maximumAge),
                new XElement("AttributeTotal", _attributeTotal ?? 0),
                new XElement("SDescPattern", _sdescPattern?.Id ?? 0),
                new XElement("FDescPattern", _fdescPattern?.Id ?? 0),
                new XElement("HeightWeightModels", new object[]
                {
                    from hwmodel in _heightWeightModels
                    select
                        new XElement("HeightWeightModel", new XAttribute("Model", hwmodel.Value.Id),
                            new XAttribute("Gender", hwmodel.Key))
                }),
                new XElement("PriorityAttributes", new object[]
                {
                    from item in _priorityAttributeDefinitions
                    select new XElement("Attribute", item.Id)
                }),
				_skillGroupSeed.HasValue ? new XElement("SkillGroupSeed", _skillGroupSeed.Value) : null,
				new XElement("OptionalSkillGroupPolicy", (int)_optionalSkillGroupPolicy),
				_savedSkillGroupClaims.Save(),
                new XElement("Skills", new object[]
                {
                    from item in _skillTemplates
					select item.SaveToXml()
                }),
                new XElement("Roles", new object[]
                {
                    from item in _roles
                    select new XElement("Role", item.Id)
                }),
                new XElement("Knowledges",
                    from item in _knowledgeChances
                    select new XElement("Knowledge",
                        new XAttribute("which", item.Knowledge.Id),
                        new XAttribute("chance", item.Chance)
                    )
                ),
                new XElement("Merits",
                    new XAttribute("nummerits", _numberMerits),
                    new XAttribute("numflaws", _numberFlaws),
                    new XAttribute("numquirks", _numberQuirks),
                    from item in _validMerits
                    select new XElement("Merit", item.Id)
                ),
                new XElement("Accents",
                    from item in _validAccents
                    select new XElement("Accent", item.Id)
                )
                ).ToString();
    }

    public override bool CanSubmit()
    {
        return _genderChances.Any() &&
               _genderChances.All(
                   x =>
                       _heightWeightModels.Any(y => y.Key == x.Value) &&
                        _nameProfiles.Any(y => y.Key == x.Value && y.Value.IsReady)) &&
               _race != null &&
               _culture != null &&
               Gameworld.Ethnicities.Any(x => _race.SameRace(x.ParentRace)) &&
               base.CanSubmit();
    }

    public override string WhyCannotSubmit()
    {
        List<string> errors = new();

        if (_race == null)
        {
            errors.Add("You must select a race.");
        }

        if (_culture == null)
        {
            errors.Add("You must select a culture.");
        }

        if (_race is not null && _ethnicity is null && Gameworld.Ethnicities.All(x => !_race.SameRace(x.ParentRace)))
        {
            errors.Add("The selected race doesn't have any ethnicities.");
        }

        if (!_genderChances.Any())
        {
            errors.Add("You must set up at least one gender for this NPC.");
        }
        else
        {
            List<Gender> genders = _genderChances.Where(x => _heightWeightModels.All(y => y.Key != x.Value))
                                        .Select(x => x.Value).ToList();
            if (genders.Any())
            {
                errors.Add(
                    $"You are missing height/weight models for the following genders: {genders.Select(x => x.DescribeEnum()).ListToString()}");
            }

            genders = _genderChances.Where(x => _nameProfiles.All(y => y.Key != x.Value || !y.Value.IsReady))
                                    .Select(x => x.Value).ToList();
            if (genders.Any())
            {
                errors.Add(
                    $"You are missing ready name profiles for the following genders: {genders.Select(x => x.DescribeEnum()).ListToString()}");
            }
        }

        if (!base.CanSubmit())
        {
            errors.Add(base.WhyCannotSubmit());
        }

        return errors.Select(x => x.ColourIncludingReset(Telnet.Red)).ListToLines(true);
    }

    protected override ICharacterTemplate CharacterTemplate(IRoom location)
    {
        Gender rolledGender = _genderChances.GetWeightedRandom();
        (double, double) rolledHeightWeight = _heightWeightModels[rolledGender].GetRandomHeightWeight();
        int rolledAge = Constants.Random.Next(_minimumAge, _maximumAge + 1);
        List<IAttributeDefinition> attributeOrder =
            _race.Attributes.OrderBy(
                     x =>
                         _priorityAttributeDefinitions.Contains(x)
                             ? _priorityAttributeDefinitions.IndexOf(x)
                             : Dice.Roll("1d100+100"))
                 .ToList();
        List<int> statrolls = RollRandomStats(attributeOrder, _race,
            _attributeTotal ?? _race.AttributeTotalCap, _race.IndividualAttributeCap);
        List<ITrait> assignedStats = attributeOrder.Select(x => TraitFactory.LoadAttribute(x, null,
                                              statrolls[attributeOrder.IndexOf(x)]))
                                          .ToList<ITrait>();
        List<(ITraitDefinition Trait, double)> rolledSkills = _skillTemplates.Where(x => Constants.Random.NextDouble() <= x.Chance)
                                          .Select(y => (y.Trait,
											  RandomUtilities.RandomSkewNormal(y.SkillMean, y.SkillStddev,
												  y.SkillSkewness))).ToList();
        IPersonalName randomName = _nameProfiles[rolledGender].GetRandomPersonalName();
        MudDate birthday = _culture.PrimaryCalendar.GetRandomBirthday(rolledAge);
        List<ILanguage> languages = Gameworld.Languages.Where(x => rolledSkills.Any(y => y.Item1 == x.LinkedTrait)).ToList();
        List<IAccent> accents = new(languages.Count);
        foreach (ILanguage language in languages)
        {
            List<IAccent> languageAccents = _validAccents.Where(x => x.Language == language).ToList();
            if (languageAccents.Count == 0)
            {
                continue;
            }

            accents.Add(languageAccents.GetRandomElement());
        }

        IEthnicity ethnicity = _ethnicity ??
                        Gameworld.Ethnicities.Where(x => _race.SameRace(x.ParentRace)).GetRandomElement();
        List<IKnowledge> knowledges = _knowledgeChances.Where(x => x.Chance >= RandomUtilities.DoubleRandom(0.0, 1.0)).Select(x => x.Knowledge).ToList();
        List<ICharacterMerit> merits = new();
        List<ICharacterMerit> unselectedMerits = _validMerits.ToList();
        int i = 0;
        while (_numberMerits > i++)
        {
            ICharacterMerit merit = unselectedMerits.Where(x => x.MeritType == MeritType.Merit).GetRandomElement();
            if (merit is null)
            {
                break;
            }

            unselectedMerits.Remove(merit);
            merits.Add(merit);
        }

        i = 0;
        while (_numberFlaws > i++)
        {
            ICharacterMerit merit = unselectedMerits.Where(x => x.MeritType == MeritType.Flaw).GetRandomElement();
            if (merit is null)
            {
                break;
            }

            unselectedMerits.Remove(merit);
            merits.Add(merit);
        }

        i = 0;
        while (_numberQuirks > i++)
        {
            ICharacterMerit merit = unselectedMerits.GetRandomElement();
            if (merit is null)
            {
                break;
            }

            unselectedMerits.Remove(merit);
            merits.Add(merit);
        }

        SimpleCharacterTemplate template = new()
        {
            SelectedGender = rolledGender,
			SelectedNativeLanguage = Gameworld.Languages.Get(_nativeLanguageId ?? 0),
            SelectedCulture = _culture,
            SelectedRace = _race,
            SelectedEthnicity = ethnicity,
            SelectedName = randomName,
            SelectedHeight = rolledHeightWeight.Item1,
            SelectedWeight = rolledHeightWeight.Item2,
            SelectedBirthday = birthday,
            SelectedCharacteristics = new(),
            SelectedAttributes = assignedStats,
            SkillValues = rolledSkills,
            SelectedAccents = accents,
            SelectedStartingLocation = location,
            SelectedRoles = _roles,
            SelectedMerits = merits,
            SelectedKnowledges = knowledges,
            MissingBodyparts = new List<IBodypart>(), // TODO
            Handedness = _race.HandednessOptions.GetRandomElement(), // TODO
            SelectedProstheses = new List<GameItems.IGameItemProto>(),
            SelectedDisfigurements = new List<(IDisfigurementTemplate Disfigurement, IBodypart Bodypart)>(),
            Gameworld = Gameworld
        };


		template.SelectedAccents.RemoveAll(x => x is null || !x.IsAvailableInChargen(template));
		var nativeLanguage = LanguageAcquisition.ResolveNative(languages,
			x => rolledSkills.FirstOrDefault(y => y.Trait == x.LinkedTrait).Item2,
			template.SelectedNativeLanguage, ethnicity?.NativeLanguage, _culture?.NativeLanguage);
		foreach (var language in languages.Where(x => template.SelectedAccents.All(a => a.Language != x)))
		{
			var accent = LanguageAcquisition.ResolveAccent(language, nativeLanguage,
				available: language.Accents.Where(x => x.IsAvailableInChargen(template)));
			if (accent is not null) template.SelectedAccents.Add(accent);
		}

		ApplySkillGroupsToGeneratedTemplate(template);

        IEntityDescriptionPattern sdescTemplate = _sdescPattern ?? Gameworld.EntityDescriptionPatterns.Where(
                                                          x =>
                                                              x.Type == EntityDescriptionType.ShortDescription &&
                                                              x.IsValidSelection(template))
                                                      .GetWeightedRandom(x => x.RelativeWeight);


        IEntityDescriptionPattern fdescTemplate = _fdescPattern ?? Gameworld.EntityDescriptionPatterns.Where(
                                                          x =>
                                                              x.Type == EntityDescriptionType.FullDescription &&
                                                              x.IsValidSelection(template))
                                                      .GetWeightedRandom(x => x.RelativeWeight);

        template.SelectedFullDesc = fdescTemplate.Pattern;
        template.SelectedSdesc = sdescTemplate.Pattern;
        template.SelectedEntityDescriptionPatterns = new List<IEntityDescriptionPattern>
        {
            fdescTemplate,
            sdescTemplate
        };

        IEnumerable<ICharacteristicDefinition> characteristicChoices = template.SelectedRace.Characteristics(template.SelectedGender);
        foreach (KeyValuePair<ICharacteristicDefinition, ICharacteristicProfile> choice in ethnicity.CharacteristicChoices.Where(x => characteristicChoices.Contains(x.Key)))
        {
            template.SelectedCharacteristics.Add((choice.Key,
                choice.Value.GetRandomCharacteristic(template) ?? choice.Value.GetRandomCharacteristic()));
        }

        return template;
    }

    public override string Show(ICharacter actor)
    {
        StringBuilder sb = new();
		sb.AppendLine($"Native Language: {(Gameworld.Languages.Get(_nativeLanguageId ?? 0))?.Name.ColourName() ?? "Automatic"}");
        sb.AppendLine(
            $"Variable NPC #{Id.ToString("N0", actor)}r{RevisionNumber.ToString("N0", actor)} - {Name}".GetLineWithTitleInner(actor, Telnet.Cyan, Telnet.BoldWhite));
        sb.AppendLine();
        using (new FMDB())
        {
            sb.Append(new[]
            {
                string.Format("{1}: {0}",
                    FMDB.Context.Accounts.Find(BuilderAccountID).Name.Proper().Colour(Telnet.Green),
                    "Created By"),
                string.Format("{1}: {0}",
                    ReviewerAccountID.HasValue
                        ? FMDB.Context.Accounts.Find(ReviewerAccountID.Value).Name.Proper().Colour(Telnet.Green)
                        : "N/A",
                    "Reviewed By"),
                string.Format("{1}: {0}", Status.Describe().Colour(Telnet.Green),
                    "Status"),
                $"Unique Name: {(string.IsNullOrEmpty(UniqueName) ? "None".ColourCommand() : UniqueName.ColourValue())}"
            }.ArrangeStringsOntoLines(3, Math.Min(120u, (uint)actor.Account.LineFormatLength)));
        }

        sb.Append(new[]
        {
            $"Race: {(_race != null ? _race.Name.Colour(Telnet.Green) : "None".Colour(Telnet.Red))}",
            $"Ethnicity: {(_ethnicity != null ? _ethnicity.Name.Colour(Telnet.Green) : "Random".Colour(Telnet.Yellow))}",
            $"Culture: {(_culture != null ? _culture.Name.Colour(Telnet.Green) : "None".Colour(Telnet.Red))}"
        }.ArrangeStringsOntoLines(3, Math.Min(120u, (uint)actor.Account.LineFormatLength)));

        if (_roles.Any(x => x.RoleType == ChargenRoleType.Class))
        {
            sb.Append(new[]
            {
                $"Class: {_roles.First(x => x.RoleType == ChargenRoleType.Class).Name.Colour(Telnet.Green)}",
                $"Subclass: {_roles.FirstOrDefault(x => x.RoleType == ChargenRoleType.Subclass)?.Name.Colour(Telnet.Green) ?? "None".Colour(Telnet.Red)}",
                $"Health Strategy: {HealthStrategy?.Name.ColourName() ?? "Default".ColourCommand()}",
                $"Combat Setting: {DefaultCombatSetting?.Name.ColourName() ?? "Default".ColourCommand()}"
            }.ArrangeStringsOntoLines(3, Math.Min(120u, (uint)actor.Account.LineFormatLength)));
        }

        sb.AppendLine($"Sdesc Pattern: {(_sdescPattern != null ? $"{_sdescPattern.Pattern.ColourCharacter()} (#{_sdescPattern.Id.ToStringN0Colour(actor)})" : "Random".Colour(Telnet.Red))}");
        sb.AppendLine($"Fdesc Pattern: {(_fdescPattern != null ? _fdescPattern.Id.ToStringN0Colour(actor) : "Random".Colour(Telnet.Red))}");

        sb.AppendLine();
        sb.AppendLine("Builder Comment:");
        sb.AppendLine();
        sb.AppendLine(string.IsNullOrWhiteSpace(BuilderNotes)
            ? "\tNone".ColourName()
            : BuilderNotes.Wrap(actor.InnerLineFormatLength, "  "));
        sb.AppendLine();

        sb.AppendLine();
        sb.AppendLine("Gender Chances:");
        foreach ((Gender Value, int Weight) chance in _genderChances)
        {
            sb.AppendLine(
                $"\t{Gendering.Get(chance.Value).Name.Proper().ColourName()}: {((double)chance.Weight / _genderChances.Sum(y => y.Weight)).ToString("P1", actor).Colour(Telnet.Green)}");
        }

        sb.AppendLine();
        sb.AppendLine("Name Profiles:");
        foreach (KeyValuePair<Gender, IRandomNameProfile> profile in _nameProfiles)
        {
            sb.AppendLine(
                $"\t{Gendering.Get(profile.Key).Name.Proper().ColourName()}: {profile.Value.Name.Colour(Telnet.Green)} (#{profile.Value.Id.ToString("N0", actor)})");
        }

        sb.AppendLine();
        sb.AppendLine("Height/Weight Models:");
        foreach (KeyValuePair<Gender, IHeightWeightModel> model in _heightWeightModels)
        {
            sb.AppendLine(
                $"\t{Gendering.Get(model.Key).Name.Proper().ColourName()}: {model.Value.Name.Proper().ColourValue()} (#{model.Value.Id.ToString("N0", actor)})");
        }

        sb.AppendLine();
        sb.AppendLine($"Attribute Total: {(_attributeTotal.HasValue ? _attributeTotal.Value.ToString(actor).Colour(Telnet.Green) : "As Race".Colour(Telnet.Red))}");
        sb.AppendLine($"Priority Attributes: {_priorityAttributeDefinitions.Select(x => x.Name.Proper().Colour(Telnet.Green)).ListToString()}");
        sb.AppendLine($"Minimum Age: {_minimumAge.ToString(actor).Colour(Telnet.Green)}");
        sb.AppendLine($"Maximum Age: {_maximumAge.ToString(actor).Colour(Telnet.Green)}");
        sb.AppendLine();
        sb.AppendLine("Skills:");
        sb.AppendLine();
        sb.AppendLine(StringUtilities.GetTextTable(
            from skill in _skillTemplates
            select new List<string>
            {
                skill.Trait.Name.TitleCase().Colour(Telnet.Cyan),
                skill.Chance.ToString("P1", actor).Colour(Telnet.Green),
                $"{skill.SkillMean.ToString("N1", actor).Colour(Telnet.Green)} {skill.Trait.Decorator.Decorate(skill.SkillMean).ColourValue()}",
                skill.SkillStddev.ToString("N1", actor).Colour(Telnet.Green),
				skill.SkillSkewness.ToString("N2", actor).Colour(Telnet.Green),
				(skill.Chance * skill.SkillMean).ToString("N1", actor).Colour(Telnet.Green),
                $"{(skill.SkillMean - 3 * skill.SkillStddev).ToString("N1", actor).Colour(Telnet.Green)} {skill.Trait.Decorator.Decorate((skill.SkillMean - 3 * skill.SkillStddev)).ColourValue()}",
                $"{(skill.SkillMean + 3 * skill.SkillStddev).ToString("N1", actor).Colour(Telnet.Green)} {skill.Trait.Decorator.Decorate((skill.SkillMean + 3 * skill.SkillStddev)).ColourValue()}"
            },
            new List<string>
            {
                "Skill",
                "Chance",
                "Mean",
                "StdDev",
				"Skewness",
				"Weighted EV",
                "99.7% Min",
                "99.7% Max",
            },
            actor,
            Telnet.Yellow
        ));

        sb.AppendLine();
        sb.AppendLine("Permitted Accents:");
        sb.AppendLine();
        foreach (VariableSkillTemplate skill in _skillTemplates)
        {
            ILanguage language = Gameworld.Languages.FirstOrDefault(x => skill.Trait == x.LinkedTrait);
            if (language is null)
            {
                continue;
            }

            List<IAccent> accents = _validAccents.Where(x => x.Language == language).ToList();
            if (accents.Count == 0)
            {
                sb.AppendLine($"\t{language.Name.TitleCase().ColourName()} ({skill.Chance.ToStringP2Colour(actor)}) - {"Any".ColourValue()}");
                continue;
            }

            sb.AppendLine($"\t{language.Name.TitleCase().ColourName()} ({skill.Chance.ToStringP2Colour(actor)}) - {accents.Select(x => x.Name.TitleCase()).ListToColouredString()}");
        }
        sb.AppendLine();
		sb.AppendLine("Signed Languages:");
		sb.AppendLine();
		var signedLanguages = _skillTemplates
			.SelectMany(skill => Gameworld.SignedLanguages
				.Where(x => x.LinkedTrait == skill.Trait)
				.Select(language => (Language: language, skill.Chance)))
			.ToList();
		foreach (var (language, chance) in signedLanguages)
		{
			sb.AppendLine($"\t{language.Name.TitleCase().ColourName()} ({chance.ToStringP2Colour(actor)})");
		}
		if (signedLanguages.Count == 0)
		{
			sb.AppendLine($"\t{"None".Colour(Telnet.Red)}");
		}
		sb.AppendLine();

        sb.AppendLine();
        if (_roles.Any(x => x.RoleType != ChargenRoleType.Class && x.RoleType != ChargenRoleType.Subclass))
        {
            sb.AppendLine("Roles:");
            sb.AppendLine(
                _roles.Where(
                          x => x.RoleType != ChargenRoleType.Class && x.RoleType != ChargenRoleType.Subclass)
                      .Select(x => string.Format(actor, "#{0:N0}: {1}", x.Id, x.Name.TitleCase()))
                      .ArrangeStringsOntoLines(1));
            sb.AppendLine();
        }

        sb.AppendLine("Merits and Flaws:");
        sb.AppendLine();
        sb.AppendLine($"# Quirks: {_numberQuirks.ToStringN0Colour(actor)}");
        sb.AppendLine($"# Merits: {_numberMerits.ToStringN0Colour(actor)}");
        sb.AppendLine($"# Flaws: {_numberFlaws.ToStringN0Colour(actor)}");
        sb.AppendLine();
        sb.AppendLine($"Valid Merits: {_validMerits.Select(x => x.Name.Colour(x.MeritType == MeritType.Merit ? Telnet.Green : Telnet.Red)).DefaultIfEmpty("None".ColourCommand()).ListToString()}");

        sb.AppendLine();
        sb.AppendLine("Knowledges:");
        sb.AppendLine();

        foreach ((IKnowledge Knowledge, double Chance) knowledge in _knowledgeChances)
        {
            sb.AppendLine($"\t{knowledge.Knowledge.Name.ColourName()} ({knowledge.Chance.ToStringP2Colour(actor)})");
        }

        sb.AppendLine();
        sb.AppendLine($"OnLoadProg: {OnLoadProg?.MXPClickableFunctionName() ?? "None".Colour(Telnet.Red)}");
        sb.AppendLine($"Default Combat Setting: {DefaultCombatSetting?.Name.ColourName() ?? "None".Colour(Telnet.Red)}");

        sb.AppendLine("AI Routines:");
        sb.AppendLine();
        foreach (IArtificialIntelligence ai in ArtificialIntelligences)
        {
            sb.AppendLine($"AI #{ai.Id}: {ai.Name}");
        }

        sb.Append(ShowTemplateLoadAdditions(actor));

        if (!CanSubmit())
        {
            sb.AppendLine();
            sb.AppendLine("Building Errors:");
            sb.AppendLine(WhyCannotSubmit().Colour(Telnet.Red));
        }

        return sb.ToString();
    }

    public override IEditableRevisableItem CreateNewRevision(ICharacter initiator)
    {
        using (new FMDB())
        {
            NpcTemplate dbnew = new()
            {
                Id = Id,
                RevisionNumber = FMDB.Context.NpcTemplates.Where(x => x.Id == Id)
                                     .Select(x => x.RevisionNumber)
                                     .AsEnumerable()
                                     .DefaultIfEmpty(0)
                                     .Max() + 1,
                Name = Name,
                UniqueName = UniqueName,
                BuilderNotes = BuilderNotes,
                Type = "Variable",
                Definition = SaveDefinition()
            };
            foreach (IArtificialIntelligence item in ArtificialIntelligences)
            {
                dbnew.NpctemplatesArtificalIntelligences.Add(new NpcTemplatesArtificalIntelligences
                { Npctemplate = dbnew, AiId = item.Id });
            }

            dbnew.EditableItem = new Models.EditableItem();
            FMDB.Context.EditableItems.Add(dbnew.EditableItem);
            dbnew.EditableItem.BuilderDate = DateTime.UtcNow;
            dbnew.EditableItem.RevisionNumber = dbnew.RevisionNumber;
            dbnew.EditableItem.BuilderAccountId = initiator.Account.Id;
            dbnew.EditableItem.RevisionStatus = (int)RevisionStatus.UnderDesign;
            FMDB.Context.NpcTemplates.Add(dbnew);
            FMDB.Context.SaveChanges();

            return new VariableNPCTemplate(dbnew, Gameworld);
        }
    }

    public override string EditHeader()
    {
        return $"Variable NPC Template #{Id}r{RevisionNumber} \"{Name}\"";
    }

    public override void Save()
    {
        using (new FMDB())
        {
            NpcTemplate dbItem = FMDB.Context.NpcTemplates.Find(Id, RevisionNumber);
            dbItem.Definition = SaveDefinition();
            dbItem.Name = _name;
            dbItem.UniqueName = UniqueName;
            dbItem.BuilderNotes = BuilderNotes;
            FMDB.Context.NpctemplatesArtificalIntelligences.RemoveRange(dbItem.NpctemplatesArtificalIntelligences);
            foreach (IArtificialIntelligence item in ArtificialIntelligences)
            {
                dbItem.NpctemplatesArtificalIntelligences.Add(new NpcTemplatesArtificalIntelligences
                { Npctemplate = dbItem, AiId = item.Id });
            }

            if (_statusChanged)
            {
                Save(dbItem.EditableItem);
            }

            FMDB.Context.SaveChanges();
        }

        Changed = false;
    }

    #region Building Commands
    public override string HelpText => @"You can use the following options with this command:
	#3cleanup keep|archive|delete#0 - sets the policy for dead NPCs from this revision. Delete preserves identity where history exists.

	#3name <name>#0 - renames the template
	#3skillgroups <seed> <decline|fill>#0 - opts into deterministic skill groups, choosing optional-group policy
	#3skillgroups off#0 - disables skill groups without changing hand-authored skills
	#3race <race>#0 - sets the race of the NPC
	#3native <language|none>#0 - sets an optional native-language override
	#3culture <culture>#0 - sets the culture of the NPC
	#3ethnicity <ethnicity>#0 - sets the ethnicity of the NPC
	#3gender <gender> <weight>|0#0 - sets or removes the chance of selecting a particular gender
	#3randomname <which> [<gender>]#0 - sets a random name profile for this NPC
	#3hwmodel <gender> <which>#0 - sets a height/weight model for a gender for this NPC
	#3age <min> <max>#0 - sets the minimum and maximum age
	#3agerange <minCategory> <maxCategory>#0 - sets the minimum and maximum age relative to the race's age categories
	#3attrtotal <#>#0 - sets the total number of points to distribute amongst attributes
	#3attribute <attributes separated by spaces>#0 - sets priority attributes, in order, after roll
	#3sdesc <#>#0 - sets the NPC to use a particular sdesc pattern
	#3sdesc clear#0 - sets the NPC to use a random valid sdesc pattern
	#3fdesc <#>#0 - sets the NPC to use a particular fdesc pattern
	#3fdesc clear#0 - sets the NPC ot use a random valid fdesc pattern
	#3skill <which> <%> <avg> <stddev> [<skewness>]#0 - sets the distribution for a particular skill
	#3skill <which> 0%#0 - removes a skill from the list
	#3skillpackage <which>#0 - applies an NPC skill package when its weighted expected value is higher
	#3class <class>#0 - sets the class of this NPC (if using classes)
	#3subclass <subclass>#0 - sets the subclass of  this NPC (if using subclasses)
	#3role <which>#0 - toggles this NPC having a particular role
	#3knowledge <which> <% chance>#0 - sets the percentage chance of having a knowledge
	#3merit <which>#0 - toggles a merit being valid
	#3merit all#0 - adds all valid merits
	#3merit none#0 - removes all valid merits
	#3numquirks <##>#0 - sets the number of quirks (either merit or flaw) to give
	#3nummerits <##>#0 - sets the number of merits to give
	#3numflaws <##>#0 - sets the number of flaws to give
	#3onload <prog>#0 - sets a prog to be run on-load of the NPC
	#3onload none#0 - clears an onload prog
	#3ai add <which>#0 - adds an AI routine to this NPC
	#3ai remove <which>#0 - removes an AI routine from this NPC
	#3healthstrategy <which>#0 - sets an overriding health strategy
	#3healthstrategy none#0 - resets the health strategy to racial default
	#3combatsetting <which>#0 - sets the default combat setting override for this NPC
	#3combatsetting none#0 - clears the combat setting override
	#3accent <which>#0 - toggles an accent being permitted
	#3accent <language> <which>#0 - alternative way of toggling an accent
	#3accent <language> all#0 - resets to all accents valid for the specified language";

    public override bool BuildingCommand(ICharacter actor, StringStack command)
    {
        switch (command.PopForSwitch())
        {
			case "skillgroups":
				var seedText = command.PopSpeech();
				if (seedText.EqualTo("off")) { ConfigureSkillGroups(null, GeneratedOptionalSkillPolicy.Decline); actor.OutputHandler.Send("Skill groups disabled for this template."); return true; }
				if (!int.TryParse(seedText, out var seed) || !Enum.TryParse<GeneratedOptionalSkillPolicy>(command.PopSpeech(), true, out var policy) || !Enum.IsDefined(policy))
				{ actor.OutputHandler.Send("Use skillgroups <integer seed> <decline|fill>, or skillgroups off."); return false; }
				ConfigureSkillGroups(seed, policy);
				actor.OutputHandler.Send("Generated skill groups enabled with saved deterministic choices.");
				return true;
			case "native":
			case "nativelanguage":
				var text = command.SafeRemainingArgument;
				var language = Gameworld.Languages.GetByIdOrName(text);
				if (language is null && !text.EqualTo("none"))
				{
					actor.OutputHandler.Send("Specify a language or none for automatic inference.");
					return false;
				}
				_nativeLanguageId = language?.Id;
				Changed = true;
				actor.OutputHandler.Send($"Native language override: {language?.Name.ColourName() ?? "Automatic"}.");
				return true;
            case "accent":
                return BuildingCommandAccent(actor, command);
            case "gender":
                return BuildingCommandGender(actor, command);
            case "knowledge":
                return BuildingCommandKnowledge(actor, command);
            case "merit":
                return BuildingCommandMerit(actor, command);
            case "numquirks":
                return BuildingCommandNumQuirks(actor, command);
            case "nummerits":
                return BuildingCommandNumMerits(actor, command);
            case "numflaws":
                return BuildingCommandNumFlaws(actor, command);
            case "name":
                return BuildingCommandName(actor, command);
            case "nameprofile":
            case "randomname":
            case "np":
            case "rnp":
            case "rn":
                return BuildingCommandNameProfile(actor, command);
            case "race":
                return BuildingCommandRace(actor, command);
            case "culture":
                return BuildingCommandCulture(actor, command);
            case "ethnicity":
                return BuildingCommandEthnicity(actor, command);
            case "heightweight":
            case "hwmodel":
            case "hw":
            case "heightweightmodel":
                return BuildingCommandHeightWeightModel(actor, command);
            case "age":
                return BuildingCommandAge(actor, command);
            case "agecategory":
            case "agecat":
            case "agerange":
            case "range":
                return BuildingCommandAgeRange(actor, command);
            case "attributetotal":
            case "attrtotal":
                return BuildingCommandAttributeTotal(actor, command);
            case "attribute":
                return BuildingCommandAttribute(actor, command);
            case "sdesc":
                return BuildingCommandSdesc(actor, command);
            case "fdesc":
                return BuildingCommandFdesc(actor, command);
            case "skill":
            case "skills":
                return BuildingCommandSkill(actor, command);
			case "skillpackage":
			case "skillpack":
				return BuildingCommandSkillPackage(actor, command);
            case "class":
                return BuildingCommandClass(actor, command);
            case "subclass":
                return BuildingCommandSubclass(actor, command);
            case "role":
                return BuildingCommandRole(actor, command);
            default:
                return base.BuildingCommand(actor, command.GetUndo());
        }
    }

    private bool BuildingCommandAccent(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("You must either enter an accent to toggle, or a language to select an accent from.");
            return false;
        }

        string cmd1 = command.PopSpeech();
        string cmd2 = command.SafeRemainingArgument;
        IAccent accent;
        if (string.IsNullOrEmpty(cmd2))
        {
            accent = Gameworld.Accents.GetByIdOrName(cmd1);

            if (accent is null)
            {
                actor.OutputHandler.Send($"There is no accent identified by the text {cmd1.ColourCommand()}.");
                return false;
            }
        }
        else
        {
            ILanguage language = Gameworld.Languages.GetByIdOrName(cmd1);
            if (language is null)
            {
                actor.OutputHandler.Send($"There is no language identified by the text {cmd1.ColourCommand()}.");
                return false;
            }

            if (cmd2.EqualTo("all"))
            {
                _validAccents.RemoveAll(x => x.Language == language);
                Changed = true;
                actor.OutputHandler.Send($"All accents will now be permitted for the {language.Name.ColourName()} language.");
                return true;
            }

            accent = language.Accents.GetByIdOrName(cmd2);
            if (accent is null)
            {
                actor.OutputHandler.Send($"The {language.Name.ColourName()} language has no accent identified by the text {cmd2.ColourCommand()}.");
                return false;
            }
        }

        Changed = true;
        if (_validAccents.Contains(accent))
        {
            _validAccents.Remove(accent);
            actor.OutputHandler.Send($"The {accent.Name.ColourValue()} accent for the {accent.Language.Name.ColourName()} language is no longer a valid selection.");
            return true;
        }

        _validAccents.Add(accent);
        actor.OutputHandler.Send($"The {accent.Name.ColourValue()} accent is now a valid selection for the {accent.Language.Name.ColourName()} language.");
        return true;
    }

    private bool BuildingCommandGender(ICharacter actor, StringStack command)
    {
        if (!command.PopSpeech().TryParseEnum<Gender>(out Gender gender))
        {
            actor.OutputHandler.Send("That is not a valid gender.");
            return false;
        }

        if (!int.TryParse(command.PopSpeech(), out int value))
        {
            actor.OutputHandler.Send("You must enter a number weighting for this gender.");
            return false;
        }

        _genderChances.RemoveAll(x => x.Value == gender);
        Changed = true;
        if (value == 0)
        {
            actor.OutputHandler.Send(
                $"You remove the {Gendering.Get(gender).Name.Proper()} gender as an option for this NPC.");
            return true;
        }

        _genderChances.Add((gender, value));
        actor.OutputHandler.Send(
            $"You set the {Gendering.Get(gender).Name.Proper()} gender to have {value} relative chances to be selected for this NPC.");
        return true;
    }

    private bool BuildingCommandName(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What name did you want to give this Variable NPC Template?");
            return false;
        }

        _name = command.SafeRemainingArgument;
        actor.OutputHandler.Send(
            $"You change the name of this Variable NPC Template to {_name.Colour(Telnet.Cyan)}.");
        Changed = true;
        return true;
    }

    internal override bool TryNormaliseNameForBulkRename(string proposedName, out string normalisedName,
        out string error)
    {
        normalisedName = proposedName.Trim();
        if (string.IsNullOrWhiteSpace(normalisedName))
        {
            error = "NPC template names cannot be blank.";
            return false;
        }

        if (normalisedName.All(char.IsDigit))
        {
            error = "NPC template names cannot be entirely numeric, because numeric input is reserved for IDs.";
            return false;
        }

        error = string.Empty;
        return true;
    }

    private bool BuildingCommandNameProfile(ICharacter actor, StringStack command)
    {
        if (_culture == null)
        {
            actor.OutputHandler.Send("You must first select a culture for this NPC.");
            return false;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                $"Which Random Name Profile do you wish to set for this NPC? See {"randomname list".FluentTagMXP("send", "href='randomname list'")} for a list of possible values.");
            return false;
        }

        string profileText = command.PopSpeech();
        IEnumerable<IRandomNameProfile> ncs = (_ethnicity?.NameCultures.FallbackIfEmpty(_culture.NameCultures) ?? _culture.NameCultures).SelectMany(x => x.RandomNameProfiles).Distinct();
        IRandomNameProfile profile = ncs.GetByIdOrName(profileText);
        if (profile == null)
        {
            actor.OutputHandler.Send("There is no such Random Name Profile.");
            return false;
        }

        Gender gender = profile.Gender;
        if (!command.IsFinished)
        {
            if (!command.SafeRemainingArgument.TryParseEnum<Gender>(out gender))
            {
                actor.OutputHandler.Send(
                    $"The text {command.SafeRemainingArgument.ColourCommand()} is not a valid gender.");
                return false;
            }
        }

        INameCulture nc = ResolveAutomaticNameCulture(_culture, _ethnicity, gender);
        if (nc != profile.Culture)
        {
            actor.OutputHandler.Send(
                $"The Name Profile {profile.Name.ColourName()} is designed for the Name Culture {profile.Culture.Name.ColourName()}, whereas it needs to match {nc.Name.ColourName()}.");
            return false;
        }

        if (_genderChances.All(x => !profile.IsCompatibleGender(x.Value)))
        {
            actor.OutputHandler.Send(
                $"You must first add a chance for the {Gendering.Get(profile.Gender).Name.Proper()} gender before you can use a Random Name Profile of this gender.");
            return false;
        }

        _nameProfiles[gender] = profile;
        actor.OutputHandler.Send(
            $"You set this NPC to use the {profile.Name.Proper().Colour(Telnet.Cyan)} profile for the {Gendering.Get(gender).Name.Proper()} gender.");
        Changed = true;
        return true;
    }

    private bool BuildingCommandRace(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which race do you wish to set for this NPC?");
            return false;
        }

        IRace race = actor.Gameworld.Races.GetByIdOrName(command.SafeRemainingArgument);
        if (race == null)
        {
            actor.OutputHandler.Send("There is no such race.");
            return false;
        }

        if (race == _race)
        {
            actor.OutputHandler.Send($"This NPC is already of the {_race.Name.Proper().Colour(Telnet.Cyan)} race.");
            return false;
        }

        _race = race;
        _ethnicity = null;
        _genderChances.Clear();
        foreach (Gender gender in _race.AllowedGenders)
        {
            switch (gender)
            {
                case Form.Shape.Gender.Neuter:
                case Form.Shape.Gender.Male:
                case Form.Shape.Gender.Female:
                    _genderChances.Add((gender, 100));
                    break;
                case Form.Shape.Gender.NonBinary:
                    _genderChances.Add((gender, 2));
                    break;
            }
        }

        _minimumAge = _race.MinimumAgeForCategory(AgeCategory.YoungAdult);
        _maximumAge = _race.MinimumAgeForCategory(AgeCategory.Venerable);
        _heightWeightModels.Clear();
        foreach (Gender gender in _genderChances.Select(x => x.Value))
        {
            IHeightWeightModel hwModel = race.DefaultHeightWeightModel(gender);
            if (hwModel is not null)
            {
                _heightWeightModels[gender] = hwModel;
            }
        }

        RefreshAutomaticNameProfiles();

        _priorityAttributeDefinitions.RemoveAll(x => !_race.Attributes.Contains(x));
		var packageChanges = 0;
		foreach (var package in _race.DefaultSkillPackages)
		{
			packageChanges += ApplySkillPackage(package).Changed;
		}
        Changed = true;
		actor.Send("You set the race of this NPC to {0}; its race defaults added or upgraded {1} skill definition{2}.",
			_race.Name.Proper().Colour(Telnet.Cyan), packageChanges.ToString("N0", actor).ColourValue(),
			packageChanges == 1 ? "" : "s");
        return true;
    }

    private bool BuildingCommandCulture(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which culture do you wish to set for this NPC?");
            return false;
        }

        ICulture culture = Gameworld.Cultures.GetByIdOrName(command.SafeRemainingArgument);
        if (culture == null)
        {
            actor.OutputHandler.Send("There is no such culture.");
            return false;
        }

        if (_culture == culture)
        {
            actor.OutputHandler.Send(
                $"This NPC is already of the {_culture.Name.Proper().Colour(Telnet.Cyan)} culture.");
            return false;
        }

        _culture = culture;
        RefreshAutomaticNameProfiles();

        Changed = true;
        actor.OutputHandler.Send($"You set the culture of this NPC to {_culture.Name.Proper().Colour(Telnet.Cyan)}.");
        return true;
    }

    private bool BuildingCommandEthnicity(ICharacter actor, StringStack command)
    {
        if (_race == null)
        {
            actor.OutputHandler.Send("You must first select a race for this NPC.");
            return false;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which ethnicity do you wish to set for this NPC?");
            return false;
        }

        IEthnicity ethnicity = Gameworld.Ethnicities.GetByIdOrName(command.SafeRemainingArgument);
        if (ethnicity == null)
        {
            actor.OutputHandler.Send("There is no such ethnicity.");
            return false;
        }

        if (_ethnicity == ethnicity)
        {
            actor.OutputHandler.Send(
                $"This NPC is already of the {_ethnicity.Name.Proper().Colour(Telnet.Cyan)} ethnicity.");
            return false;
        }

        if (!_race.SameRace(ethnicity.ParentRace))
        {
            actor.OutputHandler.Send($"The {ethnicity.Name.ColourName()} ethnicity is not valid for the {_race.Name.ColourName()} race.");
            return false;
        }

        _ethnicity = ethnicity;
        RefreshAutomaticNameProfiles();
        Changed = true;
        actor.OutputHandler.Send(
            $"You set the ethnicity of this NPC to {_ethnicity.Name.Proper().Colour(Telnet.Cyan)}.");
        return true;
    }

    private bool BuildingCommandHeightWeightModel(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.Send("Which gender do you wish to set a height-weight model for?");
            return false;
        }

        if (!command.PopSpeech().TryParseEnum<Gender>(out Gender gender))
        {
            actor.OutputHandler.Send("That is not a valid gender.");
            return false;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which Height-Weight Model do you wish to set for this NPC? See SHOW HWMODELS.");
            return false;
        }

        IHeightWeightModel hwmodel = Gameworld.HeightWeightModels.GetByIdOrName(command.SafeRemainingArgument);
        if (hwmodel == null)
        {
            actor.OutputHandler.Send("There is no such Height-Weight Model. See SHOW HWMODELS.");
            return false;
        }

        _heightWeightModels[gender] = hwmodel;
        Changed = true;
        actor.OutputHandler.Send(
            $"This NPC will now use the {hwmodel.Name.ColourName()} Height-Weight Model for the {Gendering.Get(gender).Name.ColourValue()} gender.");
        return true;
    }

    private bool BuildingCommandAge(ICharacter actor, StringStack command)
    {
        if (!int.TryParse(command.PopSpeech(), out int minAge))
        {
            actor.OutputHandler.Send("You must enter a minimum age for this NPC.");
            return false;
        }

        if (!int.TryParse(command.PopSpeech(), out int maxAge))
        {
            actor.OutputHandler.Send("You must enter a maximum age for this NPC.");
            return false;
        }

        if (minAge > maxAge)
        {
            int oldMin = minAge;
            minAge = maxAge;
            maxAge = oldMin;
        }

        _minimumAge = minAge;
        _maximumAge = maxAge;
        Changed = true;
        actor.OutputHandler.Send($"This NPC will now be between {_minimumAge} and {_maximumAge} years old.");
        return true;
    }

    private bool BuildingCommandAgeRange(ICharacter actor, StringStack command)
    {
        if (_race == null)
        {
            actor.OutputHandler.Send("You must first give this NPC a race.");
            return false;
        }

        if (!command.PopSpeech().TryParseEnum<AgeCategory>(out AgeCategory minAgeCat))
        {
            actor.OutputHandler.Send(
                $"You must enter a valid minimum age category from the following list of values: {Enum.GetValues<AgeCategory>().Select(x => x.DescribeEnum().ColourValue()).ListToString()}");
            return false;
        }

        if (!command.SafeRemainingArgument.TryParseEnum<AgeCategory>(out AgeCategory maxAgeCat))
        {
            actor.OutputHandler.Send(
                $"You must enter a valid maximum age category from the following list of values: {Enum.GetValues<AgeCategory>().Select(x => x.DescribeEnum().ColourValue()).ListToString()}");
            return false;
        }

        int minAge = _race.MinimumAgeForCategory(minAgeCat);
        int maxAge = maxAgeCat == AgeCategory.Venerable
            ? (int)(_race.MinimumAgeForCategory(maxAgeCat) * 1.2)
            : _race.MinimumAgeForCategory(maxAgeCat + 1) - 1;

        if (minAge > maxAge)
        {
            (minAge, maxAge) = (maxAge, minAge);
        }

        _minimumAge = minAge;
        _maximumAge = maxAge;
        Changed = true;
        actor.OutputHandler.Send($"This NPC will now be between {_minimumAge} and {_maximumAge} years old.");
        return true;
    }

    private bool BuildingCommandAttributeTotal(ICharacter actor, StringStack command)
    {
        if (!int.TryParse(command.PopSpeech(), out int total))
        {
            actor.OutputHandler.Send(
                "You must either enter a number to be the attribute total for this NPC, or 0 to clear it and use the race's default.");
            return false;
        }

        if (total == 0)
        {
            _attributeTotal = null;
            actor.OutputHandler.Send("This NPC will now use its race's default value for attribute total.");
        }
        else
        {
            _attributeTotal = total;
            actor.Send("This NPC will now have attributes totalling {0}.", total);
        }

        Changed = true;
        return true;
    }

    private bool BuildingCommandAttribute(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which attributes did you wish to make priority attributes for this NPC?");
            return false;
        }

        if (_race == null)
        {
            actor.OutputHandler.Send("You must first select a race for this NPC.");
            return false;
        }

        List<IAttributeDefinition> attributes =
            command.SafeRemainingArgument.Split(' ')
                   .Select(
                       x =>
                           _race.Attributes.FirstOrDefault(
                               y => y.Alias.Equals(x, StringComparison.InvariantCultureIgnoreCase))).ToList();

        if (attributes.Any(x => x == null))
        {
            actor.OutputHandler.Send(
                "You may only enter valid attributes. Enter the aliases of the attributes separated by spaces.");
            return false;
        }

        _priorityAttributeDefinitions.Clear();
        _priorityAttributeDefinitions.AddRange(attributes);
        actor.OutputHandler.Send(
            $"This NPC will now prioritise, in order, {_priorityAttributeDefinitions.Select(x => x.Name.Proper()).ListToString()}; thereafter, the order is random.");
        Changed = true;
        return true;
    }

    private bool BuildingCommandSdesc(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which short description pattern did you wish to give this NPC?");
            return false;
        }

        if (command.Peek().Equals("clear", StringComparison.InvariantCultureIgnoreCase))
        {
            _sdescPattern = null;
            Changed = true;
            actor.OutputHandler.Send(
                "You clear the short description pattern for this NPC. It will now use a random one.");
            return true;
        }

        if (!long.TryParse(command.PopSpeech(), out long value))
        {
            actor.OutputHandler.Send("You must enter the ID of a description pattern you'd like to use.");
            return false;
        }

        IEntityDescriptionPattern pattern = Gameworld.EntityDescriptionPatterns.Get(value);
        if (pattern == null)
        {
            actor.OutputHandler.Send("There is no such description pattern.");
            return false;
        }

        if (pattern.Type != EntityDescriptionType.ShortDescription)
        {
            actor.OutputHandler.Send("That description pattern is not for short descriptions.");
            return false;
        }

        _sdescPattern = pattern;
        actor.OutputHandler.Send("This NPC will now use the specified short description pattern.");
        Changed = true;
        return true;
    }

    private bool BuildingCommandFdesc(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which full description pattern did you wish to give this NPC?");
            return false;
        }

        if (command.Peek().Equals("clear", StringComparison.InvariantCultureIgnoreCase))
        {
            _fdescPattern = null;
            Changed = true;
            actor.OutputHandler.Send(
                "You clear the full description pattern for this NPC. It will now use a random one.");
            return true;
        }

        if (!long.TryParse(command.PopSpeech(), out long value))
        {
            actor.OutputHandler.Send("You must enter the ID of a description pattern you'd like to use.");
            return false;
        }

        IEntityDescriptionPattern pattern = Gameworld.EntityDescriptionPatterns.Get(value);
        if (pattern == null)
        {
            actor.OutputHandler.Send("There is no such description pattern.");
            return false;
        }

        if (pattern.Type != EntityDescriptionType.FullDescription)
        {
            actor.OutputHandler.Send("That description pattern is not for full descriptions.");
            return false;
        }

        _fdescPattern = pattern;
        actor.OutputHandler.Send("This NPC will now use the specified full description pattern.");
        Changed = true;
        return true;
    }

    private bool BuildingCommandSkill(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "You must enter the name of the skill, the percentage chance for it to be selected, the mean value and a standard deviation.");
            return false;
        }

        string skillText = command.PopSpeech();
        ITraitDefinition skill =
            Gameworld.Traits.Where(x => x.TraitType == TraitType.Skill)
                     .FirstOrDefault(x => x.Name.Equals(skillText, StringComparison.InvariantCultureIgnoreCase));
        if (skill == null)
        {
            actor.OutputHandler.Send("There is no such skill.");
            return false;
        }

        if (!command.PopSpeech().TryParsePercentage(actor.Account.Culture, out double chance) ||
	        !double.IsFinite(chance) || chance < 0.0 || chance > 1.0)
        {
            actor.OutputHandler.Send("You must specify a percentage between 0% and 100%.");
            return false;
        }

        if (chance <= 0 && _skillTemplates.Any(x => x.Trait == skill))
        {
            _skillTemplates.RemoveAll(x => x.Trait == skill);
            Changed = true;
            actor.Send("You remove the {0} skill from this NPC.", skill.Name);
            return true;
        }

        if (!double.TryParse(command.PopSpeech(), actor, out double mean) ||
	        !double.IsFinite(mean) || mean < 0.0)
        {
            actor.OutputHandler.Send("You must enter a non-negative mean (average) value for this skill.");
            return false;
        }

		if (!double.TryParse(command.PopSpeech(), actor, out double stddev) ||
		    !double.IsFinite(stddev) || stddev < 0.0)
        {
            actor.OutputHandler.Send(
                $"You must enter a standard deviation value for this skill. Based on your average, a suggested value for standard deviation is {(mean * 0.05).ToString("N2", actor).ColourValue()}.");
            return false;
        }

		double skewness = 0.0;
		if (!command.IsFinished &&
			(!double.TryParse(command.PopSpeech(), actor, out skewness) ||
			 !double.IsFinite(skewness) ||
			 Math.Abs(skewness) > NPCSkillPackage.MaximumAbsoluteSkewness))
		{
			actor.OutputHandler.Send("Skewness must be between -0.99 and 0.99.");
			return false;
		}

        _skillTemplates.RemoveAll(x => x.Trait == skill);
        _skillTemplates.Add(new VariableSkillTemplate
        {
            Trait = skill,
            Chance = chance,
            SkillMean = mean,
            SkillStddev = stddev,
			SkillSkewness = skewness
        });

        actor.OutputHandler.Send(
            string.Format(actor,
				"You set the {0} skill to have a {1:P2} chance, mean {2:N2}, standard deviation {3:N2} and skewness {4:N2}.",
				skill.Name.Proper().Colour(Telnet.Cyan), chance, mean, stddev, skewness
            ));
        Changed = true;
        return true;
    }

	private bool BuildingCommandSkillPackage(ICharacter actor, StringStack command)
	{
		if (command.IsFinished)
		{
			actor.OutputHandler.Send("Which NPC skill package do you want to apply?");
			return false;
		}

		var package = Gameworld.NpcSkillPackages.GetByIdOrName(command.SafeRemainingArgument);
		if (package is null)
		{
			actor.OutputHandler.Send("There is no such NPC skill package.");
			return false;
		}

		var result = ApplySkillPackage(package);
		actor.OutputHandler.Send($"Applying {package.Name.ColourName()} applied {result.Added.ToString("N0", actor).ColourValue()}, upgraded {result.Raised.ToString("N0", actor).ColourValue()}, skipped {result.Skipped.ToString("N0", actor).ColourValue()} and failed {result.FailedChance.ToString("N0", actor).ColourValue()} chance rolls.");
		return result.Changed > 0;
	}

	public override NPCSkillPackageApplicationResult ApplySkillPackage(INPCSkillPackage package)
	{
		var result = ApplySkillPackageToTemplates(_skillTemplates, package);
		if (result.Changed > 0)
		{
			Changed = true;
		}

		return result;
	}

	internal static NPCSkillPackageApplicationResult ApplySkillPackageToTemplates(
		List<VariableSkillTemplate> skillTemplates,
		INPCSkillPackage package)
	{
		var added = 0;
		var upgraded = 0;
		var skipped = 0;
		foreach (var entry in package.Skills)
		{
			var existing = skillTemplates.FirstOrDefault(x => x.Trait == entry.Skill);
			if (existing is not null && existing.Chance * existing.SkillMean >= entry.WeightedExpectedValue)
			{
				skipped++;
				continue;
			}

			skillTemplates.RemoveAll(x => x.Trait == entry.Skill);
			skillTemplates.Add(new VariableSkillTemplate
			{
				Trait = entry.Skill,
				Chance = entry.Chance,
				SkillMean = entry.Mean,
				SkillStddev = entry.StandardDeviation,
				SkillSkewness = entry.Skewness
			});
			if (existing is null)
			{
				added++;
			}
			else
			{
				upgraded++;
			}
		}

		return new NPCSkillPackageApplicationResult(added, upgraded, 0, skipped, 0);
	}

    private bool BuildingCommandClass(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.Send("Which class do you want this NPC to have?");
            return false;
        }

        IChargenRole selectedClass = long.TryParse(command.PopSpeech(), out long value)
            ? actor.Gameworld.Roles.Where(x => x.RoleType == ChargenRoleType.Class)
                   .FirstOrDefault(x => x.Id == value)
            : actor.Gameworld.Roles.Where(x => x.RoleType == ChargenRoleType.Class)
                   .FirstOrDefault(x => x.Name.Equals(command.Last, StringComparison.InvariantCultureIgnoreCase));
        if (selectedClass == null)
        {
            actor.Send("There is no such class.");
            return false;
        }

        _roles.RemoveAll(x => x.RoleType == ChargenRoleType.Class);
        _roles.Add(selectedClass);
        actor.Send("This NPC is now of class {0}.", selectedClass.Name.TitleCase().Colour(Telnet.Green));
        Changed = true;
        return true;
    }

    private bool BuildingCommandSubclass(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.Send("Which subclass do you want this NPC to have?");
            return false;
        }

        IChargenRole selectedClass = long.TryParse(command.PopSpeech(), out long value)
            ? actor.Gameworld.Roles.Where(x => x.RoleType == ChargenRoleType.Subclass)
                   .FirstOrDefault(x => x.Id == value)
            : actor.Gameworld.Roles.Where(x => x.RoleType == ChargenRoleType.Subclass)
                   .FirstOrDefault(x => x.Name.Equals(command.Last, StringComparison.InvariantCultureIgnoreCase));
        if (selectedClass == null)
        {
            actor.Send("There is no such subclass.");
            return false;
        }

        _roles.RemoveAll(x => x.RoleType == ChargenRoleType.Subclass);
        _roles.Add(selectedClass);
        actor.Send("This NPC is now of subclass {0}.", selectedClass.Name.TitleCase().Colour(Telnet.Green));
        Changed = true;
        return true;
    }

    private bool BuildingCommandRole(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.Send("Which role do you want to toggle for this NPC?");
            return false;
        }

        IChargenRole selectedRole = long.TryParse(command.PopSpeech(), out long value)
            ? actor.Gameworld.Roles.Where(
                       x => x.RoleType != ChargenRoleType.Class && x.RoleType != ChargenRoleType.Subclass)
                   .FirstOrDefault(x => x.Id == value)
            : actor.Gameworld.Roles.Where(
                       x => x.RoleType != ChargenRoleType.Class && x.RoleType != ChargenRoleType.Subclass)
                   .FirstOrDefault(x => x.Name.Equals(command.Last, StringComparison.InvariantCultureIgnoreCase));
        if (selectedRole == null)
        {
            actor.Send("There is no such role.");
            return false;
        }

        if (_roles.Contains(selectedRole))
        {
            _roles.Remove(selectedRole);
            actor.Send("You remove the role {0} from this NPC.", selectedRole.Name.TitleCase().Colour(Telnet.Green));
        }
        else
        {
            _roles.Add(selectedRole);
            actor.Send("You add the role {0} to this NPC.", selectedRole.Name.TitleCase().Colour(Telnet.Green));
        }

        Changed = true;
        return true;
    }


    private bool BuildingCommandNumFlaws(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("How many flaws should this Variable NPC roll?");
            return false;
        }

        if (!int.TryParse(command.SafeRemainingArgument, out int value) || value < 0)
        {
            actor.OutputHandler.Send($"The text {command.SafeRemainingArgument.ColourCommand()} is not a valid number zero or greater.");
            return false;
        }

        _numberFlaws = value;
        Changed = true;
        actor.OutputHandler.Send($"This variable NPC will now have {value.ToStringN0Colour(actor)} {"flaw".Pluralise(value != 1)} rolled.");
        return true;
    }

    private bool BuildingCommandNumMerits(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("How many merits should this Variable NPC roll?");
            return false;
        }

        if (!int.TryParse(command.SafeRemainingArgument, out int value) || value < 0)
        {
            actor.OutputHandler.Send($"The text {command.SafeRemainingArgument.ColourCommand()} is not a valid number zero or greater.");
            return false;
        }

        _numberMerits = value;
        Changed = true;
        actor.OutputHandler.Send($"This variable NPC will now have {value.ToStringN0Colour(actor)} {"merit".Pluralise(value != 1)} rolled.");
        return true;
    }

    private bool BuildingCommandNumQuirks(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("How many quirks should this Variable NPC roll?");
            return false;
        }

        if (!int.TryParse(command.SafeRemainingArgument, out int value) || value < 0)
        {
            actor.OutputHandler.Send($"The text {command.SafeRemainingArgument.ColourCommand()} is not a valid number zero or greater.");
            return false;
        }

        _numberQuirks = value;
        Changed = true;
        actor.OutputHandler.Send($"This variable NPC will now have {value.ToStringN0Colour(actor)} {"quirk".Pluralise(value != 1)} rolled.");
        return true;
    }

    private bool BuildingCommandMerit(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send($"Which merit do you want to toggle as being a part of the valid mixture for this NPC?");
            return false;
        }

        if (command.SafeRemainingArgument.EqualTo("all"))
        {
            _validMerits.Clear();
            _validMerits.AddRange(Gameworld.Merits.OfType<ICharacterMerit>());
            Changed = true;
            actor.OutputHandler.Send($"This NPC could now get any merit in the game.");
            return true;
        }

        if (command.SafeRemainingArgument.EqualTo("none"))
        {
            _validMerits.Clear();
            Changed = true;
            actor.OutputHandler.Send($"This NPC no longer has any valid merits.");
            return true;
        }

        ICharacterMerit merit = Gameworld.Merits.OfType<ICharacterMerit>().GetByIdOrName(command.SafeRemainingArgument);
        if (merit is null)
        {
            actor.OutputHandler.Send($"There is no character merit identified by the text {command.SafeRemainingArgument.ColourCommand()}.");
            return false;
        }

        Changed = true;
        if (_validMerits.Remove(merit))
        {
            actor.OutputHandler.Send($"The merit {merit.Name.ColourValue()} is no longer a valid choice for this NPC.");
            return true;
        }

        _validMerits.Add(merit);
        actor.OutputHandler.Send($"The merit {merit.Name.ColourValue()} is now a valid choice for this NPC.");
        return true;
    }

    private bool BuildingCommandKnowledge(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which knowledge would you like to edit for this NPC Template?");
            return false;
        }

        IKnowledge knowledge = Gameworld.Knowledges.GetByIdOrName(command.PopSpeech());
        if (knowledge is null)
        {
            actor.OutputHandler.Send($"There is no knowledge identified by the text {command.Last.ColourCommand()}.");
            return false;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What should be the percentage chance of this NPC having that knowledge?");
            return false;
        }

        if (!command.SafeRemainingArgument.TryParsePercentage(actor.Account.Culture, out double value))
        {
            actor.OutputHandler.Send($"The text {command.SafeRemainingArgument.ColourCommand()} is not a valid percentage.");
            return false;
        }

        _knowledgeChances.RemoveAll(x => x.Knowledge == knowledge);
        Changed = true;
        if (value <= 0.0)
        {
            actor.OutputHandler.Send($"This NPC no longer has any chance to have the {knowledge.Name.ColourValue()} knowledge.");
            return true;
        }

        _knowledgeChances.Add((knowledge, value));
        actor.OutputHandler.Send($"This NPC has a {value.ToStringP2Colour(actor)} chance to have the {knowledge.Name.ColourValue()} knowledge.");
        return true;
    }

    #endregion
}
