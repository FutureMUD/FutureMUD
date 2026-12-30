using Microsoft.EntityFrameworkCore;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Economy;
using MudSharp.Economy.Civil;
using MudSharp.Economy.Wages;
using MudSharp.Economy.Employment;
using MudSharp.Framework.Save;
using MudSharp.FutureProg.Variables;
using MudSharp.GameItems;
using MudSharp.Models;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Intervals;
using MudSharp.TimeAndDate.Listeners;
using MudSharp.TimeAndDate.Time;
using System.Diagnostics;

namespace MudSharp.Community;

public partial class Clan : SaveableItem, IClan, IPostCharacterLoadFinalisable
{
    private static IFutureProg CanCreateClanProg;
    private static IFutureProg OnCreateClanProg;

    internal Clan(MudSharp.Models.Clan clan, IFuturemud gameworld)
    {
        Gameworld = gameworld;
        _id = clan.Id;
        _name = clan.Name;
        Alias = clan.Alias;
        FullName = clan.FullName;
        Description = clan.Description;
        _calendar = Gameworld.Calendars.Get(clan.CalendarId);
        ShowClanMembersInWho = clan.ShowClanMembersInWho;
		ShowFormsOfAddressInLook = clan.ShowFormsOfAddressInLook;
        ShowFamousMembersInNotables = clan.ShowFamousMembersInNotables;
        Sphere = clan.Sphere;
        IsTemplate = clan.IsTemplate;
        _paymasterId = clan.PaymasterId;
        _paymasterItemProtoId = clan.PaymasterItemProtoId;
        MaximumPeriodsOfUncollectedBackPay = clan.MaximumPeriodsOfUncollectedBackPay;
        _clanBankAccountId = clan.BankAccountId;
        OnPayProg = Gameworld.FutureProgs.Get(clan.OnPayProgId ?? 0);
        _payInterval = new RecurringInterval
        {
            Type = (IntervalType)clan.PayIntervalType,
            IntervalAmount = clan.PayIntervalModifier,
            Modifier = clan.PayIntervalOther,
            SecondaryModifier = clan.PayIntervalOtherSecondary,
            OrdinalFallbackMode = (OrdinalFallbackMode)clan.PayIntervalFallback
        };
        MudTime payTime = Calendar.FeedClock.GetStoredTimeOrFallback(clan.PayIntervalReferenceTime,
            StoredMudTimeFallback.CurrentTime, "Clan", clan.Id, clan.Name, "PayIntervalReferenceTime", Calendar);
        var payDate = Calendar.GetStoredDateOrFallback(clan.PayIntervalReferenceDate,
            StoredMudDateFallback.CurrentDate, "Clan", clan.Id, clan.Name, "PayIntervalReferenceDate");
        _nextPay = new MudDateTime(
            PayInterval.GetNextDate(Calendar, payDate), payTime,
            payTime.Timezone);
        foreach (ClanTreasuryRoom room in clan.ClansTreasuryRooms)
        {
            IRoom gameRoom = gameworld.Rooms.Get(room.RoomId);
            gameRoom.RoomRequestsDeletion -= TreasuryRoomRequestsDeletion;
            gameRoom.RoomRequestsDeletion += TreasuryRoomRequestsDeletion;
            _treasuryRooms.Add(gameRoom);
        }

        foreach (ClanAdministrationRoom room in clan.ClansAdministrationRooms)
        {
            IRoom gameRoom = gameworld.Rooms.Get(room.RoomId);
            gameRoom.RoomRequestsDeletion -= AdminRoomRequestsDeletion;
            gameRoom.RoomRequestsDeletion += AdminRoomRequestsDeletion;
            _administrationRooms.Add(gameRoom);
        }

        foreach (ClanHallRoom room in clan.ClansHallRooms)
        {
            IRoom gameRoom = gameworld.Rooms.Get(room.RoomId);
            gameRoom.RoomRequestsDeletion -= ClanHallRoomRequestsDeletion;
            gameRoom.RoomRequestsDeletion += ClanHallRoomRequestsDeletion;
            _clanHallRooms.Add(gameRoom);
        }

        DiscordChannelId = clan.DiscordChannelId;
    }

