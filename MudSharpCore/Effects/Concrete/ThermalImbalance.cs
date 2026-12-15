using MudSharp.Body;
using MudSharp.Form.Material;
using MudSharp.Health;
using MudSharp.Movement;
using System.Collections.Generic;
using System.Linq;

namespace MudSharp.Effects.Concrete;

public class ThermalImbalance : Effect, IStaminaExpenditureEffect, IStaminaRegenerationRateEffect, IOrganFunctionEffect,
    IMovementDelayEffect
{
    public static void InitialiseEffectType()
    {
        RegisterFactory("ThermalImbalance", (effect, owner) => new ThermalImbalance(effect, owner));
    }

    public ThermalImbalance(IPerceivable owner, IFutureProg applicabilityProg = null) : base(owner, applicabilityProg)
    {
        ImbalanceProgress = 0.0;
        TemperatureStatus = BodyTemperatureStatus.NormalTemperature;
        (owner as IHaveWounds)?.StartHealthTick();
    }

    protected ThermalImbalance(XElement root, IPerceivable owner) : base(root, owner)
    {
        root = root.Element("Effect");
        ImbalanceProgress = double.Parse(root.Element("ImbalanceProgress").Value);
        TemperatureStatus = (BodyTemperatureStatus)int.Parse(root.Element("TemperatureStatus").Value);
    }

    public override string Describe(IPerceiver voyeur)
    {
        return $"Suffering from {TemperatureStatus.DescribeColour()} and {ImbalanceProgress} progress";
    }

    private double _imbalanceProgress;
    private BodyTemperatureStatus _temperatureStatus;

    public double ImbalanceProgress
    {
        get => _imbalanceProgress;
        set
        {
            _imbalanceProgress = value;
            Changed = true;
        }
    }

    public BodyTemperatureStatus TemperatureStatus
    {
        get => _temperatureStatus;
        set
        {
            _temperatureStatus = value;
            Changed = true;
        }
    }

    /// <summary>Whether this thermal state is progressed by environmental temperature ticks.</summary>
    public virtual bool IsAmbientExposureDriven => true;

    /// <summary>Returns the strongest environmental thermal state, excluding medical/infection states.</summary>
    public static ThermalImbalance DominantAmbientExposureEffect(IEnumerable<ThermalImbalance> effects) =>
        effects.Where(x => x.IsAmbientExposureDriven)
            .OrderByDescending(x => ThermalImbalanceConsequenceModel.EffectSeverityScore(x.TemperatureStatus, x.ImbalanceProgress))
            .FirstOrDefault();

    private bool SystemEnabled => Gameworld.GetStaticBool(ThermalImbalanceConsequenceModel.EnabledStaticConfiguration);

    public void TenSecondProgress(Temperature currentExposure)
    {
        if (!SystemEnabled)
        {
            RemovalEffect();
            return;
        }

        BodyTemperatureStatus decayFloor = BodyTemperatureStatus.NormalTemperature;
        double changeMultiplier = 1.0;
        switch (currentExposure)
        {
            case Temperature.AbysmallyHot:
                changeMultiplier = 20.0;
                decayFloor = BodyTemperatureStatus.CriticalHyperthermia;
                break;
            case Temperature.Torrid:
                changeMultiplier = 15.0;
                decayFloor = BodyTemperatureStatus.CriticalHyperthermia;
                break;
            case Temperature.Sweltering:
                changeMultiplier = 10.0;
                decayFloor = BodyTemperatureStatus.CriticalHyperthermia;
                break;
            case Temperature.ExtremelyHot:
                changeMultiplier = 7.0;
                decayFloor = BodyTemperatureStatus.CriticalHyperthermia;
                break;
            case Temperature.VeryHot:
                changeMultiplier = 5.0;
                decayFloor = BodyTemperatureStatus.CriticalHyperthermia;
                break;
            case Temperature.Hot:
                changeMultiplier = 4.0;
                decayFloor = BodyTemperatureStatus.CriticalHyperthermia;
                break;
            case Temperature.VeryWarm:
                changeMultiplier = 3.0;
                decayFloor = BodyTemperatureStatus.CriticalHyperthermia;
                break;
            case Temperature.Warm:
                changeMultiplier = 2.0;
                decayFloor = BodyTemperatureStatus.VeryMildHyperthermia;
                break;
            case Temperature.Temperate:
                break;
            case Temperature.Cool:
                changeMultiplier = 1.5;
                decayFloor = BodyTemperatureStatus.VeryMildHypothermia;
                break;
            case Temperature.Chilly:
                changeMultiplier = 2.25;
                decayFloor = BodyTemperatureStatus.CriticalHypothermia;
                break;
            case Temperature.Cold:
                changeMultiplier = 3.0;
                decayFloor = BodyTemperatureStatus.CriticalHypothermia;
                break;
            case Temperature.VeryCold:
                changeMultiplier = 3.75;
                decayFloor = BodyTemperatureStatus.CriticalHypothermia;
                break;
            case Temperature.ExtremelyCold:
                changeMultiplier = 5.0;
                decayFloor = BodyTemperatureStatus.CriticalHypothermia;
                break;
            case Temperature.Frigid:
                changeMultiplier = 7.0;
                decayFloor = BodyTemperatureStatus.CriticalHypothermia;
                break;
            case Temperature.Freezing:
                changeMultiplier = 10.0;
                decayFloor = BodyTemperatureStatus.CriticalHypothermia;
                break;
            case Temperature.AbysmallyCold:
                changeMultiplier = 15.0;
                decayFloor = BodyTemperatureStatus.CriticalHypothermia;
                break;
        }

		var step = Gameworld.GetStaticDouble("TemperatureImbalanceBasePerTenSeconds") * changeMultiplier;
		if (!double.IsFinite(step) || step <= 0) return;
		// In a temperate room, residual heat must dissipate even below the first stage.
		// Only the critical extremes continue to accumulate beyond their target stage.
		var change = TemperatureStatus < decayFloor || decayFloor == BodyTemperatureStatus.CriticalHyperthermia
			? step
			: TemperatureStatus > decayFloor || decayFloor == BodyTemperatureStatus.CriticalHypothermia
				? -step
				: Math.Clamp(-ImbalanceProgress, -step, step);
		AdjustTemperature(change, decayFloor);
		if (TemperatureStatus == BodyTemperatureStatus.NormalTemperature && ImbalanceProgress == 0 &&
			currentExposure == Temperature.Temperate)
			Owner.RemoveEffect(this);
	}

	internal void ApplyHeat(double heat)
	{
		if (heat > 0 && double.IsFinite(heat)) AdjustTemperature(heat);
	}

	private void AdjustTemperature(double change, BodyTemperatureStatus? ambientTarget = null)
	{
		var (status, progress) = ThermalImbalanceConsequenceModel.ApplyLoad(
			TemperatureStatus, ImbalanceProgress, change,
			Gameworld.GetStaticDouble("TemperatureImbalanceHotterThreshold"),
			Gameworld.GetStaticDouble("TemperatureImbalanceColderThreshold"));

		// A large configured tick can cross more than one stage. A temperate,
		// warm or cool room must stop at equilibrium instead of overshooting it.
		if (ambientTarget is { } target &&
			target is not (BodyTemperatureStatus.CriticalHypothermia or BodyTemperatureStatus.CriticalHyperthermia) &&
			((TemperatureStatus < target && status >= target) || (TemperatureStatus > target && status <= target)))
		{
			status = target;
			progress = 0;
		}

		if (progress != ImbalanceProgress) ImbalanceProgress = progress;
		if (status == TemperatureStatus) return;
		var warming = status > TemperatureStatus;
		TemperatureStatus = status;
		if (warming) DoHeatUpMessage();
		else DoCoolDownMessage();
	}

    public virtual double Multiplier => SystemEnabled
        ? ThermalImbalanceConsequenceModel.StaminaMultiplier(
            TemperatureStatus,
            Gameworld.GetStaticDouble(ThermalImbalanceConsequenceModel.MaximumHypothermiaStaminaMultiplier),
            Gameworld.GetStaticDouble(ThermalImbalanceConsequenceModel.MaximumHyperthermiaStaminaMultiplier))
        : 1.0;

    protected virtual double StaminaRegenerationRateMultiplier => SystemEnabled
        ? ThermalImbalanceConsequenceModel.StaminaRegenerationMultiplier(
            TemperatureStatus,
            Gameworld.GetStaticDouble(
                ThermalImbalanceConsequenceModel.MinimumHypothermiaStaminaRegenerationMultiplier),
            Gameworld.GetStaticDouble(
                ThermalImbalanceConsequenceModel.MinimumHyperthermiaStaminaRegenerationMultiplier))
        : 1.0;

    double IStaminaRegenerationRateEffect.Multiplier => StaminaRegenerationRateMultiplier;

    public double DelayMultiplier(IMoveSpeed speed)
    {
        if (!SystemEnabled)
        {
            return 1.0;
        }

        return ThermalImbalanceConsequenceModel.MovementDelayMultiplier(
            TemperatureStatus,
            Gameworld.GetStaticDouble(ThermalImbalanceConsequenceModel.MaximumHypothermiaMovementDelayMultiplier),
            Gameworld.GetStaticDouble(ThermalImbalanceConsequenceModel.MaximumHyperthermiaMovementDelayMultiplier));
    }

    public IEnumerable<(IOrganProto Organ, double Bonus)> OrganFunctionBonuses(IBody body)
    {
        if (!SystemEnabled)
        {
            yield break;
        }

        double penaltySeverity = ThermalImbalanceConsequenceModel.OrganPenaltySeverity(
            TemperatureStatus,
            ImbalanceProgress,
            Gameworld.GetStaticDouble("TemperatureImbalanceHotterThreshold"),
            Gameworld.GetStaticDouble("TemperatureImbalanceColderThreshold"),
            Gameworld.GetStaticDouble(ThermalImbalanceConsequenceModel.SevereOrganPenaltyFraction),
            Gameworld.GetStaticDouble(ThermalImbalanceConsequenceModel.CriticalThresholdsForMaximumOrganPenalty));

        if (penaltySeverity <= 0.0)
        {
            yield break;
        }

        foreach ((BodypartTypeEnum organType, double hypothermiaPenalty, double hyperthermiaPenalty) in new[]
                 {
                     (
                         BodypartTypeEnum.Brain,
                         Gameworld.GetStaticDouble(ThermalImbalanceConsequenceModel.MaximumHypothermiaBrainPenalty),
                         Gameworld.GetStaticDouble(ThermalImbalanceConsequenceModel.MaximumHyperthermiaBrainPenalty)
                     ),
                     (
                         BodypartTypeEnum.Heart,
                         Gameworld.GetStaticDouble(ThermalImbalanceConsequenceModel.MaximumHypothermiaHeartPenalty),
                         Gameworld.GetStaticDouble(ThermalImbalanceConsequenceModel.MaximumHyperthermiaHeartPenalty)
                     ),
                     (
                         BodypartTypeEnum.Kidney,
                         Gameworld.GetStaticDouble(ThermalImbalanceConsequenceModel.MaximumHypothermiaKidneyPenalty),
                         Gameworld.GetStaticDouble(ThermalImbalanceConsequenceModel.MaximumHyperthermiaKidneyPenalty)
                     ),
                     (
                         BodypartTypeEnum.Liver,
                         Gameworld.GetStaticDouble(ThermalImbalanceConsequenceModel.MaximumHypothermiaLiverPenalty),
                         Gameworld.GetStaticDouble(ThermalImbalanceConsequenceModel.MaximumHyperthermiaLiverPenalty)
                     )
                 })
        {
            double penalty = ThermalImbalanceConsequenceModel.PenaltyAmount(
                TemperatureStatus,
                penaltySeverity,
                hypothermiaPenalty,
                hyperthermiaPenalty);

            if (penalty <= 0.0)
            {
                continue;
            }

            foreach (IOrganProto organ in body.Organs.Where(x => x.BodypartType == organType))
            {
                yield return (organ, -penalty);
            }
        }
    }

    public void DoHeatUpMessage()
    {
        if (TemperatureStatus == BodyTemperatureStatus.NormalTemperature)
        {
            Owner.OutputHandler.Send("You are no longer too cold.");
            return;
        }

        if (TemperatureStatus < BodyTemperatureStatus.NormalTemperature)
        {
            Owner.OutputHandler.Send($"You feel as if you are only {TemperatureStatus.DescribeAdjectiveColour()}.");
            return;
        }

        Owner.OutputHandler.Send($"You feel as if you are becoming {TemperatureStatus.DescribeAdjectiveColour()}.");
    }

    public void DoCoolDownMessage()
    {
        if (TemperatureStatus == BodyTemperatureStatus.NormalTemperature)
        {
            Owner.OutputHandler.Send("You are no longer too hot.");
            return;
        }

        if (TemperatureStatus > BodyTemperatureStatus.NormalTemperature)
        {
            Owner.OutputHandler.Send($"You feel as if you are only {TemperatureStatus.DescribeAdjectiveColour()}.");
            return;
        }

        Owner.OutputHandler.Send($"You feel as if you are becoming {TemperatureStatus.DescribeAdjectiveColour()}.");
    }

    protected override string SpecificEffectType => "ThermalImbalance";

    public override bool SavingEffect => true;

    protected override XElement SaveDefinition()
    {
        return new XElement("Effect",
            new XElement("TemperatureStatus", (int)TemperatureStatus),
            new XElement("ImbalanceProgress", ImbalanceProgress)
        );
    }
}
