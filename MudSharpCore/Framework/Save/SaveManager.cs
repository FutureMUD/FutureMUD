using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using MoreLinq.Extensions;
using MudSharp.Body;
using MudSharp.Character.Name;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Effects;
using MudSharp.Framework.Diagnostics;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using System.Diagnostics;

namespace MudSharp.Framework.Save;

public class SaveManager : ISaveManager
{
	private readonly IRuntimePerformanceMonitor _monitor;

	public SaveManager() { }

	internal SaveManager(IRuntimePerformanceMonitor monitor)
	{
		_monitor = monitor;
	}

    protected readonly List<ILateInitialisingItem> _initialisationQueue = new();
    protected readonly List<ISaveable> _saveStack = new();
    protected readonly List<ISaveable> _delayedSaveStack = new();
    protected Queue<ILazyLoadDuringIdleTime> _lazyLoaders = new();
#if DEBUG
    private readonly Dictionary<string, (int Count, TimeSpan Duration)> _lazyLoadProfile = new();
    private Stopwatch _lazyLoadProfileStopwatch;
#endif

    #region ISaveManager Members

    public void AddInitialisation(ILateInitialisingItem item)
    {
        if (IsNoSave(item))
        {
            return;
        }

        _initialisationQueue.Add(item);
    }

    public void Add(ISaveable item)
    {
        if (IsNoSave(item))
        {
            return;
        }
#if DEBUG
        if (MudBootingMode)
        {
            switch (item)
            {
                case ProgSchedule _:
                case IMeleeWeapon _:
                case IShield _:
                case ProstheticGameItemComponent _:
                case IContainer _:
                    break;
                default:
                    break;
                    throw new ApplicationException(
                        "An item was added to the SaveManager during the Booting sequence. This probably shouldn't happen and should be investigated.");
            }
        }
#endif
        _saveStack.Add(item);
    }

    public void Abort(ISaveable item)
    {
        _saveStack.RemoveAll(x => ReferenceEquals(x, item));
        _delayedSaveStack.RemoveAll(x => ReferenceEquals(x, item));
        _initialisationQueue.RemoveAll(x => ReferenceEquals(x, item));
        if (_lazyLoaders.Contains(item))
        {
            _lazyLoaders = new Queue<ILazyLoadDuringIdleTime>(_lazyLoaders.ExceptCovariant(item).ToList());
        }
    }

    public void AbortLazyLoad(ILazyLoadDuringIdleTime item)
    {
        if (_lazyLoaders.Contains(item))
        {
            _lazyLoaders = new Queue<ILazyLoadDuringIdleTime>(_lazyLoaders.Except(item).ToList());
        }
    }

    public bool IsQueued(ISaveable saveable)
    {
        return _saveStack.Contains(saveable) || _delayedSaveStack.Contains(saveable) || _initialisationQueue.Contains(saveable) ||
               _lazyLoaders.Contains(saveable);
    }

    public string DebugInfo(IFuturemud gameworld)
    {
        StringBuilder sb = new();
        sb.AppendLine(
            $"The save queue is currently {(Flushing ? "flushing".Colour(Telnet.Red) : "sleeping".Colour(Telnet.Green))}");
        sb.AppendLine("The following things are waiting to be initialised: ");

        string DescribeThing(ISaveable thing)
        {
            if (thing is ICharacter c)
            {
                return
                    $"Character {c.Id} - {c.CurrentName.GetName(NameStyle.SimpleFull)} - {c.HowSeen(c, colour: false, flags: PerceiveIgnoreFlags.IgnoreSelf)}";
            }

            if (thing is IBody b)
            {
                return
                    $"Body {b.Id} - Actor {b.Actor.Id} - {b.Actor.CurrentName.GetName(NameStyle.SimpleFull)} - {b.Actor.HowSeen(b.Actor, colour: false, flags: PerceiveIgnoreFlags.IgnoreSelf)}";
            }

            if (thing is IGameItem g)
            {
                return $"GameItem {g.Id} - {g.HowSeen(g, colour: false, flags: PerceiveIgnoreFlags.IgnoreSelf)}";
            }

            if (thing is IRoom room)
            {
                return $"Room {room.Id} - {room.Name}";
            }

            if (thing is IGameItemComponent component)
            {
                return $"GameItemComponent {component.Id} - {component.Prototype.TypeDescription} -  [{component.Prototype.Name} #{component.Prototype.Id}]";
            }

            return thing.ToString();
        }

        foreach (ILateInitialisingItem item in _initialisationQueue.ToList())
        {
            sb.AppendLine(DescribeThing(item));
        }

        sb.AppendLine();
        sb.AppendLine("The following things are waiting to be saved: ");
        foreach (ISaveable item in _saveStack.ToList())
        {
            sb.AppendLine(DescribeThing(item));
        }

        sb.AppendLine("The following Characters are Changed without being in the queue.");
        foreach (ICharacter character in gameworld.Actors.Where(x => x.Changed && !_saveStack.Contains(x)).ToList())
        {
            sb.AppendLine(DescribeThing(character));
        }

        return sb.ToString();
    }

