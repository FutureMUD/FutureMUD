#nullable enable

using System.Data;
using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.GameItems.Components;

namespace MudSharp.GameItems.Cards;

/// <summary>
/// A move is prepared on detached copies. An interrupted extraction leaves either an inert, retire-on-load
/// item or a real loose card and a short pack. An insertion does the reverse before retiring the empty item.
/// </summary>
internal static class CardPersistence
{
	internal sealed record Change(CardComponent Component, string Before, string After, Action Publish);

	internal enum Outcome { Rejected, Committed, InDoubt }

	internal static Change Update(PlayingCardPackGameItemComponent pack, CardPackState next) =>
		new(pack, pack.State.Save(), next.Save(), () => pack.Publish(next));

	internal static Change Update(PlayingCardGameItemComponent item, PlayingCard? next) =>
		new(item, PlayingCardGameItemComponent.Save(item.Card), PlayingCardGameItemComponent.Save(next),
			() => item.Publish(next));

	internal static Change Update(DiceGameItemComponent dice, CardTable? next, long returnTo = 0) =>
		new(dice, dice.SavedDefinition, DiceGameItemComponent.Serialize(next, returnTo), () => dice.Publish(next, returnTo));

	// Both the component definition and the prototype definition are MySQL TEXT.
	internal static bool Fits(string definition) => Encoding.UTF8.GetByteCount(definition) <= 65535;

	internal static bool Commit(IEnumerable<Change> changes, WagerWrite? wager = null,
		Action<FuturemudDatabaseContext>? evidence = null)
	{
		var updates = changes.Where(x => x.Before != x.After).OrderBy(x => x.Component.Id).ToList();
		if (updates.Count == 0)
		{
			return wager is null;
		}

		var world = updates[0].Component.Gameworld;
		if (updates.Any(x => !Fits(x.After) || x.Component.InDoubt || x.Component.Parent.Deleted || !x.Component.IdHasBeenRegistered) ||
		    updates.Select(x => x.Component.Id).Distinct().Count() != updates.Count)
		{
			return false;
		}

		var attemptedCommit = false;
		try
		{
			if (wager?.Prepare() == false)
			{
				return false;
			}

			using (FMDB.BeginIndependentScope(requireWrites: true))
			using (new FMDB())
			using (var transaction = FMDB.Context.Database.BeginTransaction(IsolationLevel.Serializable))
			{
				foreach (var change in updates)
				{
					var row = FMDB.Context.GameItemComponents.Find(change.Component.Id);
					if (row is null || row.GameItemId != change.Component.Parent.Id || row.Definition != change.Before)
					{
						return false;
					}

					row.Definition = change.After;
				}

				if (wager?.Write(FMDB.Context) == false)
				{
					return false;
				}

				evidence?.Invoke(FMDB.Context);
				FMDB.Context.SaveChanges();
				attemptedCommit = true;
				transaction.Commit();
			}
		}
		catch (Exception error)
		{
			world.DebugMessage($"Table play could not save component #{updates[0].Component.Id}. {error.GetType().Name}");
			if (!attemptedCommit)
			{
				return false;
			}

			if (wager is not null)
			{
				// The layout and every coin and ledger entry have a single commit point.
				if (!GameLedger.Verify(db => updates.All(x =>
				        db.GameItemComponents.Find(x.Component.Id)?.Definition == x.After)))
				{
					return false;
				}

				wager.Publish();
				return Publish(updates);
			}

			// A lost acknowledgement does not roll back a committed transfer. Read the whole write set
			// through a new connection, never reroll, and keep unresolved shells out of ordinary cleanup.
			return RecoverCommit(updates, () =>
			{
				using (FMDB.BeginIndependentScope())
				using (new FMDB())
				{
					var ids = updates.Select(x => x.Component.Id).ToArray();
					var rows = FMDB.Context.GameItemComponents.AsNoTracking()
						.Where(row => ids.Contains(row.Id))
						.ToDictionary(row => row.Id);
					return updates.Select(x => rows.TryGetValue(x.Component.Id, out var row) &&
						row.GameItemId == x.Component.Parent.Id ? row.Definition : null).ToArray();
				}
			});
		}

		wager?.Publish();
		return Publish(updates);
	}

	internal static bool RecoverCommit(IReadOnlyList<Change> updates, Func<string?[]> read)
	{
		Outcome result;
		try
		{
			var saved = read();
			result = saved.Length != updates.Count ? Outcome.InDoubt :
				updates.Select(x => x.After).SequenceEqual(saved) ? Outcome.Committed :
				updates.Select(x => x.Before).SequenceEqual(saved) ? Outcome.Rejected : Outcome.InDoubt;
		}
		catch
		{
			result = Outcome.InDoubt;
		}

		if (result == Outcome.InDoubt)
		{
			foreach (var update in updates)
			{
				update.Component.InDoubt = true;
			}

			updates[0].Component.Gameworld.SystemMessage(
				$"A table action involving component #{updates[0].Component.Id} needs recovery. Its items are held until reload.", true);
		}

		return result == Outcome.Committed && Publish(updates);
	}

	private static bool Publish(IEnumerable<Change> updates)
	{
		foreach (var change in updates)
		{
			change.Publish();
		}

		return true;
	}
}
