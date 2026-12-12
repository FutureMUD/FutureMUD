using System.Diagnostics;
using MudSharp.Framework.Diagnostics;
using MudSharp.Server;
using MudSharp.Economy.Employment;
using MudSharp.NPC;
using MudSharp.NPC.AI.Groups;

namespace MudSharp.Framework.Scheduling;

public class HeartbeatManager : IHaveFuturemud, IHeartbeatManager
{
    private HeartbeatManagerDelegate _hourHeartbeat;
    private HeartbeatManagerDelegate _minuteHeartbeat;
    private HeartbeatManagerDelegate _secondHeartbeat;
    private HeartbeatManagerDelegate _tenSecondHeartbeat;
    private HeartbeatManagerDelegate _thirtySecondHeartbeat;

    private uint heartbeatCount;
    private readonly AiHeartbeatQueue _aiTicks;
	private readonly HeartbeatDispatch _automatic;

    public HeartbeatManager(IFuturemud gameworld) : this(gameworld, TimeProvider.System) { }

	internal HeartbeatManager(IFuturemud gameworld, TimeProvider clock)
	{
		Gameworld = gameworld;
		_aiTicks = new AiHeartbeatQueue(gameworld, InvokeSubscriber, clock);
		_automatic = new HeartbeatDispatch(gameworld, clock, DueGroups, InvokeSubscriber, _aiTicks, IsAiTick);
	}

    public void StartHeartbeatTick()
    {
        Gameworld.Scheduler.AddSchedule(new RepeatingSchedule(Gameworld, Heartbeat, ScheduleType.System,
            TimeSpan.FromSeconds(1), "Heatbeat Tick"));
    }

    public void ManuallyFireHeartbeatHour()
    {
        InvokeHeartbeat(_hourHeartbeat, "Hour");
        InvokeHeartbeat(_FuzzyHourGeneration1, "FuzzyHour1");
        InvokeHeartbeat(_FuzzyHourGeneration2, "FuzzyHour2");
        InvokeHeartbeat(_FuzzyHourGeneration3, "FuzzyHour3");
        InvokeHeartbeat(_FuzzyHourGeneration4, "FuzzyHour4");
        InvokeHeartbeat(_FuzzyHourGeneration5, "FuzzyHour5");
    }
    public void ManuallyFireHeartbeatMinute()
    {
        InvokeHeartbeat(_minuteHeartbeat, "Minute");
        InvokeHeartbeat(_FuzzyMinuteGeneration1, "FuzzyMinute1");
        InvokeHeartbeat(_FuzzyMinuteGeneration2, "FuzzyMinute2");
        InvokeHeartbeat(_FuzzyMinuteGeneration3, "FuzzyMinute3");
        InvokeHeartbeat(_FuzzyMinuteGeneration4, "FuzzyMinute4");
        InvokeHeartbeat(_FuzzyMinuteGeneration5, "FuzzyMinute5");
    }
    public void ManuallyFireHeartbeat30Second()
    {
        InvokeHeartbeat(_thirtySecondHeartbeat, "ThirtySecond");
        InvokeHeartbeat(_FuzzyThirtySecondGeneration1, "FuzzyThirtySecond1");
        InvokeHeartbeat(_FuzzyThirtySecondGeneration2, "FuzzyThirtySecond2");
        InvokeHeartbeat(_FuzzyThirtySecondGeneration3, "FuzzyThirtySecond3");
        InvokeHeartbeat(_FuzzyThirtySecondGeneration4, "FuzzyThirtySecond4");
        InvokeHeartbeat(_FuzzyThirtySecondGeneration5, "FuzzyThirtySecond5");
    }
    public void ManuallyFireHeartbeat10Second()
    {
        InvokeHeartbeat(_tenSecondHeartbeat, "TenSecond");
        InvokeHeartbeat(_FuzzyTenSecondGeneration1, "FuzzyTenSecond1");
        InvokeHeartbeat(_FuzzyTenSecondGeneration2, "FuzzyTenSecond2");
        InvokeHeartbeat(_FuzzyTenSecondGeneration3, "FuzzyTenSecond3");
        InvokeHeartbeat(_FuzzyTenSecondGeneration4, "FuzzyTenSecond4");
        InvokeHeartbeat(_FuzzyTenSecondGeneration5, "FuzzyTenSecond5");
    }
    public void ManuallyFireHeartbeat5Second()
    {
        InvokeHeartbeat(_FuzzyFiveSecondGeneration1, "FuzzyFiveSecond1");
        InvokeHeartbeat(_FuzzyFiveSecondGeneration2, "FuzzyFiveSecond2");
        InvokeHeartbeat(_FuzzyFiveSecondGeneration3, "FuzzyFiveSecond3");
        InvokeHeartbeat(_FuzzyFiveSecondGeneration4, "FuzzyFiveSecond4");
        InvokeHeartbeat(_FuzzyFiveSecondGeneration5, "FuzzyFiveSecond5");
    }
    public void ManuallyFireHeartbeatSecond()
    {
        InvokeHeartbeat(_secondHeartbeat, "Second");
    }

