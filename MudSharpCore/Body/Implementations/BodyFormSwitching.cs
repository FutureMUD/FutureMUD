#nullable enable

using MudSharp.Body.Disfigurements;
using MudSharp.Body.PartProtos;
using MudSharp.Construction;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems;
using MudSharp.GameItems.Inventory;
using MudSharp.Health;
using MudSharp.Health.Breathing;
using MudSharp.Health.Wounds;

namespace MudSharp.Body.Implementations;

public partial class Body
{
	internal sealed class BodySwitchPlan
	{
		public required Body Source { get; init; }
		public required Body Target { get; init; }
		public required BodySwitchTraumaMode TraumaMode { get; init; }
		public Dictionary<IBodypart, IBodypart> PartMappings { get; } = new();
		public List<(IWound Wound, IBodypart TargetPart, IBodypart? TargetSeveredPart)> Wounds { get; init; } = new();
		public List<(IInfection Infection, IBodypart TargetPart)> PartInfections { get; init; } = new();
		public List<(IScar Scar, IBodypart TargetPart)> Scars { get; init; } = new();
		public List<(ITattoo Tattoo, IBodypart TargetPart)> Tattoos { get; init; } = new();
		public List<IBodypart> SeveredRoots { get; init; } = new();
		public List<(IImplant Implant, IBodypart TargetPart)> Implants { get; init; } = new();
		public List<IProsthetic> Prosthetics { get; init; } = new();
		public List<(IGameItem Item, IWearProfile Profile, bool IsRestraint)> WornItems { get; init; } = new();
		public List<(IGameItem Item, ItemCanWieldFlags Flags)> WieldedItems { get; init; } = new();
		public List<IGameItem> HeldItems { get; init; } = new();
		public List<(AntisepticProtection Effect, IBodypart TargetPart, TimeSpan Duration)> AntisepticEffects { get; init; } = new();
		public List<(AntiInflammatoryTreatment Effect, IBodypart TargetPart, TimeSpan Duration)> AntiInflammatoryEffects { get; init; } = new();
		public List<(InternalBleeding Effect, IBodypart TargetPart, TimeSpan Duration)> InternalBleedingEffects { get; init; } = new();
		public List<(ReplantedBodypartsEffect Effect, IBodypart TargetPart, TimeSpan Duration)> ReplantedEffects { get; init; } = new();
	}

	internal static double BloodVolumeRatioForFormSwitch(double currentBloodVolumeLitres, double totalBloodVolumeLitres)
	{
		if (!double.IsFinite(totalBloodVolumeLitres) || totalBloodVolumeLitres <= 0.0)
		{
			return 1.0;
		}

		if (!double.IsFinite(currentBloodVolumeLitres))
		{
			return 1.0;
		}

		return Math.Clamp(currentBloodVolumeLitres / totalBloodVolumeLitres, 0.0, 1.0);
	}

	private void SetBloodVolumeFromRatio(double ratio)
	{
		_currentBloodVolumeLitres = double.IsFinite(TotalBloodVolumeLitres) && TotalBloodVolumeLitres > 0.0
			? TotalBloodVolumeLitres * Math.Clamp(ratio, 0.0, 1.0)
			: 0.0;
	}

