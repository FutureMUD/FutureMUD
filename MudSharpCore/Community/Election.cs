using MudSharp.Economy.Civil;
using MudSharp.Character.Name;
using MudSharp.CharacterCreation;
using MudSharp.Database;
using MudSharp.Economy.Employment;
using MudSharp.Framework.Save;
using MudSharp.Models;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Listeners;
using System.Text.Json;

namespace MudSharp.Community;
#nullable enable
public partial class Election : SaveableItem, IElection
{
    public override string FrameworkItemType => "Election";

    public Election(IAppointment appointment, bool isByElection, int numberOfAppointments,
        MudDateTime? endOfCurrentTerm, IClanMembership? recallTarget = null)
    {
        Gameworld = appointment.Gameworld;
        Appointment = appointment;
        IsRecall = recallTarget is not null;
        RecallThreshold = appointment.RecallThreshold;
        IsByElection = isByElection;
        IsFinalised = false;
        NumberOfAppointments = numberOfAppointments;
        ElectionStage = ElectionStage.Preelection;
        if (endOfCurrentTerm is null)
        {
            MudDateTime now = appointment.Clan.Calendar.CurrentDateTime;
            NominationStartDate = now;
            VotingStartDate = now + appointment.NominationPeriod;
            VotingEndDate = VotingStartDate + appointment.VotingPeriod;
            ResultsInEffectDate = IsByElection ? VotingEndDate : VotingEndDate + appointment.ElectionLeadTime;
        }
        else
        {
            ResultsInEffectDate = endOfCurrentTerm;
            VotingEndDate = endOfCurrentTerm - appointment.ElectionLeadTime;
            VotingStartDate = VotingEndDate - appointment.VotingPeriod;
            NominationStartDate = VotingStartDate - appointment.NominationPeriod;
        }

        if (recallTarget is not null)
        {
            _nominees.Add(recallTarget);
            NominationStartDate = VotingStartDate = appointment.Clan.Calendar.CurrentDateTime;
            ResultsInEffectDate = VotingEndDate = VotingStartDate + appointment.VotingPeriod;
            ElectionStage = ElectionStage.Voting;
        }

        if (Appointment.Clan.IsTemplate)
        {
            return;
        }

        RefreshRecallAuthorities();
        using (new FMDB())
        {
            Models.Election dbitem = new()
            {
                AppointmentId = appointment.Id,
                IsByElection = IsByElection,
                IsRecall = IsRecall,
                RecallThreshold = RecallThreshold,
                RecallLiegeApprovals = JsonSerializer.Serialize(_recallLiegeApprovals),
                IsFinalised = IsFinalised,
                NumberOfAppointments = NumberOfAppointments,
                NominationStartDate = NominationStartDate.GetDateTimeString(),
                VotingStartDate = VotingStartDate.GetDateTimeString(),
                VotingEndDate = VotingEndDate.GetDateTimeString(),
                ResultsInEffectDate = ResultsInEffectDate.GetDateTimeString(),
                ElectionStage = (int)ElectionStage
            };
            if (recallTarget is not null)
            {
                dbitem.ElectionNominees.Add(new ElectionNominee
                { NomineeId = recallTarget.MemberId, NomineeClanId = appointment.Clan.Id });
            }
            FMDB.Context.Elections.Add(dbitem);
            FMDB.Context.SaveChanges();
            _id = dbitem.Id;
        }

        Gameworld.Add(this);
        SetupListeners(ElectionStage);
    }

	public Election(Models.Election election, IAppointment appointment) : this(election, appointment, true)
	{
	}

	internal Election(Models.Election election, IAppointment appointment, bool setupListeners)
    {
        Gameworld = appointment.Gameworld;
        Appointment = appointment;
        IsByElection = election.IsByElection;
        IsRecall = election.IsRecall;
        RecallThreshold = election.RecallThreshold;
        IsFinalised = election.IsFinalised;
        IsConfirmed = election.IsConfirmed;
        foreach (var approval in JsonSerializer.Deserialize<Dictionary<string, bool>>(election.RecallLiegeApprovals ?? "{}")!)
        {
            _recallLiegeApprovals.Add(approval.Key, approval.Value);
        }
        NumberOfAppointments = election.NumberOfAppointments;
        NominationStartDate = MudDateTime.FromStoredStringOrFallback(election.NominationStartDate, Gameworld,
            StoredMudDateTimeFallback.CurrentDateTime, "Election", election.Id, null, "NominationStartDate");
        VotingStartDate = MudDateTime.FromStoredStringOrFallback(election.VotingStartDate, Gameworld,
            StoredMudDateTimeFallback.CurrentDateTime, "Election", election.Id, null, "VotingStartDate");
        VotingEndDate = MudDateTime.FromStoredStringOrFallback(election.VotingEndDate, Gameworld,
            StoredMudDateTimeFallback.CurrentDateTime, "Election", election.Id, null, "VotingEndDate");
        ResultsInEffectDate = MudDateTime.FromStoredStringOrFallback(election.ResultsInEffectDate, Gameworld,
            StoredMudDateTimeFallback.CurrentDateTime, "Election", election.Id, null, "ResultsInEffectDate");
        ElectionStage = (ElectionStage)election.ElectionStage;
        _id = election.Id;
        foreach (ElectionNominee? nominee in election.ElectionNominees)
        {
            _nominees.Add(Appointment.Clan.Memberships.First(x => x.MemberId == nominee.NomineeId));
        }

        foreach (ElectionVote? vote in election.ElectionVotes)
        {
            _votes.Add((Appointment.Clan.Memberships.First(x => x.MemberId == vote.VoterId),
                Appointment.Clan.Memberships.First(x => x.MemberId == vote.NomineeId), vote.NumberOfVotes));
        }

        Gameworld.Add(this);
		if (setupListeners)
		{
			SetupListeners(ElectionStage);
		}
    }