    private bool _flushingQueue;
    public bool Flushing => _flushingQueue;

	internal bool HasPendingWrites => _initialisationQueue.Count > 0 || _saveStack.Count > 0 || _delayedSaveStack.Count > 0;

    public void Flush()
    {
		ForeignCustodyTransferContext.EnsureFlushOutsideTransfer();
        if (_flushingQueue)
        {
            return;
        }

        _flushingQueue = true;
        try
        {
            if (_initialisationQueue.Any())
            {
                FlushInitialisation();
            }

            while (_saveStack.Count > 0)
            {
                FlushTop();
            }
        }
        finally
        {
            // If any items failed to save this round, queue them up to try on a future save pass.
            foreach (ISaveable item in _delayedSaveStack)
            {
                if (!_saveStack.Contains(item))
                {
                    _saveStack.Add(item);
                }
            }

            _delayedSaveStack.Clear();
            _flushingQueue = false;
        }
    }

	private int _identityInitialisationOnlyDepth;

	private sealed class IdentityInitialisationScope(SaveManager manager) : IDisposable
	{
		private bool _disposed;
		public void Dispose()
		{
			if (_disposed) return;
			_disposed = true;
			manager._identityInitialisationOnlyDepth--;
		}
	}

	internal IDisposable DeferUnrelatedIdentitySaves()
	{
		_identityInitialisationOnlyDepth++;
		return new IdentityInitialisationScope(this);
	}

	internal static void FlushForIdentity(ISaveManager manager)
	{
		if (manager is SaveManager { _identityInitialisationOnlyDepth: > 0 } native) native.FlushInitialisationQueue();
		else manager.Flush();
	}

	public void FlushInitialisationQueue()
	{
		ForeignCustodyTransferContext.EnsureFlushOutsideTransfer();
		if (_flushingQueue) return;
		_flushingQueue = true;
		try
		{
			while (_initialisationQueue.Count > 0) FlushInitialisation();
		}
		finally
		{
			_flushingQueue = false;
		}
	}

    public void DirectInitialise(ILateInitialisingItem item)
    {
		ForeignCustodyTransferContext.EnsureFlushOutsideTransfer();
        if (IsNoSave(item))
        {
            Abort(item);
            return;
        }

        using (new FMDB())
        {
			using var initialisation = PersistenceTimer.Start(_monitor, RuntimePersistenceStage.SaveInitialisation, 1);
			Action action = item.InitialiseItem();
			WriteInitialisation(1);
			action();
			Abort(item);
			initialisation?.Complete();
        }
    }

	private void WriteInitialisation(int count)
	{
		using var write = PersistenceTimer.Start(_monitor, RuntimePersistenceStage.SaveInitialisationWrite, count);
		FMDB.Context.SaveChanges();
		write?.Complete();
	}

