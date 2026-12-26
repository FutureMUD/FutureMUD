#nullable enable

using System.Globalization;
using Microsoft.EntityFrameworkCore;
using MudSharp.Accounts;
using MudSharp.Database;
using MudSharp.Framework.Revision;
using MudSharp.GameItems.Prototypes;
using MudSharp.Models;
using CultureInfo = System.Globalization.CultureInfo;

namespace MudSharp.Discord;

internal static class DiscordStoryDispatcher
{
	internal const int BatchSize = 8;
	private const int MaxAttempts = 8;

	private sealed class EventTarget
	{
		public long EventId { get; init; }
		public required string Destination { get; init; }
	}

	private static IQueryable<EventTarget> EventTargets(FuturemudDatabaseContext db, DateTime now) =>
		from link in db.DiscordAccountLinks
		where link.EventAlertsEnabled && link.Account.AccessStatus == (int)AccountStatus.Normal &&
		      link.Account.AuthorityGroup.AuthorityLevel >= (int)PermissionLevel.Player
		join character in db.Characters on link.AccountId equals character.AccountId
		where !character.IsArchived && !character.NpcsCharacter.Any() && character.Guest == null &&
		      (character.Status == (int)CharacterStatus.Active || character.Status == (int)CharacterStatus.Retired)
		join assignment in db.ScriptedEvents on character.Id equals assignment.CharacterId
		where assignment.IsReady && !assignment.IsTemplate && !assignment.IsFinished &&
		      assignment.EarliestDate <= now && (assignment.BallotClosesUtc == null || assignment.BallotClosesUtc > now)
		select new EventTarget { EventId = assignment.Id, Destination = link.DiscordUserId };

	// Display-on-login only exposes the count. Require an actual unrestricted reading surface.
	internal static bool PublicViews(long alwaysTrue, IEnumerable<long?> viewProgs)
	{
		var found = false;
		foreach (var prog in viewProgs)
		{
			if (prog != alwaysTrue || alwaysTrue <= 0) return false;
			found = true;
		}

		return found;
	}

	internal static bool CanMirror(IFuturemud world, FuturemudDatabaseContext db, long boardId)
	{
		if (boardId <= 0 || boardId == world.GetStaticLong("DeathsBoardId") ||
		    boardId == world.GetStaticLong("PetitionsBoardId") || boardId == world.GetStaticLong("TyposBoardId"))
			return false;

		var readers = world.ItemComponentProtos
			.OfType<BoardGameItemComponentProto>()
			.Where(x => x.Status == RevisionStatus.Current && x.Board?.Id == boardId)
			.Select(x => x.CanViewBoard?.Id);
		return PublicViews(world.GetStaticLong("AlwaysTrueProg"), readers) &&
		       !db.EmploymentHostStates.Any(x => x.BoardId == boardId);
	}

	internal static void QueuePost(FuturemudDatabaseContext db, BoardPost post, string destination, DateTime now)
	{
		// Use the navigation here because the parent post has not received its database ID yet.
		db.DiscordStoryDispatches.Add(new DiscordStoryDispatch
		{
			Id = Guid.NewGuid().ToString("D"), BoardPost = post, Destination = destination, NextAttemptUtc = now
		});
	}

	internal static string PublicText(BoardPost post)
	{
		var body = $"{post.Title}\n\n{post.Content}".SubstituteANSIColour().RawText();
		if (body.Length <= 6000) return body;
		const string tail = "\n[Read the full post in game.]";
		var count = 6000 - tail.Length;
		if (char.IsHighSurrogate(body[count - 1])) count--;
		return body[..count] + tail;
	}

	internal static DateTime? NextAttempt(int attempts, DateTime now) =>
		attempts >= MaxAttempts ? null : now.AddSeconds(30 * (1 << (attempts - 1)));

	internal static IReadOnlyList<DiscordStoryDelivery> Claim(IFuturemud world, FuturemudDatabaseContext db, DateTime now)
	{
		// Scanning due copies also picks up offline distribution, future eligibility and bot downtime.
		// Never materialise a character or execute a prog just to send an alert.
		var targets = EventTargets(db, now);
		var due = targets
			.Where(t => !db.DiscordStoryDispatches.Any(d => d.ScriptedEventId == t.EventId))
			.OrderBy(t => t.EventId)
			.Take(BatchSize)
			.ToList();
		foreach (var target in due)
		{
			db.DiscordStoryDispatches.Add(new DiscordStoryDispatch
			{
				Id = Guid.NewGuid().ToString("D"), ScriptedEventId = target.EventId,
				Destination = target.Destination, NextAttemptUtc = now
			});
		}

		if (due.Count != 0) db.SaveChanges();
		var batch = db.DiscordStoryDispatches
			.Where(x => x.NextAttemptUtc <= now && x.DeliveredUtc == null)
			.OrderBy(x => x.NextAttemptUtc)
			.ThenBy(x => x.Id)
			.Take(BatchSize)
			.Include(x => x.BoardPost!)
			.ThenInclude(x => x.Board)
			.ToList();
		if (batch.Count == 0) return [];

		var ids = batch.Where(d => d.ScriptedEventId.HasValue).Select(d => d.ScriptedEventId!.Value).ToArray();
		var recipients = ids.Length == 0 ? new Dictionary<long, string>() : targets
			.Where(x => ids.Contains(x.EventId))
			.ToDictionary(x => x.EventId, x => x.Destination);
		var deliveries = new List<DiscordStoryDelivery>();
		foreach (var row in batch)
		{
			row.NextAttemptUtc = null;
			if (!Guid.TryParseExact(row.Id, "D", out var id) || id == Guid.Empty ||
			    !ulong.TryParse(row.Destination, NumberStyles.None, CultureInfo.InvariantCulture, out var target) || target == 0)
				continue;

			if (row.ScriptedEventId is { } assignment && row.BoardPostId is null &&
			    recipients.GetValueOrDefault(assignment) == row.Destination)
			{
				deliveries.Add(new DiscordStoryDelivery(id, "event", target,
					"A Scripted Event is available for your account. Use /events list to read it privately, or use events in game."));
			}
			else if (row.ScriptedEventId is null && row.BoardPost is { } post &&
			         post.Board.DiscordChannelId == row.Destination && CanMirror(world, db, post.BoardId))
			{
				var text = PublicText(post);
				if (string.IsNullOrWhiteSpace(text)) continue;
				deliveries.Add(new DiscordStoryDelivery(id, "board", target, text));
			}
			else
			{
				continue;
			}

			row.NextAttemptUtc = NextAttempt(++row.Attempts, now);
		}

		// Persist the retry cursor before writing to the socket. A lost receipt retries the same ID.
		db.SaveChanges();
		return deliveries;
	}

	internal static void Acknowledge(FuturemudDatabaseContext db, Guid id, DateTime now)
	{
		var key = id.ToString("D");
		db.DiscordStoryDispatches
			.Where(x => x.Id == key && x.Attempts > 0 && x.DeliveredUtc == null)
			.ExecuteUpdate(update => update
				.SetProperty(x => x.DeliveredUtc, now)
				.SetProperty(x => x.NextAttemptUtc, (DateTime?)null));
	}
}