    public override void Save()
    {
        Models.Election dbitem = FMDB.Context.Elections.Find(Id)!;
        dbitem.IsFinalised = IsFinalised;
        dbitem.IsConfirmed = IsConfirmed;
        dbitem.RecallLiegeApprovals = JsonSerializer.Serialize(_recallLiegeApprovals);
        dbitem.ElectionStage = (int)ElectionStage;
        FMDB.Context.ElectionNominees.RemoveRange(dbitem.ElectionNominees);
        foreach (IClanMembership nominee in _nominees)
        {
            dbitem.ElectionNominees.Add(new ElectionNominee
            { Election = dbitem, NomineeId = nominee.MemberId, NomineeClanId = Appointment.Clan.Id });
        }

        FMDB.Context.ElectionVotes.RemoveRange(dbitem.ElectionVotes);
        foreach ((IClanMembership Voter, IClanMembership Nominee, int Votes) vote in _votes)
        {
            dbitem.ElectionVotes.Add(new ElectionVote
            {
                Election = dbitem,
                NomineeId = vote.Nominee.MemberId,
                NomineeClanId = Appointment.Clan.Id,
                VoterId = vote.Voter.MemberId,
                VoterClanId = Appointment.Clan.Id,
                NumberOfVotes = vote.Votes
            });
        }

        Changed = false;
    }

    public IAppointment Appointment { get; protected set; }

    public bool IsByElection { get; protected set; }
    public bool IsFinalised { get; protected set; }
    public bool IsConfirmed { get; protected set; }
    public int NumberOfAppointments { get; protected set; }
    public MudDateTime NominationStartDate { get; set; }
    public MudDateTime VotingStartDate { get; set; }
    public MudDateTime VotingEndDate { get; set; }
    public MudDateTime ResultsInEffectDate { get; set; }
    public ElectionStage ElectionStage { get; protected set; }

    private readonly List<IClanMembership> _nominees = new();
    public IEnumerable<IClanMembership> Nominees => _nominees;

    private readonly List<(IClanMembership Voter, IClanMembership Nominee, int Votes)> _votes = new();
    public IEnumerable<(IClanMembership Voter, IClanMembership Nominee, int Votes)> Votes => _votes;