    #region IHaveGame Members

    public IFuturemud Gameworld { get; }

    #endregion

    /// <summary>
    ///     The SecondHeartbeat fires approximately once every second. It does not allow the same delegate to be subscribed
    ///     more than once.
    /// </summary>
    public event HeartbeatManagerDelegate SecondHeartbeat
    {
        add
        {
            if (_secondHeartbeat != null && value != null)
            {
                Unsubscribe(ref _secondHeartbeat, value, "Second");
            }

            _secondHeartbeat += value;
        }
        remove => Unsubscribe(ref _secondHeartbeat, value, "Second");
    }

    /// <summary>
    ///     The TenSecondHeartbeat fires approximately once every 10 seconds. It does not allow the same delegate to be
    ///     subscribed more than once.
    /// </summary>
    public event HeartbeatManagerDelegate TenSecondHeartbeat
    {
        add
        {
            if (_tenSecondHeartbeat != null && value != null)
            {
                Unsubscribe(ref _tenSecondHeartbeat, value, "TenSecond");
            }

            _tenSecondHeartbeat += value;
        }
        remove => Unsubscribe(ref _tenSecondHeartbeat, value, "TenSecond");
    }

    /// <summary>
    /// The ThirtySecondHeartbeat fires approximately once every 30 seconds. It does not allow the same delegate to be subscribed more than once.
    /// </summary>
    public event HeartbeatManagerDelegate ThirtySecondHeartbeat
    {
        add
        {
            if (_thirtySecondHeartbeat != null && value != null)
            {
                Unsubscribe(ref _thirtySecondHeartbeat, value, "ThirtySecond");
            }

            _thirtySecondHeartbeat += value;
        }
        remove => Unsubscribe(ref _thirtySecondHeartbeat, value, "ThirtySecond");
    }

    /// <summary>
    ///     The MinuteHeartbeat fires approximately once every minute. It does not allow the same delegate to be subscribed
    ///     more than once.
    /// </summary>
    public event HeartbeatManagerDelegate MinuteHeartbeat
    {
        add
        {
            if (_minuteHeartbeat != null && value != null)
            {
                Unsubscribe(ref _minuteHeartbeat, value, "Minute");
            }

            _minuteHeartbeat += value;
        }
        remove => Unsubscribe(ref _minuteHeartbeat, value, "Minute");
    }

    /// <summary>
    ///     The HourHeartbeat fires approximately once every hour. It does not allow the same delegate to be subscribed more
    ///     than once.
    /// </summary>
    public event HeartbeatManagerDelegate HourHeartbeat
    {
        add
        {
            if (_hourHeartbeat != null && value != null)
            {
                Unsubscribe(ref _hourHeartbeat, value, "Hour");
            }

            _hourHeartbeat += value;
        }
        remove => Unsubscribe(ref _hourHeartbeat, value, "Hour");
    }

    private event HeartbeatManagerDelegate _FuzzyFiveSecondGeneration1;
    private event HeartbeatManagerDelegate _FuzzyFiveSecondGeneration2;
    private event HeartbeatManagerDelegate _FuzzyFiveSecondGeneration3;
    private event HeartbeatManagerDelegate _FuzzyFiveSecondGeneration4;
    private event HeartbeatManagerDelegate _FuzzyFiveSecondGeneration5;
    private int _lastFiveSecondGeneration = 1;