    private void ClanHallRoomRequestsDeletion(object sender, EventArgs e)
    {
        _clanHallRooms.Remove((IRoom)sender);
        Changed = true;
    }

    private void AdminRoomRequestsDeletion(object sender, EventArgs e)
    {
        _administrationRooms.Remove((IRoom)sender);
        Changed = true;
    }

    private void TreasuryRoomRequestsDeletion(object sender, EventArgs e)
    {
        _treasuryRooms.Remove((IRoom)sender);
        Changed = true;
    }

    public override void Save()
    {
        using (new FMDB())
        {
            Models.Clan clan = FMDB.Context.Clans.Find(Id);
            clan.Name = Name;
            clan.FullName = FullName;
            clan.Alias = Alias;
            clan.CalendarId = Calendar.Id;
            clan.Description = Description;
            clan.ShowClanMembersInWho = ShowClanMembersInWho;
			clan.ShowFormsOfAddressInLook = ShowFormsOfAddressInLook;
            clan.ShowFamousMembersInNotables = ShowFamousMembersInNotables;
            clan.Sphere = Sphere;
            clan.IsTemplate = IsTemplate;
            clan.PayIntervalType = (int)PayInterval.Type;
            clan.PayIntervalModifier = PayInterval.IntervalAmount;
            clan.PayIntervalOther = PayInterval.Modifier;
            clan.PayIntervalOtherSecondary = PayInterval.SecondaryModifier;
            clan.PayIntervalFallback = (int)PayInterval.OrdinalFallbackMode;
            clan.PayIntervalReferenceDate = NextPay.Date.GetDateString();
            clan.PayIntervalReferenceTime = NextPay.Time.GetTimeString();
            clan.BankAccountId = _clanBankAccountId;
            clan.PaymasterId = _paymasterId;
            clan.PaymasterItemProtoId = _paymasterItemProtoId;
            clan.MaximumPeriodsOfUncollectedBackPay = MaximumPeriodsOfUncollectedBackPay;
            clan.OnPayProgId = OnPayProg?.Id;
            clan.DiscordChannelId = DiscordChannelId;
            FMDB.Context.ClansAdministrationRooms.RemoveRange(clan.ClansAdministrationRooms);
            foreach (IRoom room in AdministrationRooms)
            {
                clan.ClansAdministrationRooms.Add(new Models.ClanAdministrationRoom { Clan = clan, RoomId = room.Id });
            }

            FMDB.Context.ClansHallRooms.RemoveRange(clan.ClansHallRooms);
            foreach (IRoom room in ClanHallRooms)
            {
                clan.ClansHallRooms.Add(new Models.ClanHallRoom { Clan = clan, RoomId = room.Id });
            }

            FMDB.Context.ClansTreasuryRooms.RemoveRange(clan.ClansTreasuryRooms);
            foreach (IRoom room in TreasuryRooms)
            {
                clan.ClansTreasuryRooms.Add(new Models.ClanTreasuryRoom { Clan = clan, RoomId = room.Id });
            }

            FMDB.Context.SaveChanges();
        }

        Changed = false;
    }

    public override string FrameworkItemType => "Clan";

    public void SetRank(IClanMembership membership, IRank newRank)
    {
        membership.Rank = newRank;
        membership.Changed = true;
    }

    public void SetPaygrade(IClanMembership membership, IPaygrade newPaygrade)
    {
        membership.Paygrade = newPaygrade;
        membership.Changed = true;
    }

