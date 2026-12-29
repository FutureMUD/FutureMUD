#nullable enable

using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Effects.Concrete;
using MudSharp.Form.Material;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.Magic;
using MudSharp.Work.Projects.ConcreteTypes;
using System;
using System.Linq;

namespace MudSharp.RPG.Influences;

internal sealed partial class InfluenceService
{
	internal bool KnowsPractice(ICharacter actor, MagicSpell spell) =>
		Find(spell.InfluenceScale) is { Active: true, Rules.Devotion: { } devotion } scale && scale.Applies(actor) &&
		devotion.Spells.TryGetValue(spell.Id, out var practice) &&
		devotion.Lessons.TryGetValue(practice.LessonProjectId, out var lesson) &&
		Knows(actor, lesson.KnowledgeId) && Permitted(actor, practice.AuthorityProgId);

	private static bool Together(ICharacter caster, ICharacter patient) =>
		ReadyParticipant(patient) && caster.Location == patient.Location && caster.RoomLayer == patient.RoomLayer &&
		LocalProjectSpatialRules.IsAtSite(RouteSpatialService.Instance.GetEffectiveLocation(caster), patient);

	internal bool CanPractise(ICharacter caster, MagicSpell spell, IPerceivable? target)
	{
		if (!ReadyParticipant(caster) || !spell.HasLegacyRoute(caster) ||
		    Find(spell.InfluenceScale) is not { Active: true, Rules.Devotion: { } devotion } scale ||
		    !devotion.Spells.TryGetValue(spell.Id, out var practice) ||
		    TryGet(scale, Id(caster), caster) is not { } leader ||
		    !Projection(scale, leader, Now).Ready($"spell/{spell.Id}") ||
		    ReserveBalance(leader.Id, devotion.ResourceId) < practice.Cost) return false;

		if (practice.Protection is not { } protection)
			return target is IGameItem vessel && InfluenceDose.Convert(caster, vessel, practice, out _).Allowed;

		return target is ICharacter patient && Together(caster, patient) && scale.Applies(patient) &&
		       (Id(caster) != Id(patient) || ReferenceEquals(caster, patient)) &&
		       TryGet(scale, Id(patient), patient) is { } person &&
		       !Projection(scale, person, Now).ProtectionUntil.ContainsKey(protection);
	}

	internal void BeginPractice(ICharacter caster, MagicSpell spell, IPerceivable target)
	{
		var scale = Find(spell.InfluenceScale)!;
		var practice = scale.Rules.Devotion!.Spells[spell.Id];
		var revision = scale.Row.Revision;
		var operation = $"practice/{Guid.NewGuid():N}";
		var first = Link(caster);
		var recipient = target as ICharacter ?? caster;
		var second = Link(recipient);
		var contents = string.Empty;
		var expiry = Now.AddSeconds(Math.Max(60, practice.PreparationSeconds + 10));
		if (first is null || second is null || caster.IsBlocked("general").Truth) return;

		void Finish()
		{
			try
			{
				if (!scale.Active || revision != scale.Row.Revision || Now > expiry ||
				    !ReferenceEquals(first, Link(caster)) || !ReferenceEquals(second, Link(recipient)) ||
				    !spell.CharacterCanCast(caster, target) ||
				    caster.CombinedEffectsOfType<MudSharp.Effects.Interfaces.IMindImpairmentEffect>().Any(x => x.Applies()) ||
				    _store.Receipt(scale.Row.Id, operation) is not null ||
				    !PayForPractice(scale, practice, caster, recipient, target as IGameItem, contents, operation, spell.Id))
				{
					caster.OutputHandler.Send("The conditions have changed. Begin again.");
					return;
				}

				caster.OutputHandler.Send(practice.Success);
				if (caster != recipient) recipient.OutputHandler.Send(practice.Success);
			}
			catch (Exception ex) when (ex is InvalidOperationException or System.Data.Common.DbException or
			                          Microsoft.EntityFrameworkCore.DbUpdateException)
			{
				caster.OutputHandler.Send("The result could not be confirmed. Ask staff to check the record.");
				_world.SystemMessage($"Check service operation {operation} ({ex.GetType().Name}).", true);
			}
		}

		if (target is IGameItem vessel)
		{
			if (!InfluenceDose.Convert(caster, vessel, practice, out var initial).Allowed) return;
			contents = initial!.OriginalContents;
			caster.OutputHandler.Send($"You begin {spell.Name.ColourName()} over {vessel.HowSeen(caster)}.");
			caster.AddEffect(new RiteAction(caster, vessel, Finish, "performing a rite", "performing a rite over $1"),
				TimeSpan.FromSeconds(practice.PreparationSeconds));
			return;
		}

		if (ReferenceEquals(caster, recipient))
		{
			Finish();
			return;
		}

		caster.OutputHandler.Send($"You offer {spell.Name.ColourName()} to {recipient.HowSeen(caster)}.");
		recipient.OutputHandler.Send($"{caster.HowSeen(recipient, true)} offers you {spell.Name.ColourName()}. " +
		                             $"Type {"accept prayer".ColourCommand()} within a minute to accept.");
		recipient.AddEffect(new Accept(recipient, new GenericProposal
		{
			DescriptionString = $"accepting {spell.Name}", Keywords = ["prayer"],
			AcceptAction = _ => Finish(),
			RejectAction = _ => caster.OutputHandler.Send("The offer was declined."),
			ExpireAction = () => caster.OutputHandler.Send("The offer has expired.")
		}), TimeSpan.FromMinutes(1));
	}