    /// <summary>
    /// The FuzzyFiveSecondHeartbeat fires every 5 seconds but splits up subscribers into different generations so that they are approximately "load balanced" and not all fire at the same 5 second intervals
    /// </summary>
    public event HeartbeatManagerDelegate FuzzyFiveSecondHeartbeat
    {
        add
        {
            switch (_lastFiveSecondGeneration++)
            {
                case 1:
                    _FuzzyFiveSecondGeneration1 += value;
                    break;
                case 2:
                    _FuzzyFiveSecondGeneration2 += value;
                    break;
                case 3:
                    _FuzzyFiveSecondGeneration3 += value;
                    break;
                case 4:
                    _FuzzyFiveSecondGeneration4 += value;
                    break;
                case 5:
                    _FuzzyFiveSecondGeneration5 += value;
                    break;
            }

            if (_lastFiveSecondGeneration > 5)
            {
                _lastFiveSecondGeneration = 1;
            }
        }
        remove
        {
            _aiTicks.Cancel(value);
            Unsubscribe(ref _FuzzyFiveSecondGeneration1, value, "FuzzyFiveSecond1");
            Unsubscribe(ref _FuzzyFiveSecondGeneration2, value, "FuzzyFiveSecond2");
            Unsubscribe(ref _FuzzyFiveSecondGeneration3, value, "FuzzyFiveSecond3");
            Unsubscribe(ref _FuzzyFiveSecondGeneration4, value, "FuzzyFiveSecond4");
            Unsubscribe(ref _FuzzyFiveSecondGeneration5, value, "FuzzyFiveSecond5");
        }
    }

    private event HeartbeatManagerDelegate _FuzzyTenSecondGeneration1;
    private event HeartbeatManagerDelegate _FuzzyTenSecondGeneration2;
    private event HeartbeatManagerDelegate _FuzzyTenSecondGeneration3;
    private event HeartbeatManagerDelegate _FuzzyTenSecondGeneration4;
    private event HeartbeatManagerDelegate _FuzzyTenSecondGeneration5;
    private int _lastTenSecondGeneration = 1;

    /// <summary>
    /// The FuzzyTenSecondHeartbeat fires every 10 seconds but splits up subscribers into different generations so that they are approximately "load balanced" and not all fire at the same 10 second intervals
    /// </summary>
    public event HeartbeatManagerDelegate FuzzyTenSecondHeartbeat
    {
        add
        {
            switch (_lastTenSecondGeneration++)
            {
                case 1:
                    _FuzzyTenSecondGeneration1 += value;
                    break;
                case 2:
                    _FuzzyTenSecondGeneration2 += value;
                    break;
                case 3:
                    _FuzzyTenSecondGeneration3 += value;
                    break;
                case 4:
                    _FuzzyTenSecondGeneration4 += value;
                    break;
                case 5:
                    _FuzzyTenSecondGeneration5 += value;
                    break;
            }

            if (_lastTenSecondGeneration > 5)
            {
                _lastTenSecondGeneration = 1;
            }
        }
        remove
        {
            _aiTicks.Cancel(value);
            Unsubscribe(ref _FuzzyTenSecondGeneration1, value, "FuzzyTenSecond1");
            Unsubscribe(ref _FuzzyTenSecondGeneration2, value, "FuzzyTenSecond2");
            Unsubscribe(ref _FuzzyTenSecondGeneration3, value, "FuzzyTenSecond3");
            Unsubscribe(ref _FuzzyTenSecondGeneration4, value, "FuzzyTenSecond4");
            Unsubscribe(ref _FuzzyTenSecondGeneration5, value, "FuzzyTenSecond5");
        }
    }

    public event HeartbeatManagerDelegate FuzzyThirtySecondHeartbeat
    {
        add
        {
            switch (_lastThirtySecondGeneration++)
            {
                case 1:
                    _FuzzyThirtySecondGeneration1 += value;
                    break;
                case 2:
                    _FuzzyThirtySecondGeneration2 += value;
                    break;
                case 3:
                    _FuzzyThirtySecondGeneration3 += value;
                    break;
                case 4:
                    _FuzzyThirtySecondGeneration4 += value;
                    break;
                case 5:
                    _FuzzyThirtySecondGeneration5 += value;
                    break;
            }

            if (_lastThirtySecondGeneration > 5)
            {
                _lastThirtySecondGeneration = 1;
            }
        }
        remove
        {
            Unsubscribe(ref _FuzzyThirtySecondGeneration1, value, "FuzzyThirtySecond1");
            Unsubscribe(ref _FuzzyThirtySecondGeneration2, value, "FuzzyThirtySecond2");
            Unsubscribe(ref _FuzzyThirtySecondGeneration3, value, "FuzzyThirtySecond3");
            Unsubscribe(ref _FuzzyThirtySecondGeneration4, value, "FuzzyThirtySecond4");
            Unsubscribe(ref _FuzzyThirtySecondGeneration5, value, "FuzzyThirtySecond5");
        }
    }