    public bool CheckElectionStage()
    {
        if (Appointment.Clan.IsTemplate)
        {
            _activeListener?.CancelListener();
            _activeListener = null;
            return false;
        }

        if (IsRecall)
        {
            return CheckRecallStage();
        }
        if (IsFinalised || ElectionStage == ElectionStage.AwaitingConfirmation)
        {
            return IsFinalised;
        }

        MudDateTime now = Appointment.Clan.Calendar.CurrentDateTime;
        MunicipalService.PrepareCouncilElection(Gameworld, this, now);
        if (ElectionStage == ElectionStage.Preinstallation && now < ResultsInEffectDate)
        {
            return false;
        }
        // A missed voting-start listener (e.g. downtime) must not turn an empty
        // nomination period into a completed vote that unseats the incumbents.
        if (now >= VotingStartDate && ElectionStage < ElectionStage.Voting && !Nominees.Any())
        {
            var covered = ClanCommandUtilities.GetOpenByElectionAppointmentSlots(Appointment, this);
            FinishElection(now);
            var runoff = ClanCommandUtilities.GetOpenByElectionAppointmentSlots(Appointment) > covered;
            var echo = $"There were no nominees in the election for the position of {Appointment.Name.ColourValue()} in {Appointment.Clan.FullName.ColourName()}. " +
                       (runoff ? "A by-election has been called." : "No additional by-election is required.");
            Gameworld.SystemMessage(echo, ch => ch.ClanMemberships.Any(x =>
                x.Clan == Appointment.Clan && x.NetPrivileges.HasFlag(ClanPrivilegeType.CanViewClanOfficeHolders)));
            Gameworld.DiscordConnection?.NotifyAdmins(echo.RawText());
            if (Appointment.Clan.DiscordChannelId is not null)
            {
                Gameworld.DiscordConnection?.NotifyCustomChannel(Appointment.Clan.DiscordChannelId.Value,
                    "Runoff Election Notification", echo.RawText());
            }

            return true;
        }

        if (now >= VotingEndDate && ElectionStage < ElectionStage.Preinstallation)
        {
            ElectionStage = ElectionStage.Preinstallation;
            List<IClanMembership> victors = Victors.ToList();
            string victorsText;
            if (victors.Any())
            {
                if (victors.Count < NumberOfAppointments)
                {
                    victorsText =
                        $"{victors.Select(x => x.PersonalName.GetName(NameStyle.FullName).ColourName()).ListToString()} {(victors.Count == 1 ? "was the successful nominee" : "were the successful nominees")}. There are still {(NumberOfAppointments - victors.Count).ToString("N0").ColourValue()} positions remaining, and so a by-election will be held.";
                }
                else
                {
                    victorsText =
                        $"{victors.Select(x => x.PersonalName.GetName(NameStyle.FullName).ColourName()).ListToString()} {(victors.Count == 1 ? "was the successful nominee" : "were the successful nominees")}.";
                }
            }
            else
            {
                victorsText = "there were no successful nominees. A by-election will be held.";
            }

            string echo =
                $"The election for the position of {Appointment.Name.ColourValue()} in {Appointment.Clan.FullName.ColourName()} has concluded, and {victorsText}";
            if (victors.Count > 0 && Appointment.RequiresElectionConfirmation && !IsConfirmed)
            {
                echo += Appointment.ElectionConfirmationAppointment is { } authority
                    ? $" The result requires confirmation by {authority.Name.ColourName()} in {authority.Clan.FullName.ColourName()} before anyone takes office."
                    : " The result requires confirmation by its designated office before anyone takes office.";
            }
            Gameworld.SystemMessage(echo,
                ch => ClanCommandUtilities.CanConfirmElection(ch, Appointment) || ch.ClanMemberships.Any(x =>
                    x.Clan == Appointment.Clan && x.NetPrivileges.HasFlag(ClanPrivilegeType.CanViewClanOfficeHolders)));
            Gameworld.DiscordConnection?.NotifyAdmins(echo.RawText());
            if (Appointment.Clan.DiscordChannelId is not null)
            {
                Gameworld.DiscordConnection?.NotifyCustomChannel(Appointment.Clan.DiscordChannelId.Value,
                    $"Voting Result Notification", echo.RawText());
            }

            Changed = true;
            if (victors.Count > 0 && Appointment.RequiresElectionConfirmation && !IsConfirmed)
            {
                ElectionStage = ElectionStage.AwaitingConfirmation;
                _activeListener?.CancelListener();
                _activeListener = null;
                return false;
            }

            if (now < ResultsInEffectDate && Appointment.ElectionLeadTime > TimeSpan.Zero)
            {
                SetupListeners(ElectionStage);
                return false;
            }
        }

        if (now >= ResultsInEffectDate)
        {
            ElectionStage = ElectionStage.Finalised;

            List<IClanMembership> victors = Victors.Where(x => !x.IsArchivedMembership &&
                x.MemberCharacter?.State.IsAlive() != false).ToList();
            if (!IsByElection && Appointment.ElectionTerm > TimeSpan.Zero)
            {
                foreach (IClanMembership? member in Appointment.Clan.Memberships
                                                  .Where(x => x.Appointments.Contains(Appointment) &&
                                                      !Appointment.Clan.ExternalControls.Any(y =>
                                                          y.VassalClan == Appointment.Clan &&
                                                          y.ControlledAppointment == Appointment && y.Appointees.Contains(x)))
                                                  .ToList())
                {
					// The prior term ends here, including for an incumbent elected to a fresh term.
					ActiveJobBase.RelinquishClanGrants(Gameworld.ActiveJobs, member, Appointment);
                    if (victors.Contains(member))
                    {
                        continue;
                    }

                    ICharacter? ch = Gameworld.Actors.Get(member.MemberId);
                    ch?.OutputHandler.Send(
                        $"Your term as {Appointment.Title(ch).ColourValue()} in {Appointment.Clan.FullName.ColourName()} has ended.");
                    member.Appointments.Remove(Appointment);
                    foreach (var recall in Appointment.Elections.Where(x => x.IsRecall && !x.IsFinalised).ToList())
                    {
                        recall.WithdrawNomination(member);
                    }
                    member.Changed = true;
                }

                var vacancies = ClanCommandUtilities.GetVacantAppointmentSlots(Appointment, Appointment.Clan.Memberships,
                    Appointment.Clan.ExternalControls);
                foreach (IClanMembership? victor in victors)
                {
                    if (victor.Appointments.Contains(Appointment))
                    {
                        continue;
                    }

                    if (vacancies-- <= 0)
                    {
                        break;
                    }

                    PromoteVictor(victor);
                    victor.Appointments.Add(Appointment);
                    victor.Changed = true;
                    ICharacter? ch = Gameworld.Actors.Get(victor.MemberId);
                    ch?.OutputHandler.Send(
                        $"Your term as {Appointment.Title(ch).ColourValue()} in {Appointment.Clan.FullName.ColourName()} has begun.");
                }
            }
            else
            {
                var vacancies = ClanCommandUtilities.GetVacantAppointmentSlots(Appointment, Appointment.Clan.Memberships,
                    Appointment.Clan.ExternalControls);
                foreach (IClanMembership? victor in victors)
                {
                    if (vacancies <= 0)
                    {
                        break;
                    }

                    if (victor.Appointments.Contains(Appointment))
                    {
                        continue;
                    }

                    PromoteVictor(victor);
                    victor.Appointments.Add(Appointment);
                    victor.Changed = true;
                    vacancies--;
                    ICharacter? ch = Gameworld.Actors.Get(victor.MemberId);
                    ch?.OutputHandler.Send(
                        $"Your term as {Appointment.Title(ch).ColourValue()} in {Appointment.Clan.FullName.ColourName()} has begun.");
                }
            }

            FinishElection(now);
            return true;
        }

        if (now >= VotingStartDate)
        {
            if (ClanCommandUtilities.ElectionNeedsContestedVote(this))
            {
                string echo =
                    $"Voting has begun in the election for the position of {Appointment.Name.ColourValue()} in {Appointment.Clan.FullName.ColourName()}. The nominees are {Nominees.Select(x => x.PersonalName.GetName(NameStyle.FullName).ColourName()).ListToString()}.\nThe voting period will last for {Appointment.VotingPeriod.Describe().ColourValue()}.";
                Gameworld.SystemMessage(echo,
                    ch => ch.ClanMemberships.Any(x =>
                        x.Clan == Appointment.Clan &&
                        x.NetPrivileges.HasFlag(ClanPrivilegeType.CanViewClanOfficeHolders)));
                Gameworld.DiscordConnection?.NotifyAdmins(echo.RawText());
                if (Appointment.Clan.DiscordChannelId is not null)
                {
                    Gameworld.DiscordConnection?.NotifyCustomChannel(Appointment.Clan.DiscordChannelId.Value,
                        $"Voting Start Notification", echo.RawText());
                }
            }
            else
            {
                string echo =
                    $"Voting has begun in the election for the position of {Appointment.Name.ColourValue()} in {Appointment.Clan.FullName.ColourName()}. The nominees are {Nominees.Select(x => x.PersonalName.GetName(NameStyle.FullName).ColourName()).ListToString()}.\nThe voting period will last for {Appointment.VotingPeriod.Describe().ColourValue()}.\n{"As there are more positions up for election than there are nominees, any nominee who receives at least one vote will be automatically elected.".Colour(Telnet.Red)}";
                Gameworld.SystemMessage(echo,
                    ch => ch.ClanMemberships.Any(x =>
                        x.Clan == Appointment.Clan &&
                        x.NetPrivileges.HasFlag(ClanPrivilegeType.CanViewClanOfficeHolders)));
                Gameworld.DiscordConnection?.NotifyAdmins(echo.RawText());
                if (Appointment.Clan.DiscordChannelId is not null)
                {
                    Gameworld.DiscordConnection?.NotifyCustomChannel(Appointment.Clan.DiscordChannelId.Value,
                        $"Voting Start Notification", echo.RawText());
                }
            }

            ElectionStage = ElectionStage.Voting;
            Changed = true;
            SetupListeners(ElectionStage);
            return false;
        }

        if (now >= NominationStartDate)
        {
            string echo =
                $"An election has begun for the position of {Appointment.Name.ColourValue()} in {Appointment.Clan.FullName.ColourName()}.\nThe nomination period will last for {Appointment.NominationPeriod.Describe().ColourValue()}, after which voting will commence.";
            Gameworld.SystemMessage(echo,
                ch => ch.ClanMemberships.Any(x =>
                    x.Clan == Appointment.Clan && x.NetPrivileges.HasFlag(ClanPrivilegeType.CanViewClanOfficeHolders)));
            Gameworld.DiscordConnection?.NotifyAdmins(echo.RawText());
            if (Appointment.Clan.DiscordChannelId is not null)
            {
                Gameworld.DiscordConnection?.NotifyCustomChannel(Appointment.Clan.DiscordChannelId.Value,
                    $"Election Start Notification", echo.RawText());
            }

            ElectionStage = ElectionStage.Nomination;
            Changed = true;
            SetupListeners(ElectionStage);
            return false;
        }

        return false;
    }

