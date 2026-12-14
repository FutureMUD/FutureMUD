using MudSharp.Magic;
using MudSharp.NPC;
using MudSharp.RPG.Checks;
using MudSharp.Magic.Vancian;
using MudSharp.Magic.Environment;

namespace MudSharp.Effects.Concrete;

public class MagicSpellParent : Effect, IMagicSpellEffectParent
{
    private bool _removingSpellEffects;
	private bool _loaded;
	public Guid Identity { get; private set; } = Guid.NewGuid();
	public bool RemoveWhenLoadedChildrenExpire { get; set; }
	public TimeSpan ResolvedDuration { get; init; }
#nullable enable annotations
	public MagicSpellLifetimeState? LifetimeState { get; init; }
	public string? LifetimePolicyError { get; private set; }
	private XElement? _invalidLifetimePolicy;
	public string? LifetimeGroup => LifetimeState?.Policy.Group ?? (string?)_invalidLifetimePolicy?.Attribute("group");
#nullable restore annotations

    public static void InitialiseEffectType()
    {
        RegisterFactory("MagicSpellParent", (effect, owner) => new MagicSpellParent(effect, owner));
    }

    public MagicSpellParent(IPerceivable owner, IMagicSpell spell, ICharacter caster,
        SpellPower power = SpellPower.Standard, OpposedOutcomeDegree outcome = OpposedOutcomeDegree.None) : base(owner, null)
    {
        Spell = spell;
        _caster = caster;
        _casterId = caster?.Id ?? 0;
        _casterInstanceId = caster?.InstanceId;
        Power = power;
        Outcome = outcome;
    }

    protected MagicSpellParent(XElement root, IPerceivable owner) : base(root, owner)
    {
		_loaded = true;
        XElement trueRoot = root.Element("Effect");
		Identity = Guid.TryParse(trueRoot.Element("Identity")?.Value, out var identity) ? identity : Guid.Empty;
		RemoveWhenLoadedChildrenExpire = bool.TryParse(trueRoot.Element("RemoveWhenLoadedChildrenExpire")?.Value, out var removeEmpty) && removeEmpty;
        Spell = trueRoot.Element("StoredSpell") is { } snapshot
            ? StoredSpellSnapshot.Load(snapshot).CreateSpell(Gameworld, false)
            : Gameworld.MagicSpells.Get(long.Parse(trueRoot.Element("Spell").Value));
        _casterId = long.Parse(trueRoot.Element("Caster").Value);
        _casterInstanceId = (long?)trueRoot.Element("CasterInstance");
        Power = (SpellPower)int.Parse(trueRoot.Element("SpellPower")?.Value ?? ((int)SpellPower.Standard).ToString());
        Outcome = (OpposedOutcomeDegree)int.Parse(trueRoot.Element("OutcomeDegree")?.Value ?? ((int)OpposedOutcomeDegree.None).ToString());
		if (trueRoot.Element("LifetimePolicy") is { } lifetime)
		{
			try
			{
				var policy = MudSharp.Magic.SpellEffects.DetectInvisibleEffect.ReadPolicy(lifetime);
				var grade = (int?)lifetime.Attribute("grade") ?? 0;
				if (grade is < 1 or > 7 || !Enum.IsDefined(Power)) throw new FormatException("Invalid retained lifetime strength.");
				LifetimeState = new(policy, grade);
			}
			catch (Exception error) when (error is FormatException or OverflowException or ArgumentException)
			{
				LifetimePolicyError = error.Message;
				_invalidLifetimePolicy = new XElement(lifetime);
			}
		}
        foreach (XElement element in trueRoot.Element("Children").Elements())
        {
            IMagicSpellEffect child = (IMagicSpellEffect)LoadEffect(element, owner);
            child.ParentEffect = this;
            _spellEffects.Add(child);
            owner.AddEffect(child);
        }
    }

    #region Overrides of Effect

    public override string Describe(IPerceiver voyeur)
    {
        return Spell is null ? "Orphaned spell parent (missing source spell)." : $"Affected by the {Spell.Name.Colour(Spell.School.PowerListColour)} spell.";
    }

	public override void InitialEffect()
	{
		if (RemoveWhenLoadedChildrenExpire && !_spellEffects.Any())
		{
			Owner.RemoveEffect(this, true);
			return;
		}
		if (!_loaded) foreach (var treatment in _spellEffects.OfType<ILandRejuvenationEffect>().ToArray()) treatment.ActivateTreatment();
	}

	public override void Login()
	{
		foreach (var treatment in _spellEffects.OfType<ILandRejuvenationEffect>().ToArray()) treatment.ActivateTreatment();
	}

