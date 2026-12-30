using MudSharp.Community;
using MudSharp.Database;
using MudSharp.Economy.Currency;
using MudSharp.Framework.Save;
using MudSharp.Models;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;
using MudSharp.Work.Projects;

namespace MudSharp.Economy.Employment;
#nullable enable
public abstract class ActiveJobBase : SaveableItem, IActiveJob, ILazyLoadDuringIdleTime
{
    protected ActiveJobBase(Models.ActiveJob dbitem, IJobListing listing, IFuturemud gameworld)
    {
        Gameworld = gameworld;
        _id = dbitem.Id;
        Listing = listing;
        _characterId = dbitem.CharacterId;
        JobCommenced = MudDateTime.FromStoredStringOrFallback(dbitem.JobCommenced, gameworld,
            StoredMudDateTimeFallback.CurrentDateTime, "ActiveJob", dbitem.Id, listing.Name, "JobCommenced");
        JobDueToEnd = string.IsNullOrEmpty(dbitem.JobDueToEnd)
            ? default
            : MudDateTime.FromStoredStringOrFallback(dbitem.JobDueToEnd, gameworld,
                StoredMudDateTimeFallback.Never, "ActiveJob", dbitem.Id, listing.Name, "JobDueToEnd");
        IsJobComplete = dbitem.IsJobComplete;
        AlreadyHadClanPosition = dbitem.AlreadyHadClanPosition;
        JobEnded = string.IsNullOrEmpty(dbitem.JobEnded)
            ? default
            : MudDateTime.FromStoredStringOrFallback(dbitem.JobEnded, gameworld,
                StoredMudDateTimeFallback.Never, "ActiveJob", dbitem.Id, listing.Name, "JobEnded");
        _activeProjectId = dbitem.ActiveProjectId;
        foreach (XElement item in XElement.Parse(dbitem.BackpayOwed).Elements("Pay"))
        {
            ICurrency? currency = Gameworld.Currencies.Get(long.Parse(item.Attribute("currency")!.Value));
            if (currency is null)
            {
                continue;
            }

            BackpayOwed[currency] += decimal.Parse(item.Attribute("amount")!.Value);
        }

		var revenue = XElement.Parse(dbitem.RevenueEarned);
		AlreadyHadClanAppointment = (bool?)revenue.Attribute("AlreadyHadClanAppointment") ?? false;
		if (revenue.Attribute("FinalPayAvailable") is { } available)
		{
			FinalPayAvailable = MudDateTime.FromStoredStringOrFallback(available.Value, gameworld,
				StoredMudDateTimeFallback.CurrentDateTime, "ActiveJob", dbitem.Id, listing.Name, "FinalPayAvailable");
		}
		foreach (var item in revenue.Elements("Pay"))
        {
            ICurrency? currency = Gameworld.Currencies.Get(long.Parse(item.Attribute("currency")!.Value));
            if (currency is null)
            {
                continue;
            }

            RevenueEarned[currency] += decimal.Parse(item.Attribute("amount")!.Value);
        }

        gameworld.SaveManager.AddLazyLoad(this);
    }

    protected ActiveJobBase(IJobListing listing, ICharacter character, MudDateTime commenced, MudDateTime? ending,
		bool alreadyHadClanPosition, IActiveProject? activeProject, bool alreadyHadClanAppointment)
    {
        Gameworld = listing.Gameworld;
        Listing = listing;
        _characterId = CharacterInstanceIdentityComparer.IdentityId(character);
        _character = character;
        JobCommenced = new MudDateTime(commenced);
        JobDueToEnd = ending;
		AlreadyHadClanPosition = alreadyHadClanPosition;
		AlreadyHadClanAppointment = alreadyHadClanAppointment;
        _activeProjectId = activeProject?.Id;
        using (new FMDB())
        {
            ActiveJob dbitem = new()
            {
                JobListingId = listing.Id,
                CharacterId = _characterId,
                JobCommenced = JobCommenced.GetDateTimeString(),
                JobDueToEnd = JobDueToEnd?.GetDateTimeString(),
                JobEnded = null,
                IsJobComplete = false,
                AlreadyHadClanPosition = AlreadyHadClanPosition,
                ActiveProjectId = activeProject?.Id,
                BackpayOwed = new XElement("Pays").ToString(),
				RevenueEarned = SaveRevenue(),
                CurrentPerformance = 0.0
            };
            FMDB.Context.ActiveJobs.Add(dbitem);
            FMDB.Context.SaveChanges();
            _id = dbitem.Id;
        }
    }