    private void FlushInitialisation()
    {
		using var initialisation = PersistenceTimer.Start(_monitor, RuntimePersistenceStage.SaveInitialisation,
			_initialisationQueue.Count);
        using (new FMDB())
        {
            List<Action> actions = new();
            List<ILateInitialisingItem> queuedItems = _initialisationQueue.Where(x => !IsNoSave(x)).ToList();
            List<ILateInitialisingItem> firstQueue = queuedItems.Where(x => x.InitialisationPhase == InitialisationPhase.First)
                                        .ToList();
            List<ILateInitialisingItem> secondQueue = queuedItems.Where(x => x.InitialisationPhase == InitialisationPhase.Second)
                                         .ToList();
            List<ILateInitialisingItem> thirdQueue = queuedItems
                            .Where(x => x.InitialisationPhase == InitialisationPhase.AfterFirstDatabaseHit)
                            .ToList();
            _initialisationQueue.Clear();

            // Some items need to be sure to run before other items (parents with children for example). They may take action in their InitialiseItem() function to prime their subordinates.
            // However, they are all saved to the database at the same time.
            foreach (ILateInitialisingItem item in firstQueue)
            {
                actions.Add(item.InitialiseItem());
            }

            foreach (ILateInitialisingItem item in secondQueue)
            {
                actions.Add(item.InitialiseItem());
            }

            WriteInitialisation(actions.Count);
            foreach (Action item in actions)
            {
                item();
            }

            actions.Clear();

            foreach (ILateInitialisingItem item in thirdQueue)
            {
                actions.Add(item.InitialiseItem());
            }

            WriteInitialisation(actions.Count);
            foreach (Action item in actions)
            {
                item();
            }

            actions.Clear();

            // Some items may add additional items to the queue to process (particularly things for which an entity relationship cannot be established - e.g. anything that applies to "perceivers"). These must run AFTER the first transactions have been processed.
            foreach (ILateInitialisingItem item in _initialisationQueue.Where(x => !IsNoSave(x)))
            {
                actions.Add(item.InitialiseItem());
            }

            _initialisationQueue.Clear();

            WriteInitialisation(actions.Count);
            foreach (Action item in actions)
            {
                item();
            }

            actions.Clear();
        }
		initialisation?.Complete();
    }

	private const int MinimumItemPreload = 32;
	private const int ItemQuerySize = 256;

	private static void PreloadGameItems(List<ISaveable> batch)
	{
		if (batch.Count < MinimumItemPreload) return;

		// Reading an unregistered Id can itself trigger an identity flush. Only warm
		// the identity map for native items that can already look up a persistent row.
		var ids = new HashSet<long>();
		foreach (var owner in batch)
		{
			if (owner is GameItem { IdHasBeenRegistered: true, Deleted: false } item &&
			    !item.GetNoSave() && !item.SkipNativeSave && item.Id > 0)
			{
				ids.Add(item.Id);
			}
		}

		if (ids.Count < MinimumItemPreload) return;

		// A nested flush may already have most of its rows. Avoid both reloading
		// them and forcing DetectChanges on the caller's unfinished graph.
		foreach (var entry in FMDB.Context.ChangeTracker.GetEntriesForState<Models.GameItem>(
			         added: true, modified: true, deleted: true, unchanged: true))
		{
			ids.Remove(entry.Entity.Id);
			if (ids.Count < MinimumItemPreload) return;
		}

		// GameItem.Save still owns eligibility, missing rows and all dirty flags.
		foreach (var chunk in ids.Chunk(ItemQuerySize))
		{
			FMDB.Context.GameItems
				.AsTracking()
				.Where(x => chunk.Contains(x.Id))
				.Load();
		}
	}