    private event HeartbeatManagerDelegate _FuzzyThirtySecondGeneration1;
    private event HeartbeatManagerDelegate _FuzzyThirtySecondGeneration2;
    private event HeartbeatManagerDelegate _FuzzyThirtySecondGeneration3;
    private event HeartbeatManagerDelegate _FuzzyThirtySecondGeneration4;
    private event HeartbeatManagerDelegate _FuzzyThirtySecondGeneration5;
    private int _lastThirtySecondGeneration = 1;

    private event HeartbeatManagerDelegate _FuzzyMinuteGeneration1;
    private event HeartbeatManagerDelegate _FuzzyMinuteGeneration2;
    private event HeartbeatManagerDelegate _FuzzyMinuteGeneration3;
    private event HeartbeatManagerDelegate _FuzzyMinuteGeneration4;
    private event HeartbeatManagerDelegate _FuzzyMinuteGeneration5;
    private int _lastMinuteGeneration = 1;

    /// <summary>
    /// The FuzzyMinuteHeartbeat fires every 60 seconds but splits up subscribers into different generations so that they are approximately "load balanced" and not all fire at the same 60 second intervals
    /// </summary>
    public event HeartbeatManagerDelegate FuzzyMinuteHeartbeat
    {
        add
        {
            switch (_lastMinuteGeneration++)
            {
                case 1:
                    _FuzzyMinuteGeneration1 += value;
                    break;
                case 2:
                    _FuzzyMinuteGeneration2 += value;
                    break;
                case 3:
                    _FuzzyMinuteGeneration3 += value;
                    break;
                case 4:
                    _FuzzyMinuteGeneration4 += value;
                    break;
                case 5:
                    _FuzzyMinuteGeneration5 += value;
                    break;
            }

            if (_lastMinuteGeneration > 5)
            {
                _lastMinuteGeneration = 1;
            }
        }
        remove
        {
            _aiTicks.Cancel(value);
            Unsubscribe(ref _FuzzyMinuteGeneration1, value, "FuzzyMinute1");
            Unsubscribe(ref _FuzzyMinuteGeneration2, value, "FuzzyMinute2");
            Unsubscribe(ref _FuzzyMinuteGeneration3, value, "FuzzyMinute3");
            Unsubscribe(ref _FuzzyMinuteGeneration4, value, "FuzzyMinute4");
            Unsubscribe(ref _FuzzyMinuteGeneration5, value, "FuzzyMinute5");
        }
    }

    #region 5 Minute Heartbeat
    private event HeartbeatManagerDelegate _Fuzzy5mGeneration1;
    private event HeartbeatManagerDelegate _Fuzzy5mGeneration2;
    private event HeartbeatManagerDelegate _Fuzzy5mGeneration3;
    private event HeartbeatManagerDelegate _Fuzzy5mGeneration4;
    private event HeartbeatManagerDelegate _Fuzzy5mGeneration5;
    private int _last5mGeneration = 1;
    public event HeartbeatManagerDelegate FuzzyFiveMinuteHeartbeat
    {
        add
        {
            switch (_last5mGeneration++)
            {
                case 1:
                    _Fuzzy5mGeneration1 += value;
                    break;
                case 2:
                    _Fuzzy5mGeneration2 += value;
                    break;
                case 3:
                    _Fuzzy5mGeneration3 += value;
                    break;
                case 4:
                    _Fuzzy5mGeneration4 += value;
                    break;
                case 5:
                    _Fuzzy5mGeneration5 += value;
                    break;
            }

            if (_last5mGeneration > 5)
            {
                _last5mGeneration = 1;
            }
        }
        remove
        {
            Unsubscribe(ref _Fuzzy5mGeneration1, value, "FuzzyFiveMinute1");
            Unsubscribe(ref _Fuzzy5mGeneration2, value, "FuzzyFiveMinute2");
            Unsubscribe(ref _Fuzzy5mGeneration3, value, "FuzzyFiveMinute3");
            Unsubscribe(ref _Fuzzy5mGeneration4, value, "FuzzyFiveMinute4");
            Unsubscribe(ref _Fuzzy5mGeneration5, value, "FuzzyFiveMinute5");
        }
    }
    #endregion

