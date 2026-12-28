#nullable enable
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Economy.Lending;
using MudSharp.Framework;
using MudSharp.Models;

namespace MudSharp.Economy.Civil;

/// <summary>
/// World-local indexes for the civil offices. The engine owns all writes on the world thread.
/// Unconfigured worlds have empty indexes, including during world construction. Persist each
/// record independently so that processing a receipt never rewrites another case's history.
/// </summary>
internal sealed class CivilRegistry
{
	private static readonly ConditionalWeakTable<IFuturemud, CivilRegistry> Worlds = new();
	private readonly Dictionary<string, Dictionary<(long Zone, string Key), Entry>> _records = new(StringComparer.Ordinal);
	private readonly Dictionary<string, object> _lists = new(StringComparer.Ordinal);
	private readonly bool _persistent;

	private sealed class Entry(long revision, string definition, object? value = null)
	{
		public long Revision { get; } = revision;
		public string Definition { get; } = definition;
		private object? _value = value;

		public T As<T>() where T : class =>
			(T)(_value ??= JsonSerializer.Deserialize<T>(Definition) ??
			              throw new JsonException($"Civil register contains a null {typeof(T).Name}."));
	}

	internal CivilRegistry(IEnumerable<CivilServiceRecord> records, bool persistent = false)
	{
		_persistent = persistent;
		foreach (var record in records)
		{
			Index(record.Kind).Add((record.EconomicZoneId, record.RecordKey),
				new Entry(record.Revision, record.Definition));
		}
	}

	public static CivilRegistry For(IFuturemud gameworld) =>
		Worlds.GetValue(gameworld, _ => new CivilRegistry([]));

	public static void Load(IFuturemud gameworld)
	{
		using (new FMDB())
		{
			var registry = new CivilRegistry(FMDB.Context.CivilServiceRecords.AsNoTracking().ToList(), true);
			Worlds.AddOrUpdate(gameworld, registry);
		}
	}

	private Dictionary<(long Zone, string Key), Entry> Index(string kind)
	{
		if (!_records.TryGetValue(kind, out var records))
		{
			_records.Add(kind, records = []);
		}

		return records;
	}

	public bool HasRecords(string kind) => _records.TryGetValue(kind, out var records) && records.Count > 0;

	public T? Get<T>(long zoneId, string kind, string key) where T : class =>
		_records.TryGetValue(kind, out var records) && records.TryGetValue((zoneId, key), out var record)
			? record.As<T>()
			: null;

	/// <summary>Verify a commit receipt on the caller's independent connection, bypassing the live cache.</summary>
	public T? GetFresh<T>(long zoneId, string kind, string key) where T : class
	{
		if (!_persistent) return Get<T>(zoneId, kind, key);
		using (new FMDB())
		{
			var db = FMDB.Context;
			using var tx = db.Database.IsRelational() && db.Database.CurrentTransaction is null
				? db.Database.BeginTransaction(IsolationLevel.Serializable)
				: null;
			var json = db.CivilServiceRecords.AsNoTracking()
				.Where(x => x.EconomicZoneId == zoneId && x.Kind == kind && x.RecordKey == key)
				.Select(x => x.Definition).SingleOrDefault();
			return json is null ? null : JsonSerializer.Deserialize<T>(json);
		}
	}

	private void EnlistRollback(long zoneId, string kind, string key, Entry? previous)
	{
		if (!LoanService.GuardingSettlement) return;
		LoanService.OnRollback(() =>
		{
			var records = Index(kind);
			if (previous is null)
			{
				records.Remove((zoneId, key));
			}
			else
			{
				records[(zoneId, key)] = new Entry(previous.Revision, previous.Definition);
			}

			_lists.Remove(kind);
		});
	}

	public IReadOnlyList<T> All<T>(string kind) where T : class
	{
		if (_lists.TryGetValue(kind, out var list))
		{
			return (IReadOnlyList<T>)list;
		}

		if (!_records.TryGetValue(kind, out var records) || records.Count == 0)
		{
			return Array.Empty<T>();
		}

		var snapshot = records.Values.Select(x => x.As<T>()).ToArray();
		_lists[kind] = snapshot;
		return snapshot;
	}

	public void Put<T>(long zoneId, string kind, string key, T record) where T : class
	{
		ArgumentNullException.ThrowIfNull(record);
		ArgumentException.ThrowIfNullOrWhiteSpace(kind);
		ArgumentException.ThrowIfNullOrWhiteSpace(key);
		var records = Index(kind);
		var previous = records.GetValueOrDefault((zoneId, key));
		EnlistRollback(zoneId, kind, key, previous);
		var json = JsonSerializer.Serialize(record);
		var revision = checked((previous?.Revision ?? 0) + 1);
		if (_persistent)
		{
			try
			{
				using (new FMDB())
				{
					var rows = FMDB.Context.CivilServiceRecords;
					var row = rows.Find(zoneId, kind, key);
					ValidateRevision(row, previous);
					if (row is null)
					{
						row = new CivilServiceRecord { EconomicZoneId = zoneId, Kind = kind, RecordKey = key };
						rows.Add(row);
					}

					row.Definition = json;
					row.Revision = revision;
					FMDB.Context.SaveChanges();
				}
			}
			catch
			{
				// A caller may have edited a cached record in place. Restore the last
				// successful definition on a failed write, including concurrency failures.
				if (previous is not null)
				{
					records[(zoneId, key)] = new Entry(previous.Revision, previous.Definition);
				}

				_lists.Remove(kind);
				throw;
			}
		}

		records[(zoneId, key)] = new Entry(revision, json, record);
		_lists.Remove(kind);
	}

	public void Remove(long zoneId, string kind, string key)
	{
		if (!_records.TryGetValue(kind, out var records) || !records.TryGetValue((zoneId, key), out var previous))
		{
			return;
		}

		EnlistRollback(zoneId, kind, key, previous);
		if (_persistent)
		{
			using (new FMDB())
			{
				var rows = FMDB.Context.CivilServiceRecords;
				var row = rows.Find(zoneId, kind, key);
				ValidateRevision(row, previous);
				rows.Remove(row!);
				FMDB.Context.SaveChanges();
			}
		}

		records.Remove((zoneId, key));
		_lists.Remove(kind);
	}

	private static void ValidateRevision(CivilServiceRecord? row, Entry? expected)
	{
		if (row?.Revision != expected?.Revision)
		{
			throw new DbUpdateConcurrencyException("The civil register changed outside the running world.");
		}
	}
}