    public void RemoveMembership(IClanMembership membership)
    {
		ActiveJobBase.RelinquishClanGrants(Gameworld.ActiveJobs, membership);
        membership.IsArchivedMembership = true;
        List<IAppointment> oldAppointments = membership.Appointments.ToList();
        membership.Appointments.Clear();
        foreach (var recall in Appointments.SelectMany(x => x.Elections).Where(x => x.IsRecall && !x.IsFinalised).ToList())
        {
            recall.WithdrawNomination(membership);
        }
        foreach (var control in ExternalControls.Where(x => x.VassalClan == this && x.Appointees.Remove(membership)))
        {
            control.Changed = true;
        }
        foreach (IAppointment appointment in oldAppointments)
        {
            appointment.CheckForByElections();
        }

        membership.Changed = true;
        Gameworld.Actors.Get(membership.MemberId)?.RemoveMembership(membership);
        Gameworld.CachedActors.Get(membership.MemberId)?.RemoveMembership(membership);
    }

    public void DismissAppointment(IClanMembership membership, IAppointment appointment)
    {
		ActiveJobBase.RelinquishClanGrants(Gameworld.ActiveJobs, membership, appointment);
        membership.Appointments.Remove(appointment);
        foreach (var recall in appointment.Elections.Where(x => x.IsRecall && !x.IsFinalised).ToList())
        {
            recall.WithdrawNomination(membership);
        }
        foreach (var control in ExternalControls.Where(x => x.VassalClan == this &&
                     x.ControlledAppointment == appointment && x.Appointees.Remove(membership)))
        {
            control.Changed = true;
        }
        membership.Changed = true;
        appointment.CheckForByElections();
    }

    public bool FreePosition(IAppointment appointment)
    {
        return ClanCommandUtilities.HasFreePosition(appointment, Memberships, ExternalControls);
    }

    public bool FreePosition(IAppointment appointment, IClan liegeClan)
    {
        IExternalClanControl external =
            ExternalControls.FirstOrDefault(
                x =>
                    x.LiegeClan == liegeClan && x.VassalClan == this &&
                    x.ControlledAppointment == appointment);

        return (external?.NumberOfAppointments - external?.Appointees.Count ?? 0) > 0;
    }

    public static bool CanCreateClan(ICharacter character)
    {
        return CanCreateClanProg?.ExecuteBool(character) ?? true;
    }

    public static void SetupClans(IFuturemud gameworld)
    {
        string stringValue = gameworld.GetStaticConfiguration("PlayersCanCreateClansProg");
        if (stringValue != null && long.TryParse(stringValue, out long value))
        {
            CanCreateClanProg = gameworld.FutureProgs.Get(value);
        }

        stringValue = gameworld.GetStaticConfiguration("OnCreateClanProg");
        if (stringValue != null && long.TryParse(stringValue, out value))
        {
            OnCreateClanProg = gameworld.FutureProgs.Get(value);
        }
    }

	internal static void AccruePay(IClanMembership member, IPaygrade paygrade, IAppointment appointment = null)
	{
		if (member.IsArchivedMembership)
		{
			return;
		}

		var amount = paygrade.PayAmount;
		var before = member.BackPayDiciontary?.GetValueOrDefault(paygrade.PayCurrency) ?? 0M;
		// A zero award still enforces the member's current backpay cap.
		member.AwardPay(paygrade.PayCurrency, amount);
		if (amount == 0M)
		{
			return;
		}

		var description = appointment is null
			? $"Paygrade {paygrade.Name} payroll accrual"
			: $"Appointment {appointment.Name} payroll accrual";
		var entry = ClanPayrollHistoryEntry.Create(member, paygrade.PayCurrency, amount, ClanPayrollHistoryType.PayAccrued,
			description, paygrade, appointment);
		if (MudSharp.Economy.Lending.LoanService.GuardingSettlement)
			WageService.Award(member.Clan.Gameworld, member, paygrade, appointment,
				member.BackPayDiciontary.GetValueOrDefault(paygrade.PayCurrency) - before, entry.Id);
	}

	protected virtual void ProcessPays(object[] arguments)
	{
		var due = _nextPay;
		WageService.Payroll(Gameworld, this, accrue =>
		{
			if (accrue) AccrueMembers();
			_nextPay = new MudDateTime(PayInterval.GetNextDateExclusive(Calendar, due.Date), due.Time, due.TimeZone);
			Changed = true;
		}, () => { _nextPay = due; Changed = true; });

		// Registering a rolled-back, still-due date would retry synchronously.
		SchedulePayday();
	}