    #region 10 Minute Heartbeat
    private event HeartbeatManagerDelegate _Fuzzy10mGeneration1;
    private event HeartbeatManagerDelegate _Fuzzy10mGeneration2;
    private event HeartbeatManagerDelegate _Fuzzy10mGeneration3;
    private event HeartbeatManagerDelegate _Fuzzy10mGeneration4;
    private event HeartbeatManagerDelegate _Fuzzy10mGeneration5;
    private int _last10mGeneration = 1;
    public event HeartbeatManagerDelegate FuzzyTenMinuteHeartbeat
    {
        add
        {
            switch (_last10mGeneration++)
            {
                case 1:
                    _Fuzzy10mGeneration1 += value;
                    break;
                case 2:
                    _Fuzzy10mGeneration2 += value;
                    break;
                case 3:
                    _Fuzzy10mGeneration3 += value;
                    break;
                case 4:
                    _Fuzzy10mGeneration4 += value;
                    break;
                case 5:
                    _Fuzzy10mGeneration5 += value;
                    break;
            }

            if (_last10mGeneration > 5)
            {
                _last10mGeneration = 1;
            }
        }
        remove
        {
            Unsubscribe(ref _Fuzzy10mGeneration1, value, "FuzzyTenMinute1");
            Unsubscribe(ref _Fuzzy10mGeneration2, value, "FuzzyTenMinute2");
            Unsubscribe(ref _Fuzzy10mGeneration3, value, "FuzzyTenMinute3");
            Unsubscribe(ref _Fuzzy10mGeneration4, value, "FuzzyTenMinute4");
            Unsubscribe(ref _Fuzzy10mGeneration5, value, "FuzzyTenMinute5");
        }
    }
    #endregion

    #region 30 Minute Heartbeat
    private event HeartbeatManagerDelegate _Fuzzy30mGeneration1;
    private event HeartbeatManagerDelegate _Fuzzy30mGeneration2;
    private event HeartbeatManagerDelegate _Fuzzy30mGeneration3;
    private event HeartbeatManagerDelegate _Fuzzy30mGeneration4;
    private event HeartbeatManagerDelegate _Fuzzy30mGeneration5;
    private int _last30mGeneration = 1;
    public event HeartbeatManagerDelegate FuzzyThirtyMinuteHeartbeat
    {
        add
        {
            switch (_last30mGeneration++)
            {
                case 1:
                    _Fuzzy30mGeneration1 += value;
                    break;
                case 2:
                    _Fuzzy30mGeneration2 += value;
                    break;
                case 3:
                    _Fuzzy30mGeneration3 += value;
                    break;
                case 4:
                    _Fuzzy30mGeneration4 += value;
                    break;
                case 5:
                    _Fuzzy30mGeneration5 += value;
                    break;
            }

            if (_last30mGeneration > 5)
            {
                _last30mGeneration = 1;
            }
        }
        remove
        {
            Unsubscribe(ref _Fuzzy30mGeneration1, value, "FuzzyThirtyMinute1");
            Unsubscribe(ref _Fuzzy30mGeneration2, value, "FuzzyThirtyMinute2");
            Unsubscribe(ref _Fuzzy30mGeneration3, value, "FuzzyThirtyMinute3");
            Unsubscribe(ref _Fuzzy30mGeneration4, value, "FuzzyThirtyMinute4");
            Unsubscribe(ref _Fuzzy30mGeneration5, value, "FuzzyThirtyMinute5");
        }
    }
    #endregion

    #region Hour Heartbeat
    private event HeartbeatManagerDelegate _FuzzyHourGeneration1;
    private event HeartbeatManagerDelegate _FuzzyHourGeneration2;
    private event HeartbeatManagerDelegate _FuzzyHourGeneration3;
    private event HeartbeatManagerDelegate _FuzzyHourGeneration4;
    private event HeartbeatManagerDelegate _FuzzyHourGeneration5;
    private int _lastHourGeneration = 1;

