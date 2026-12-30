#nullable enable

using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.Magic.Powers;
using MudSharp.Work.Projects.ConcreteTypes;
using System;
using System.Linq;

namespace MudSharp.RPG.Influences;

internal sealed partial class InfluenceService
{
	internal static bool IsMinistry(InfluenceRite rite) =>
		rite.Kind is InfluenceRiteKind.CharacterMinistry or InfluenceRiteKind.ItemMinistry;

	private static bool AtMinistry(ICharacter leader, InfluenceRite rite, IPerceivable target)
	{
		if (!ReadyParticipant(leader) || leader.Location is not { } room ||
		    !ReferenceEquals(target.Location, room) || target.RoomLayer != leader.RoomLayer) return false;
		var site = RouteSpatialService.Instance.GetEffectiveLocation(leader);
		return (rite.Kind, target) switch
		{
			// An unconscious patient can receive ministry. A death during it cancels the action.
			(InfluenceRiteKind.CharacterMinistry, ICharacter person) => Id(person) != Id(leader) && Live(person) &&
				person.Movement is null && LocalProjectSpatialRules.IsAtSite(site, person),
			(InfluenceRiteKind.ItemMinistry, IGameItem item) => item.Id > 0 &&
				LocalProjectSpatialRules.GameItemsAtSite(site).Any(x => ReferenceEquals(x, item)),
			_ => false
		};
	}

	internal InfluenceResult BeginMinistry(Scale scale, ICharacter leader, string key, string token,
		Func<IPerceivable, bool>? powerCheck = null, MinistryEchoes? echoes = null)
	{
		if (!scale.Active || !scale.Applies(leader) || !scale.Rules.Rites.TryGetValue(key, out var rite) ||
		    !IsMinistry(rite) || !KnowsRite(leader, rite))
			return InfluenceResult.No("You do not know a usable rite by that name.");
		IPerceivable? target = string.IsNullOrWhiteSpace(token) ? null :
			rite.Kind == InfluenceRiteKind.CharacterMinistry ? leader.TargetActor(token) : leader.TargetLocalItem(token);
		if (target is null)
			return InfluenceResult.No(rite.Kind == InfluenceRiteKind.CharacterMinistry
				? "Choose one person here to attend." : "Choose one visible item here to attend.");
		var result = PrepareMinistry(scale, leader, key, target, out var finish, out var current, powerCheck);
		if (!result.Success || finish is null || current is null) return result;
		void Complete()
		{
			var outcome = finish();
			if (outcome.Success && MinistryEchoes.Emit(leader, target, echoes?.End)) return;
			if (!outcome.Success) MinistryEchoes.Emit(leader, target, echoes?.Cancel);
			leader.OutputHandler.Send(outcome.Success ? outcome.Message : outcome.Message.ColourError());
		}

		var action = new MinistryAction(leader, target, Complete, current, rite.DurationSeconds, echoes);
		leader.AddEffect(action, action.NextDelay);
		return InfluenceResult.Yes(MinistryEchoes.Emit(leader, target, echoes?.Start)
			? string.Empty : $"You begin the rite for {target.HowSeen(leader)}.");
	}

	internal InfluenceResult PrepareMinistry(Scale scale, ICharacter leader, string key, IPerceivable target,
		out Func<InfluenceResult>? finish, Func<IPerceivable, bool>? powerCheck = null) =>
		PrepareMinistry(scale, leader, key, target, out finish, out _, powerCheck);

