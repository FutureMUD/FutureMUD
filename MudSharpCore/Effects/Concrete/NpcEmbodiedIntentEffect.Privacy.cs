#nullable enable

namespace MudSharp.Effects.Concrete;

public sealed partial class NpcEmbodiedIntentEffect
{
	internal string ParticipantReport(IPerceiver viewer, long person, DateTime now)
	{
		var sb = new StringBuilder();
		sb.AppendLine("Other links".GetLineWithTitleInner(viewer, Telnet.Cyan, Telnet.BoldWhite));
		sb.AppendLine($"Mood evidence: {(_moodCauseAudience == person || MoodSubject == person).ToColouredString()}");
		foreach (var promise in _situations.Where(x => x.Kind == "promise" && x.Subject == person))
			sb.AppendLine($"Commitment ({(promise.Active(now) ? "current" : "expired")}): {promise.Summary.RawText()}");
		foreach (var item in _experience.Concat(_objectiveEvidence.Values).Where(x => x.Participant == person).Distinct())
			sb.AppendLine($"{item.At.ToString("g", viewer)} UTC {item.Tool.ColourCommand()} ({item.Status}): {item.Result.RawText()}");
		return sb.ToString().Wrap(viewer.InnerLineFormatLength);
	}

	internal void RedactParticipant(long person, DateTime now)
	{
		if (person <= 0) throw new ArgumentOutOfRangeException(nameof(person));
		if (_moodCauseAudience == person || MoodSubject == person) RedactMoodEvidence(false);
		// A room, item and character may have the same numeric key. Only promises identify a person.
		foreach (var item in _situations.Where(x => x.Kind == "promise" && x.Subject == person).ToArray())
			Retire(item, "released", now);
		var keep = _experience.Where(x => x.Participant != person).ToArray();
		_experience.Clear();
		foreach (var item in keep) _experience.Enqueue(item);
		foreach (var key in _objectiveEvidence.Where(x => x.Value.Participant == person).Select(x => x.Key).ToArray())
			_objectiveEvidence.Remove(key);
		ExperienceRevision++;
		Version++;
		Changed = true;
	}

	internal void ForgetParticipant(long person, DateTime now, Action deleteNotes)
	{
		var old = (_moodCauseAudience, MoodSubject, MoodCause, MoodCue, Portfolio, ExperienceRevision, Version);
		var situations = _situations.ToArray();
		var events = _experience.ToArray();
		var evidence = _objectiveEvidence.ToArray();
		try
		{
			RedactParticipant(person, now);
			PersistNow(deleteNotes);
		}
		catch
		{
			(_moodCauseAudience, MoodSubject, MoodCause, MoodCue, Portfolio, ExperienceRevision, Version) = old;
			_situations.Clear();
			_situations.AddRange(situations);
			_experience.Clear();
			foreach (var item in events) _experience.Enqueue(item);
			_objectiveEvidence.Clear();
			foreach (var pair in evidence) _objectiveEvidence.Add(pair.Key, pair.Value);
			throw;
		}
	}
}