    /// <summary>
    /// The FuzzyHourHeartbeat fires every 3600 seconds but splits up subscribers into different generations so that they are approximately "load balanced" and not all fire at the same 3600 second intervals
    /// </summary>
    public event HeartbeatManagerDelegate FuzzyHourHeartbeat
    {
        add
        {
            switch (_lastHourGeneration++)
            {
                case 1:
                    _FuzzyHourGeneration1 += value;
                    break;
                case 2:
                    _FuzzyHourGeneration2 += value;
                    break;
                case 3:
                    _FuzzyHourGeneration3 += value;
                    break;
                case 4:
                    _FuzzyHourGeneration4 += value;
                    break;
                case 5:
                    _FuzzyHourGeneration5 += value;
                    break;
            }

            if (_lastHourGeneration > 5)
            {
                _lastHourGeneration = 1;
            }
        }
        remove
        {
            _aiTicks.Cancel(value);
            Unsubscribe(ref _FuzzyHourGeneration1, value, "FuzzyHour1");
            Unsubscribe(ref _FuzzyHourGeneration2, value, "FuzzyHour2");
            Unsubscribe(ref _FuzzyHourGeneration3, value, "FuzzyHour3");
            Unsubscribe(ref _FuzzyHourGeneration4, value, "FuzzyHour4");
            Unsubscribe(ref _FuzzyHourGeneration5, value, "FuzzyHour5");
        }
    }
    #endregion

    private void Heartbeat() => _automatic.Tick();

	private IEnumerable<HeartbeatGroup> DueGroups()
	{
        heartbeatCount++;

        // Hard set
        yield return new(_secondHeartbeat, "Second");

        if (heartbeatCount % 10 == 0)
        {
            yield return new(_tenSecondHeartbeat, "TenSecond");
        }

        if (heartbeatCount % 30 == 0)
        {
            yield return new(_thirtySecondHeartbeat, "ThirtySecond");
        }

        if (heartbeatCount % 60 == 0)
        {
            yield return new(_minuteHeartbeat, "Minute");
        }

        if (heartbeatCount % 3600 == 0)
        {
            yield return new(_hourHeartbeat, "Hour");
        }

        // Fuzzy
        switch (heartbeatCount % 5)
        {
            case 0:
                yield return new(_FuzzyFiveSecondGeneration1, "FuzzyFiveSecond1", true);
                break;
            case 1:
                yield return new(_FuzzyFiveSecondGeneration2, "FuzzyFiveSecond2", true);
                break;
            case 2:
                yield return new(_FuzzyFiveSecondGeneration3, "FuzzyFiveSecond3", true);
                break;
            case 3:
                yield return new(_FuzzyFiveSecondGeneration4, "FuzzyFiveSecond4", true);
                break;
            case 4:
                yield return new(_FuzzyFiveSecondGeneration5, "FuzzyFiveSecond5", true);
                break;
        }

        switch (heartbeatCount % 10)
        {
            case 0:
                yield return new(_FuzzyTenSecondGeneration1, "FuzzyTenSecond1", true);
                break;
            case 2:
                yield return new(_FuzzyTenSecondGeneration2, "FuzzyTenSecond2", true);
                break;
            case 4:
                yield return new(_FuzzyTenSecondGeneration3, "FuzzyTenSecond3", true);
                break;
            case 6:
                yield return new(_FuzzyTenSecondGeneration4, "FuzzyTenSecond4", true);
                break;
            case 8:
                yield return new(_FuzzyTenSecondGeneration5, "FuzzyTenSecond5", true);
                break;
        }

        switch (heartbeatCount % 30)
        {
            case 0:
                yield return new(_FuzzyThirtySecondGeneration1, "FuzzyThirtySecond1");
                break;
            case 6:
                yield return new(_FuzzyThirtySecondGeneration2, "FuzzyThirtySecond2");
                break;
            case 12:
                yield return new(_FuzzyThirtySecondGeneration3, "FuzzyThirtySecond3");
                break;
            case 18:
                yield return new(_FuzzyThirtySecondGeneration4, "FuzzyThirtySecond4");
                break;
            case 24:
                yield return new(_FuzzyThirtySecondGeneration5, "FuzzyThirtySecond5");
                break;
        }

        switch (heartbeatCount % 60)
        {
            case 0:
                yield return new(_FuzzyMinuteGeneration1, "FuzzyMinute1", true);
                break;
            case 12:
                yield return new(_FuzzyMinuteGeneration2, "FuzzyMinute2", true);
                break;
            case 24:
                yield return new(_FuzzyMinuteGeneration3, "FuzzyMinute3", true);
                break;
            case 36:
                yield return new(_FuzzyMinuteGeneration4, "FuzzyMinute4", true);
                break;
            case 48:
                yield return new(_FuzzyMinuteGeneration5, "FuzzyMinute5", true);
                break;
        }

        switch (heartbeatCount % 300)
        {
            case 0:
                yield return new(_Fuzzy5mGeneration1, "FuzzyFiveMinute1");
                break;
            case 60:
                yield return new(_Fuzzy5mGeneration2, "FuzzyFiveMinute2");
                break;
            case 120:
                yield return new(_Fuzzy5mGeneration3, "FuzzyFiveMinute3");
                break;
            case 180:
                yield return new(_Fuzzy5mGeneration4, "FuzzyFiveMinute4");
                break;
            case 240:
                yield return new(_Fuzzy5mGeneration5, "FuzzyFiveMinute5");
                break;
        }

        switch (heartbeatCount % 600)
        {
            case 0:
                yield return new(_Fuzzy10mGeneration1, "FuzzyTenMinute1");
                break;
            case 120:
                yield return new(_Fuzzy10mGeneration2, "FuzzyTenMinute2");
                break;
            case 240:
                yield return new(_Fuzzy10mGeneration3, "FuzzyTenMinute3");
                break;
            case 360:
                yield return new(_Fuzzy10mGeneration4, "FuzzyTenMinute4");
                break;
            case 480:
                yield return new(_Fuzzy10mGeneration5, "FuzzyTenMinute5");
                break;
        }

        switch (heartbeatCount % 1800)
        {
            case 0:
                yield return new(_Fuzzy30mGeneration1, "FuzzyThirtyMinute1");
                break;
            case 360:
                yield return new(_Fuzzy30mGeneration2, "FuzzyThirtyMinute2");
                break;
            case 720:
                yield return new(_Fuzzy30mGeneration3, "FuzzyThirtyMinute3");
                break;
            case 1080:
                yield return new(_Fuzzy30mGeneration4, "FuzzyThirtyMinute4");
                break;
            case 1440:
                yield return new(_Fuzzy30mGeneration5, "FuzzyThirtyMinute5");
                break;
        }

        switch (heartbeatCount % 3600)
        {
            case 0:
                yield return new(_FuzzyHourGeneration1, "FuzzyHour1", true);
                break;
            case 720:
                yield return new(_FuzzyHourGeneration2, "FuzzyHour2", true);
                break;
            case 1440:
                yield return new(_FuzzyHourGeneration3, "FuzzyHour3", true);
                break;
            case 2160:
                yield return new(_FuzzyHourGeneration4, "FuzzyHour4", true);
                break;
            case 2880:
                yield return new(_FuzzyHourGeneration5, "FuzzyHour5", true);
                break;
        }

    }