	private void AccrueMembers()
	{
		// A charter replaces cash pay only for its named retainers and funded commissions.
		foreach (var member in Memberships)
		{
			if (member.IsArchivedMembership || WageService.Frozen(Gameworld, Id, member.MemberId)) continue;
			if (member.Paygrade is { } paygrade && !MunicipalService.ReplacesNativePay(Gameworld, Id, member.MemberId))
				AccruePay(member, paygrade);
			foreach (var appointment in member.Appointments)
			{
				if (appointment.Paygrade is { } appointmentGrade &&
				    !MunicipalService.ReplacesNativePay(Gameworld, Id, member.MemberId, appointment.Id))
					AccruePay(member, appointmentGrade, appointment);
			}
		}
	}

    public class ClanFactory
    {
        public static IClan LoadClan(MudSharp.Models.Clan clan, IFuturemud gameworld)
        {
            return new Clan(clan, gameworld);
        }
    }

    #region IClan Members

    private bool _isTemplate;
    public bool IsTemplate
    {
        get => _isTemplate;
        set
        {
            if (_isTemplate == value)
            {
                return;
            }

            _isTemplate = value;
            foreach (var election in Appointments.SelectMany(x => x.Elections).ToList())
            {
                election.SetupListeners(election.ElectionStage);
            }

            if (!value)
            {
                LoadElections();
            }
        }
    }

    public bool ShowClanMembersInWho { get; set; }
	public bool ShowFormsOfAddressInLook { get; set; } = true;

    public string Sphere { get; set; }
    public bool ShowFamousMembersInNotables { get; set; }
    public ulong? DiscordChannelId { get; set; }
    public string Alias { get; set; }

    private string _fullName;

    public string FullName
    {
        get => _fullName;
        set
        {
            _fullName = value;
            _name = value;
        }
    }

    IEnumerable<string> IHaveMultipleNames.Names => [Name, FullName, Alias];

    public string Description { get; set; }

    private readonly List<IRoom> _treasuryRooms = new();
    public IEnumerable<IRoom> TreasuryRooms => _treasuryRooms;

    private readonly List<IRoom> _administrationRooms = new();
    public IEnumerable<IRoom> AdministrationRooms => _administrationRooms;

    private readonly List<IRoom> _clanHallRooms = new();
    public IEnumerable<IRoom> ClanHallRooms => _clanHallRooms;

    public void AddTreasuryRoom(IRoom room)
    {
        _treasuryRooms.Add(room);
        Changed = true;
    }
    public void RemoveTreasuryRoom(IRoom room)
    {
        _treasuryRooms.Remove(room);
        Changed = true;
    }
    public void AddAdministrationRoom(IRoom room)
    {
        _administrationRooms.Add(room);
        Changed = true;
    }
    public void RemoveAdministrationRoom(IRoom room)
    {
        _administrationRooms.Remove(room);
        Changed = true;
    }
    public void AddClanHallRoom(IRoom room)
    {
        if (_clanHallRooms.Contains(room))
        {
            return;
        }

        room.RoomRequestsDeletion -= ClanHallRoomRequestsDeletion;
        room.RoomRequestsDeletion += ClanHallRoomRequestsDeletion;
        _clanHallRooms.Add(room);
        Changed = true;
    }
    public void RemoveClanHallRoom(IRoom room)
    {
        if (_clanHallRooms.Remove(room))
        {
            room.RoomRequestsDeletion -= ClanHallRoomRequestsDeletion;
            Changed = true;
        }
    }

    private IEmploymentHostState _employment;
    public IEmploymentHostState Employment => _employment ??= EmploymentPersistenceStore.LoadOrCreate(this);
    public bool HasUnloadedEmployment => _employment is null;
    public EmploymentHostType EmploymentHostType => MudSharp.Economy.Employment.EmploymentHostType.Clan;
    public IMarket Market => null;

