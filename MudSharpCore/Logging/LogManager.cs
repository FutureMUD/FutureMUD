using MudSharp.Database;
using MudSharp.Framework.Diagnostics;
using MudSharp.Models;

namespace MudSharp.Logging;

public class LogManager : ILogManager
{
    private readonly Queue<CharacterLog> _commandQueue = new();

    private readonly bool _logNpcCommands;

    public LogManager(IFuturemud gameworld)
    {
        Gameworld = gameworld;
        _logNpcCommands = Gameworld.GetStaticBool("LogNPCCommands");
    }

    #region IHaveFuturemud Members

    public IFuturemud Gameworld { get; }

    #endregion

    public void LogCharacterCommand(ICharacter character, string command)
    {
        if (character == null)
        {
            return;
        }

        if (!_logNpcCommands && !character.IsPlayerCharacter)
        {
            return;
        }

        _commandQueue.Enqueue(new CharacterLog
        {
            AccountId = character.Account?.Id == 0 ? default : character.Account?.Id,
            CharacterId = CharacterInstanceIdentityComparer.IdentityId(character),
            RoomId = character.Location?.Id ?? 0,
            Command = command,
            Time = DateTime.UtcNow,
            IsPlayerCharacter = character.IsPlayerCharacter
        });
    }

	public bool HasPendingCommand(long characterId) =>
		_commandQueue.Any(x => x.CharacterId == characterId && x.RoomId != 0);

    private readonly List<ICustomLogger> _customLoggers = new();

    public void InstallLogger(ICustomLogger logger)
    {
        _customLoggers.Add(logger);
    }

    public void CustomLogEntry(LogEntryType type, params object[] arguments)
    {
        foreach (ICustomLogger logger in _customLoggers)
        {
            logger.HandleLog(type, arguments);
        }
    }

	public void CloseCustomLogs()
	{
		foreach (var logger in _customLoggers)
		{
			try
			{
				using var writer = logger as IDisposable;
				logger.SaveLog();
			}
			catch (Exception error)
			{
				Server.ExceptionReporter.WriteFallback(null, $"Closing {logger.GetType().Name} failed ({error.GetType().Name}).");
			}
		}
		_customLoggers.Clear();
	}

	public void FlushLog()
	{
		if (_commandQueue.Count == 0) return;

		var monitor = (Gameworld as IRuntimePerformanceMonitorProvider)?.RuntimePerformanceMonitor;
		using var prepare = PersistenceTimer.Start(monitor, RuntimePersistenceStage.LogPrepare, _commandQueue.Count);
		using (new FMDB())
		{
			var count = 0;
			while (_commandQueue.TryDequeue(out var command))
			{
				if (command.RoomId == 0) continue;
				FMDB.Context.CharacterLogs.Add(command);
				count++;
			}

			prepare?.Complete();
			using var write = PersistenceTimer.Start(monitor, RuntimePersistenceStage.LogWrite, count);
			FMDB.Context.SaveChanges();
			write?.Complete();
		}

		if (_customLoggers.Count == 0) return;
		using var custom = PersistenceTimer.Start(monitor, RuntimePersistenceStage.LogCustom, _customLoggers.Count);
		foreach (var logger in _customLoggers)
		{
			logger.SaveLog();
		}
		custom?.Complete();
	}
}
