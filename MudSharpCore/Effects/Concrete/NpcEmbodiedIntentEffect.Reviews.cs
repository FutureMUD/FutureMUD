#nullable enable

namespace MudSharp.Effects.Concrete;

internal sealed record NpcReview(string Id, string Kind, DateTime Due, DateTime Expires);

public sealed partial class NpcEmbodiedIntentEffect
{
	// The reservation owns the durable receipt. This copy suppresses redundant
	// wakes without a database read, and can be rebuilt after an abrupt restart.
	internal DateTime LastReviewUtc { get; private set; }
	internal DateTime ReviewQuietUntil { get; private set; }
	internal static readonly TimeSpan ReviewGrace = TimeSpan.FromMinutes(30);

	internal void ConfirmReview(DateTime through)
	{
		if (through <= LastReviewUtc) return;
		LastReviewUtc = through;
		QueueEffectSave();
	}

	internal void DeferReviews(DateTime until)
	{
		if (until <= ReviewQuietUntil) return;
		ReviewQuietUntil = until;
		_persistencePending = true;
		Changed = true;
	}

	internal IEnumerable<NpcReview> Reviews(DateTime now)
	{
		foreach (var plan in Portfolio.Plans)
			if (plan.ReviewUtc is { } due && Eligible(due))
				yield return new(plan.Id, "objective", due, due + ReviewGrace);
		foreach (var promise in Situations(now))
			if (promise.ReviewUtc is { } due && Eligible(due))
				yield return new(promise.Id, "promise", due, promise.Expires < due + ReviewGrace ? promise.Expires : due + ReviewGrace);

		bool Eligible(DateTime due) => due > LastReviewUtc && due <= DateTime.MaxValue - ReviewGrace && due + ReviewGrace > now;
	}

	internal NpcReview[] DueReviews(DateTime now) => now < ReviewQuietUntil ? [] :
		Reviews(now).Where(x => x.Due <= now).OrderBy(x => x.Due).ThenBy(x => x.Id).ToArray();
}