    private long? _clanBankAccountId;
    private IBankAccount _clanBankAccount;

    public IBankAccount ClanBankAccount
    {
        get => _clanBankAccount ??= Gameworld.BankAccounts.Get(_clanBankAccountId ?? 0L);
        set
        {
            _clanBankAccount = value;
            _clanBankAccountId = value?.Id;
            Changed = true;
        }
    }

    private readonly List<IRank> _ranks = new();
    public virtual List<IRank> Ranks => _ranks;

    public List<IAppointment> Appointments { get; } = new();

    public List<IClanMembership> Memberships { get; } = new();

    private readonly List<IPaygrade> _paygrades = new();
    public virtual List<IPaygrade> Paygrades => _paygrades;

    private readonly List<IClanBudget> _budgets = new();
    public virtual List<IClanBudget> Budgets => _budgets;

    public virtual List<IExternalClanControl> ExternalControls { get; } = new();

    private RecurringInterval _payInterval;

    public RecurringInterval PayInterval
    {
        get => _payInterval;
        set
        {
            _payInterval = value;
            _paydayListener?.CancelListener();
            SchedulePayday();
            Changed = true;
        }
    }

    private MudDateTime _nextPay;

    public MudDateTime NextPay
    {
        get => _nextPay;
        set
        {
            _nextPay = value;
            _paydayListener?.CancelListener();
            SchedulePayday();
            Changed = true;
        }
    }

    private long? _paymasterId;
    private ICharacter _paymaster;

    /// <summary>
    ///     If not null, the Paymaster must be present for pay to be collected
    /// </summary>
    public ICharacter Paymaster
    {
        get
        {
            if (_paymaster != null)
            {
                return _paymaster;
            }

            _paymaster = Gameworld.TryGetCharacter(_paymasterId ?? 0, true);
            return _paymaster;
        }
        set
        {
            _paymaster = value;
            _paymasterId = value?.Id;
            Changed = true;
        }
    }

    private long? _paymasterItemProtoId;
    private IGameItemProto _paymasterItemProto;

    /// <summary>
    ///     If not null, an instance of the paymaster item proto must exist in the location for pay to be collected
    /// </summary>
    public IGameItemProto PaymasterItemProto
    {
        get
        {
            if (_paymasterItemProto != null)
            {
                return _paymasterItemProto;
            }

            _paymasterItemProto = Gameworld.ItemProtos.Get(_paymasterItemProtoId ?? 0);
            return _paymasterItemProto;
        }
        set
        {
            _paymasterItemProto = value;
            _paymasterItemProtoId = value?.Id;
            Changed = true;
        }
    }

    /// <summary>
    ///     Executed when someone collects pay in this clan
    /// </summary>
    public IFutureProg OnPayProg { get; set; }

    public int? MaximumPeriodsOfUncollectedBackPay { get; set; }

    private ICalendar _calendar;

    public ICalendar Calendar
    {
        get => _calendar;
        set
        {
            if (_calendar is not null && _calendar != value && value is not null)
            {
                Changed = true;
                _calendar = value;
                NextPay = NextPay.ConvertToOtherCalendar(value);
                foreach (IClanMembership membership in Memberships)
                {
                    membership.JoinDate = membership.JoinDate.ConvertToOtherCalendar(value);
                    membership.Changed = true;
                }

                foreach (IElection election in Appointments.SelectMany(x => x.Elections))
                {
                    election.NominationStartDate = election.NominationStartDate?.ConvertToOtherCalendar(value);
                    election.ResultsInEffectDate = election.ResultsInEffectDate?.ConvertToOtherCalendar(value);
                    election.VotingEndDate = election.VotingEndDate?.ConvertToOtherCalendar(value);
                    election.VotingStartDate = election.VotingStartDate?.ConvertToOtherCalendar(value);
                    election.Changed = true;
                }

                return;
            }
            _calendar = value;
            Changed = true;
        }
    }

