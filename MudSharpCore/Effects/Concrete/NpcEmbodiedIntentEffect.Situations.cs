#nullable enable
using System.Globalization;
using System.Text.Json;
using MudSharp.NPC.AI;

namespace MudSharp.Effects.Concrete;

internal sealed record NpcItemBarrier(long ItemId, string Reason, string Reconsider);

/// <summary>An expectation, not a source of world authority. Subject ids never leave the engine.</summary>
internal sealed record NpcSituation(string Kind, long Subject, string Topic, string Summary, string Confidence,
	string Reconsider, DateTime Recorded, DateTime Expires)
{
	internal string Id { get; init; } = NpcPortfolio.NewId('s');
	internal DateTime? ReviewUtc { get; init; }
	internal bool Active(DateTime now) => Recorded <= now && now < Expires;

	internal bool Valid =>
		NpcPortfolio.ValidId(Id, 's') && Subject > 0 && Topic.Length is > 0 and <= 40 && Topic.All(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '-') &&
		Recorded.Kind == DateTimeKind.Utc && Expires.Kind == DateTimeKind.Utc &&
		(Expires - Recorded).TotalMinutes is >= 1 and <= 120 &&
		(ReviewUtc is null || Kind == "promise" && ReviewUtc.Value.Kind == DateTimeKind.Utc &&
			ReviewUtc.Value > Recorded && ReviewUtc.Value < Expires) &&
		Summary.Length is > 0 and <= 140 && Reconsider.Length is > 0 and <= 100 &&
		!string.IsNullOrWhiteSpace(Summary) && !string.IsNullOrWhiteSpace(Reconsider) &&
		!Summary.Any(char.IsControl) && !Reconsider.Any(char.IsControl) &&
		Kind switch
		{
			"belief" => Confidence is "tentative" or "likely" or "strong",
			"promise" => Confidence == "made" && Topic == "promise",
			"obstacle" => Confidence == "observed" && NpcCapabilityRegistry.Find(Topic)?.Effect == NpcToolEffect.World,
			_ => false
		};

	internal XElement Save() => new("Situation", new XAttribute("id", Id), new XAttribute("kind", Kind), new XAttribute("subject", Subject),
		new XAttribute("topic", Topic), new XAttribute("confidence", Confidence), new XAttribute("recorded", Recorded),
		new XAttribute("expires", Expires), ReviewUtc.HasValue ? new XAttribute("review", ReviewUtc.Value) : null,
		new XElement("Summary", Summary), new XElement("Reconsider", Reconsider));

	internal static NpcSituation? Load(XElement e)
	{
		string Field(string key) => (string?)e.Attribute(key) ?? "";
		if (!long.TryParse(Field("subject"), NumberStyles.None, CultureInfo.InvariantCulture, out var subject) ||
		    !DateTime.TryParse(Field("recorded"), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var recorded) ||
		    !DateTime.TryParse(Field("expires"), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var expires))
			return null;
		var item = new NpcSituation(Field("kind"), subject, Field("topic"), (string?)e.Element("Summary") ?? "",
			Field("confidence"), (string?)e.Element("Reconsider") ?? "", recorded, expires);
		if (e.Attribute("id") is { } id) item = item with { Id = id.Value };
		if (DateTime.TryParse(Field("review"), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var due) &&
		    due.Kind == DateTimeKind.Utc && item.Kind == "promise" && due > recorded && due < expires)
			item = item with { ReviewUtc = due };
		return item.Valid ? item : null;
	}
}

public sealed partial class NpcEmbodiedIntentEffect
{
	// Separate quotas prevent repeated failures from evicting commitments.
	private const int PerKind = 3;
	private readonly List<NpcSituation> _situations = [];
	internal IEnumerable<NpcSituation> Situations(DateTime now) => _situations.Where(x => x.Active(now));

	internal void ObserveBarrier(string tool, NpcItemBarrier barrier, DateTime now) =>
		RememberSituation(new("obstacle", barrier.ItemId, tool, barrier.Reason, "observed", barrier.Reconsider,
			now, now.AddMinutes(30)));