	internal bool TryPrepareSwitchFrom(Body source, BodySwitchTraumaMode traumaMode, out BodySwitchPlan? plan,
		out string whyNot)
	{
		plan = null;
		if (source.Actor != Actor)
		{
			whyNot = "You can only switch into bodies that belong to the same character.";
			return false;
		}

		var effectiveTraumaMode = traumaMode == BodySwitchTraumaMode.Automatic
			? source.HealthStrategy.CanTransferBodyStateTo(HealthStrategy) &&
			  HealthStrategy.CanTransferBodyStateTo(source.HealthStrategy)
				? BodySwitchTraumaMode.Transfer
				: BodySwitchTraumaMode.Stash
			: traumaMode;

		if (DirectItems.Any())
		{
			whyNot = "That form is not a dormant shell and cannot be used for a phase 1 form switch.";
			return false;
		}

		if (effectiveTraumaMode == BodySwitchTraumaMode.Transfer &&
		    (_implants.Any() || _prosthetics.Any() || _wounds.Any() || _partInfections.Any() ||
		     _severedRoots.Any() || _tattoos.Any() || _scars.Any()))
		{
			whyNot = "That form is not a dormant shell and cannot be used for a phase 1 form switch.";
			return false;
		}

		var strictMappings = new Dictionary<IBodypart, IBodypart?>();
		var relaxedMappings = new Dictionary<IBodypart, IBodypart?>();

		IBodypart? MapBodypartStrict(IBodypart sourcePart)
		{
			return Prototype.AllBodypartsBonesAndOrgans.FirstOrDefault(x => x.CountsAs(sourcePart)) ??
			       Prototype.AllBodypartsBonesAndOrgans.FirstOrDefault(x => x.Id == sourcePart.Id) ??
			       Prototype.AllBodypartsBonesAndOrgans.FirstOrDefault(x =>
				       x.BodypartType == sourcePart.BodypartType &&
				       x.Alignment == sourcePart.Alignment &&
				       x.Orientation == sourcePart.Orientation &&
				       x.Shape.Id == sourcePart.Shape.Id);
		}

		static int GetEquivalentTypeScore(IBodypart sourcePart, IBodypart targetPart)
		{
			if (sourcePart.BodypartType == targetPart.BodypartType)
			{
				return 1200;
			}

			return (sourcePart.BodypartType, targetPart.BodypartType) switch
			{
				(BodypartTypeEnum.Brain, BodypartTypeEnum.PositronicBrain) => 1100,
				(BodypartTypeEnum.PositronicBrain, BodypartTypeEnum.Brain) => 1100,
				(BodypartTypeEnum.Brain, BodypartTypeEnum.SensorArray) => 800,
				(BodypartTypeEnum.PositronicBrain, BodypartTypeEnum.SensorArray) => 750,
				(BodypartTypeEnum.SensorArray, BodypartTypeEnum.Brain) => 700,
				(BodypartTypeEnum.SensorArray, BodypartTypeEnum.PositronicBrain) => 750,
				(BodypartTypeEnum.Eye, BodypartTypeEnum.SensorArray) => 1000,
				(BodypartTypeEnum.Ear, BodypartTypeEnum.SensorArray) => 1000,
				(BodypartTypeEnum.SensorArray, BodypartTypeEnum.Eye) => 900,
				(BodypartTypeEnum.SensorArray, BodypartTypeEnum.Ear) => 900,
				(BodypartTypeEnum.Heart, BodypartTypeEnum.PowerCore) => 1100,
				(BodypartTypeEnum.PowerCore, BodypartTypeEnum.Heart) => 1100,
				(BodypartTypeEnum.Mouth, BodypartTypeEnum.SpeechSynthesizer) => 900,
				(BodypartTypeEnum.Tongue, BodypartTypeEnum.SpeechSynthesizer) => 900,
				(BodypartTypeEnum.Esophagus, BodypartTypeEnum.SpeechSynthesizer) => 750,
				(BodypartTypeEnum.Trachea, BodypartTypeEnum.SpeechSynthesizer) => 750,
				(BodypartTypeEnum.SpeechSynthesizer, BodypartTypeEnum.Mouth) => 750,
				(BodypartTypeEnum.SpeechSynthesizer, BodypartTypeEnum.Tongue) => 750,
				(BodypartTypeEnum.SpeechSynthesizer, BodypartTypeEnum.Esophagus) => 650,
				(BodypartTypeEnum.SpeechSynthesizer, BodypartTypeEnum.Trachea) => 650,
				(BodypartTypeEnum.Lung, BodypartTypeEnum.Blowhole) => 700,
				(BodypartTypeEnum.Lung, BodypartTypeEnum.Gill) => 700,
				(BodypartTypeEnum.Gill, BodypartTypeEnum.Lung) => 700,
				(BodypartTypeEnum.Blowhole, BodypartTypeEnum.Lung) => 700,
				(BodypartTypeEnum.Trachea, BodypartTypeEnum.Blowhole) => 650,
				(BodypartTypeEnum.Trachea, BodypartTypeEnum.Gill) => 650,
				(BodypartTypeEnum.Blowhole, BodypartTypeEnum.Trachea) => 650,
				(BodypartTypeEnum.Gill, BodypartTypeEnum.Trachea) => 650,
				_ => 0
			};
		}

		int ScoreFallbackBodypart(IBodypart sourcePart, IBodypart targetPart, IBodypart? mappedUpstream)
		{
			var score = GetEquivalentTypeScore(sourcePart, targetPart);

			if (sourcePart.BodypartType.IsBone() == targetPart.BodypartType.IsBone())
			{
				score += 350;
			}

			if (sourcePart.BodypartType.IsOrgan() == targetPart.BodypartType.IsOrgan())
			{
				score += 350;
			}

			if (sourcePart.Alignment == targetPart.Alignment)
			{
				score += 250;
			}

			if (sourcePart.Orientation == targetPart.Orientation)
			{
				score += 250;
			}

			if (sourcePart.Shape.Id == targetPart.Shape.Id)
			{
				score += 150;
			}

			if (sourcePart.Size == targetPart.Size)
			{
				score += 75;
			}

			if (sourcePart.IsCore == targetPart.IsCore)
			{
				score += 200;
			}

			if (sourcePart.IsVital == targetPart.IsVital)
			{
				score += 250;
			}

			if (sourcePart.Significant == targetPart.Significant)
			{
				score += 75;
			}

			if (mappedUpstream is not null)
			{
				if (targetPart == mappedUpstream)
				{
					score += 500;
				}
				else if (targetPart.DownstreamOfPart(mappedUpstream))
				{
					score += 425;
				}
			}

			return score;
		}

		IBodypart? FindFallbackBodypart(IBodypart sourcePart)
		{
			var candidates = Prototype.AllBodypartsBonesAndOrgans.AsEnumerable();
			if (sourcePart.BodypartType.IsBone())
			{
				var boneCandidates = candidates.Where(x => x.BodypartType.IsBone()).ToList();
				if (boneCandidates.Any())
				{
					candidates = boneCandidates;
				}
			}
			else if (sourcePart.BodypartType.IsOrgan())
			{
				var organCandidates = candidates.Where(x => x.BodypartType.IsOrgan()).ToList();
				if (organCandidates.Any())
				{
					candidates = organCandidates;
				}
			}

			var mappedUpstream = sourcePart.UpstreamConnection is not null
				? MapBodypart(sourcePart.UpstreamConnection, true)
				: null;

			return candidates
				.Select(x => (Part: x, Score: ScoreFallbackBodypart(sourcePart, x, mappedUpstream)))
				.OrderByDescending(x => x.Score)
				.ThenByDescending(x => x.Part.IsVital)
				.ThenByDescending(x => x.Part.IsCore)
				.ThenByDescending(x => x.Part.RelativeHitChance)
				.Select(x => x.Part)
				.FirstOrDefault();
		}

		IBodypart? MapBodypart(IBodypart? sourcePart, bool allowFallback = false)
		{
			if (sourcePart is null)
			{
				return null;
			}

			var cache = allowFallback ? relaxedMappings : strictMappings;
			if (cache.TryGetValue(sourcePart, out var existing))
			{
				return existing;
			}

			var targetPart = MapBodypartStrict(sourcePart);
			if (targetPart is null && allowFallback)
			{
				targetPart = FindFallbackBodypart(sourcePart);
			}

			cache[sourcePart] = targetPart;
			return targetPart;
		}

		var switchPlan = new BodySwitchPlan
		{
			Source = source,
			Target = this,
			TraumaMode = effectiveTraumaMode
		};

		if (effectiveTraumaMode == BodySwitchTraumaMode.Stash)
		{
			goto PrepareInventory;
		}

		foreach (var severedRoot in source._severedRoots)
		{
			var targetRoot = MapBodypart(severedRoot);
			if (targetRoot is null)
			{
				whyNot = $"Your severed {severedRoot.FullDescription()} has no matching location on that form.";
				return false;
			}

			switchPlan.SeveredRoots.Add(targetRoot);
		}

		foreach (var wound in source._wounds)
		{
			var targetPart = MapBodypart(wound.Bodypart, true);
			if (targetPart is null)
			{
				whyNot = $"The wound on your {wound.Bodypart?.FullDescription() ?? "body"} has no matching location on that form.";
				return false;
			}

			IBodypart? targetSeveredPart = null;
			if (wound.SeveredBodypart is not null)
			{
				targetSeveredPart = MapBodypart(wound.SeveredBodypart);
				if (targetSeveredPart is null)
				{
					whyNot = $"The severed state for your {wound.SeveredBodypart.FullDescription()} cannot be mapped to that form.";
					return false;
				}
			}

			switchPlan.Wounds.Add((wound, targetPart, targetSeveredPart));
		}

		foreach (var infection in source._partInfections)
		{
			var targetPart = MapBodypart(infection.Bodypart, true);
			if (targetPart is null)
			{
				whyNot = $"The infection affecting your {infection.Bodypart?.FullDescription() ?? "body"} has no matching location on that form.";
				return false;
			}

			switchPlan.PartInfections.Add((infection, targetPart));
		}

		foreach (var scar in source._scars)
		{
			var targetPart = MapBodypart(scar.Bodypart, true);
			if (targetPart is null)
			{
				whyNot = $"The scar on your {scar.Bodypart.FullDescription()} has no matching location on that form.";
				return false;
			}

			switchPlan.Scars.Add((scar, targetPart));
		}

		foreach (var tattoo in source._tattoos)
		{
			var targetPart = MapBodypart(tattoo.Bodypart, true);
			if (targetPart is null)
			{
				whyNot = $"The tattoo on your {tattoo.Bodypart.FullDescription()} has no matching location on that form.";
				return false;
			}

			switchPlan.Tattoos.Add((tattoo, targetPart));
		}

		foreach (var implant in source._implants)
		{
			var targetPart = MapBodypart(implant.TargetBodypart);
			if (targetPart is null)
			{
				whyNot = $"The implant in your {implant.TargetBodypart?.FullDescription() ?? "body"} cannot be mapped to that form.";
				return false;
			}

			if (!(Prototype.CountsAs(implant.TargetBody) || implant.TargetBody.CountsAs(Prototype)))
			{
				whyNot = $"{implant.Parent.HowSeen(Actor, true)} is not compatible with that form.";
				return false;
			}

			switchPlan.Implants.Add((implant, targetPart));
		}

		foreach (var prosthetic in source._prosthetics)
		{
			if (!(Prototype.CountsAs(prosthetic.TargetBody) || prosthetic.TargetBody.CountsAs(Prototype)) ||
			    !Prototype.AllBodypartsBonesAndOrgans.Contains(prosthetic.TargetBodypart))
			{
				whyNot = $"{prosthetic.Parent.HowSeen(Actor, true)} is not compatible with that form.";
				return false;
			}

			switchPlan.Prosthetics.Add(prosthetic);
		}

	PrepareInventory:

		foreach (var group in source._wornItems
		                            .GroupBy(x => x.Item)
		                            .Select(x => (Item: x.Key, Profile: x.Key.GetItemType<IWearable>()?.CurrentProfile))
		                            .ToList())
		{
			if (group.Profile is null)
			{
				whyNot = $"{group.Item.HowSeen(Actor, true)} does not have a valid wear profile to transfer.";
				return false;
			}

			var restraint = group.Item.GetItemType<IRestraint>();
			if (restraint?.RestraintType == RestraintType.Binding)
			{
				whyNot = "You cannot switch forms while bound.";
				return false;
			}

			if (!CanWear(group.Item, group.Profile))
			{
				if (restraint is not null)
				{
					whyNot = $"{group.Item.HowSeen(Actor, true)} cannot be transferred to that form while it restrains you.";
					return false;
				}

				continue;
			}

			switchPlan.WornItems.Add((group.Item, group.Profile, restraint is not null));
		}

		foreach (var item in source._wieldedItems.Select(x => x.Item1).Distinct())
		{
			var hands = source._wieldedItems.Count(x => x.Item1 == item);
			switchPlan.WieldedItems.Add((item, hands > 1 ? ItemCanWieldFlags.RequireTwoHands : ItemCanWieldFlags.None));
		}

		foreach (var item in source._heldItems.Select(x => x.Item1).Distinct().Except(switchPlan.WieldedItems.Select(x => x.Item)))
		{
			switchPlan.HeldItems.Add(item);
		}

		if (effectiveTraumaMode == BodySwitchTraumaMode.Transfer)
		{
			foreach (var effect in source.EffectsOfType<AntisepticProtection>().ToList())
			{
				var targetPart = MapBodypart(effect.Bodypart, true);
				if (targetPart is null)
				{
					whyNot =
						$"An antiseptic treatment on your {effect.Bodypart.FullDescription()} cannot be mapped to that form.";
					return false;
				}

				switchPlan.AntisepticEffects.Add((effect, targetPart, source.ScheduledDuration(effect)));
			}

			foreach (var effect in source.EffectsOfType<AntiInflammatoryTreatment>().ToList())
			{
				var targetPart = MapBodypart(effect.Bodypart, true);
				if (targetPart is null)
				{
					whyNot =
						$"An anti-inflammatory treatment on your {effect.Bodypart.FullDescription()} cannot be mapped to that form.";
					return false;
				}

				switchPlan.AntiInflammatoryEffects.Add((effect, targetPart, source.ScheduledDuration(effect)));
			}

			foreach (var effect in source.EffectsOfType<InternalBleeding>().ToList())
			{
				var targetPart = MapBodypart(effect.Organ, true);
				if (targetPart is not IOrganProto)
				{
					whyNot = $"Internal bleeding affecting your {effect.Organ.FullDescription()} cannot be mapped to that form.";
					return false;
				}

				switchPlan.InternalBleedingEffects.Add((effect, targetPart, source.ScheduledDuration(effect)));
			}

			foreach (var effect in source.EffectsOfType<ReplantedBodypartsEffect>().ToList())
			{
				var targetPart = MapBodypart(effect.Bodypart);
				if (targetPart is null)
				{
					whyNot = $"Your replanted {effect.Bodypart.FullDescription()} cannot be mapped to that form.";
					return false;
				}

				switchPlan.ReplantedEffects.Add((effect, targetPart, source.ScheduledDuration(effect)));
			}

			foreach (var mapping in strictMappings
				         .Concat(relaxedMappings)
				         .GroupBy(x => x.Key)
				         .Select(x => x.Last())
				         .Where(x => x.Value is not null))
			{
				switchPlan.PartMappings[mapping.Key] = mapping.Value!;
			}
		}

		plan = switchPlan;
		whyNot = string.Empty;
		return true;
	}