	private InfluenceResult PrepareMinistry(Scale scale, ICharacter leader, string key, IPerceivable target,
		out Func<InfluenceResult>? finish, out Func<bool>? current, Func<IPerceivable, bool>? powerCheck)
	{
		finish = null;
		current = null;
		if (_world is not IInfluenceMinistryRegistry registry || !scale.Active || !scale.Applies(leader) ||
		    !scale.Rules.Rites.TryGetValue(key, out var rite) || !IsMinistry(rite) || !KnowsRite(leader, rite) ||
		    Link(leader) is not { } officiant || !AtMinistry(leader, rite, target) || powerCheck?.Invoke(target) == false)
			return InfluenceResult.No("You cannot perform that rite here.");

		var patient = target is ICharacter person ? Link(person) : null;
		if (target is ICharacter && patient is null) return InfluenceResult.No("That person is no longer here.");
		var revision = scale.Row.Revision;
		if (!registry.TryBegin(leader, key, target, out var episode, out var refusal))
			return InfluenceResult.No(refusal);
		if (string.IsNullOrWhiteSpace(episode)) return InfluenceResult.No("There is no current case for that rite.");

		// Keep the exact case resolved at the beginning. Never discover a fresh case at the final response.
		var operation = Guid.NewGuid().ToString("N");
		var ended = false;
		bool StillPresent() => scale.Active && scale.Row.Revision == revision && scale.Applies(leader) &&
			ReferenceEquals(officiant, Link(leader)) &&
			(target is not ICharacter person || ReferenceEquals(patient, Link(person))) &&
			AtMinistry(leader, rite, target) && KnowsRite(leader, rite) && powerCheck?.Invoke(target) != false;
		current = StillPresent;
		finish = () =>
		{
			if (ended) return InfluenceResult.No("That rite has ended.");
			ended = true;
			if (!StillPresent()) return InfluenceResult.No("The rite was interrupted.");
			try
			{
				return registry.TryComplete(leader, key, target, episode, operation, out var reason)
					? InfluenceResult.Yes("You complete the rite.")
					: InfluenceResult.No(reason);
			}
			catch (Exception ex) when (ex is InvalidOperationException or System.Data.Common.DbException or
			                          Microsoft.EntityFrameworkCore.DbUpdateException)
			{
				_world.SystemMessage($"Check ministry {operation} ({ex.GetType().Name}).", true);
				return InfluenceResult.No("The result could not be confirmed. Ask staff to check the record.");
			}
		};
		return InfluenceResult.Yes("The rite can begin.");
	}

	// The ordinary timed target constructor subscribes to mortals and movers. Also watch
	// the item itself so taking it away and putting it back cannot preserve this action.
	private class RiteAction : CharacterActionWithTarget
	{
		public RiteAction(ICharacter leader, IPerceivable target, Action finish, string action, string description)
			: base(leader, target, _ => finish(), action, "@ stop|stops the rite", "@ cannot move during the rite.",
				["general", "movement"], description)
		{
			if (target is not IGameItem item) return;
			TargetItem = item;
			SetupEventHandlers();
		}
	}

	// Keep one cancellable action and one scheduled wake-up. A step never commits the
	// case or extends its original deadline. A late wake-up skips obsolete narration.
	private sealed class MinistryAction(ICharacter leader, IPerceivable target, Action complete,
		Func<bool> current, int seconds, MinistryEchoes? echoes)
		: RiteAction(leader, target, complete, "performing a rite", "performing a rite for $1"),
			IEffectRemovalNotification
	{
		private readonly DateTime _start = Now;
		private int _next;
		private bool _ended;
		private bool _detached;
		private int StepCount => echoes?.Steps.Count ?? 0;
		private DateTime Deadline(int index) => _start.AddSeconds(index < StepCount ? echoes!.Steps[index].Key : seconds);
		internal TimeSpan NextDelay => TimeSpan.FromTicks(Math.Max(0L, (Deadline(_next) - Now).Ticks));
		public override bool HasOwnStopEmote => echoes?.Cancel is not null && CharacterOwner.State.IsConscious();

		public override void ExpireEffect()
		{
			if (_ended || _detached) return;
			var now = Now;
			while (_next < StepCount && Deadline(_next + 1) <= now) _next++;
			if (_next == StepCount)
			{
				_ended = true;
				base.ExpireEffect();
				return;
			}

			if (!current())
			{
				CharacterOwner.RemoveEffect(this, true);
				CharacterOwner.OutputHandler.Send("The rite was interrupted.".ColourError());
				return;
			}

			var step = echoes!.Steps[_next++];
			MinistryEchoes.Emit(CharacterOwner, Target, step.Value);
			// Speech hooks can themselves interrupt the action.
			if (!_ended && !_detached)
				CharacterOwner.Gameworld.EffectScheduler.AddSchedule(new EffectSchedule(this, NextDelay));
		}

		public override void RemovalEffect()
		{
			if (_ended) return;
			_ended = true;
			base.RemovalEffect();
			MinistryEchoes.Emit(CharacterOwner, Target, echoes?.Cancel);
		}

		public void OnRemovedFromOwner()
		{
			_detached = true;
			ReleaseEventHandlers();
		}
	}
}
