using Microsoft.EntityFrameworkCore;
using MudSharp.Body.Needs;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Effects.Concrete;
using MudSharp.Framework.Save;
using MudSharp.Models;
using MudSharp.NPC.AI.Groups.GroupTypes;

namespace MudSharp.NPC.AI.Groups;

public class GroupAI : LateInitialisingItem, IGroupAI
{
	/// <summary>
	/// Older data could place the same physical NPC in more than one live group. Keep the
	/// lowest-ID group and mark later groups changed so the canonical membership is saved.
	/// </summary>
	public static int ReconcileLegacyDuplicateMemberships(IEnumerable<IGroupAI> groups)
	{
		Dictionary<ICharacter, IGroupAI> claims = new(CharacterPhysicalInstanceEqualityComparer.Instance);
		int reconciled = 0;
		foreach (IGroupAI group in groups.OrderBy(x => x.Id))
		{
			foreach (ICharacter member in group.GroupMembers.ToList())
			{
				if (claims.ContainsKey(member))
				{
					group.RemoveFromGroup(member);
					reconciled++;
					continue;
				}

				claims[member] = group;
			}
		}

		return reconciled;
	}

    public GroupAI(GroupAi ai, IFuturemud gameworld)
    {
        Gameworld = gameworld;
        _id = ai.Id;
        IdInitialised = true;
        _name = ai.Name;
        XElement root = XElement.Parse(ai.Definition);
        _currentAction = (GroupAction)int.Parse(root.Element("Action").Value);
        _alertness = (GroupAlertness)int.Parse(root.Element("Alertness").Value);
        foreach (var reference in LoadMemberReferences(root.Element("Members")))
        {
            _groupMemberReferences.Add(reference);
        }

        Template = Gameworld.GroupAITemplates.Get(ai.GroupAiTemplateId);
        _data = Template.GroupAIType.LoadData(XElement.Parse(ai.Data), Gameworld);
        Gameworld.HeartbeatManager.FuzzyTenSecondHeartbeat += TenSecondTick;
        Gameworld.HeartbeatManager.FuzzyMinuteHeartbeat += MinuteTick;
    }

    public GroupAI(IGroupAITemplate template, string name)
    {
        Gameworld = template.Gameworld;
        Template = template;
        _name = name;
        _currentAction = GroupAction.Graze;
        _alertness = GroupAlertness.NotAlert;
        Data = Template.GroupAIType.GetInitialData(Gameworld);
        Gameworld.Add(this);
        Gameworld.SaveManager.AddInitialisation(this);
        Gameworld.HeartbeatManager.FuzzyTenSecondHeartbeat += TenSecondTick;
        Gameworld.HeartbeatManager.FuzzyMinuteHeartbeat += MinuteTick;
    }

    private XElement SaveToXml()
    {
		InitialiseGroupMembers();
        return new XElement("Group",
            new XElement("Action", (int)CurrentAction),
            new XElement("Alertness", (int)Alertness),
            new XElement("Members",
                from ch in _groupMembers
                select SaveMemberReference(ch, _groupRoles.GetValueOrDefault(ch,GroupRole.Adult))
            )
        );
    }

    private static IEnumerable<GroupMemberReference> LoadMemberReferences(XElement membersRoot)
    {
        if (membersRoot is null)
        {
            yield break;
        }

        foreach (var element in membersRoot.Elements())
        {
            if (element.Name.LocalName.EqualTo("Member"))
            {
                var characterText = element.Attribute("character")?.Value ?? element.Attribute("id")?.Value;
                if (!long.TryParse(characterText, out var characterId))
                {
                    continue;
                }

                var instanceId = long.TryParse(element.Attribute("instance")?.Value, out var parsedInstanceId)
                    ? parsedInstanceId
                    : (long?)null;
                GroupRole? role = Enum.TryParse(element.Attribute("role")?.Value, true, out GroupRole parsedRole)
                    ? parsedRole
                    : null;
                yield return new GroupMemberReference(characterId, instanceId, role);
                continue;
            }

            if (long.TryParse(element.Value, out var legacyId))
            {
                yield return new GroupMemberReference(legacyId, null, null);
            }
        }
    }