    public void Delete()
    {
        Gameworld.Destroy(this);
        Gameworld.SaveManager.Abort(this);
        if (_id != 0)
        {
            using (new FMDB())
            {
                Gameworld.SaveManager.Flush();
                ActiveJob? dbitem = FMDB.Context.ActiveJobs.Find(Id);
                if (dbitem != null)
                {
                    FMDB.Context.ActiveJobs.Remove(dbitem);
                    FMDB.Context.SaveChanges();
                }
            }
        }
    }

	// Two engagements may supply the same membership or appointment. A second contract
	// does not turn a benefit from the first into an independent, permanent entitlement.
	internal static (bool Membership, bool Appointment) IndependentPositions(IClanMembership? membership,
		IAppointment? appointment, IEnumerable<IActiveJob> jobs)
	{
		if (membership is null or { IsArchivedMembership: true })
		{
			return (false, false);
		}

		var existing = jobs.Where(x => !x.IsJobComplete && x.Listing.ClanMembership == membership.Clan).ToList();
		return (existing.All(x => x.AlreadyHadClanPosition),
			appointment is not null && membership.Appointments.Contains(appointment) &&
			existing.Where(x => x.Listing.ClanAppointment == appointment).All(x => x.AlreadyHadClanAppointment));
	}

	// If clan officials end a grant, a later independent reinstatement must survive
	// the termination of the old job. Do not load offline employees to revoke it.
	internal static void RelinquishClanGrants(IEnumerable<IActiveJob> jobs, IClanMembership membership,
		IAppointment? appointment = null)
	{
		foreach (var job in jobs.OfType<ActiveJobBase>())
		{
			if (job.IsJobComplete || job._characterId != membership.MemberId ||
			    job.Listing.ClanMembership != membership.Clan ||
			    appointment is not null && job.Listing.ClanAppointment != appointment)
			{
				continue;
			}

			if (appointment is null)
			{
				job.AlreadyHadClanPosition = true;
			}

			job.AlreadyHadClanAppointment = job.Listing.ClanAppointment is not null;
			job.Changed = true;
		}
	}

	internal static void ReleaseClanPosition(IActiveJob job)
	{
		if (job.Listing.ClanMembership is not { } clan ||
		    job.Character.ClanMemberships.FirstOrDefault(x => x.Clan == clan && !x.IsArchivedMembership) is not { } membership)
		{
			return;
		}

		var remaining = job.Character.ActiveJobs
			.Where(x => x != job && !x.IsJobComplete && x.Listing.ClanMembership == clan)
			.ToList();
		// An election or independent appointment can give a previous recruit a new
		// reason to remain a member. Only remove the office this engagement supplied.
		var granted = job.AlreadyHadClanAppointment ? null : job.Listing.ClanAppointment;
		if (!job.AlreadyHadClanPosition && remaining.All(x => x.AlreadyHadClanPosition) &&
		    membership.Appointments.All(x => x == granted))
		{
			clan.RemoveMembership(membership);
			return;
		}

		if (granted is not null && membership.Appointments.Contains(granted) &&
		    remaining.All(x => x.Listing.ClanAppointment != granted || x.AlreadyHadClanAppointment))
		{
			clan.DismissAppointment(membership, granted);
		}
	}