	internal void ApplySwitchPlan(BodySwitchPlan plan)
	{
		ChangeBodyItemPresence(() => ApplySwitchPlanCore(plan));
	}

	private void ApplySwitchPlanCore(BodySwitchPlan plan)
	{
		var source = plan.Source;
		LoginBodyItems();

		var transferTrauma = plan.TraumaMode == BodySwitchTraumaMode.Transfer;

		if (transferTrauma)
		{
			source.ClearTransferableEffects();
			ClearTransferableEffects();
			source.ClearDirectInventoryState();
			source.ClearImplantsAndProsthetics();
			ClearImplantsAndProsthetics();

			_wounds.Clear();
			_partInfections.Clear();
			_scars.Clear();
			_tattoos.Clear();
			_severedRoots.Clear();

			foreach (var severedRoot in plan.SeveredRoots)
			{
				_severedRoots.Add(severedRoot);
			}

			foreach (var woundPlan in plan.Wounds)
			{
				woundPlan.Wound.RemapTo(Actor, woundPlan.TargetPart, woundPlan.TargetSeveredPart);
				_wounds.Add(woundPlan.Wound);
			}

			foreach (var infectionPlan in plan.PartInfections)
			{
				infectionPlan.Infection.RemapTo(this, null!, infectionPlan.TargetPart);
				_partInfections.Add(infectionPlan.Infection);
			}

			foreach (var scarPlan in plan.Scars)
			{
				var root = scarPlan.Scar.SaveToXml();
				root.Element("Bodypart")!.Value = scarPlan.TargetPart.Id.ToString();
				_scars.Add(new Scar(root, Gameworld, Actor.Race));
			}

			foreach (var tattooPlan in plan.Tattoos)
			{
				var root = tattooPlan.Tattoo.SaveToXml();
				root.Element("Bodypart")!.Value = tattooPlan.TargetPart.Id.ToString();
				_tattoos.Add(new Tattoo(root, Gameworld));
			}

			_activeDrugDosages.Clear();
			_activeDrugDosages.AddRange(source._activeDrugDosages.Select(x => new DrugDosage
			{
				Drug = x.Drug,
				Grams = x.Grams,
				OriginalVector = x.OriginalVector,
				Originator = x.Originator,
				SpellOriginId = x.SpellOriginId,
				SpellOriginFamily = x.SpellOriginFamily,
				SpellOriginFormula = x.SpellOriginFormula
			}));
			_latentDrugDosages.Clear();
			_latentDrugDosages.AddRange(source._latentDrugDosages.Select(x => new DrugDosage
			{
				Drug = x.Drug,
				Grams = x.Grams,
				OriginalVector = x.OriginalVector,
				Originator = x.Originator,
				SpellOriginId = x.SpellOriginId,
				SpellOriginFamily = x.SpellOriginFamily,
				SpellOriginFormula = x.SpellOriginFormula
			}));
			DrugsChanged = true;

			Bloodtype = source.Bloodtype;
			TotalBloodVolumeLitres = MudSharp.Character.Character.TotalBloodVolume(Actor);
			BaseLiverAlcoholRemovalKilogramsPerHour = MudSharp.Character.Character.LiverFunction(Actor);
			SetBloodVolumeFromRatio(BloodVolumeRatioForFormSwitch(source._currentBloodVolumeLitres, source.TotalBloodVolumeLitres));
			HeldBreathTime = source.HeldBreathTime;
		}
		else
		{
			source.ClearRestraintEffects();
			ClearRestraintEffects();
			source.ClearDirectInventoryState();
			ClearDirectInventoryState();
			TotalBloodVolumeLitres = MudSharp.Character.Character.TotalBloodVolume(Actor);
			BaseLiverAlcoholRemovalKilogramsPerHour = MudSharp.Character.Character.LiverFunction(Actor);
			SanitizeIncompatibleHealthState(true);
		}

		MaximumStamina = MudSharp.Character.Character.BaseMaximumStaminaFor(Actor);
		_currentStamina = Math.Min(source.CurrentStamina, MaximumStamina);
		CurrentExertion = source.CurrentExertion;
		LongtermExertion = source.LongtermExertion;
		StaminaChanged = true;
		Changed = true;

		if (transferTrauma)
		{
			foreach (var implantPlan in plan.Implants)
			{
				implantPlan.Implant.TargetBodypart = implantPlan.TargetPart;
				InstallImplant(implantPlan.Implant);
			}

			foreach (var prosthetic in plan.Prosthetics)
			{
				InstallProsthetic(prosthetic);
			}
		}

		ExecuteWithSuppressedHealthFeedback(() =>
		{
			RecalculatePartsAndOrgans();
			RecalculateItemHelpers();

			foreach (var wornPlan in plan.WornItems)
			{
				if (wornPlan.IsRestraint)
				{
					ApplyTransferredRestraint(wornPlan.Item, wornPlan.Profile);
					continue;
				}

				var holdable = wornPlan.Item.GetItemType<IHoldable>();
				if (holdable is not null)
				{
					holdable.HeldBy = null;
				}

				if (!LoadtimeWear(wornPlan.Item, wornPlan.Profile))
				{
					DropTransferredItem(wornPlan.Item);
				}
			}

			foreach (var wieldPlan in plan.WieldedItems)
			{
				wieldPlan.Item.Get(this);
				if (!LoadtimeWield(wieldPlan.Item, wieldPlan.Flags))
				{
					DropTransferredItem(wieldPlan.Item);
				}
			}

			foreach (var heldItem in plan.HeldItems)
			{
				heldItem.Get(this);
				if (!LoadtimeGet(heldItem))
				{
					DropTransferredItem(heldItem);
				}
			}

			if (transferTrauma)
			{
				ApplyTransferredEffects(plan);
			}

			CalculateOrganFunctions(true);
			ReevaluateLimbAndPartDamageEffects();
		});

		source.ResetDormantFormState(plan.TraumaMode);
	}