	internal bool RecordPromise(long subject, JsonElement args, DateTime now)
	{
		if (!args.TryGetProperty("promise_action", out var field)) return true;
		var existing = Situations(now).Any(x => x.Kind == "promise" && x.Subject == subject);
		switch (field.GetString())
		{
			case "none": return !existing;
			case "keep": return existing;
			case "release" when existing:
				ForgetSituation("promise", subject, "promise", now);
				return true;
			case "replace" when existing:
			case "make" when !existing:
				break;
			default:
				return false;
		}
		var commitment = args.GetProperty("commitment").GetString()!.Trim();
		var minutes = args.GetProperty("minutes").GetInt32();
		var review = args.TryGetProperty("review_minutes", out var value) ? value.GetInt32() : 0;
		if (minutes is < 1 or > 120 || review < 0 || review >= minutes) return false;
		return RememberSituation(new NpcSituation("promise", subject, "promise", commitment, "made",
			args.GetProperty("reconsider").GetString()!.Trim(), now, now.AddMinutes(minutes))
			{ ReviewUtc = review > 0 ? now.AddMinutes(review) : null });
	}

	internal bool EditBelief(long room, JsonElement args, DateTime now)
	{
		var topic = args.GetProperty("topic").GetString()!.Trim().ToLowerInvariant();
		var minutes = args.GetProperty("minutes").GetInt32();
		if (minutes == 0)
		{
			if (!Situations(now).Any(x => x.Kind == "belief" && x.Subject == room && x.Topic == topic)) return false;
			ForgetSituation("belief", room, topic, now);
			return true;
		}
		return minutes is >= 1 and <= 120 && RememberSituation(new("belief", room, topic,
			args.GetProperty("summary").GetString()!.Trim(), args.GetProperty("confidence").GetString()!,
			args.GetProperty("reconsider").GetString()!.Trim(), now, now.AddMinutes(minutes)));
	}

	private void LoadSituations(XElement? data)
	{
		if (data is null) return;
		foreach (var element in data.Elements("Situation").TakeLast(3 * PerKind))
			if (NpcSituation.Load(element) is { } item && _situations.Count(x => x.Kind == item.Kind) < PerKind &&
			    !_situations.Any(x => x.Id == item.Id || Matches(x, item.Kind, item.Subject, item.Topic)))
				_situations.Add(item);
	}

	private static bool Matches(NpcSituation item, string kind, long subject, string topic) =>
		item.Kind == kind && item.Subject == subject && item.Topic == topic;

	private void Retire(NpcSituation item, string reason, DateTime now)
	{
		_situations.Remove(item);
		Portfolio = Portfolio.Notify(item.Id, item.Kind, reason, now);
		ExperienceRevision++;
		Changed = true;
	}

	internal void ExpireSituations(DateTime now)
	{
		foreach (var item in _situations.Where(x => x.Expires <= now).ToArray())
			Retire(item, "expired", item.Expires);
	}

	internal void ForgetSituation(string kind, long subject, string topic, DateTime now)
	{
		if (_situations.FirstOrDefault(x => Matches(x, kind, subject, topic)) is { } old)
			Retire(old, kind == "promise" ? "released" : "resolved", now);
	}

	internal bool RememberSituation(NpcSituation item)
	{
		if (!item.Valid) return false;
		ExpireSituations(item.Recorded);
		var previous = _situations.FirstOrDefault(x => Matches(x, item.Kind, item.Subject, item.Topic));
		if (previous is not null)
		{
			_situations.Remove(previous);
			item = item with { Id = previous.Id };
		}
		if (_situations.Count(x => x.Kind == item.Kind) >= PerKind)
			Retire(_situations.First(x => x.Kind == item.Kind), "evicted", item.Recorded);
		_situations.Add(item);
		Portfolio = Portfolio.Notify(item.Id, item.Kind, previous is null ? "created" : "revised", item.Recorded);
		ExperienceRevision++;
		Changed = true;
		return true;
	}
}
