using System.Threading;
using MudSharp.Body.Traits;

#nullable enable
namespace MudSharp.RPG.Checks;

/// <summary>Suppress native branching and improvement for one actor and check type within this scope.</summary>
internal sealed class CheckImprovementScope : IDisposable
{
	private static readonly AsyncLocal<CheckImprovementScope?> Current = new();
	private readonly CheckImprovementScope? _previous;
	private readonly ICharacter _actor;
	private readonly CheckType _type;
	public CheckImprovementScope(ICharacter actor, CheckType type = CheckType.CastSpellCheck)
	{
		_actor = actor;
		_type = type;
		_previous = Current.Value;
		Current.Value = this;
	}

	public static bool Suppresses(IPerceivableHaveTraits actor, CheckType type)
	{
		for (var scope = Current.Value; scope is not null; scope = scope._previous)
			if (scope._type == type && ReferenceEquals(scope._actor, actor)) return true;
		return false;
	}
	public void Dispose() => Current.Value = _previous;
}