	internal void FinaliseSwitchActivation()
	{
		ScheduleCachedEffects();
		StartHealthTick(true);
		ExecuteWithSuppressedHealthFeedback(() =>
		{
			CheckDrugTick();
			CheckHealthStatus();
		});
		CheckConsequences();
		StartStaminaTick();
	}

	internal void SanitizeIncompatibleHealthState(bool restoreLostFluids = false)
	{
		var removedAny = false;
		var removedBleedSource = false;

		foreach (var wound in _wounds.ToList())
		{
			if (WoundCompatibleWithHealthStrategy(wound))
			{
				continue;
			}

			removedAny = true;
			removedBleedSource |= wound.BleedStatus == BleedStatus.Bleeding;
			removedBleedSource |= wound.Infection is not null;
			wound.Delete();
			_wounds.Remove(wound);
		}

		if (!HealthStrategySupportsOrganicTrauma())
		{
			foreach (var infection in _partInfections.ToList())
			{
				removedAny = true;
				removedBleedSource = true;
				infection.Delete();
				_partInfections.Remove(infection);
			}

			foreach (var effect in EffectsOfType<InternalBleeding>().ToList())
			{
				removedAny = true;
				removedBleedSource |= effect.BloodlossPerTick > 0.0 || effect.BloodlossTotal > 0.0;
				RemoveEffect(effect, true);
			}

			foreach (var effect in EffectsOfType<AntisepticProtection>().ToList())
			{
				removedAny = true;
				RemoveEffect(effect, true);
			}

			foreach (var effect in EffectsOfType<AntiInflammatoryTreatment>().ToList())
			{
				removedAny = true;
				RemoveEffect(effect, true);
			}

			foreach (var effect in EffectsOfType<ReplantedBodypartsEffect>().ToList())
			{
				removedAny = true;
				RemoveEffect(effect, true);
			}
		}

		if (restoreLostFluids &&
		    removedBleedSource &&
		    TotalBloodVolumeLitres > 0.0 &&
		    !HasAnyCompatibleBleedSources())
		{
			_currentBloodVolumeLitres = TotalBloodVolumeLitres;
			Changed = true;
		}

		if (!removedAny)
		{
			return;
		}

		ExecuteWithSuppressedHealthFeedback(() =>
		{
			RecalculatePartsAndOrgans();
			RecalculateItemHelpers();
			ReevaluateLimbAndPartDamageEffects();
		});
		Changed = true;
	}

