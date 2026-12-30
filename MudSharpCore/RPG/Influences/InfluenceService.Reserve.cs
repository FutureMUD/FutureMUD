#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Character;
using MudSharp.Database;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.GameItems.Prototypes;
using MudSharp.Magic;
using MudSharp.Magic.SpellTriggers;
using MudSharp.Models;
using MudSharp.RPG.Merits.Interfaces;
using MudSharp.Work.Projects;
using MudSharp.Work.Projects.ConcreteTypes;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MudSharp.RPG.Influences;

internal sealed partial class InfluenceService
{
	private void CheckDevotion(InfluenceDevotion devotion, Scale? current)
	{
		static bool MeasuresTime(IProject project, double hours) =>
			project.Phases.ToArray() is [var phase] &&
			phase.LabourRequirements.ToArray() is [{ IsMandatoryForProjectCompletion: true,
				MaximumSimultaneousWorkers: 1 } task] &&
			Math.Abs(task.TotalProgressRequired - hours) < 1e-8 && !phase.MaterialRequirements.Any();

		if (_world.MagicResources.Get(devotion.ResourceId) is not { IsServiceReserve: true } ||
		    _scales.Values.Any(x => x != current && x.Rules.Devotion?.ResourceId == devotion.ResourceId))
			throw new ArgumentException("The service reserve must be private and owned by one scale.");
		if (_scales.Values.Any(x => x != current && x.Rules.Devotion is { } other &&
		    other.Deliveries.Keys.Any(devotion.Deliveries.ContainsKey)))
			throw new ArgumentException("A delivery craft can serve only one influence scale.");

		foreach (var (project, lesson) in devotion.Lessons)
		{
			CheckPermission(lesson.EligibilityProgId);
			CheckPermission(lesson.AlternativeProgId);
			if (_world.Projects.Get(project) is not PersonalProject study || !MeasuresTime(study, lesson.MinimumHours) ||
			    _world.Knowledges.Get(lesson.KnowledgeId) is null ||
			    _world.Merits.Get(lesson.MeritId) is not IMagicCapabilityMerit ||
			    lesson.SkillId.HasValue && _world.Traits.Get(lesson.SkillId.Value) is null)
				throw new ArgumentException($"Unknown lesson, merit, knowledge or skill for project #{project}.");
		}

		foreach (var (id, practice) in devotion.Spells)
		{
			CheckPermission(practice.AuthorityProgId);
			var lesson = devotion.Lessons[practice.LessonProjectId];
			if (_world.MagicSpells.Get(id) is not Magic.MagicSpell spell || !spell.ReadyForGame ||
			    !string.Equals(spell.InfluenceScale, current?.Row.Name, StringComparison.OrdinalIgnoreCase) ||
			    _world.Merits.Get(lesson.MeritId) is not IMagicCapabilityMerit merit ||
			    !merit.Capabilities.Any(x => x.School == spell.School) ||
			    (practice.Protection is null
				    ? spell.Trigger is not CastingTriggerItem ||
				      practice.VesselPrototypeId is { } vessel && _world.ItemProtos.Get(vessel) is null ||
				      _world.Liquids.Get(practice.InputLiquidId!.Value) is null ||
				      _world.Liquids.Get(practice.OutputLiquidId!.Value) is null
				    : spell.Trigger is not CastingTriggerCharacter))
				throw new ArgumentException($"Check service spell #{id}, its school, trigger and supplies.");
		}

		foreach (var (id, shift) in devotion.Shifts)
		{
			if (_world.Projects.Get(id) is not LocalProject job || !MeasuresTime(job, shift.MinimumHours) ||
			    shift.RoomIds.Any(room => _world.Rooms.Get(room) is null))
				throw new ArgumentException($"Check service project #{id} and its work sites.");
		}

		foreach (var (id, order) in devotion.Deliveries)
		{
			// A unit of ordered work must retain its own identity from issue through handover.
			if (_world.Crafts.Get(id) is null || _world.ItemProtos.Get(order.ProductId) is not { } product ||
			    product.IsItemType<StackableGameItemComponentProto>() ||
			    order.SourceRooms.Concat(order.Destinations.Values).Any(room => _world.Rooms.Get(room) is null))
				throw new ArgumentException($"Check service craft #{id}, its non-stacking product and rooms.");
		}

		if (devotion.Contact is not { } contact) return;
		CheckPermission(contact.SusceptibleProgId);
		if (_world.Liquids.Get(contact.LiquidId) is null)
			throw new ArgumentException("Unknown contact liquid.");
	}