    public virtual void FinaliseLoad(MudSharp.Models.Clan clan, IEnumerable<Models.ClanMembership> memberships, bool loadElections = true)
    {
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
        ConsoleUtilities.WriteLine($"...Clan #6{FullName}#0...Loading #5paygrades#0 [#2{sw.ElapsedMilliseconds}ms#0]");
#endif
        foreach (Models.Paygrade item in clan.Paygrades)
        {
            _paygrades.Add(new Paygrade(item, this));
        }

#if DEBUG
        ConsoleUtilities.WriteLine($"...Clan #6{FullName}#0...Loading ranks [#2{sw.ElapsedMilliseconds}ms#0]");
#endif
        int rankNumber = 0;
        foreach (Models.Rank item in clan.Ranks.OrderBy(x => x.RankNumber))
        {
            _ranks.Add(new Rank(item, this) { RankNumber = rankNumber++ });
        }

#if DEBUG
        ConsoleUtilities.WriteLine($"...Clan #6{FullName}#0...Loading appointments [#2{sw.ElapsedMilliseconds}ms#0]");
#endif
        Dictionary<IAppointment, Models.Appointment> staging = new();
        foreach (Models.Appointment item in clan.Appointments)
        {
            Appointment newAppointment = new(item, this);
            Appointments.Add(newAppointment);
            staging.Add(newAppointment, item);
        }

#if DEBUG
        ConsoleUtilities.WriteLine($"...Clan #6{FullName}#0...Finalising appointments [#2{sw.ElapsedMilliseconds}ms#0]");
#endif
        foreach (KeyValuePair<IAppointment, Models.Appointment> item in staging)
        {
            item.Key.FinaliseLoad(item.Value);
        }

#if DEBUG
        ConsoleUtilities.WriteLine($"...Clan #6{FullName}#0...Loading budgets [#2{sw.ElapsedMilliseconds}ms#0]");
#endif
        foreach (Models.ClanBudget item in clan.ClanBudgets)
        {
            _budgets.Add(new ClanBudget(item, this));
        }

#if DEBUG
        ConsoleUtilities.WriteLine($"...Clan #6{FullName}#0...Loading memberships [#2{sw.ElapsedMilliseconds}ms#0]");
#endif
        foreach (Models.ClanMembership item in memberships.Where(x => x.ClanId == Id))
        {
            Memberships.Add(new ClanMembership(item, this, Gameworld));
        }

#if DEBUG
        ConsoleUtilities.WriteLine($"...Clan #6{FullName}#0...Loading elections [#2{sw.ElapsedMilliseconds}ms#0]");
#endif
        if (loadElections)
        {
            LoadElections();
        }

#if DEBUG
        ConsoleUtilities.WriteLine($"...Clan #6{FullName}#0...Setting up listener [#2{sw.ElapsedMilliseconds}ms#0]");
#endif
		// The boot loader registers these after the civil registry and tracks are ready.
		if (Gameworld.SaveManager?.MudBootingMode != true)
		{
			EnsurePaydayListener();
		}
    }

	internal void EnsurePaydayListener()
	{
		if (_paydayListener is null)
		{
			SchedulePayday();
		}
	}

    public void LoadElections()
    {
        if (IsTemplate)
        {
            return;
        }

		// An overdue ballot can immediately check the council charter and living members.
		if (Gameworld.SaveManager.MudBootingMode)
		{
			Gameworld.RegisterPostCharacterLoadFinalisable(this);
			return;
		}

		LoadElectionRecords();
	}

	void IPostCharacterLoadFinalisable.FinaliseLoading() => LoadElectionRecords();

	private void LoadElectionRecords()
	{
        using (new FMDB())
        {
            foreach (var appointment in Appointments)
            {
                var elections = FMDB.Context.Elections.Where(x => x.AppointmentId == appointment.Id)
                    .Include(x => x.ElectionNominees).Include(x => x.ElectionVotes).ToList();
                appointment.LoadElections(elections);
            }
        }
    }