	private static bool IsAiTick(HeartbeatManagerDelegate callback) =>
		callback.Target is IGroupAI ||
		callback.Target is IArtificialIntelligenceControlledCharacter && callback.Method.DeclaringType == typeof(PerceivedItem);

	public void AppendPerformanceReport(System.Text.StringBuilder sb)
	{
		sb.AppendLine("Heartbeat subscribers:");
		_automatic.AppendReport(sb);
		_aiTicks.AppendReport(sb);
		EmploymentOperationsDispatcher.AppendReport(Gameworld, sb);
		EcologyTicks.For(Gameworld).AppendReport(sb);
		if (Gameworld.EnvironmentalMagic?.RegionalGathering is MudSharp.Magic.Environment.RegionalGatheringCoordinator regional)
		{
			regional.AppendReport(sb);
		}
		AppendSubscriberCount(sb, "Second", _secondHeartbeat);
		AppendSubscriberCount(sb, "Ten Second", _tenSecondHeartbeat);
		AppendSubscriberCount(sb, "Thirty Second", _thirtySecondHeartbeat);
		AppendSubscriberCount(sb, "Minute", _minuteHeartbeat);
		AppendSubscriberCount(sb, "Hour", _hourHeartbeat);
		AppendSubscriberCount(sb, "Fuzzy Five Second", _FuzzyFiveSecondGeneration1, _FuzzyFiveSecondGeneration2,
			_FuzzyFiveSecondGeneration3, _FuzzyFiveSecondGeneration4, _FuzzyFiveSecondGeneration5);
		AppendSubscriberCount(sb, "Fuzzy Ten Second", _FuzzyTenSecondGeneration1, _FuzzyTenSecondGeneration2,
			_FuzzyTenSecondGeneration3, _FuzzyTenSecondGeneration4, _FuzzyTenSecondGeneration5);
		AppendSubscriberCount(sb, "Fuzzy Thirty Second", _FuzzyThirtySecondGeneration1, _FuzzyThirtySecondGeneration2,
			_FuzzyThirtySecondGeneration3, _FuzzyThirtySecondGeneration4, _FuzzyThirtySecondGeneration5);
		AppendSubscriberCount(sb, "Fuzzy Minute", _FuzzyMinuteGeneration1, _FuzzyMinuteGeneration2,
			_FuzzyMinuteGeneration3, _FuzzyMinuteGeneration4, _FuzzyMinuteGeneration5);
		AppendSubscriberCount(sb, "Fuzzy Five Minute", _Fuzzy5mGeneration1, _Fuzzy5mGeneration2,
			_Fuzzy5mGeneration3, _Fuzzy5mGeneration4, _Fuzzy5mGeneration5);
		AppendSubscriberCount(sb, "Fuzzy Ten Minute", _Fuzzy10mGeneration1, _Fuzzy10mGeneration2,
			_Fuzzy10mGeneration3, _Fuzzy10mGeneration4, _Fuzzy10mGeneration5);
		AppendSubscriberCount(sb, "Fuzzy Thirty Minute", _Fuzzy30mGeneration1, _Fuzzy30mGeneration2,
			_Fuzzy30mGeneration3, _Fuzzy30mGeneration4, _Fuzzy30mGeneration5);
		AppendSubscriberCount(sb, "Fuzzy Hour", _FuzzyHourGeneration1, _FuzzyHourGeneration2,
			_FuzzyHourGeneration3, _FuzzyHourGeneration4, _FuzzyHourGeneration5);
	}