	// A single SaveChanges owns the character revision, the unique incident and the balance.
	// Ordinary deferred magic saves deliberately skip this row, including on secondary bodies.
	private sealed record ReserveChange(long Owner, IMagicResource Resource, double Before, double After)
	{
		internal void Write(FuturemudDatabaseContext db)
		{
			var row = db.CharactersMagicResources.SingleOrDefault(x =>
				x.CharacterId == Owner && x.MagicResourceId == Resource.Id);
			if ((row?.Amount ?? 0) != Before || !double.IsFinite(After) || After < 0)
				throw new InvalidOperationException("The reserve changed before commitment.");
			if (row is null)
			{
				row = new CharactersMagicResources { CharacterId = Owner, MagicResourceId = Resource.Id };
				db.CharactersMagicResources.Add(row);
			}

			row.Amount = After;
		}
	}

	private double ReserveBalance(long owner, long resource) => _store.Read(db =>
		db.CharactersMagicResources.AsNoTracking()
			.Where(x => x.CharacterId == owner && x.MagicResourceId == resource)
			.Select(x => x.Amount)
			.SingleOrDefault());

	private void Publish(ReserveChange reserve)
	{
		if (!_present.TryGetValue(reserve.Owner, out var links)) return;
		foreach (var link in links)
		{
			if (link.Actor is Character.Character actor) actor.PublishServiceReserve(reserve.Resource, reserve.After);
			if (link.Actor.Identity is Character.Character owner) owner.PublishServiceReserve(reserve.Resource, reserve.After);
		}
	}

	private static string Slot(string kind, long definition, long place, int seconds, DateTime now) =>
		$"{kind}/{definition}/{place}/{now.Ticks / (seconds * TimeSpan.TicksPerSecond)}";

	private static bool ServiceStorageFailure(Exception ex) =>
		ex is InvalidOperationException or System.Data.Common.DbException or DbUpdateException or TimeoutException;

	private bool CompleteWork(Scale scale, ICharacter worker, string slot, string work, int units, string message)
	{
		var actorId = Id(worker);
		if (!scale.Active || !Live(worker) || !scale.Applies(worker) || _store.Receipt(scale.Row.Id, slot) is not null ||
		    _store.Receipt(scale.Row.Id, work) is not null) return false;
		var rules = scale.Rules.Devotion!;
		if (_world.MagicResources.Get(rules.ResourceId) is not { IsServiceReserve: true } resource) return false;
		var person = Get(scale, actorId, worker);
		var now = Now;
		Settle(scale, person, now);
		var next = person.State.Copy();
		var balance = ReserveBalance(actorId, resource.Id);
		var service = next.Service ??= new ServiceRecord();
		var after = service.Credit(rules, now, units, balance, resource.ResourceCap(worker));
		var audit = new InfluenceAudit(work, message, Source: $"{units} units, {balance:R} to {after:R}");
		var receipt = Receipt(scale, slot, "service", actorId, audit, actorId, worker.Location.Id);
		var consumed = Receipt(scale, work, "completion", actorId, new InfluenceAudit(slot, message), actorId);
		Commit(scale, receipt, [(person, next)], reserves: [new ReserveChange(actorId, resource, balance, after)],
			additional: [consumed]);
		worker.OutputHandler.Send(message);
		return true;
	}