    private void FlushTop()
    {
		using var prepare = PersistenceTimer.Start(_monitor, RuntimePersistenceStage.SavePrepare, _saveStack.Count);
        List<ISaveable> tempStack = _saveStack.ToList();
        HashSet<ISaveable> attemptedItems = new(ReferenceEqualityComparer.Instance);
        _saveStack.Clear();
        try
        {
            using (new FMDB())
            {
#if DEBUG
                if (tempStack.Count > 500)
                {
                    StringBuilder sb = new();
                    sb.AppendLine($"[PERF] SaveStack has over 500 items in it: {tempStack.Count}".Colour(Telnet.Orange));
                    foreach (IGrouping<string, IFrameworkItem> group in tempStack.OfType<IFrameworkItem>().GroupBy(x => x.FrameworkItemType))
                    {
                        if (group.Key == "GameItemComponent")
                        {
                            IEnumerable<IGrouping<string, IGameItemComponent>> sub = group.OfType<IGameItemComponent>().GroupBy(x => x.Prototype.TypeDescription);
                            foreach (IGrouping<string, IGameItemComponent> subgroup in sub)
                            {
                                sb.AppendLine($"\tGameItemComponent {subgroup.Key}: {subgroup.Count()}".Colour(Telnet.FunctionYellow));
                            }

                            continue;
                        }
                        sb.AppendLine($"\t{group.Key}: {group.Count()}".Colour(Telnet.FunctionYellow));
                    }
                    Console.WriteLine(sb.ToString());
                }
#endif
				if (_identityInitialisationOnlyDepth > 0)
				{
					var identities = tempStack.OfType<MudSharp.Character.Character>()
						.Where(x => x.IdHasBeenRegistered && !x.GetNoSave() && x.IsPrimaryInstance)
						.Select(x => x.Id).Distinct().ToArray();
					if (identities.Length >= 32)
					{
						// The final startup save needs the same tracked collections as load.
						// Avoid repeating those navigation queries once for every dirty NPC.
						if (FMDB.Context.Database.IsRelational() &&
						    FMDB.Context.Database.GetDbConnection().State != System.Data.ConnectionState.Open)
							FMDB.Context.Database.OpenConnection();
						CharacterBootGraph.Load(FMDB.Context, identities);
					}
				}

				PreloadGameItems(tempStack);
                foreach (ISaveable item in tempStack)
                {
                    if (IsNoSave(item))
                    {
                        item.Changed = false;
                        continue;
                    }

                    attemptedItems.Add(item);
					if (_monitor?.Enabled == true)
					{
						var allocated = GC.GetAllocatedBytesForCurrentThread();
						var start = Stopwatch.GetTimestamp();
						try
						{
							item.Save();
						}
						finally
						{
							_monitor.RecordSaveOwner(item.GetType(), Stopwatch.GetTimestamp() - start,
								GC.GetAllocatedBytesForCurrentThread() - allocated);
						}
					}
					else
					{
						item.Save();
					}
                    if (item.Changed == true)
                    {
                        _delayedSaveStack.Add(item);
#if DEBUG
                        //I can't decide if this is a critical error or not. For now I'll just re-queue the item for saving on a future
                        //update, but in debug, at least, we should trap this case to take a closer look at the cause. Objects should
                        //always end up Changed = false after a Save() call unless there was an error encountered in saving it.
                        throw new ApplicationException(
                            "Save() called on object being removed from _saveStack but item still flagged as Changed.");
#endif
                    }
                }

				prepare?.Complete();
				using var write = PersistenceTimer.Start(_monitor, RuntimePersistenceStage.SaveWrite, attemptedItems.Count);
				FMDB.Context.SaveChanges();
				write?.Complete();
            }
        }
#if DEBUG
        catch (DbUpdateException dbUpdateException)
        {
            RecoverFailedSaveBatch(tempStack, attemptedItems);

            StringBuilder sb = new();
            sb.AppendLine(dbUpdateException.ToString());
            sb.AppendLine();
            sb.AppendLine($"DbUpdateException error details - {dbUpdateException.InnerException?.InnerException?.Message}");

            foreach (EntityEntry eve in dbUpdateException.Entries)
            {
                sb.AppendLine($"Entity of type {eve.Entity.GetType().Name} in state {eve.State} could not be updated");
            }

            throw new ApplicationException(sb.ToString(), dbUpdateException);
        }
#endif
        catch
        {
            RecoverFailedSaveBatch(tempStack, attemptedItems);
            throw;
        }
    }

    internal void RecoverFailedSaveBatch(IEnumerable<ISaveable> batch, IReadOnlySet<ISaveable> attemptedItems)
    {
        foreach (ISaveable item in batch.Where(x => !IsNoSave(x)))
        {
            if (attemptedItems.Contains(item) && item is IRecoverableSaveFailure recoverable)
            {
                recoverable.RecoverFromSaveFailure();
            }

            if (!item.Changed)
            {
                item.Changed = true;
            }

            if (!_saveStack.Contains(item) && !_delayedSaveStack.Contains(item))
            {
                _saveStack.Add(item);
            }
        }
    }