	private bool HealthStrategySupportsOrganicTrauma()
	{
		return HealthStrategy.HealthStateModel == HealthStateModel.Organic;
	}

	private bool WoundCompatibleWithHealthStrategy(IWound wound)
	{
		return HealthStrategy.HealthStateModel switch
		{
			HealthStateModel.Organic => wound is SimpleOrganicWound or HealingSimpleWound or BoneFracture,
			HealthStateModel.Robot => wound is RobotWound,
			HealthStateModel.Construct => wound is SimpleWound,
			HealthStateModel.GameItem => wound is SimpleWound,
			_ => false
		};
	}

	private bool HasAnyCompatibleBleedSources()
	{
		return _wounds.Any(x => WoundCompatibleWithHealthStrategy(x) && x.BleedStatus == BleedStatus.Bleeding) ||
		       EffectsOfType<InternalBleeding>().Any(x => x.BloodlossPerTick > 0.0);
	}

	private void ApplyTransferredRestraint(IGameItem item, IWearProfile profile)
	{
		_wornItems.AddRange(profile.Profile(this).Select(x => (item, x.Key, x.Value)));
		_carriedItems.Add(item);
		item.GetItemType<IWearable>()?.UpdateWear(this, profile);
		UpdateDescriptionWorn(item);
		InventoryChanged = true;
		var restraint = item.GetItemType<IRestraint>();
		var limbs = Limbs.Where(x =>
			restraint?.Limbs.Contains(x.LimbType) == true &&
			profile.AllProfiles.Any(y => Prototype.PartsForLimb(x).Contains(y.Key))).ToList();
		var effect = new RestraintEffect(this, limbs, restraint?.TargetItem, item);
		AddEffect(effect);
		if (restraint is not null)
		{
			restraint.Effect = effect;
		}
	}