	public bool TracesProducts(long craftId) =>
		_scales.Values.Any(scale => scale.Active && scale.Rules.Devotion?.Deliveries.ContainsKey(craftId) == true);

	private InfluenceCheck CheckDelivery(Scale scale, ServiceDelivery order, InfluenceWork work)
	{
		if (!scale.Active || !Permanent(work.Site) || !order.SourceRooms.Contains(work.Site!.Id))
			return InfluenceCheck.Refuse("These supplies must be prepared at an issuing site.");
		if (!work.Starting) return InfluenceCheck.Pass;
		var now = Now;
		return order.Destinations.Keys.Any(id =>
			_store.Receipt(scale.Row.Id, Slot("order", work.DefinitionId, id, order.PeriodSeconds, now)) is null)
			? InfluenceCheck.Pass
			: InfluenceCheck.Refuse("All the current orders for these supplies have already been filled.");
	}

	public void RecordProducts(long craftId, ICharacter worker, IReadOnlyList<IGameItem> released)
	{
		if (!Live(worker) || worker.Location is null) return;
		foreach (var scale in _scales.Values)
		{
			if (!scale.Active || scale.Rules.Devotion is not { } service ||
			    !service.Deliveries.TryGetValue(craftId, out var order) ||
			    !order.SourceRooms.Contains(worker.Location.Id) || !scale.Applies(worker)) continue;
			var items = released.Where(x => x.Prototype.Id == order.ProductId && !x.Deleted && !x.Destroyed).ToList();
			if (items.Count != 1) continue;
			var item = items[0];
			try
			{
				_world.SaveManager.Flush();
				var key = $"issue/{craftId}/{item.Id}";
				if (item.Id <= 0 || _store.Receipt(scale.Row.Id, key) is not null) continue;
				_store.Commit([], [], [Receipt(scale, key, "issue", Id(worker),
					new InfluenceAudit(key, "Issued for delivery."), Id(worker), worker.Location.Id)]);
			}
			catch (Exception ex) when (ServiceStorageFailure(ex))
			{
				// The native craft has released the product. Its completion hook must still run.
				_world.SystemMessage($"Check issue/{craftId}/{item.Id} ({ex.GetType().Name}).", true);
			}
		}
	}

	public void ReceiveDelivery(ICharacter worker, IGameItem item, IGameItem destination)
	{
		if (worker.Location is null || !ReferenceEquals(item.ContainedIn, destination) ||
		    !ReferenceEquals(destination.Location, worker.Location) || destination.RoomLayer != worker.RoomLayer) return;
		foreach (var scale in _scales.Values)
		{
			if (!scale.Active || scale.Rules.Devotion is not { } devotion) continue;
			foreach (var (craftId, order) in devotion.Deliveries)
			{
				if (order.ProductId != item.Prototype.Id ||
				    order.Destinations.GetValueOrDefault(destination.Id) != worker.Location.Id) continue;
				try
				{
					var issue = _store.Receipt(scale.Row.Id, $"issue/{craftId}/{item.Id}");
					if (issue is null || order.MakerOnly && issue.CharacterId != Id(worker) ||
					    issue.RecordedUtc > Now || Now - issue.RecordedUtc >= TimeSpan.FromSeconds(order.PeriodSeconds)) continue;
					_world.SaveManager.Flush();
					if (!ReferenceEquals(item.ContainedIn, destination) || item.Deleted || item.Destroyed) return;
					var slot = Slot("order", craftId, destination.Id, order.PeriodSeconds, Now);
					CompleteWork(scale, worker, slot, $"delivery/{item.Id}", order.Units, order.Completion);
				}
				catch (Exception ex) when (ServiceStorageFailure(ex))
				{
					// The transfer already happened. Leave the native witness and inventory checks intact.
					_world.SystemMessage($"Check delivery/{item.Id} for #{Id(worker)} ({ex.GetType().Name}).", true);
				}
				return;
			}
		}
	}
}