	private void FinishElection(MudDateTime now)
	{
		ElectionStage = ElectionStage.Finalised;
		IsFinalised = true;
		_activeListener?.CancelListener();
		_activeListener = null;
		Changed = true;
		if (!IsByElection && Appointment.ElectionTerm > TimeSpan.Zero &&
		    ClanCommandUtilities.GetPrimaryOpenElection(Appointment) is null)
		{
			var nextTerm = (now > ResultsInEffectDate ? now : ResultsInEffectDate) + Appointment.ElectionTerm;
			Appointment.AddElection(new Election(Appointment, false, Appointment.MaximumSimultaneousHolders, nextTerm));
		}

		Appointment.CheckForByElections();
	}

	private void PromoteVictor(IClanMembership victor)
	{
		ActiveJobBase.RelinquishClanGrants(Gameworld.ActiveJobs, victor, Appointment);
		if (Appointment.MinimumRankToHold is { } minimum && victor.Rank.RankNumber < minimum.RankNumber)
		{
			victor.SetRank(minimum);
		}
	}

    public bool Confirm(ICharacter actor)
    {
        if (Appointment.Clan.IsTemplate || IsFinalised || ElectionStage != ElectionStage.AwaitingConfirmation ||
            !ClanCommandUtilities.CanConfirmElection(actor, this))
        {
            return false;
        }

        if (IsRecall)
        {
            return ConfirmRecall(actor);
        }

        IsConfirmed = true;
        ElectionStage = ElectionStage.Preinstallation;
        Changed = true;
        AnnounceDecision(actor, "confirmed");
        if (Appointment.Clan.Calendar.CurrentDateTime >= ResultsInEffectDate)
        {
            CheckElectionStage();
        }
        else
        {
            SetupListeners(ElectionStage);
        }

        return true;
    }