	private void SchedulePayday()
	{
		var listener = PayInterval.CreateListenerFromInterval(Calendar, NextPay.Date, NextPay.Time, NextPay.TimeZone,
			ProcessPays, [], $"Clan Payday Listener for {FullName.ColourName()}");
		// Immediate callbacks return null after ProcessPays installs the next listener.
		if (listener is not null)
		{
			_paydayListener = listener;
		}
	}

    public void Disband(ICharacter disbander)
    {
		if (WageService.HasUnresolvedPay(Gameworld, Id))
		{
			disbander.OutputHandler.Send("Reconcile this clan's automatic wage commitments before disbanding it.");
			return;
		}

        if (Gameworld.Clans.SelectMany(x => x.Appointments).Any(x =>
                x.ElectionConfirmationAppointment?.Clan == this))
        {
            disbander.OutputHandler.Send("Clear the election confirmation settings that reference this clan's offices before disbanding it.");
            return;
        }
        Gameworld.SaveManager.Abort(this);
        using (new FMDB())
        {
            Gameworld.SaveManager.Flush();
            Models.Clan dbclan = FMDB.Context.Clans.Find(Id);
            if (dbclan == null)
            {
                disbander.Send("That clan has already been disbanded.");
                return;
            }

            FMDB.Context.Clans.Remove(dbclan);
            FMDB.Context.SaveChanges();
        }

        EmoteOutput emote = new(new Emote($"@ have|has disbanded the clan \"{FullName}\", effective immediately.",
            disbander));
        foreach (IClanMembership member in Memberships)
        {
            ICharacter ch = Gameworld.Actors.Get(member.MemberId);
            ch?.RemoveMembership(member);
            ch?.OutputHandler.Send(emote);
            Gameworld.SaveManager.Abort(member);
        }

        Gameworld.Destroy(this);
    }

    public void DeleteRank(IRank rank)
    {
        List<IRank> ordered = Ranks.OrderBy(x => x.RankNumber).ToList();
        IRank newRank =
                ordered.LastOrDefault(x => x.RankNumber < rank.RankNumber && x.RankPath == rank.RankPath) ??
                ordered.FirstOrDefault(x => x.RankNumber > rank.RankNumber && x.RankPath == rank.RankPath) ??
                ordered.LastOrDefault(x => x.RankNumber < rank.RankNumber) ??
                ordered.First(x => x.RankNumber > rank.RankNumber)
            ;
        Gameworld.SaveManager.Flush();
        foreach (IClanMembership member in Memberships)
        {
            if (member.Rank == rank)
            {
                member.SetRank(newRank);
            }
        }

        foreach (IAppointment item in Appointments)
        {
            if (item.MinimumRankToAppoint == rank)
            {
                item.MinimumRankToAppoint = newRank;
            }

            if (item.MinimumRankToHold == rank)
            {
                item.MinimumRankToHold = newRank;
            }
        }

        Ranks.Remove(rank);
        rank.Delete();
    }

    public void DeleteAppointment(IAppointment appointment)
    {
        if (Gameworld.Clans.SelectMany(x => x.Appointments).Any(x => x.ElectionConfirmationAppointment == appointment))
        {
            throw new InvalidOperationException("Clear election confirmation references before deleting this appointment.");
        }

        Gameworld.SaveManager.Flush();
        using (new FMDB())
        {
            if (FMDB.Context.JobListings.Any(x => x.AppointmentId == appointment.Id))
            {
                throw new InvalidOperationException("Clear job listing references before deleting this appointment.");
            }
        }

        foreach (var role in Gameworld.Roles)
        {
            foreach (var membership in role.ClanMemberships.Where(x => x.Clan == this))
            {
                if (membership.Appointments.Remove(appointment)) role.Changed = true;
            }
        }
        foreach (IClanMembership member in Memberships)
        {
            if (member.Appointments.Contains(appointment))
            {
                member.Appointments.Remove(appointment);
                member.Changed = true;
            }
        }

        foreach (IAppointment item in Appointments)
        {
            if (item.ParentPosition == appointment)
            {
                item.ParentPosition = null;
                item.Changed = true;
            }
        }

        foreach (IExternalClanControl item in ExternalControls.ToList())
        {
            if (item.ControlledAppointment == appointment || item.ControllingAppointment == appointment)
            {
                item.Delete();
                item.VassalClan.ExternalControls.Remove(item);
                item.LiegeClan.ExternalControls.Remove(item);
            }
        }

        foreach (var budget in Budgets.Where(x => x.Appointment == appointment).ToList())
        {
            budget.Delete();
            Budgets.Remove(budget);
        }

        Appointments.Remove(appointment);
        appointment.Delete();
    }