    private static XElement SaveMemberReference(ICharacter character, GroupRole role)
    {
        var element = new XElement("Member",
            new XAttribute("character", CharacterInstanceIdentityComparer.IdentityId(character)),
            new XAttribute("role", role));
        var instanceId = CharacterInstanceIdentityComparer.InstanceId(character);
        if (instanceId is not null)
        {
            element.Add(new XAttribute("instance", instanceId.Value));
        }

        return element;
    }

    public override void Save()
    {
        GroupAi dbitem = FMDB.Context.GroupAis.Find(Id);
        dbitem.Name = Name;
        var definition = SaveToXml();
        if (_unconfirmedRecruit is { } id && !definition.Element("Members").Elements("Member")
                .Any(member => (long?)member.Attribute("character") == id))
        {
            // If the database was unavailable during commit confirmation, a subsequent tick
            // must not discard a durable recruit that has not been published in this process.
            var persisted = FMDB.Context.GroupAis.AsNoTracking().Where(x => x.Id == Id).Select(x => x.Definition).Single();
            var stored = XElement.Parse(persisted).Element("Members")?.Elements("Member")
                .FirstOrDefault(member => (long?)member.Attribute("character") == id);
            if (stored is not null) definition.Element("Members").Add(new XElement(stored));
        }
        dbitem.Definition = definition.ToString();
        dbitem.Data = Data.SaveToXml().ToString();
        Changed = false;
    }

    public override object DatabaseInsert()
    {
        GroupAi dbitem = new();
        FMDB.Context.GroupAis.Add(dbitem);

        dbitem.Name = Name;
        dbitem.Definition = SaveToXml().ToString();
        dbitem.Data = Data.SaveToXml().ToString();
        dbitem.GroupAiTemplateId = Template.Id;

        return dbitem;
    }

    public override void SetIDFromDatabase(object dbitem)
    {
        _id = ((GroupAi)dbitem).Id;
    }

    public sealed override string FrameworkItemType => "GroupAI";

    public void TenSecondTick()
    {
		TickAvailableMembers(GroupAIType.HandleTenSecondTick);
    }

    public void MinuteTick()
    {
		TickAvailableMembers(GroupAIType.HandleMinuteTick);
    }

	private List<ICharacter> _tickMembers;
	private Dictionary<ICharacter,GroupRole> _tickRoles;

	private void TickAvailableMembers(Action<IGroupAI> behaviour)
	{
		InitialiseGroupMembers();
		if (Alertness >= GroupAlertness.Agitated || !_groupMembers.Any(x => x.EffectsOfType<PerformanceClaimEffect>().Any()))
		{
			PeriodicAiDecision.Group(Gameworld, this, behaviour);
			return;
		}

		// Group behaviours can move several members directly. Give the tick a temporary
		// roster, including temporary leadership, without altering saved membership.
		var available = _groupMembers.Where(x => !x.EffectsOfType<PerformanceClaimEffect>().Any()).ToList();
		if (available.Count == 0) return;
		var roles = available.ToDictionary(x => x,RoleFor,CharacterPhysicalInstanceEqualityComparer.Instance);
		if (!roles.ContainsValue(GroupRole.Leader)) roles[available[0]] = GroupRole.Leader;
		_tickMembers = available;
		_tickRoles = roles;
		try { PeriodicAiDecision.Group(Gameworld, this, behaviour); }
		finally { _tickMembers = null; _tickRoles = null; }
	}

    public IGroupTypeData Data
    {
        get => _data;
        set
        {
            _data = value;
            Changed = true;
        }
    }

    private readonly record struct GroupMemberReference(long CharacterId, long? InstanceId, GroupRole? Role);