    public bool Veto(ICharacter actor)
    {
        if (Appointment.Clan.IsTemplate || IsFinalised || ElectionStage != ElectionStage.AwaitingConfirmation ||
            !ClanCommandUtilities.CanConfirmElection(actor, this))
        {
            return false;
        }

        RefreshRecallAuthorities();
        ElectionStage = ElectionStage.Vetoed;
        IsFinalised = true;
        _activeListener?.CancelListener();
        _activeListener = null;
        Changed = true;
        AnnounceDecision(actor, "vetoed");
        if (!IsRecall && !IsByElection && Appointment.ElectionTerm > TimeSpan.Zero)
        {
            Appointment.AddElection(new Election(Appointment, false, NumberOfAppointments, null));
        }

        Appointment.CheckForByElections();
        return true;
    }

    private void AnnounceDecision(ICharacter actor, string decision)
    {
        var echo = $"{actor.PersonalName.GetName(NameStyle.FullName).ColourName()} has {decision} election #{Id} for {Appointment.Name.ColourName()} in {Appointment.Clan.FullName.ColourName()}.";
        Gameworld.SystemMessage(echo, ch => ClanCommandUtilities.CanConfirmElection(ch, this) ||
            ch.ClanMemberships.Any(x => !x.IsArchivedMembership && x.Clan == Appointment.Clan &&
                x.NetPrivileges.HasFlag(ClanPrivilegeType.CanViewClanOfficeHolders)));
        Gameworld.DiscordConnection?.NotifyAdmins(echo.RawText());
        if (Appointment.Clan.DiscordChannelId is { } channel)
        {
            Gameworld.DiscordConnection?.NotifyCustomChannel(channel, "Election Confirmation", echo.RawText());
        }
    }

    public void Nominate(IClanMembership nominee)
    {
        if (Appointment.Clan.IsTemplate || IsRecall ||
            !MunicipalService.ValidCouncilElectionMember(Gameworld, Appointment.Id, nominee, candidate: true)) return;
        if (!_nominees.Contains(nominee))
        {
            _nominees.Add(nominee);
            Changed = true;
        }
    }

    public void WithdrawNomination(IClanMembership nominee)
    {
        if (Appointment.Clan.IsTemplate || IsFinalised)
        {
            return;
        }

        if (IsRecall)
        {
            if (nominee == RecallTarget) CancelRecall();
            return;
        }

        var approvedVictors = IsConfirmed ? Victors.ToList() : null;
        _nominees.Remove(nominee);
        _votes.RemoveAll(x => x.Nominee == nominee);
        if (approvedVictors is not null && Appointment.RequiresElectionConfirmation &&
            !approvedVictors.SequenceEqual(Victors))
        {
            IsConfirmed = false;
            ElectionStage = ElectionStage.AwaitingConfirmation;
            _activeListener?.CancelListener();
            _activeListener = null;
            var echo = $"The result of election #{Id} for {Appointment.Name.ColourName()} in {Appointment.Clan.FullName.ColourName()} has changed and requires confirmation again.";
            Gameworld.SystemMessage(echo, ch => ClanCommandUtilities.CanConfirmElection(ch, Appointment) ||
                ch.ClanMemberships.Any(x => !x.IsArchivedMembership && x.Clan == Appointment.Clan &&
                    x.NetPrivileges.HasFlag(ClanPrivilegeType.CanViewClanOfficeHolders)));
            Gameworld.DiscordConnection?.NotifyAdmins(echo.RawText());
        }
        Changed = true;
    }

