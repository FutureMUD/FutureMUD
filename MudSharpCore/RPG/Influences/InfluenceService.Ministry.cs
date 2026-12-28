#nullable enable

using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.GameItems;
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

	internal InfluenceResult BeginMinistry(Scale scale, ICharacter leader, string key, string token)
	{
		if (!scale.Active || !scale.Applies(leader) || !scale.Rules.Rites.TryGetValue(key, out var rite) ||
		    !IsMinistry(rite) || !KnowsRite(leader, rite))
			return InfluenceResult.No("You do not know a usable rite by that name.");
		IPerceivable? target = string.IsNullOrWhiteSpace(token) ? null :
			rite.Kind == InfluenceRiteKind.CharacterMinistry ? leader.TargetActor(token) : leader.TargetLocalItem(token);
		if (target is null)
			return InfluenceResult.No(rite.Kind == InfluenceRiteKind.CharacterMinistry
				? "Choose one person here to attend." : "Choose one visible item here to attend.");
		var result = PrepareMinistry(scale, leader, key, target, out var finish);
		if (!result.Success || finish is null) return result;
		leader.AddEffect(new RiteAction(leader, target, () =>
		{
			var outcome = finish();
			leader.OutputHandler.Send(outcome.Success ? outcome.Message : outcome.Message.ColourError());
		}, "performing a rite", "performing a rite for $1"), TimeSpan.FromSeconds(rite.DurationSeconds));
		return InfluenceResult.Yes($"You begin the rite for {target.HowSeen(leader)}.");
	}

	internal InfluenceResult PrepareMinistry(Scale scale, ICharacter leader, string key, IPerceivable target,
		out Func<InfluenceResult>? finish)
	{
		finish = null;
		if (_world is not IInfluenceMinistryRegistry registry || !scale.Active || !scale.Applies(leader) ||
		    !scale.Rules.Rites.TryGetValue(key, out var rite) || !IsMinistry(rite) || !KnowsRite(leader, rite) ||
		    Link(leader) is not { } officiant || !AtMinistry(leader, rite, target))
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
		finish = () =>
		{
			if (ended) return InfluenceResult.No("That rite has ended.");
			ended = true;
			if (!scale.Active || scale.Row.Revision != revision || !scale.Applies(leader) ||
			    !ReferenceEquals(officiant, Link(leader)) ||
			    target is ICharacter current && !ReferenceEquals(patient, Link(current)) ||
			    !AtMinistry(leader, rite, target) || !KnowsRite(leader, rite))
				return InfluenceResult.No("The rite was interrupted.");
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
	private sealed class RiteAction : CharacterActionWithTarget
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
}
