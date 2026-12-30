#nullable enable

using System.Diagnostics;
using MudSharp.Accounts;
using MudSharp.Database;
using MudSharp.Framework.Scheduling;
using MudSharp.Server;
using Event = MudSharp.RPG.ScriptedEvents.ScriptedEvent;

namespace MudSharp.RPG.Stories;

// Lives on the game loop. Only the unfinished audience scan is transient.
internal sealed class StoryClock(IFuturemud world)
{
	private readonly StoryCallbacks _callbacks = new(world);
	private readonly HashSet<long> _scanning = [];

	internal void Start()
	{
		world.HeartbeatManager.TenSecondHeartbeat += Tick;
		Tick();
	}

	internal void Tick()
	{
		try
		{
			List<long> ids;
			using (new FMDB())
			{
				ids = FMDB.Context.StoryAreas.Where(x => x.Enabled).OrderBy(x => x.Id)
					.Select(x => x.Id).ToList();
			}

			foreach (var id in ids)
			{
				if (_scanning.Contains(id)) continue;
				try
				{
					AdvanceArea(id);
				}
				catch (Exception ex)
				{
					Pause(id, ex);
				}
			}
		}
		catch (Exception ex)
		{
			ExceptionReporter.WriteFallback(Console.Error, ExceptionReporter.Format(ex, "Story area clock", false));
		}
	}

	private void AdvanceArea(long id)
	{
		using (new FMDB())
		{
			var db = FMDB.Context;
			var arc = db.StoryArcs.SingleOrDefault(x => x.StoryAreaId == id &&
				x.Phase != StoryProgress.Queued && x.Phase != StoryProgress.Complete);
			if (arc is null)
			{
				foreach (var next in db.StoryArcs.Where(x => x.StoryAreaId == id && x.Phase == StoryProgress.Queued)
					         .OrderBy(x => x.Id).ToList())
				{
					var definition = StoryDefinition.Read(next);
					if (!_callbacks.Eligible(definition.Gate)) continue;
					_callbacks.Validate(definition);
					if (definition.Opinion && definition.PreludeMinutes > 0)
					{
						StoryProgress.BeginPrelude(db, next, definition, DateTime.UtcNow,
							step => _callbacks.Apply(definition, next, step));
						return;
					}
					Scan(id, next.Id, definition);
					return;
				}

				Pause(id, "No eligible queued ballots. Check conditions or queue more content.");
				return;
			}

			if (StoryProgress.NeedsReview(arc.Phase))
			{
				throw new InvalidOperationException($"Arc #{arc.Id} stopped during {arc.Phase}. Check effects before acknowledging.");
			}

			var plan = StoryDefinition.Read(arc);
			if (arc.Phase == StoryProgress.Investigating)
			{
				var now = DateTime.UtcNow;
				var opens = arc.StartedUtc!.Value.AddMinutes(plan.PreludeMinutes);
				if (now >= opens && now < arc.EndsUtc)
				{
					Scan(id, arc.Id, plan);
					return;
				}
				StoryProgress.AdvancePrelude(db, arc, plan, now, step => _callbacks.Apply(plan, arc, step));
				return;
			}
			StoryProgress.Advance(db, arc, plan, DateTime.UtcNow,
				() => _callbacks.Resolve(plan, arc), step => _callbacks.Apply(plan, arc, step));
		}
	}

	private void Scan(long areaId, long arcId, StoryDefinition plan)
	{
		long upper;
		using (new FMDB())
		{
			upper = FMDB.Context.Characters.Max(x => (long?)x.Id) ?? 0L;
		}

		long cursor = 0;
		Dictionary<long, int> voters = [];
		var filterSource = plan.Electorate is { } id ? world.FutureProgs.Get(id)?.FunctionText : null;

		void ScheduleSlice() => world.Scheduler.AddSchedule(new Schedule(Slice, ScheduleType.System,
			TimeSpan.Zero, $"Story ballot #{arcId} roll"));

		void Slice()
		{
			try
			{
				using (new FMDB())
				{
					var db = FMDB.Context;
					var areaName = db.StoryAreas
						.Where(x => x.Id == areaId && x.Enabled)
						.Select(x => x.Name)
						.SingleOrDefault();
					if (areaName is null)
					{
						_scanning.Remove(areaId);
						return;
					}

					if (plan.Electorate is { } filter && world.FutureProgs.Get(filter)?.FunctionText != filterSource)
					{
						throw new InvalidOperationException("Electorate changed while preparing the roll.");
					}

					var candidates = db.Characters.Where(x => x.Id > cursor && x.Id <= upper &&
							!x.IsArchived && !x.NpcsCharacter.Any() && x.Guest == null && x.Status == (int)CharacterStatus.Active)
						.OrderBy(x => x.Id).Select(x => x.Id).Take(32).ToList();
					if (candidates.Count != 0)
					{
						var timer = Stopwatch.StartNew();
						foreach (var candidate in candidates)
						{
							var weight = _callbacks.VoteWeight(plan, candidate);
							if (weight > 0) voters.Add(candidate, weight);
							cursor = candidate;
							if (timer.ElapsedMilliseconds >= 20) break;
						}

						ScheduleSlice();
						return;
					}

					var arc = db.StoryArcs.SingleOrDefault(x => x.Id == arcId &&
						(x.Phase == StoryProgress.Queued || plan.Opinion && x.Phase == StoryProgress.Investigating));
					if (arc is not null)
					{
						var now = DateTime.UtcNow;
						if (arc.Phase == StoryProgress.Investigating && now >= arc.EndsUtc)
						{
							StoryProgress.AdvancePrelude(db, arc, plan, now, _ => { });
							_scanning.Remove(areaId);
							return;
						}
						var copies = StoryProgress.Open(db, arc, plan, areaName, voters, now);
						foreach (var copy in copies)
						{
							Event.RegisterCopy(copy, world);
						}
					}

					_scanning.Remove(areaId);
				}
			}
			catch (Exception ex)
			{
				_scanning.Remove(areaId);
				Pause(areaId, ex);
			}
		}

		ScheduleSlice();
		_scanning.Add(areaId);
	}

	private void Pause(long id, Exception ex)
	{
		ExceptionReporter.WriteFallback(Console.Error, ExceptionReporter.Format(ex, $"Story area #{id}", false));
		Pause(id, ex is InvalidOperationException ? ex.Message : "Unexpected failure. Check the server log.");
	}

	private void Pause(long id, string reason)
	{
		using (new FMDB())
		{
			var area = FMDB.Context.StoryAreas.Find(id)!;
			area.Enabled = false;
			area.PauseReason = reason;
			FMDB.Context.SaveChanges();
			world.SystemMessage($"Story area #{id} paused. Use STORYAREA SHOW {id} to inspect it.".ColourError(), true);
		}
	}
}