    public void DeletePaygrade(IPaygrade paygrade)
    {
        Gameworld.SaveManager.Flush();
        foreach (IClanMembership member in Memberships)
        {
            if (member.Paygrade == paygrade)
            {
                member.Paygrade = null;
                member.Changed = true;
            }
        }
    }

    private ITemporalListener _paydayListener;

    #endregion

    #region IFutureProgVariable Members

    public IProgVariable GetProperty(string property)
    {
        switch (property.ToLowerInvariant())
        {
            case "id":
                return new NumberVariable(Id);
            case "name":
                return new TextVariable(FullName);
            case "alias":
                return new TextVariable(Alias);
            case "description":
                return new TextVariable(Description);
            case "ranks":
                return new CollectionVariable(new List<IRank>(Ranks), ProgVariableTypes.ClanRank);
            case "paygrades":
                return new CollectionVariable(new List<IPaygrade>(Paygrades), ProgVariableTypes.ClanPaygrade);
            case "appointments":
                return new CollectionVariable(new List<IAppointment>(Appointments),
                    ProgVariableTypes.ClanAppointment);
            case "bankaccount":
                return ClanBankAccount;
            case "onlinemembers":
                return
                    new CollectionVariable(
                        Gameworld.Characters.Where(x => x.ClanMemberships.Any(y => y.Clan == this)).ToList(),
                        ProgVariableTypes.Character);
            default:
                return null;
        }
    }

    public ProgVariableTypes Type => ProgVariableTypes.Clan;

    public object GetObject => this;

    private static IReadOnlyDictionary<string, ProgVariableTypes> DotReferenceHandler()
    {
        return new Dictionary<string, ProgVariableTypes>(StringComparer.InvariantCultureIgnoreCase)
        {
            { "id", ProgVariableTypes.Number },
            { "name", ProgVariableTypes.Text },
            { "alias", ProgVariableTypes.Text },
            { "description", ProgVariableTypes.Text },
            { "ranks", ProgVariableTypes.Collection | ProgVariableTypes.ClanRank },
            { "paygrades", ProgVariableTypes.Collection | ProgVariableTypes.ClanPaygrade },
            { "appointments", ProgVariableTypes.Collection | ProgVariableTypes.ClanAppointment },
            { "onlinemembers", ProgVariableTypes.Collection | ProgVariableTypes.Character },
            { "bankaccount", ProgVariableTypes.BankAccount }
        };
    }

    private static IReadOnlyDictionary<string, string> DotReferenceHelp()
    {
        return new Dictionary<string, string>(StringComparer.InvariantCultureIgnoreCase)
        {
            { "id", "The Id of the clan" },
            { "name", "The name of the clan" },
            { "alias", "The alias of the clan" },
            { "description", "The full description of the clan" },
            { "ranks", "An ordered list of the ranks in the clan" },
            { "paygrades", "A list of all of the paygrades in the clan" },
            { "appointments", "A list of all of the appointments in the clan" },
            { "onlinemembers", "A list of all of the online characters who are clan members" },
            { "bankaccount", "The bank account for the clan, if one is set. Otherwise null." }
        };
    }

    public static void RegisterFutureProgCompiler()
    {
        ProgVariable.RegisterDotReferenceCompileInfo(ProgVariableTypes.Clan, DotReferenceHandler(),
            DotReferenceHelp());
    }

    internal static void CreatedClan(ICharacter actor, Clan newClan)
    {
        OnCreateClanProg?.Execute(actor, newClan);
    }

    #endregion
}