	private bool PayForPractice(Scale scale, ServicePractice practice, ICharacter caster, ICharacter recipient,
		IGameItem? vessel, string contents, string operation, long spellId)
	{
		using var environment = vessel is null ? null : EnvironmentalExposureService.Changing(vessel);
		if (vessel is not null) _world.SaveManager.Flush();
		var person = Get(scale, Id(caster));
		var patient = Get(scale, Id(recipient));
		var now = Now;
		Settle(scale, person, now);
		if (person != patient) Settle(scale, patient, now);
		var cooldown = $"spell/{spellId}";
		if (!person.State.Ready(cooldown)) return false;
		var leader = person.State.Copy();
		var next = person == patient ? leader : patient.State.Copy();
		InfluenceDose? dose = null;
		if (practice.Protection is { } key)
		{
			if (next.ProtectionUntil.ContainsKey(key)) return false;
			var protection = scale.Rules.Protections[key];
			next.ProtectionUntil[key] = checked(next.Age + protection.Seconds!.Value * TimeSpan.TicksPerSecond);
		}
		else if (vessel is null || !InfluenceDose.Convert(caster, vessel, practice, out dose).Allowed ||
		         dose!.OriginalContents != contents) return false;

		if (_world.MagicResources.Get(scale.Rules.Devotion!.ResourceId) is not { IsServiceReserve: true } resource)
			return false;
		var balance = ReserveBalance(person.Id, resource.Id);
		if (!double.IsFinite(balance) || balance < practice.Cost) return false;
		leader.Spend(cooldown, practice.CooldownSeconds);
		var receipt = Receipt(scale, operation, "practice", person.Id,
			new InfluenceAudit(cooldown, practice.Success, Source: $"{balance:R} to {balance - practice.Cost:R}"),
			patient.Id, caster.Location.Id);
		Commit(scale, receipt, person == patient ? [(person, leader)] : [(person, leader), (patient, next)], dose,
			[new ReserveChange(person.Id, resource, balance, balance - practice.Cost)]);
		return true;
	}

	public bool ReactsToLiquid(long liquidId) =>
		_scales.Values.Any(x => x.Active && x.Rules.Devotion?.Contact is { Enabled: true } contact &&
		                        contact.LiquidId == liquidId);

	private bool Susceptible(ICharacter actor, decimal present, ServiceContact contact) =>
		present <= contact.Threshold || contact.SusceptibleProgId.HasValue && Permitted(actor, contact.SusceptibleProgId);

	public void LiquidContact(ICharacter actor, long liquidId, double volume)
	{
		if (!Live(actor) || !double.IsFinite(volume) || volume <= 0) return;
		foreach (var scale in _scales.Values)
		{
			if (!scale.Active || scale.Rules.Devotion?.Contact is not { Enabled: true } contact || contact.LiquidId != liquidId ||
			    Inspect(actor, scale.Row.Name) is not { } reading || !Susceptible(actor, reading.Present, contact)) continue;
			ContactDamage(scale, actor, contact, volume);
		}
	}

	private static void ContactDamage(Scale scale, ICharacter actor, ServiceContact contact, double volume)
	{
		// Explicit contact reactions have their own dose. Neither a site's injury clock nor a treatment
		// recalculation is involved. The per-delivery ceiling bounds an immersion or very large spill.
		var amount = contact.Damage * Math.Min(1.0, volume / contact.Volume);
		actor.OutputHandler.Send(contact.Warning);
		InfluenceDamage.Apply(actor, scale.Row.Id, $"liquid-{contact.LiquidId}",
			new InfluenceConflict(new(), new(), contact.Warning, DamageType: contact.DamageType, Damage: amount,
				Pain: amount, RecordOnly: false));
	}
}
