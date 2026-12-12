#nullable enable

using MudSharp.Character;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Intervals;

namespace MudSharp.FutureProg;

public interface IProgSchedule : ISaveable, IFrameworkItem
{
	RecurringInterval Interval { get; }
	MudDateTime NextReferenceTime { get; }
	IFutureProg? Prog { get; }
	string? ReviewReason { get; }
	bool Acknowledge(ICharacter staff, string reason);
	bool Delete();
}
