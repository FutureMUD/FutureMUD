#nullable enable

namespace MudSharp.Effects.Concrete;

internal sealed record NpcReview(string Id, string Kind, DateTime Due, DateTime Expires);

public sealed partial class NpcEmbodiedIntentEffect
{
	// The marker shares the tier charge commit. An interrupted queue entry is still due,
	// while an uncertain provider result after submission cannot trigger the same alarm twice.
	internal DateTime LastReviewUtc { get; private set; }
	internal DateTime ReviewQuietUntil { get; private set; }
	internal static readonly TimeSpan ReviewGrace = TimeSpan.FromMinutes(30);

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