    public void Vote(IClanMembership voter, IClanMembership nominee, int votes)
    {
        if (Appointment.Clan.IsTemplate ||
            !MunicipalService.ValidCouncilElectionMember(Gameworld, Appointment.Id, voter) ||
            !MunicipalService.ValidCouncilElectionMember(Gameworld, Appointment.Id, nominee, candidate: true)) return;
        // Recall ballots use positive weights for removal and negative weights for retention.
        if (IsRecall && (ElectionStage != ElectionStage.Voting || IsFinalised ||
            Appointment.Clan.Calendar.CurrentDateTime >= VotingEndDate || nominee != RecallTarget ||
            voter.IsArchivedMembership || voter.Clan != Appointment.Clan || votes == 0)) return;
        _votes.RemoveAll(x => x.Voter == voter);
        _votes.Add((voter, nominee, votes));
        Changed = true;
    }

    public void CancelElection()
    {
        _activeListener?.CancelListener();
        _activeListener = null;
        Gameworld.SaveManager.Abort(this);
        Gameworld.Destroy(this);
        Appointment.RemoveElection(this);
        using (new FMDB())
        {
            Gameworld.SaveManager.Flush();
            Models.Election? dbitem = FMDB.Context.Elections.Find(Id);
            if (dbitem != null)
            {
                FMDB.Context.Elections.Remove(dbitem);
                FMDB.Context.SaveChanges();
            }
        }
    }

    private ITemporalListener? _activeListener;

    public void SetupListeners(ElectionStage stage)
    {
        _activeListener?.CancelListener();
        _activeListener = null;
        if (Appointment.Clan.IsTemplate)
        {
            return;
        }

        (MudDateTime? transitionDate, string transitionName) = stage switch
        {
            ElectionStage.Preelection => (NominationStartDate, "Nomination Start Date"),
            ElectionStage.Nomination => (VotingStartDate, "Voting Start Date"),
            ElectionStage.Voting => (VotingEndDate, "Voting End Date"),
            ElectionStage.Preinstallation => (ResultsInEffectDate, "Results In Effect Date"),
            _ => (null, string.Empty)
        };
        if (transitionDate is null)
        {
            return;
        }

        // The factory invokes overdue transitions synchronously. Do not overwrite the
        // next stage's listener with the null returned by that immediate callback.
        if (transitionDate <= Appointment.Clan.Calendar.CurrentDateTime)
        {
            CheckElectionStage();
            return;
        }

        _activeListener = ListenerFactory.CreateDateTimeListener(transitionDate,
            objects => { CheckElectionStage(); }, new object[] { }, $"Election #{Id} {transitionName}");
    }