    private readonly List<GroupMemberReference> _groupMemberReferences = new();
    private List<ICharacter> _groupMembers;
    private IGroupTypeData _data;

    private void InitialiseGroupMembers()
    {
        if (_groupMembers == null)
        {
            var resolvedMembers = _groupMemberReferences
                .Select(x => (Reference: x, Character: CharacterInstanceIdentityComparer.ResolvePhysicalInstance(
                    Gameworld,
                    x.CharacterId,
                    x.InstanceId,
                    fallbackToPrimary: x.InstanceId is null)))
                .Where(x => x.Character is not null)
                .Select(x => (x.Reference, Character: x.Character!))
                .GroupBy(x => x.Character, CharacterPhysicalInstanceEqualityComparer.Instance)
                .Select(x => x.First())
                .ToList();

            _groupMembers = resolvedMembers.Select(x => x.Character).ToList();
            foreach (var (reference, character) in resolvedMembers.Where(x => x.Reference.Role.HasValue))
            {
                GroupRoles[character] = reference.Role!.Value;
            }
            _groupMemberReferences.Clear();
            _groupMemberReferences.AddRange(_groupMembers.Select(x => new GroupMemberReference(
                CharacterInstanceIdentityComparer.IdentityId(x),
                CharacterInstanceIdentityComparer.InstanceId(x),
                RoleFor(x))));
        }
    }

    public IEnumerable<ICharacter> GroupMembers
    {
        get
        {
            InitialiseGroupMembers();
            return _tickMembers ?? _groupMembers;
        }
    }

    public ICharacter GroupLeader => GroupMembers.FirstOrDefault(x => RoleFor(x) == GroupRole.Leader);

    internal IEnumerable<ICharacter> PopulationMembers
    {
        get { InitialiseGroupMembers(); return _groupMembers; }
    }

    internal static string AdmissionError(IGroupAI group, INPC npc)
    {
        if (npc.GroupAI is { } existing)
            return $"That NPC already belongs to {existing.Name.ColourName()}.";
        return TemplateAdmissionError(group, npc.AIs);
    }

    internal static string TemplateAdmissionError(IGroupAI group, IEnumerable<IArtificialIntelligence> ais)
        => group.GroupAIType is GroupTypes.WildlifeGroupAIType && ais.OfType<MonsterAI>().Any()
            ? "Monster AI cannot participate in a Wildlife group." : null;

    private long? _unconfirmedRecruit;
    internal void PreserveUnconfirmedRecruit(long characterId) => _unconfirmedRecruit = characterId;

    internal string DefinitionWithRecruit(long characterId, long instanceId)
    {
        var definition = SaveToXml();
        definition.Element("Members").Add(new XElement("Member", new XAttribute("character", characterId),
            new XAttribute("instance", instanceId), new XAttribute("role", GroupRole.Adult)));
        return definition.ToString();
    }

    public void AddToGroup(ICharacter character)
    {
        InitialiseGroupMembers();
        if (_groupMembers.ContainsPhysicalInstance(character))
        {
            return;
        }

		if (character is INPC npc && npc.GroupAI is { } existingGroup && !ReferenceEquals(existingGroup, this))
		{
			return;
		}

        RegisterNewRecruit(character);
    }

    internal void RegisterNewRecruit(ICharacter character)
    {
        InitialiseGroupMembers();
        _groupMembers.Add(character);
        _groupMemberReferences.Add(new GroupMemberReference(
            CharacterInstanceIdentityComparer.IdentityId(character),
            CharacterInstanceIdentityComparer.InstanceId(character),
            GroupRole.Adult));
        Changed = true;
    }

    public void RemoveFromGroup(ICharacter character)
    {
        InitialiseGroupMembers();
        _groupMembers.RemovePhysicalInstance(character);
        _groupMemberReferences.RemoveAll(x =>
            x.CharacterId == CharacterInstanceIdentityComparer.IdentityId(character) &&
            (x.InstanceId is null || x.InstanceId == CharacterInstanceIdentityComparer.InstanceId(character)));
        Changed = true;
    }

