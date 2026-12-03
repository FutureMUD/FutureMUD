using MudSharp.Accounts;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems;
using MudSharp.Menus;
using MudSharp.Network;
using MudSharp.PerceptionEngine.Handlers;

namespace MudSharp.Framework;

public sealed class FuturemudControlContext : IFuturemudControlContext
{
    private readonly List<IMonitor> _observedBy = new();

    private readonly List<IMonitorable> _observes = new();
    private IPlayerConnection _connection;
    private IControllable _context;
    // Kept while the connected player is using an in-world editor or scripted event.
    private ICharacter _presenceCharacter;

    internal ICharacter ConnectedWorldCharacter => !Closing && _connection?.State == ConnectionState.Open ? _presenceCharacter : null;

    //static FuturemudControlContext() {
    //    BuildCommandsTree();
    //}

    public FuturemudControlContext(IPlayerConnection player, IFuturemud game)
    {
        _connection = player;
        _context = new MainMenu(game, this);
        OutputHandler = new PlayerOutputHandler(new StringBuilder(), null);
        Gameworld = game;

        _context.AssumeControl(this);
    }

    public IGameItemProto GameItemEdit { get; private set; }

    public string Prompt => "\n> ";

    public IOutputHandler OutputHandler { get; private set; }

    public IAccount Account { get; private set; }

    public IFuturemud Gameworld { get; }

    /// <summary>
    ///     This function passes through a command to the relevant controllable object, which will return the
    ///     string results, and if there is a context change, a reference to the new context.
    /// </summary>
    public void HandleCommand(string command)
    {
        if (_context.HandleSubContext(command))
        {
            return;
        }

        _context.ExecuteCommand(command);
		ApplyPendingContext();
	}

	internal bool IsControlling(IControllable context) => ReferenceEquals(_context, context) && !Closing &&
		_connection?.State == ConnectionState.Open;
	public bool IsSensitiveInput => _context is Menu { IsSensitiveInput: true };
	public bool AwaitingAccountSecurityWork => _context is Menu { AwaitingAccountSecurityWork: true };
	internal void SendPrivateSecurityMessage(string message) => _connection?.AddOutgoing(message + "\n");

	internal void ApplyPendingContext()
	{

        if (_context?.NextContext == null)
        {
            return;
        }

        _context.LoseControl(this);
        _context = _context.NextContext;
        if (_context is LoggedInMenu or MainMenu) EndRoomPresence();
        _context.AssumeControl(this);
    }

    void IAccountController.BindAccount(IAccount loginAccount)
    {
        if (loginAccount.ControllingContext != null)
        {
            if (loginAccount.ControllingContext != this)
            {
                loginAccount.ControllingContext.DetachConnection();
                Console.WriteLine($"Connection closed due to account {loginAccount.Name} being logged into from another connection.");
            }
        }

        if (Account != null)
        {
            if (Account.ControllingContext == this && Account == loginAccount)
            {
                return;
            }

            Console.WriteLine("Account " + Account.Name + " has logged out.");
        }

        Account = loginAccount;
        Account.Register(this);
        _connection?.NegotiateClientSet();
    }

    public void Close()
    {
        EndRoomPresence();
        Account?.Register(default);
        _connection?.PrepareOutgoing();
        _connection?.SendOutgoing();
        Closing = true;
		if (_connection is IAsyncPlayerConnection asyncConnection)
		{
			asyncConnection.RequestClose(ConnectionCloseMode.Drain);
		}
		else
		{
			_connection?.Dispose();
		}
    }

    void IAccountController.DetachConnection()
    {
        if (_connection == null)
        {
            return;
        }

        RequestConnectionClose(_connection);
        _connection = null;
        Account?.Gameworld.SystemMessage($"Account {Account.Name.Proper()} has disconnected.", true);
        ICharacter characterContext = _context as ICharacter ?? _presenceCharacter;
        EndRoomPresence();
		if (characterContext is not null) MudSharp.Economy.Shops.HaggleService.CancelPending(characterContext);
        if (characterContext is not null)
        {
            CharacterInstanceFocusService.TryReturnFocusToPrimary(characterContext, string.Empty, false);
            characterContext = _context as ICharacter ?? CharacterInstanceFocusService.GetLogoutIdentityActor(characterContext);
        }

        bool hasNoTimeOutEffect = characterContext?.CombinedEffectsOfType<INoTimeOutEffect>()
            .Any(x => x.Applies()) ?? false;
        if (characterContext?.IsGuest ?? false)
        {
            if (!hasNoTimeOutEffect)
            {
                characterContext.AddEffect(new LinkdeadLogout(characterContext),
                    TimeSpan.FromSeconds(1));
            }
            else
            {
                characterContext.RemoveAllEffects(effect => effect.IsEffectType<LinkdeadLogout>());
            }
        }
        else
        {
            characterContext?.OutputHandler.Handle(
                new EmoteOutput(new Emote("@ have|has gone linkdead.", characterContext),
                    flags: OutputFlags.SuppressObscured));
            if (characterContext is not null)
            {
                if (!hasNoTimeOutEffect)
                {
                    characterContext.AddEffect(new LinkdeadLogout(characterContext),
                        TimeSpan.FromMinutes(10));
                }
                else
                {
                    characterContext.RemoveAllEffects(effect => effect.IsEffectType<LinkdeadLogout>());
                }
            }
        }
    }

