#nullable enable

using System;
using System.Runtime.CompilerServices;
using MudSharp.Character;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.Events;
using MudSharp.Framework;
using MudSharp.Framework.Diagnostics;
using MudSharp.FutureProg;
using MudSharp.NPC.AI.Groups;

namespace MudSharp.NPC.AI;

/// <summary>One synchronous behaviour evaluation, including its candidate searches.</summary>
internal sealed class PeriodicAiDecision(IFuturemud world, RuntimeProgCallback kind, IFrameworkItem owner,
	IArtificialIntelligence? ai = null)
{
	[ThreadStatic]
	private static PeriodicAiDecision? _current;

	private WorldProgCallback? _budget;
	private static readonly ConditionalWeakTable<IFutureProg, Warning> Warnings = new();

	private sealed class Warning
	{
		public long Next;
	}

	private sealed class DecisionStoppedException : Exception;

	internal static bool HandleEvent(IArtificialIntelligence ai, EventType type, dynamic[] arguments)
	{
		if (type is not (EventType.FiveSecondTick or EventType.TenSecondTick or EventType.MinuteTick or EventType.HourTick)
		    || arguments.Length == 0 || arguments[0] is not ICharacter actor)
		{
			if (_current is null) return ai.HandleEvent(type, arguments);

			// Native actions can synchronously raise unrelated AI events.
			var previous = _current;
			_current = null;
			try { return ai.HandleEvent(type, arguments); }
			finally { _current = previous; }
		}

		return new PeriodicAiDecision(actor.Gameworld, RuntimeProgCallback.NpcDecision, actor, ai)
			.Run(() => ai.HandleEvent(type, arguments));
	}

	internal static void Wander(IArtificialIntelligence ai, ICharacter actor, Action<ICharacter> evaluate)
	{
		Delayed(ai, actor, evaluate, RuntimeProgCallback.NpcWander);
	}

	internal static void Delayed(IArtificialIntelligence ai, ICharacter actor, Action<ICharacter> evaluate,
		RuntimeProgCallback callback = RuntimeProgCallback.NpcDecision)
	{
		if (actor is not IArtificialIntelligenceControlledCharacter controlled ||
		    !controlled.AIs.Any(x => ReferenceEquals(x, ai)) ||
		    (actor.State & (CharacterState.Dead | CharacterState.Stasis)) != 0 ||
		    actor.Movement is not null || actor.Combat is not null || actor.EffectsOfType<IPauseAIEffect>().Any() ||
		    actor.EffectsOfType<PerformanceClaimEffect>().Any())
		{
			return;
		}

		new PeriodicAiDecision(actor.Gameworld, callback, actor, ai)
			.Run(() => { evaluate(actor); return true; });
	}

	internal static void Group(IFuturemud world, IGroupAI group, Action<IGroupAI> behaviour)
	{
		new PeriodicAiDecision(world, RuntimeProgCallback.GroupDecision, group)
			.Run(() => { behaviour(group); return true; });
	}

	private bool Run(Func<bool> evaluate)
	{
		var previous = _current;
		_current = this;
		try
		{
			return evaluate();
		}
		catch (DecisionStoppedException)
		{
			// A failed ordinary AI must not select a lower priority fallback this tick.
			return true;
		}
		finally
		{
			_current = previous;
		}
	}

	internal static PeriodicAiDecision? Current => _current;

	internal bool Evaluate(IFutureProg prog, bool defaultIfNull, object[] arguments)
	{
		_budget ??= new WorldProgCallback(TimeProvider.System);
		try
		{
			if (_budget.TryPredicate(world, kind, prog, out var result, arguments))
			{
				return (bool?)result ?? defaultIfNull;
			}
		}
		catch (Exception ex) when (ex is not WorldProgCallback.CallbackStoppedException)
		{
			throw Failure(prog, ex.GetType().Name);
		}

		throw Failure(prog, "failed or exceeded the decision budget");
	}

	private DecisionStoppedException Failure(IFutureProg prog, string reason)
	{
		var warning = Warnings.GetOrCreateValue(prog);
		var now = Environment.TickCount64;
		if (now >= warning.Next)
		{
			warning.Next = now + 60_000;
			var subject = owner is ICharacter actor
				? $"character #{actor.Id} instance #{actor.InstanceId} AI #{ai?.Id}"
				: $"group #{owner.Id}";
			world.DebugMessage($"{kind} stopped for {subject}. Prog #{prog.Id} ({prog.FunctionName}) {reason}. " +
			                   "Will retry on the next normal decision. Further warnings suppressed for one minute.");
		}

		return new DecisionStoppedException();
	}
}

internal static class AiPredicateExtensions
{
	internal static bool ExecuteDecision(this IFutureProg prog, params object[] arguments) =>
		PeriodicAiDecision.Current?.Evaluate(prog, false, arguments) ?? prog.ExecuteBool(arguments);

	internal static bool ExecuteDecision(this IFutureProg prog, bool defaultIfNull, params object[] arguments) =>
		PeriodicAiDecision.Current?.Evaluate(prog, defaultIfNull, arguments) ?? prog.ExecuteBool(defaultIfNull, arguments);

	internal static bool? ExecuteGroupDecision(this IFutureProg prog, params object[] arguments) =>
		PeriodicAiDecision.Current?.Evaluate(prog, false, arguments) ?? prog.Execute<bool?>(arguments);
}