	private void ApplyTransferredEffects(BodySwitchPlan plan)
	{
		foreach (var effectPlan in plan.AntisepticEffects)
		{
			var newEffect = new AntisepticProtection(this, effectPlan.TargetPart, effectPlan.Effect.ApplicabilityProg);
			AddTransferredEffect(newEffect, effectPlan.Duration);
		}

		foreach (var effectPlan in plan.AntiInflammatoryEffects)
		{
			var newEffect = new AntiInflammatoryTreatment(this, effectPlan.TargetPart,
				effectPlan.Effect.PainReductionMultiplier, effectPlan.Effect.FlatPainReductionAmount)
			{
				ApplicabilityProg = effectPlan.Effect.ApplicabilityProg
			};
			AddTransferredEffect(newEffect, effectPlan.Duration);
		}

		foreach (var effectPlan in plan.InternalBleedingEffects)
		{
			var newEffect = new InternalBleeding(this, (IOrganProto)effectPlan.TargetPart,
				effectPlan.Effect.BloodlossPerTick)
			{
				ApplicabilityProg = effectPlan.Effect.ApplicabilityProg,
				BloodlossTotal = effectPlan.Effect.BloodlossTotal
			};
			AddTransferredEffect(newEffect, effectPlan.Duration);
		}

		foreach (var effectPlan in plan.ReplantedEffects)
		{
			var newEffect = new ReplantedBodypartsEffect(this, effectPlan.TargetPart,
				effectPlan.Effect.ResistRejectionDifficulty)
			{
				ApplicabilityProg = effectPlan.Effect.ApplicabilityProg,
				ChecksAtCurrentDifficulty = effectPlan.Effect.ChecksAtCurrentDifficulty
			};
			AddTransferredEffect(newEffect, effectPlan.Duration);
		}
	}

