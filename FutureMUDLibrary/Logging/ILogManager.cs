using MudSharp.Character;
using MudSharp.Framework;

namespace MudSharp.Logging
{
    public interface ILogManager : IHaveFuturemud
    {
        void LogCharacterCommand(ICharacter character, string command);

		/// <summary>True if this loop still has command history awaiting the database flush.</summary>
		bool HasPendingCommand(long characterId);
        void InstallLogger(ICustomLogger logger);
        void CustomLogEntry(LogEntryType type, params object[] arguments);
        void FlushLog();
		void CloseCustomLogs();
    }
}