	internal static void RequestConnectionClose(IPlayerConnection connection)
	{
		if (connection is IAsyncPlayerConnection asyncConnection)
		{
			asyncConnection.RequestClose(ConnectionCloseMode.Drain);
			return;
		}

		connection.State = ConnectionState.Closing;
	}

    public void AddObservee(IMonitorable observee)
    {
        if (_observes.Contains(observee))
        {
            return;
        }

        _observes.Add(observee);
        observee.AddObserver(this);
    }

    public void UpdateObservers()
    {
        if (!_observedBy.Any() || OutputHandler?.HasBufferedOutput != true ||
            string.IsNullOrEmpty(OutputHandler.BufferedOutput))
        {
            return;
        }

        var sb = new StringBuilder();
        sb.AppendLine();
        sb.AppendLine("Watch:");
        sb.Append(OutputHandler.BufferedOutput);
        sb.AppendLine();
        sb.AppendLine("End Watch");
        foreach (var observer in _observedBy.ToList())
        {
            observer.OutputHandler.Send(sb.ToString(), false, true);
        }
    }

    void IMonitorable.AddObserver(IMonitor observer)
    {
        if (!_observedBy.Contains(observer))
        {
            _observedBy.Add(observer);
        }
    }

    public void RemoveObservee(IMonitorable observee)
    {
        if (!_observes.Contains(observee))
        {
            return;
        }

        _observes.Remove(observee);
        observee.RemoveObserver(this);
    }

    void IMonitorable.RemoveObserver(IMonitor observer)
    {
        if (_observedBy.Contains(observer))
        {
            _observedBy.Remove(observer);
        }
    }

    public void Dispose()
    {
        EndRoomPresence();
        Account = null;
        _context?.LoseControl(this);
        _context = null;
        foreach (IMonitorable observee in _observes.ToList())
        {
            RemoveObservee(observee);
        }
    }

    public void Register(IOutputHandler handler)
    {
        OutputHandler = handler;
        Actor?.Register(handler);
    }

    public void SetContext(IControllable context)
    {
        _context?.LoseControl(this);
        _context = context;
        if (_context is LoggedInMenu or MainMenu) EndRoomPresence();
        _context?.AssumeControl(this);
    }

    public string LDescAdditionalTags
    {
        get
        {
            if (_connection == null || _connection.State != ConnectionState.Open)
            {
                return " (link dead)".Colour(Telnet.Red);
            }

            // Idle after 10 minutes
            return _connection.InactivityMilliseconds > 600000 ? " (idle)".Colour(Telnet.Red) : "";
        }
    }

    public long InactivityMilliseconds => _connection?.InactivityMilliseconds ?? 0L;

    public bool Closing { get; private set; }

    public ICharacter Actor { get; private set; }

    public int Timeout => _context?.Timeout ?? 1000 * 60 * 60;

    public string IPAddress => _connection?.IP ?? "n/a";

    public void UpdateControlFocus(ICharacter newFocus)
    {
        Actor = newFocus;
        TrackWorldCharacter(newFocus);
    }

    internal void TrackWorldCharacter(ICharacter newFocus)
    {
        if (newFocus is null || _connection?.State != ConnectionState.Open || Closing ||
            ReferenceEquals(newFocus, _presenceCharacter)) return;
        EndRoomPresence();
        if (!newFocus.IsPlayerCharacter || newFocus.IsGuest) return;
        MudSharp.Character.CharacterRoomPresenceRecorder.Begin(newFocus);
        _presenceCharacter = newFocus;
    }

    private void EndRoomPresence()
    {
        if (_presenceCharacter is null) return;
        MudSharp.Character.CharacterRoomPresenceRecorder.End(_presenceCharacter);
        _presenceCharacter = null;
    }

    public void CuePrompt()
    {
        if (_context?.HasPrompt ?? false)
        {
            OutputHandler.Send(_context.Prompt, false);
        }
    }

    public void Quit()
    {
        Console.WriteLine("Account {0} has quit.", Account.Name);
        Dispose();
    }

    public void CloseSubContext()
    {
        if (_context is ISubContextController controller)
        {
            controller.CloseSubContext();
        }
    }
}