	public override void ExpireEffect()
	{
		foreach (var treatment in _spellEffects.OfType<ILandRejuvenationEffect>().ToArray()) treatment.ExpireTreatment();
		if (!_spellEffects.OfType<IIndependentlyExpiringSpellEffect>().Any(x => x.ExpiryUtc.HasValue))
		{
			base.ExpireEffect();
			return;
		}

		// Retain the dispel/save wrapper for children with their own deadline. Ordinary
		// siblings still end now, even when the independently timed child lives longer.
		using var capacityChange = (Owner as MudSharp.Character.Character ??
			(Owner as MudSharp.Body.IBody)?.Actor as MudSharp.Character.Character)
			?.DeferCastingCapacityReconciliationForMutation();
		foreach (var effect in _spellEffects.Where(x =>
			x is not IIndependentlyExpiringSpellEffect { ExpiryUtc: not null }).ToArray())
		{
			Owner.RemoveEffect(effect, true);
		}
		Gameworld.EffectScheduler.Unschedule(this);
		Owner.EffectsChanged = true;
	}

	public override IEnumerable<PhysicalEntityReference> PhysicalReferences =>
		base.PhysicalReferences
			.Append(new(PhysicalEntityKind.Character, _casterId, "Caster"))
			.Append(new(PhysicalEntityKind.CharacterInstance, _casterInstanceId ?? 0, "CasterInstance"))
			.Concat(_spellEffects.OfType<IPhysicalEntityReferenceProvider>().SelectMany(x => x.PhysicalReferences));

    protected override string SpecificEffectType => "MagicSpellParent";

    public override bool SavingEffect => true;

    protected override XElement SaveDefinition()
    {
		foreach (var treatment in _spellEffects.OfType<ILandRejuvenationEffect>().ToArray()) treatment.CheckpointTreatment();
        return new XElement("Effect",
			new XElement("Identity", Identity),
			RemoveWhenLoadedChildrenExpire ? new XElement("RemoveWhenLoadedChildrenExpire", true) : null,
            new XElement("Spell", Spell?.Id ?? 0),
            new XElement("Caster", _casterId),
            _casterInstanceId.HasValue ? new XElement("CasterInstance", _casterInstanceId.Value) : null,
            (Spell as MagicSpell)?.StoredSnapshot?.Save(),
            new XElement("SpellPower", (int)Power),
            new XElement("OutcomeDegree", (int)Outcome),
			SaveLifetimePolicy(),
            new XElement("Children",
                from child in _spellEffects.ToArray()
                select child.SaveToXml(new Dictionary<IEffect, TimeSpan>())
            )
        );
    }

    public override void RemovalEffect()
    {
		using var capacityChange = (Owner as MudSharp.Character.Character ??
			(Owner as MudSharp.Body.IBody)?.Actor as MudSharp.Character.Character)
			?.DeferCastingCapacityReconciliationForMutation();
        _removingSpellEffects = true;
		try
		{
			foreach (IMagicSpellEffect effect in _spellEffects.ToList())
			{
				Owner.RemoveEffect(effect, true);
			}
			_spellEffects.Clear();
		}
		finally
		{
			_removingSpellEffects = false;
		}
    }

#nullable enable annotations
	private XElement? SaveLifetimePolicy()
#nullable restore annotations
	{
		if (_invalidLifetimePolicy is not null) return new XElement(_invalidLifetimePolicy);
		if (LifetimeState is not { } state) return null;
		var element = MudSharp.Magic.SpellEffects.DetectInvisibleEffect.WritePolicy(state.Policy);
		element.SetAttributeValue("grade", state.Grade);
		return element;
	}

    #endregion

    #region Implementation of IMagicSpellEffectParent

    public IMagicSpell Spell { get; set; }
    public SpellPower Power { get; private set; }
    public OpposedOutcomeDegree Outcome { get; private set; }

    private long _casterId { get; set; }
    private long? _casterInstanceId;
    private ICharacter _caster;

    public ICharacter Caster
    {
        get
        {
            if (_casterId == 0) return null;
            if (_caster == null)
            {
                _caster = Gameworld.TryGetCharacter(_casterId, true);
                if (_casterInstanceId is > 0 && _caster?.Identity is { } identity)
                    _caster = identity.Instances.FirstOrDefault(x => x.InstanceId == _casterInstanceId.Value);
                if (_caster is null) return null;
                if (!Gameworld.Actors.Has(_caster))
                {
                    Gameworld.Add(_caster, _caster is INPC);
                }
            }

            return _caster;
        }
    }

    private readonly List<IMagicSpellEffect> _spellEffects = new();
    protected void RemoveOwnedChild(IMagicSpellEffect effect) => _spellEffects.Remove(effect);

    public void AddSpellEffect(IMagicSpellEffect effect)
    {
        _spellEffects.Add(effect);
    }

    public virtual void RemoveSpellEffect(IMagicSpellEffect effect)
    {
        if (_spellEffects.Remove(effect)) Owner.EffectsChanged = true;
        if (!_removingSpellEffects && !_spellEffects.Any())
        {
            Owner.RemoveEffect(this);
        }
    }

    public IEnumerable<IMagicSpellEffect> SpellEffects => _spellEffects;

    #endregion
}
