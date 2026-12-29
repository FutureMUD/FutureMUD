using MudSharp.Construction.Boundary;
using System;

namespace MudSharp.Effects.Concrete;

public class GuardingExit : Effect, IGuardExitEffect
{
    public ICharacter CharacterOwner { get; set; }

    public GuardingExit(ICharacter owner, IRoomExit exit, bool permitAllies, Guid? performanceRunId = null) : base(owner)
    {
        CharacterOwner = owner;
        Exit = exit;
        PermitAllies = permitAllies;
        PerformanceRunId = performanceRunId;
    }

    protected GuardingExit(XElement effect, IPerceivable owner) : base(effect, owner)
    {
        CharacterOwner = (ICharacter)owner;
        XElement root = effect.Element("Element");
        long exitId = long.Parse(root.Element("Exit").Value);
        Exit = CharacterOwner.Location.ExitsFor(CharacterOwner).FirstOrDefault(x => x.Exit.Id == exitId);
        PermitAllies = bool.Parse(root.Element("PermitAllies").Value);
        PerformanceRunId = Guid.TryParse(root.Element("PerformanceRunId")?.Value, out var runId) ? runId : null;
        foreach (XElement item in root.Element("Exemptions").Elements())
        {
            _permittedExemptionCharacterIds.Add(long.Parse(item.Attribute("id").Value));
            _permittedExemptionCharacterLastDescs[long.Parse(item.Attribute("id").Value)] = item.Value;
        }
    }

    protected override XElement SaveDefinition()
    {
        return new XElement("Element",
            new XElement("Exit", Exit?.Exit.Id ?? 0),
            new XElement("PermitAllies", PermitAllies),
            PerformanceRunId.HasValue ? new XElement("PerformanceRunId", PerformanceRunId.Value) : null,
            new XElement("Exemptions",
                from item in _permittedExemptionCharacterLastDescs
                select new XElement("Exemption",
                    new XAttribute("id", item.Key),
                    new XCData(item.Value)
                )
            )
        );
    }


    public static void InitialiseEffectType()
    {
        RegisterFactory("GuardingExit", (effect, owner) => new GuardingExit(effect, owner));
    }

    #region Overrides of Effect

    public override string Describe(IPerceiver voyeur)
    {
        return $"Owner is {SuffixFor(voyeur)}";
    }

    public bool ShouldRemove(IAffectedByChangeInGuarding newEffect)
    {
        if (newEffect == this)
        {
            return false;
        }

        return true;
    }

    public bool ShouldRemove(CharacterState newState)
    {
        return newState.HasFlag(CharacterState.Dead) || !CharacterState.Able.HasFlag(newState);
    }

    protected override string SpecificEffectType => "GuardingExit";

    // A shift guard is re-established by the task on arrival. Never persist an unstaffed barrier.
    internal Func<ICharacter, bool> DutyPermissions { get; init; }
    public override bool SavingEffect => DutyPermissions is null;

    #endregion

    #region Implementation of ILDescSuffixEffect

    public string SuffixFor(IPerceiver voyeur)
    {
        if (Exit.Exit.Door?.IsOpen == false)
        {
            return $"guarding {Exit.Exit.Door.Parent.HowSeen(voyeur)} to {Exit.OutboundDirectionDescription}";
        }

        return $"guarding the exit to {Exit.OutboundDirectionDescription}";
    }

    public bool SuffixApplies()
    {
        return true;
    }

    #endregion

    #region Implementation of IGuardExitEffect

    private readonly List<long> _permittedExemptionCharacterIds = new();
    private readonly Dictionary<long, string> _permittedExemptionCharacterLastDescs = new();

    public IRoomExit Exit { get; set; }
    public Guid? PerformanceRunId { get; }
    private bool _permitAllies;

    public bool PermitAllies
    {
        get => _permitAllies;
        set
        {
            _permitAllies = value;
            Changed = true;
        }
    }

    public bool PermittedToCross(ICharacter ch, IRoomExit exit)
    {
        if (ch is null)
        {
            return true;
        }

        if (Exit != exit)
        {
            return true;
        }

        if (DutyPermissions is not null) return DutyPermissions(ch);

        var characterIdentityId = CharacterInstanceIdentityComparer.IdentityId(ch);
        if (_permittedExemptionCharacterIds.Contains(characterIdentityId))
        {
            return true;
        }

        if (PermitAllies && CharacterOwner.IsAlly(ch))
        {
            return true;
        }

        if (PermitAllies && (ch.Party?.ActiveCharacterMembers.Any(x => CharacterOwner.IsAlly(x)) ?? false))
        {
            return true;
        }

        if (ch.Party?.ActiveCharacterMembers.Any(x =>
                _permittedExemptionCharacterIds.Contains(CharacterInstanceIdentityComparer.IdentityId(x))) ==
            true)
        {
            return true;
        }

        return false;
    }

    public void Exempt(ICharacter ch)
    {
        var characterIdentityId = CharacterInstanceIdentityComparer.IdentityId(ch);
        if (!_permittedExemptionCharacterIds.Contains(characterIdentityId))
        {
            _permittedExemptionCharacterIds.Add(characterIdentityId);
            _permittedExemptionCharacterLastDescs[characterIdentityId] = ch.HowSeen(CharacterOwner, colour: false);
            Changed = true;
        }
    }

    public void Exempt(long id, string lastDescription)
    {
        if (!_permittedExemptionCharacterIds.Contains(id))
        {
            _permittedExemptionCharacterIds.Add(id);
            _permittedExemptionCharacterLastDescs[id] = lastDescription;
            Changed = true;
        }
    }

    public void RemoveExemption(ICharacter ch)
    {
        var characterIdentityId = CharacterInstanceIdentityComparer.IdentityId(ch);
        _permittedExemptionCharacterIds.Remove(characterIdentityId);
        _permittedExemptionCharacterLastDescs.Remove(characterIdentityId);
        Changed = true;
    }

    public void RemoveExemption(long id)
    {
        _permittedExemptionCharacterIds.Remove(id);
        _permittedExemptionCharacterLastDescs.Remove(id);
        Changed = true;
    }

    public void RemoveExemption(string playerInput)
    {
        List<DummyKeywordedItem<long>> options = new(
            from kvp in _permittedExemptionCharacterLastDescs
            select new DummyKeywordedItem<long>(kvp.Key, item => kvp.Value.Split(' ', '-').ToList())
        );

        DummyKeywordedItem<long> option = options.GetFromItemListByKeyword(playerInput, null);
        if (option == null)
        {
            CharacterOwner.Send("You don't have any such guard exemption to remove.");
            return;
        }

        _permittedExemptionCharacterIds.Remove(option.Object);
        CharacterOwner.Send(
            $"You will no longer permit {_permittedExemptionCharacterLastDescs[option.Object]} to pass by you.");
        _permittedExemptionCharacterLastDescs.Remove(option.Object);
        Changed = true;
    }

    public IEnumerable<(long Id, string Description)> Exemptions =>
        _permittedExemptionCharacterLastDescs.Select(x => (x.Key, x.Value)).ToList();

    bool IRemoveOnMovementEffect.ShouldRemove()
    {
        return true;
    }

    #endregion
}