    public string Show(ICharacter actor)
    {
        if (IsRecall) return ShowRecall(actor);
        StringBuilder sb = new();
        sb.AppendLine(
            $"Election #{Id.ToString("N0", actor)} - {(IsByElection ? "By-Election" : "Election")} for {Appointment.Name.ColourName()} in {Appointment.Clan.FullName.ColourName()}");
        sb.AppendLine($"Status: {ElectionStage.DescribeEnum().ColourValue()}");
        if (Appointment.ElectionConfirmationAppointment is { } authority)
        {
            sb.AppendLine($"Confirmation authority: {authority.Name.ColourName()} in {authority.Clan.FullName.ColourName()}");
        }
        if (ElectionStage == ElectionStage.AwaitingConfirmation)
        {
            sb.AppendLine($"The result awaits confirmation. Use {($"clan election confirm {Id}").ColourCommand()} or {($"clan election veto {Id}").ColourCommand()}. No elected nominee takes office until confirmed.");
        }
        if (ElectionStage == ElectionStage.Vetoed)
        {
            sb.AppendLine("This election was vetoed. Its nominees did not take office through this election.");
        }
        sb.AppendLine($"No. Positions: {NumberOfAppointments.ToString("N0", actor).ColourValue()}");
        sb.AppendLine(
            $"Nominations Open: {NominationStartDate.ToString(CalendarDisplayMode.Short, TimeAndDate.Time.TimeDisplayTypes.Short).ColourValue()}");
        sb.AppendLine(
            $"Voting Begins: {VotingStartDate.ToString(CalendarDisplayMode.Short, TimeAndDate.Time.TimeDisplayTypes.Short).ColourValue()}");
        sb.AppendLine(
            $"Voting Ends: {VotingEndDate.ToString(CalendarDisplayMode.Short, TimeAndDate.Time.TimeDisplayTypes.Short).ColourValue()}");
        sb.AppendLine(
            $"Appointments Happen: {ResultsInEffectDate.ToString(CalendarDisplayMode.Short, TimeAndDate.Time.TimeDisplayTypes.Short).ColourValue()}");
        switch (ElectionStage)
        {
            case ElectionStage.Preelection:
                sb.AppendLine();
                sb.AppendLine("The election has not yet begun.");
                break;
            case ElectionStage.Nomination:
                if (!_nominees.Any())
                {
                    sb.AppendLine($"There are not yet any nominations.");
                }
                else
                {
                    sb.AppendLine("Nominees:");
                    foreach (IClanMembership nominee in _nominees)
                    {
                        string? desc = (actor.IsAdministrator()
                            ? (Gameworld.Actors.FirstOrDefault(x => x.Id == nominee.MemberId) ??
                               Gameworld.CachedActors.FirstOrDefault(x => x.Id == nominee.MemberId))?.HowSeen(actor, flags: PerceiveIgnoreFlags.TrueDescription)
                            : null) ??
                              actor.Dubs
                                   .FirstOrDefault(x =>
                                       x.TargetType == "Character" && x.TargetId == nominee.MemberId &&
                                       !x.WasIdentityConcealed)?.LastDescription.ColourCharacter();
                        if (!string.IsNullOrEmpty(desc))
                        {
                            sb.AppendLine(
                                $"\t{nominee.PersonalName.GetName(NameStyle.FullName).ColourName()} ({desc}){(actor.IsAdministrator() ? $" - Char ID {nominee.MemberId.ToString("N0", actor)}" : "")}");
                        }
                        else
                        {
                            sb.AppendLine(
                                $"\t{nominee.PersonalName.GetName(NameStyle.FullName).ColourName()}{(actor.IsAdministrator() ? $" - Char ID {nominee.MemberId.ToString("N0", actor)}" : "")}");
                        }
                    }
                }

                break;
            case ElectionStage.Voting:
                if (!_nominees.Any())
                {
                    sb.AppendLine($"There were no valid nominations.");
                }
                else
                {
                    if (actor.IsAdministrator() || !Appointment.IsSecretBallot)
                    {
                        sb.AppendLine("Nominees:");
                        Counter<IClanMembership> votes = VotesByNominee;
                        foreach (IClanMembership? nominee in _nominees.OrderByDescending(x => votes[x]))
                        {
                            string? desc = actor.IsAdministrator()
                                ? (Gameworld.Actors.FirstOrDefault(x => x.Id == nominee.MemberId) ??
                                   Gameworld.CachedActors.FirstOrDefault(x => x.Id == nominee.MemberId))?.HowSeen(actor)
                                : null ??
                                  actor.Dubs
                                       .FirstOrDefault(x =>
                                           x.TargetType == "Character" && x.TargetId == nominee.MemberId &&
                                           !x.WasIdentityConcealed)?.LastDescription.ColourCharacter();
                            if (!string.IsNullOrEmpty(desc))
                            {
                                sb.AppendLine(
                                    $"\t{nominee.PersonalName.GetName(NameStyle.FullName).ColourName()} ({desc}) - {(votes[nominee] == 1 ? "1 vote" : $"{votes[nominee].ToString("N0", actor)} votes")}{(actor.IsAdministrator() ? $" - Char ID {nominee.MemberId.ToString("N0", actor)}" : "")}");
                            }
                            else
                            {
                                sb.AppendLine(
                                    $"\t{nominee.PersonalName.GetName(NameStyle.FullName).ColourName()} - {(votes[nominee] == 1 ? "1 vote" : $"{votes[nominee].ToString("N0", actor)} votes")}{(actor.IsAdministrator() ? $" - Char ID {nominee.MemberId.ToString("N0", actor)}" : "")}");
                            }
                        }
                    }
                    else
                    {
                        sb.AppendLine("Nominees:");
                        foreach (IClanMembership nominee in _nominees)
                        {
                            string? desc = actor.IsAdministrator()
                                ? (Gameworld.Actors.FirstOrDefault(x => x.Id == nominee.MemberId) ??
                                   Gameworld.CachedActors.FirstOrDefault(x => x.Id == nominee.MemberId))?.HowSeen(actor)
                                : null ??
                                  actor.Dubs
                                       .FirstOrDefault(x =>
                                           x.TargetType == "Character" && x.TargetId == nominee.MemberId &&
                                           !x.WasIdentityConcealed)?.LastDescription.ColourCharacter();
                            if (!string.IsNullOrEmpty(desc))
                            {
                                sb.AppendLine(
                                    $"\t{nominee.PersonalName.GetName(NameStyle.FullName).ColourName()} ({desc}){(actor.IsAdministrator() ? $" - Char ID {nominee.MemberId.ToString("N0", actor)}" : "")}");
                            }
                            else
                            {
                                sb.AppendLine(
                                    $"\t{nominee.PersonalName.GetName(NameStyle.FullName).ColourName()}{(actor.IsAdministrator() ? $" - Char ID {nominee.MemberId.ToString("N0", actor)}" : "")}");
                            }
                        }
                    }
                }

                break;
            case ElectionStage.Preinstallation:
            case ElectionStage.Finalised:
            case ElectionStage.AwaitingConfirmation:
            case ElectionStage.Vetoed:
                if (!_nominees.Any())
                {
                    sb.AppendLine($"There were no valid nominations.");
                }
                else
                {
                    sb.AppendLine("Nominees:");
                    Counter<IClanMembership> votes = VotesByNominee;
                    IEnumerable<IClanMembership> victors = Victors;
                    foreach (IClanMembership? nominee in _nominees.OrderByDescending(x => votes[x]))
                    {
                        string? desc = actor.IsAdministrator()
                            ? (Gameworld.Actors.FirstOrDefault(x => x.Id == nominee.MemberId) ??
                               Gameworld.CachedActors.FirstOrDefault(x => x.Id == nominee.MemberId))?.HowSeen(actor)
                            : null ??
                              actor.Dubs
                                   .FirstOrDefault(x =>
                                       x.TargetType == "Character" && x.TargetId == nominee.MemberId &&
                                       !x.WasIdentityConcealed)?.LastDescription.ColourCharacter();
                        if (!string.IsNullOrEmpty(desc))
                        {
                            sb.AppendLine(
                                $"\t{nominee.PersonalName.GetName(NameStyle.FullName).ColourName()} ({desc}) - {(votes[nominee] == 1 ? "1 vote" : $"{votes[nominee].ToString("N0", actor)} votes")}{(actor.IsAdministrator() ? $" - Char ID {nominee.MemberId.ToString("N0", actor)}" : "")}{(victors.Contains(nominee) ? " [Elected]".Colour(Telnet.Green) : "")}");
                        }
                        else
                        {
                            sb.AppendLine(
                                $"\t{nominee.PersonalName.GetName(NameStyle.FullName).ColourName()} - {(votes[nominee] == 1 ? "1 vote" : $"{votes[nominee].ToString("N0", actor)} votes")}{(actor.IsAdministrator() ? $" - Char ID {nominee.MemberId.ToString("N0", actor)}" : "")}{(victors.Contains(nominee) ? " [Elected]".Colour(Telnet.Green) : "")}");
                        }
                    }

                    if (actor.IsAdministrator() || !Appointment.IsSecretBallot)
                    {
                        sb.AppendLine();
                        sb.AppendLine("Votes:");
                        foreach ((IClanMembership Voter, IClanMembership Nominee, int Votes) vote in _votes.OrderBy(x => x.Voter.PersonalName.GetName(NameStyle.FullName)))
                        {
                            sb.AppendLine(
                                $"\t{vote.Voter.PersonalName.GetName(NameStyle.FullName).ColourName()} {vote.Votes.ToString("N0", actor)} {(vote.Votes == 1 ? "vote" : "votes")} for {vote.Nominee.PersonalName.GetName(NameStyle.FullName).ColourName()}");
                        }
                    }
                }

                break;
        }

        return sb.ToString();
    }

    public Counter<IClanMembership> VotesByNominee
    {
        get
        {
            Counter<IClanMembership> counter = new();
            foreach ((IClanMembership Voter, IClanMembership Nominee, int Votes) vote in _votes)
            {
                if (!MunicipalService.ValidCouncilElectionMember(Gameworld, Appointment.Id, vote.Voter) ||
                    !MunicipalService.ValidCouncilElectionMember(Gameworld, Appointment.Id, vote.Nominee, candidate: true)) continue;
                counter[vote.Nominee] += vote.Votes;
            }

            return counter;
        }
    }

    public IEnumerable<IClanMembership> Victors
    {
        get
        {
            if (IsRecall || ElectionStage < ElectionStage.Preinstallation || ElectionStage == ElectionStage.Vetoed)
            {
                return Enumerable.Empty<IClanMembership>();
            }

            return VotesByNominee
                   .Where(x => x.Value > 0)
                   .OrderByDescending(x => x.Value)
                   .ThenBy(x => x.Key.JoinDate)
                   .Select(x => x.Key)
                   .Take(NumberOfAppointments)
                   .ToList();
        }
    }
}
#nullable restore