	private void Unsubscribe(ref HeartbeatManagerDelegate subscribers, HeartbeatManagerDelegate value, string cadence)
	{
		var before = subscribers;
		subscribers -= value;
		if (!ReferenceEquals(before, subscribers)) _automatic.Cancel(cadence, before, value);
	}

	// Explicit staff triggers retain synchronous multicast snapshot semantics.
	private void InvokeHeartbeat(HeartbeatManagerDelegate callbacks, string cadence)
	{
		foreach (var callback in Delegate.EnumerateInvocationList(callbacks)) InvokeSubscriber(callback, cadence);
	}

	private void InvokeSubscriber(HeartbeatManagerDelegate callback, string cadence)
	{
		var started = Stopwatch.GetTimestamp();
		try
		{
			callback();
		}
		catch (Exception error)
		{
			AnnotateFailure(error, callback, cadence);
			throw;
		}

		var elapsed = Stopwatch.GetTimestamp() - started;
		if ((Gameworld as IRuntimePerformanceMonitorProvider)?.RuntimePerformanceMonitor is { Enabled: true } monitor)
		{
			monitor.RecordHeartbeatCallback(cadence, callback, elapsed);
		}

		if (elapsed > Stopwatch.Frequency / 10)
		{
			Console.WriteLine($"[PERF] {cadence} heartbeat {callback.Method.DeclaringType?.FullName}.{callback.Method.Name} took {Stopwatch.GetElapsedTime(0, elapsed).TotalMilliseconds:N1}ms.");
		}
	}

	private static void AnnotateFailure(Exception error, HeartbeatManagerDelegate callback, string cadence)
	{
		ExceptionReporter.Annotate(error,
			("Operation", () => $"Heartbeat {cadence}: {callback.Method.DeclaringType?.FullName}.{callback.Method.Name}"),
			("EntityType", () => (callback.Target as IFrameworkItem)?.FrameworkItemType),
			("EntityId", () => (callback.Target as IFrameworkItem)?.Id));
	}

	private static void AppendSubscriberCount(System.Text.StringBuilder sb, string name,
		params HeartbeatManagerDelegate[] callbacks)
	{
		var count = 0;
		foreach (var callbackList in callbacks)
		{
			if (callbackList is null)
			{
				continue;
			}

			foreach (var _ in Delegate.EnumerateInvocationList(callbackList))
			{
				count++;
			}
		}

		sb.AppendLine($"\t{name}: {count:N0}");
	}
}