    public void AddLazyLoad(ILazyLoadDuringIdleTime item)
    {
        _lazyLoaders.Enqueue(item);
    }

    public void FlushLazyLoad(TimeSpan maximumTime)
    {
		ForeignCustodyTransferContext.EnsureFlushOutsideTransfer();
        if (!_lazyLoaders.Any())
        {
            return;
        }

#if DEBUG
        _lazyLoadProfileStopwatch ??= Stopwatch.StartNew();
#endif
        Stopwatch sw = new();
        sw.Start();
        while (sw.Elapsed < maximumTime)
        {
            ILazyLoadDuringIdleTime loader = _lazyLoaders.Dequeue();
#if DEBUG
            Stopwatch loaderStopwatch = Stopwatch.StartNew();
#endif
            loader.DoLoad();
#if DEBUG
            loaderStopwatch.Stop();
            string loaderType = loader.GetType().Name;
            _lazyLoadProfile.TryGetValue(loaderType, out (int Count, TimeSpan Duration) current);
            _lazyLoadProfile[loaderType] = (current.Count + 1, current.Duration + loaderStopwatch.Elapsed);
#endif
            if (!_lazyLoaders.Any())
            {
                break;
            }
        }

        sw.Stop();
#if DEBUG
        if (_lazyLoaders.Any())
        {
            return;
        }

        _lazyLoadProfileStopwatch.Stop();
        ConsoleUtilities.WriteLine(
            $"#ECompleted { _lazyLoadProfile.Values.Sum(x => x.Count):N0} idle lazy loads in #2{_lazyLoadProfileStopwatch.ElapsedMilliseconds:N0}ms#0.");
        foreach ((string type, (int count, TimeSpan duration)) in _lazyLoadProfile
                     .OrderByDescending(x => x.Value.Duration)
                     .Take(10))
        {
            ConsoleUtilities.WriteLine($"#E...Lazy {type}: {count:N0} items in #2{duration.TotalMilliseconds:N0}ms#0");
        }

        _lazyLoadProfile.Clear();
        _lazyLoadProfileStopwatch = null;
#endif
    }

    private bool _mudBootingMode;

    public bool MudBootingMode
    {
        get => _mudBootingMode;
        set
        {
            _mudBootingMode = value;
            if (!value)
            {
                ConsoleUtilities.WriteLine("#EFinalising and Sorting Lazy Load Queue...#0");
                List<ILazyLoadDuringIdleTime> sorted = _lazyLoaders.AsEnumerable().OrderByDescending(x => x.LazyLoadPriority).ToList();
                _lazyLoaders.Clear();
                foreach (ILazyLoadDuringIdleTime item in sorted)
                {
                    _lazyLoaders.Enqueue(item);
                }
#if DEBUG
                ConsoleUtilities.WriteLine($"#EQueued {_lazyLoaders.Count:N0} idle lazy-load operations.#0");
#endif
            }
        }
    }

    private static bool IsNoSave(ISaveable item)
    {
        return item switch
        {
            SaveableItem saveableItem => saveableItem.GetNoSave(),
            SavableKeywordedItem savableKeywordedItem => savableKeywordedItem.GetNoSave(),
            LateInitialisingItem lateInitialisingItem => lateInitialisingItem.GetNoSave(),
            LateKeywordedInitialisingItem lateKeywordedInitialisingItem => lateKeywordedInitialisingItem.GetNoSave(),
            _ => false
        };
    }

    private static bool IsNoSave(ILateInitialisingItem item)
    {
        return item switch
        {
            LateInitialisingItem lateInitialisingItem => lateInitialisingItem.GetNoSave(),
            LateKeywordedInitialisingItem lateKeywordedInitialisingItem => lateKeywordedInitialisingItem.GetNoSave(),
            _ => false
        };
    }
    #endregion
}