	protected virtual void EndEmployment()
    {
        IsJobComplete = true;
        JobEnded = Listing.EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime;
        Changed = true;
		ReleaseClanPosition(this);

        if (BackpayOwed.All(x => x.Value <= 0.0M) && RevenueEarned.All(x => x.Value <= 0.0M))
        {
            Listing.RemoveJob(this);
            Character.RemoveJob(this);
            Delete();
        }
    }

    #region Implementation of IActiveJob

    public IJobListing Listing { get; }

    private long _characterId;
    private ICharacter? _character;

    public ICharacter Character
    {
        get
        {
            if (_character is null)
            {
                _character = Gameworld.TryGetCharacter(_characterId, true);
                Gameworld.SaveManager.AbortLazyLoad(this);
            }

            return _character;
        }
    }

    public MudDateTime JobCommenced { get; }
    public MudDateTime? JobDueToEnd { get; }
    public MudDateTime? JobEnded { get; set; }
	public MudDateTime? FinalPayAvailable { get; set; }
    public bool IsJobComplete { get; protected set; }
	public bool AlreadyHadClanPosition { get; private set; }
	public bool AlreadyHadClanAppointment { get; private set; }
    public double FullTimeEquivalentRatio => Listing.FullTimeEquivalentRatio;
    protected double _currentPerformance;

    public double CurrentPerformance
    {
        get => _currentPerformance;
        set
        {
            _currentPerformance = value;
            Changed = true;
        }
    }

	private readonly long? _activeProjectId;

	// A finite project may finish while its employment continues.
	public IActiveProject? ActiveProject => _activeProjectId is { } id ? Gameworld.ActiveProjects.Get(id) : null;

    public DecimalCounter<ICurrency> BackpayOwed { get; } = new();
    public DecimalCounter<ICurrency> RevenueEarned { get; } = new();
	public abstract bool TryAddBackpay(decimal amount);
    public abstract void QuitJob();
    public abstract void FireFromJob();
    public abstract void FinishFixedTerm();
    public abstract void BeginJob();
    public abstract DecimalCounter<ICurrency> DailyPay();

    #endregion

    #region Implementation of ILazyLoadDuringIdleTime

    public void DoLoad()
    {
        _character = Gameworld.TryGetCharacter(_characterId, true);
        Gameworld.SaveManager.AbortLazyLoad(this);
    }

    #endregion

    #region Overrides of SaveableItem

	private string SaveRevenue()
	{
		return new XElement("Pays",
			AlreadyHadClanAppointment ? new XAttribute("AlreadyHadClanAppointment", true) : null,
			FinalPayAvailable is null ? null : new XAttribute("FinalPayAvailable", FinalPayAvailable.GetDateTimeString()),
			RevenueEarned.Select(item => new XElement("Pay", new XAttribute("currency", item.Key.Id),
				new XAttribute("amount", item.Value)))).ToString();
	}

	public override void Save()
    {
        ActiveJob? dbitem = FMDB.Context.ActiveJobs.Find(Id);
        if (dbitem is null)
        {
            throw new InvalidOperationException($"Active job {Id:N0} no longer exists in the database.");
        }

        dbitem.IsJobComplete = IsJobComplete;
        dbitem.AlreadyHadClanPosition = AlreadyHadClanPosition;
        dbitem.CurrentPerformance = CurrentPerformance;
        dbitem.JobEnded = JobEnded?.GetDateTimeString();
        dbitem.BackpayOwed = new XElement("Pays",
            from item in BackpayOwed
            select new XElement("Pay", new XAttribute("currency", item.Key.Id), new XAttribute("amount", item.Value))
        ).ToString();
		dbitem.RevenueEarned = SaveRevenue();
        Save(dbitem);
        Changed = false;
    }

    protected virtual void Save(Models.ActiveJob dbitem)
    {
        // Do nothing
    }

    #endregion

    #region Overrides of FrameworkItem

    public sealed override string FrameworkItemType => "ActiveJob";

    public sealed override string Name => Listing.Name;

    #endregion
}