	private void AddTransferredEffect(IEffect effect, TimeSpan duration)
	{
		if (duration > TimeSpan.Zero)
		{
			AddEffect(effect, duration);
			return;
		}

		AddEffect(effect);
	}

	private void ClearTransferableEffects()
	{
		foreach (var effect in EffectsOfType<AntisepticProtection>().ToList())
		{
			RemoveEffect(effect, true);
		}

		foreach (var effect in EffectsOfType<AntiInflammatoryTreatment>().ToList())
		{
			RemoveEffect(effect, true);
		}

		foreach (var effect in EffectsOfType<InternalBleeding>().ToList())
		{
			RemoveEffect(effect, true);
		}

		foreach (var effect in EffectsOfType<ReplantedBodypartsEffect>().ToList())
		{
			RemoveEffect(effect, true);
		}

		ClearRestraintEffects();
	}

	private void ClearRestraintEffects()
	{
		foreach (var effect in EffectsOfType<RestraintEffect>().ToList())
		{
			RemoveEffect(effect, true);
		}
	}

	private void ClearCapturedDirectInventoryState(ISet<IGameItem> capturedItems)
	{
		var held = _heldItems.Select(x => x.Item1).Where(capturedItems.Contains).Distinct().ToArray();
		var wielded = _wieldedItems.Select(x => x.Item1).Where(capturedItems.Contains).Distinct().ToArray();
		var worn = _wornItems.Select(x => x.Item).Where(capturedItems.Contains).Distinct().ToArray();
		// Remove captured slots before component callbacks can recalculate inventory. In particular,
		// a worn slot must never outlive the wear profile cleared by UpdateWear.
		_heldItems.RemoveAll(x => capturedItems.Contains(x.Item1));
		_wieldedItems.RemoveAll(x => capturedItems.Contains(x.Item1));
		_wornItems.RemoveAll(x => capturedItems.Contains(x.Item));
		_carriedItems.RemoveAll(capturedItems.Contains);
		InventoryChanged = true;

		bool CanClear(IGameItem item) => !item.Deleted && !item.Destroyed && item.ContainedIn is null &&
			(item.InInventoryOf is { } owner ? ReferenceEquals(owner, this) : item.Location is null) &&
			!DirectItems.Any(x => ReferenceEquals(x, item));
		foreach (var item in held.Concat(wielded).Concat(worn).Distinct())
		{
			if (!CanClear(item)) continue;
			if (item.GetItemType<IHoldable>() is { } holdable) holdable.HeldBy = null;
		}
		foreach (var item in wielded)
		{
			if (!CanClear(item)) continue;
			if (item.GetItemType<IWieldable>() is { } wieldable) wieldable.PrimaryWieldedLocation = null;
		}
		foreach (var item in worn)
		{
			if (!CanClear(item)) continue;
			item.GetItemType<IWearable>()?.UpdateWear(null, null);
		}
	}

