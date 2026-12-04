#nullable enable

using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using MudSharp.Body.AnatomyPackages;
using MudSharp.Database;

namespace DatabaseSeeder;

/// <summary>Collects the final proposed edits across all saves in the seeder's transaction.
/// An occupied definition cannot commit until an administrator has reviewed the proposal in game.</summary>
internal sealed class SeederAnatomyGuard : IDisposable
{
	internal static readonly CommitGuard Interceptor = new();
	private static readonly ConditionalWeakTable<DbContext, SeederAnatomyGuard> Active = new();
	private readonly FuturemudDatabaseContext _context;
	private readonly SeederAnatomyChanges _changes;
	private readonly Dictionary<(long Body, long Part, string Field), AnatomyEdit> _pending = new();
	private Guid? _transactionId;
	private IDbContextTransaction? _ownedTransaction;

	internal SeederAnatomyGuard(FuturemudDatabaseContext context)
	{
		_context = context;
		_changes = SeederAnatomyChanges.Capture(context);
		Active.Add(context, this);
		context.SavingChanges += OnSave;
	}

	private void OnSave(object? sender, SavingChangesEventArgs args)
	{
		var edits = _changes.Inspect(_context);
		if (edits.Count == 0) return;
		if (!_context.Database.IsRelational() || !_context.GetService<IDbContextOptions>().Extensions
			.OfType<CoreOptionsExtension>().Any(x => x.Interceptors?.Contains(Interceptor) == true))
			throw new InvalidOperationException($"Anatomy of body prototype #{edits[0].PrototypeId} requires a reviewable installer transaction. No structural write was permitted.");

		// Some incremental seeders rely on SaveChanges' implicit transactions. Keep their
		// proposed anatomy private through the rest of the run, including subsequent saves.
		if (_context.Database.CurrentTransaction is null) _ownedTransaction = _context.Database.BeginTransaction();
		var id = _context.Database.CurrentTransaction!.TransactionId;
		if (_transactionId != id) _pending.Clear();
		_transactionId = id;
		foreach (var edit in edits)
		{
			var key = (edit.PrototypeId, edit.PartId, edit.Field);
			var merged = edit;
			if (_pending.TryGetValue(key, out var earlier))
			{
				if (earlier.After != edit.Before)
					throw new InvalidOperationException($"Conflicting installer writes to {edit.Field} on prototype #{edit.PrototypeId}, target #{edit.PartId}. The transaction requires manual anatomy review.");
				merged = edit with { Before = earlier.Before };
			}
			if (merged.Before == merged.After) _pending.Remove(key);
			else _pending[key] = merged;
		}
	}

	internal void Finish()
	{
		_ownedTransaction?.Commit();
		if (_context.Database.CurrentTransaction is { } tx) CheckCommit(tx.TransactionId);
	}

	private void CheckCommit(Guid transactionId)
	{
		if (_transactionId == transactionId && _pending.Count != 0)
			throw new AnatomyReviewRequired(_pending.Values.OrderBy(e => e.PrototypeId).ThenBy(e => e.PartId)
				.ThenBy(e => e.Field, StringComparer.Ordinal).ToArray());
	}

	public void Dispose()
	{
		_context.SavingChanges -= OnSave;
		Active.Remove(_context);
		_ownedTransaction?.Dispose();
	}

	internal sealed class CommitGuard : DbTransactionInterceptor
	{
		public override InterceptionResult TransactionCommitting(DbTransaction transaction, TransactionEventData eventData, InterceptionResult result)
		{
			if (eventData.Context is { } db && Active.TryGetValue(db, out var guard)) guard.CheckCommit(eventData.TransactionId);
			return result;
		}

		public override ValueTask<InterceptionResult> TransactionCommittingAsync(DbTransaction transaction, TransactionEventData eventData,
			InterceptionResult result, CancellationToken cancellationToken = default) =>
			ValueTask.FromResult(TransactionCommitting(transaction, eventData, result));
	}
}

internal sealed class AnatomyReviewRequired(AnatomyEdit[] edits) : Exception("Structural anatomy changes require review.")
{
	internal AnatomyEdit[] Edits { get; } = edits;
}