    private GroupRole RoleFor(ICharacter character)
    {
        return GroupRoles.TryGetValue(character, out var role) ? role : GroupRole.Adult;
    }

    public string Show(ICharacter actor)
    {
        StringBuilder sb = new();
        sb.AppendLine($"Group AI #{Id.ToString("N0", actor)} - {Name.Colour(Telnet.Cyan)}");
        sb.AppendLine($"Template: {Template.Name.Colour(Telnet.Cyan)} (#{Template.Id.ToString("N0", actor)})");
        sb.AppendLine($"Type: {GroupAIType.Name.Colour(Telnet.Yellow)}");
        sb.AppendLine($"Alertness: {Alertness.DescribeEnum().ColourValue()}");
        sb.AppendLine($"Priority: {CurrentAction.DescribeEnum().ColourValue()}");
        sb.AppendLine("Members: ");
        foreach (ICharacter member in GroupMembers.OrderByDescending(x => x.AgeCategory)
                                           .ThenByDescending(x => RoleFor(x) == GroupRole.Leader))
        {
            StringBuilder extra = new();
            if (member.NeedsModel.Status.IsHungry())
            {
                extra.Append(" hungry".Colour(Telnet.BoldYellow));
            }

            if (member.NeedsModel.Status.IsThirsty())
            {
                extra.Append(" thirsty".Colour(Telnet.BoldYellow));
            }

            sb.AppendLine(
                $"\t[#{member.Id.ToString("N0", actor)}:{member.InstanceId.ToString("N0", actor)}] {member.HowSeen(actor)} ({member.Gender.GenderClass(true)} {member.AgeCategory.DescribeEnum(true)} - {RoleFor(member).DescribeEnum()}){extra.ToString()}");
        }

        string dataText = Data.ShowText(actor);
        if (!string.IsNullOrWhiteSpace(dataText))
        {
            sb.AppendLine();
            sb.AppendLine(dataText);
        }

        return sb.ToString();
    }

    public void Delete()
    {
        Gameworld.Destroy(this);
        Gameworld.HeartbeatManager.FuzzyTenSecondHeartbeat -= TenSecondTick;
        Gameworld.HeartbeatManager.FuzzyMinuteHeartbeat -= MinuteTick;
        using (new FMDB())
        {
            if (_id != 0)
            {
                Gameworld.SaveManager.Flush();
                Changed = false;
                Gameworld.SaveManager.Abort(this);
                GroupAi dbitem = FMDB.Context.GroupAis.Find(Id);
                if (dbitem != null)
                {
                    FMDB.Context.GroupAis.Remove(dbitem);
                    FMDB.Context.SaveChanges();
                }
            }
        }
    }

    public GroupAlertness Alertness
    {
        get => _alertness;
        set
        {
            _alertness = value;
            Changed = true;
        }
    }

    private GroupAction _currentAction;

    public GroupAction CurrentAction
    {
        get => _currentAction;
        set
        {
            _currentAction = value;
            Changed = true;
        }
    }

    public IGroupAITemplate Template { get; protected set; }

    public IGroupAIType GroupAIType => Template.GroupAIType;

    private GroupAlertness _alertness;

    public bool AvoidRoom(IRoom room, GroupAlertness alertness)
    {
        return Template.AvoidRoom(room, alertness);
    }

    public virtual bool ConsidersThreat(ICharacter ch, GroupAlertness alertness)
    {
        return Template.ConsidersThreat(ch, alertness) || GroupAIType.ConsidersThreat(ch, this, alertness);
    }

	private readonly Dictionary<ICharacter,GroupRole> _groupRoles = new(CharacterPhysicalInstanceEqualityComparer.Instance);
	public Dictionary<ICharacter,GroupRole> GroupRoles => _tickRoles ?? _groupRoles;

    public IEnumerable<IGroupEmote> GroupEmotes => Template.GroupEmotes;
}