	private void ClearDirectInventoryState(ISet<IGameItem>? retainedItems = null)
	{
		bool Retained(IGameItem item) => retainedItems?.Contains(item) == true;
		foreach (var item in _heldItems.Select(x => x.Item1).Where(x => !Retained(x)).Distinct().ToList())
		{
			var holdable = item.GetItemType<IHoldable>();
			if (holdable is not null)
			{
				holdable.HeldBy = null;
			}
		}

		foreach (var item in _wieldedItems.Select(x => x.Item1).Where(x => !Retained(x)).Distinct().ToList())
		{
			var holdable = item.GetItemType<IHoldable>();
			if (holdable is not null)
			{
				holdable.HeldBy = null;
			}

			var wieldable = item.GetItemType<IWieldable>();
			if (wieldable is not null)
			{
				wieldable.PrimaryWieldedLocation = null;
			}
		}

		foreach (var item in _wornItems.Select(x => x.Item).Where(x => !Retained(x)).Distinct().ToList())
		{
			var holdable = item.GetItemType<IHoldable>();
			if (holdable is not null)
			{
				holdable.HeldBy = null;
			}

			item.GetItemType<IWearable>()?.UpdateWear(null, null);
		}

		_heldItems.RemoveAll(x => !Retained(x.Item1));
		_wieldedItems.RemoveAll(x => !Retained(x.Item1));
		_wornItems.RemoveAll(x => !Retained(x.Item));
		_carriedItems.RemoveAll(x => !Retained(x));
		InventoryChanged = true;
		RecalculateItemHelpers();
	}

	private void ClearImplantsAndProsthetics()
	{
		foreach (var implant in _implants.ToList())
		{
			implant.RemoveImplant();
		}

		foreach (var prosthetic in _prosthetics.ToList())
		{
			prosthetic.RemoveProsthetic();
		}

		_implants.Clear();
		_prosthetics.Clear();
		ImplantsChanged = true;
		ProstheticsChanged = true;
		RecalculateItemHelpers();
	}

	private void DropTransferredItem(IGameItem item)
	{
		var holdable = item.GetItemType<IHoldable>();
		if (holdable is not null)
		{
			holdable.HeldBy = null;
		}

		item.GetItemType<IWearable>()?.UpdateWear(null, null);
		var wieldable = item.GetItemType<IWieldable>();
		if (wieldable is not null)
		{
			wieldable.PrimaryWieldedLocation = null;
		}

		item.Drop(Location);
		item.RoomLayer = RoomLayer;
		if (Location is not null)
		{
			item.InsertAtSource(Actor);
		}
	}

	private void ResetDormantFormState(BodySwitchTraumaMode traumaMode)
	{
		EndStaminaTick(true);
		EndDrugTick();
		EndHealthTick();
		CacheScheduledEffects();
		Gameworld.Scheduler.Destroy(this);
		_breathingStrategy = new NonBreather();
		if (traumaMode == BodySwitchTraumaMode.Transfer)
		{
			ClearTransferableEffects();
		}
		else
		{
			ClearRestraintEffects();
		}

		ClearDirectInventoryState();

		if (traumaMode == BodySwitchTraumaMode.Transfer)
		{
			ClearImplantsAndProsthetics();
			_wounds.Clear();
			_partInfections.Clear();
			_scars.Clear();
			_tattoos.Clear();
			_severedRoots.Clear();
			_activeDrugDosages.Clear();
			_latentDrugDosages.Clear();
			DrugsChanged = true;
			RecalculatePartsAndOrgans();
			ReevaluateLimbAndPartDamageEffects();
			TotalBloodVolumeLitres = MudSharp.Character.Character.TotalBloodVolume(Actor);
			BaseLiverAlcoholRemovalKilogramsPerHour = MudSharp.Character.Character.LiverFunction(Actor);
			_currentBloodVolumeLitres = TotalBloodVolumeLitres;
			HeldBreathTime = TimeSpan.Zero;
			MaximumStamina = MudSharp.Character.Character.BaseMaximumStaminaFor(Actor);
			_currentStamina = MaximumStamina;
			CurrentExertion = ExertionLevel.Rest;
			LongtermExertion = ExertionLevel.Rest;
			StaminaChanged = true;
			ExecuteWithSuppressedHealthFeedback(() =>
			{
				CalculateOrganFunctions(true);
				ReevaluateLimbAndPartDamageEffects();
			});
		}

		QuitBodyItems();

		Changed = true;
	}
}
