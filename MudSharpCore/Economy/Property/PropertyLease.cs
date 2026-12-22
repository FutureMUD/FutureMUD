using MudSharp.Community;
using MudSharp.Database;
using MudSharp.Economy;
using MudSharp.Framework.Save;
using MudSharp.FutureProg;
using MudSharp.FutureProg.Variables;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Intervals;
using MudSharp.TimeAndDate.Listeners;
using MudSharp.TimeAndDate.Time;
using System.Collections.Immutable;

namespace MudSharp.Economy.Property;

public class PropertyLease : SaveableItem, IPropertyLease
{
    public PropertyLease(Models.PropertyLease dbitem, IProperty property)
    {
        Gameworld = property.Gameworld;
        _property = property;
        _id = dbitem.Id;
        _leaseOrder = property.LeaseOrder?.Id == dbitem.LeaseOrderId
            ? property.LeaseOrder
            : property.ExpiredLeaseOrders.First(x => x.Id == dbitem.LeaseOrderId);
        _leaseHolderReference = new FrameworkItemReference(dbitem.LeaseholderReference, Gameworld);
        _pricePerInterval = dbitem.PricePerInterval;
        _bondPayment = dbitem.BondPayment;
        _bondClaimed = dbitem.BondClaimed;
        _bondReturned = dbitem.BondReturned;
        _paymentBalance = dbitem.PaymentBalance;
        _leaseStart = MudDateTime.FromStoredStringOrFallback(dbitem.LeaseStart, Gameworld,
            StoredMudDateTimeFallback.CurrentDateTime, "PropertyLease", dbitem.Id, null, "LeaseStart");
        _leaseEnd = MudDateTime.FromStoredStringOrFallback(dbitem.LeaseEnd, Gameworld,
            StoredMudDateTimeFallback.Never, "PropertyLease", dbitem.Id, null, "LeaseEnd");
        _lastLeasePayment = MudDateTime.FromStoredStringOrFallback(dbitem.LastLeasePayment, Gameworld,
            StoredMudDateTimeFallback.CurrentDateTime, "PropertyLease", dbitem.Id, null, "LastLeasePayment");
        _autoRenew = dbitem.AutoRenew;
        _interval = RecurringInterval.Parse(dbitem.Interval);
		// Property loads historical leases too. It starts listeners only for the active lease.
    }

    public PropertyLease(IProperty property, IFrameworkItem leaseholder, MudDateTime startDate, MudDateTime endDate,
        IPropertyLeaseOrder leaseOrder)
    {
        Gameworld = property.Gameworld;
        _property = property;
        _leaseOrder = leaseOrder;
        _leaseholder = leaseholder;
        _leaseHolderReference = new FrameworkItemReference
        { Gameworld = Gameworld, FrameworkItemType = leaseholder.FrameworkItemType, Id = leaseholder.Id };
        _pricePerInterval = leaseOrder.PricePerInterval;
        _bondPayment = leaseOrder.BondRequired;
        _paymentBalance = leaseOrder.PaymentDueAtSigning - _bondPayment;
        _leaseStart = startDate;
        _leaseEnd = endDate;
        _lastLeasePayment = startDate;
        _autoRenew = leaseOrder.AllowAutoRenew;
        _interval = leaseOrder.Interval;
        using (new FMDB())
        {
            Models.PropertyLease dbitem = new()
            {
                PropertyId = property.Id,
                LeaseOrderId = LeaseOrder.Id,
                LeaseholderReference = _leaseHolderReference.ToString(),
                PricePerInterval = PricePerInterval,
                BondPayment = BondPayment,
                PaymentBalance = PaymentBalance,
                LeaseStart = LeaseStart.GetDateTimeString(),
                LeaseEnd = LeaseEnd.GetDateTimeString(),
                LastLeasePayment = LastLeasePayment.GetDateTimeString(),
                AutoRenew = AutoRenew,
                BondReturned = BondReturned,
                Interval = Interval.ToString(),
                TenantInfo = new XElement("Tenants",
                    from tenant in _declaredTenantReferences
                    select new XElement("Tenant", new XAttribute("id", tenant.Id),
                        new XAttribute("type", tenant.FrameworkItemType))
                ).ToString()
            };
            FMDB.Context.PropertyLeases.Add(dbitem);
            FMDB.Context.SaveChanges();
            _id = dbitem.Id;
        }

        SetupListeners();
    }

    public PropertyLease(IProperty property, IFrameworkItem leaseholder, IEnumerable<IFrameworkItem> tenants,
        MudDateTime startDate, MudDateTime lastLeasePayment, IPropertyLeaseOrder leaseOrder, decimal price,
        decimal bond, decimal carryoverBalance)
    {
        Gameworld = property.Gameworld;
        _property = property;
        _leaseOrder = leaseOrder;
        _leaseholder = leaseholder;
        _leaseHolderReference = new FrameworkItemReference
        { Gameworld = Gameworld, FrameworkItemType = leaseholder.FrameworkItemType, Id = leaseholder.Id };
        _pricePerInterval = price;
        _bondPayment = bond;
        _paymentBalance = carryoverBalance;
        _leaseStart = startDate;
        _leaseEnd = startDate + leaseOrder.MinimumLeaseDuration;
        _declaredTenants = new List<IFrameworkItem>(tenants);
        _declaredTenantReferences.AddRange(tenants.Select(x => new FrameworkItemReference
        { Gameworld = Gameworld, FrameworkItemType = x.FrameworkItemType, Id = x.Id }));
        _lastLeasePayment = lastLeasePayment;
        _autoRenew = true;
        _interval = leaseOrder.Interval;
        using (new FMDB())
        {
            Models.PropertyLease dbitem = new()
            {
                PropertyId = property.Id,
                LeaseOrderId = LeaseOrder.Id,
                LeaseholderReference = _leaseHolderReference.ToString(),
                PricePerInterval = PricePerInterval,
                BondPayment = BondPayment,
                PaymentBalance = PaymentBalance,
                LeaseStart = LeaseStart.GetDateTimeString(),
                LeaseEnd = LeaseEnd.GetDateTimeString(),
                LastLeasePayment = LastLeasePayment.GetDateTimeString(),
                AutoRenew = AutoRenew,
                BondReturned = BondReturned,
                Interval = Interval.ToString(),
                TenantInfo = new XElement("Tenants",
                    from tenant in _declaredTenantReferences
                    select new XElement("Tenant", new XAttribute("id", tenant.Id),
                        new XAttribute("type", tenant.FrameworkItemType))
                ).ToString()
            };
            FMDB.Context.PropertyLeases.Add(dbitem);
            FMDB.Context.SaveChanges();
            _id = dbitem.Id;
        }

        SetupListeners();
    }

    private IProperty _property;
    private FrameworkItemReference _leaseHolderReference;
    private IFrameworkItem _leaseholder;
    private IPropertyLeaseOrder _leaseOrder;
    private decimal _pricePerInterval;
    private decimal _bondPayment;
    private decimal _paymentBalance;
    private decimal _bondClaimed;
    private RecurringInterval _interval;
    private MudDateTime _leaseStart;
    private MudDateTime _leaseEnd;
    private MudDateTime _lastLeasePayment;
    private bool _autoRenew;
    private bool _bondReturned;
    private readonly List<FrameworkItemReference> _declaredTenantReferences = new();
    private List<IFrameworkItem> _declaredTenants;
    private ITemporalListener _leaseEndListener;
    private ITemporalListener _paymentIntervalListener;

    public void SetupListeners()
    {
		ReleaseListeners();
		_leaseEndListener = new DateListener(_leaseEnd, 1, DoLeaseEnd, [], $"End of Lease for Property #{Property.Id} {Property.Name.ColourName()}");
		Gameworld.Add(_leaseEndListener);

		// Signing establishes the interval's origin. Loading a world must neither bill that
		// instant (even if the clock precedes signing) nor replay an elapsed instalment.
		var firstDue = _interval.GetNextDateTimeAfter(_lastLeasePayment);
		ScheduleRent(_interval.GetNextDateTime(firstDue));
    }

    private void ReleaseListeners()
    {
		_leaseEndListener?.CancelListener();
		_paymentIntervalListener?.CancelListener();
		_leaseEndListener = null;
		_paymentIntervalListener = null;
    }

	private void ScheduleRent(MudDateTime due)
	{
		if (due >= _leaseEnd)
		{
			return;
		}

		// Keep the current registration cancellable even after the date rolls over to
		// a clock listener. Only this lease's active registration may debit the balance.
		var target = due.GetByTimeZone(due.Clock.PrimaryTimezone);
		ITemporalListener registration = null;
		void Wake(object[] _)
		{
			if (_paymentIntervalListener != registration || _property.Lease != this)
			{
				return;
			}

			_paymentIntervalListener = null;
			var now = due.Calendar.CurrentDateTime;
			if (now >= _leaseEnd)
			{
				return;
			}

			if (now < due)
			{
				ScheduleRent(due);
				return;
			}

			DoLeaseInterval();
			ScheduleRent(_interval.GetNextDateTime(due));
		}

		if (target.Date.Equals(target.Calendar.CurrentDate))
		{
			registration = new TimeListener(target.Clock, target.Time.Seconds, target.Time.Minutes,
				target.Time.Hours, 1, Wake, []);
		}
		else
		{
			var midnight = MudTime.FromLocalTime(0, 0, 0, target.TimeZone, target.Clock);
			registration = new DateListener(new MudDateTime(target.Date, midnight, target.TimeZone), 1, Wake, [],
				$"Lease Payment for Property #{_property.Id} {_property.Name.ColourName()}");
		}

		_paymentIntervalListener = registration;
		Gameworld.Add(registration);
	}

	private void DoLeaseInterval()
	{
		_paymentBalance -= PricePerInterval;
		Changed = true;
		_property.Gameworld.EconomyAnalytics?.RecordActivity(new EconomicActivityEvent(
			EconomicActivityType.Rent, EconomicVolumeClassification.AccruedExchange,
			_property.EconomicZone.Currency.Id, PricePerInterval, _property.EconomicZone.Id,
			_leaseHolderReference.Id, _leaseHolderReference.FrameworkItemType,
			_property.Id, _property.FrameworkItemType,
			Id, "PropertyRentSettlement",
			$"Earned lease rent for {_property.Name}; lease #{Id}; interval ending {_property.EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime}"));
    }

    private void DoLeaseEnd(object[] objects)
    {
        if (Property.Lease != this)
        {
            return;
        }

        Console.WriteLine($"Lease #{Id:N0} expired (Lease Order #{_leaseOrder.Id:N0} @ {_leaseEnd.ToString(CalendarDisplayMode.Short, TimeDisplayTypes.Short)}");
        Property.ExpireLease(this);
        foreach (IPropertyOwner owner in Property.PropertyOwners)
        {
            owner.CreditRevenue(Property.EconomicZone.Currency, _bondClaimed * owner.ShareOfOwnership, null, Property,
                $"Claimed bond from {Property.Name} (PropertyRentSettlement #{Id})",
                Property.EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime);
			if (_bondClaimed > 0M)
			{
				Gameworld.EconomyAnalytics?.RecordActivity(new EconomicActivityEvent(
					EconomicActivityType.Property, EconomicVolumeClassification.None,
					Property.EconomicZone.Currency.Id, _bondClaimed * owner.ShareOfOwnership,
					Property.EconomicZone.Id, Property.Id, Property.FrameworkItemType,
					owner.OwnerId, owner.OwnerFrameworkItemType, Id, "PropertyRentSettlement",
					$"Bond claim distribution to {owner.OwnerFrameworkItemType} #{owner.OwnerId}"));
			}
        }

        _leaseOrder.DoEndOfLease(this);
        ReleaseListeners();
    }

    public void TerminateLease()
    {
        if (Property.Lease != this)
        {
            return;
        }

        AutoRenew = false;
        foreach (IPropertyKey key in PropertyRekeying.LeaseKeys(Property).Where(x => !x.IsReturned).ToList())
        {
            _bondClaimed += key.CostToReplace;
            if (!_leaseOrder.RekeyOnLeaseEnd)
            {
                PropertyRekeying.ReplaceMissingKey(key);
            }
        }

        if (_bondClaimed > _bondPayment)
        {
            _bondClaimed = _bondPayment;
        }

        DoLeaseEnd(Array.Empty<object>());
    }

    public bool IsAuthorisedLeaseHolder(ICharacter who)
    {
        return Leaseholder == who || (Leaseholder is IClan clan && who.ClanMemberships.Any(x =>
            x.Clan == clan && x.NetPrivileges.HasFlag(ClanPrivilegeType.CanManageClanProperty)));
    }

    public override string FrameworkItemType => "PropertyLease";

    public ProgVariableTypes Type => ProgVariableTypes.PropertyLease;
    public object GetObject => this;

    public IProgVariable GetProperty(string property)
    {
        return property.ToLowerInvariant() switch
        {
            "id" => new NumberVariable(Id),
            "name" => new TextVariable($"{Property.Name} lease #{Id:N0}"),
            "property" => Property,
            "leaseorder" => LeaseOrder,
            "leaseholderid" => new NumberVariable(Leaseholder?.Id ?? 0),
            "leaseholdertype" => new TextVariable(Leaseholder?.FrameworkItemType ?? string.Empty),
            "leaseholdername" => new TextVariable(Leaseholder?.Name ?? string.Empty),
            "priceperinterval" => new NumberVariable(PricePerInterval),
            "bondpayment" => new NumberVariable(BondPayment),
            "paymentbalance" => new NumberVariable(PaymentBalance),
            "bondclaimed" => new NumberVariable(BondClaimed),
            "interval" => new TextVariable(Interval.Describe(Property.EconomicZone.FinancialPeriodReferenceCalendar)),
            "leasestart" => LeaseStart,
            "leaseend" => LeaseEnd,
            "lastpayment" => LastLeasePayment,
            "autorenew" => new BooleanVariable(AutoRenew),
            "bondreturned" => new BooleanVariable(BondReturned),
            "tenantcount" => new NumberVariable(DeclaredTenants.Count()),
            _ => throw new NotSupportedException($"Unsupported property lease property {property}.")
        };
    }

    public static void RegisterFutureProgCompiler()
    {
        ProgVariable.RegisterDotReferenceCompileInfo(ProgVariableTypes.PropertyLease,
            new Dictionary<string, ProgVariableTypes>(StringComparer.InvariantCultureIgnoreCase)
            {
                ["id"] = ProgVariableTypes.Number,
                ["name"] = ProgVariableTypes.Text,
                ["property"] = ProgVariableTypes.Property,
                ["leaseorder"] = ProgVariableTypes.PropertyLeaseOrder,
                ["leaseholderid"] = ProgVariableTypes.Number,
                ["leaseholdertype"] = ProgVariableTypes.Text,
                ["leaseholdername"] = ProgVariableTypes.Text,
                ["priceperinterval"] = ProgVariableTypes.Number,
                ["bondpayment"] = ProgVariableTypes.Number,
                ["paymentbalance"] = ProgVariableTypes.Number,
                ["bondclaimed"] = ProgVariableTypes.Number,
                ["interval"] = ProgVariableTypes.Text,
                ["leasestart"] = ProgVariableTypes.MudDateTime,
                ["leaseend"] = ProgVariableTypes.MudDateTime,
                ["lastpayment"] = ProgVariableTypes.MudDateTime,
                ["autorenew"] = ProgVariableTypes.Boolean,
                ["bondreturned"] = ProgVariableTypes.Boolean,
                ["tenantcount"] = ProgVariableTypes.Number
            },
            new Dictionary<string, string>(StringComparer.InvariantCultureIgnoreCase)
            {
                ["id"] = "The stable property-lease identity.",
                ["name"] = "A generated description of this lease.",
                ["property"] = "The property governed by this lease.",
                ["leaseorder"] = "The lease order from which this lease was created.",
                ["leaseholderid"] = "The durable identity of the leaseholder, or zero if it no longer resolves.",
                ["leaseholdertype"] = "The framework-item type of the leaseholder.",
                ["leaseholdername"] = "The resolved leaseholder name, or empty text.",
                ["priceperinterval"] = "The lease charge per recurring interval.",
                ["bondpayment"] = "The bond paid for the lease.",
                ["paymentbalance"] = "The outstanding lease payment balance.",
                ["bondclaimed"] = "The amount of the bond that has been claimed.",
                ["interval"] = "The human-readable recurring payment interval.",
                ["leasestart"] = "The in-world lease start time.",
                ["leaseend"] = "The in-world lease end time.",
                ["lastpayment"] = "The in-world time of the last lease payment.",
                ["autorenew"] = "Whether the lease is configured to auto-renew.",
                ["bondreturned"] = "Whether the bond has been returned.",
                ["tenantcount"] = "The number of declared tenants."
            });
    }

    #region Overrides of SaveableItem

    public override void Save()
    {
        Models.PropertyLease dbitem = FMDB.Context.PropertyLeases.Find(Id);
        dbitem.LeaseOrderId = LeaseOrder.Id;
        dbitem.LeaseholderReference = _leaseHolderReference.ToString();
        dbitem.PricePerInterval = PricePerInterval;
        dbitem.BondPayment = BondPayment;
        dbitem.BondClaimed = BondClaimed;
        dbitem.PaymentBalance = PaymentBalance;
        dbitem.LeaseStart = LeaseStart.GetDateTimeString();
        dbitem.LeaseEnd = LeaseEnd.GetDateTimeString();
        dbitem.LastLeasePayment = LastLeasePayment.GetDateTimeString();
        dbitem.AutoRenew = AutoRenew;
        dbitem.BondReturned = BondReturned;
        dbitem.Interval = Interval.ToString();
        dbitem.TenantInfo = new XElement("Tenants",
            from tenant in _declaredTenantReferences
            select new XElement("Tenant", new XAttribute("id", tenant.Id),
                new XAttribute("type", tenant.FrameworkItemType))
        ).ToString();

        FMDB.Context.SaveChanges();
        Changed = false;
    }

    #endregion

    #region Implementation of IPropertyLease

    public void Delete()
    {
		ReleaseListeners();
        Gameworld.SaveManager.Abort(this);
        if (_id != 0)
        {
            using (new FMDB())
            {
                Gameworld.SaveManager.Flush();
                Models.PropertyLease dbitem = FMDB.Context.PropertyLeases.Find(Id);
                if (dbitem != null)
                {
                    FMDB.Context.PropertyLeases.Remove(dbitem);
                    FMDB.Context.SaveChanges();
                }
            }
        }
    }

    public IPropertyLeaseOrder LeaseOrder => _leaseOrder;

    public void MakePayment(decimal paymentAmount)
    {
        if (Lending.LoanService.PayRecoveryRent(_property, paymentAmount, () =>
        {
            var prior = PaymentBalance;
            Lending.LoanService.OnRollback(() => PaymentBalance = prior);
            PaymentBalance += paymentAmount;
        })) return;
        PaymentBalance += paymentAmount;
        foreach (IPropertyOwner owner in _property.PropertyOwners)
        {
            owner.CreditRevenue(_property.EconomicZone.Currency, paymentAmount * owner.ShareOfOwnership, null, _property,
                $"Lease Revenue from {_property.Name}",
                _property.EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime);
        }

    }

    private void EnsureLoadTenants()
    {
        _declaredTenants ??= _declaredTenantReferences.SelectNotNull(x => x.GetItem).ToList();
    }

    public bool IsTenant(ICharacter character, bool ignoreIndirectTenancy)
    {
        EnsureLoadTenants();
        if (_declaredTenants.Any(x => x == character))
        {
            return true;
        }

        if (ignoreIndirectTenancy)
        {
            return false;
        }

        if (_declaredTenants.OfType<IClan>().Any(x => character.ClanMemberships.Any(y =>
                y.Clan == x && y.NetPrivileges.HasFlag(ClanPrivilegeType.CanAccessLeasedProperties))))
        {
            return true;
        }

        if (_declaredTenants.OfType<IShop>().Any(x => x.IsManager(character)))
        {
            return true;
        }

        return false;
    }

    public void DeclareTenant(IFrameworkItem tenant)
    {
        EnsureLoadTenants();
        if (!_declaredTenants.Contains(tenant))
        {
            _declaredTenants.Add(tenant);
            _declaredTenantReferences.Add(new FrameworkItemReference
            { Gameworld = Gameworld, FrameworkItemType = tenant.FrameworkItemType, Id = tenant.Id });
            Changed = true;
        }
    }

    public void RemoveTenant(IFrameworkItem tenant)
    {
        _declaredTenantReferences.RemoveAll(x => x.GetItem.Equals(tenant));
        Changed = true;
        EnsureLoadTenants();
        if (_declaredTenants.Contains(tenant))
        {
            _declaredTenants.Remove(tenant);
        }
    }

    public IProperty Property
    {
        get => _property;
        set
        {
            _property = value;
            Changed = true;
        }
    }

    public IFrameworkItem Leaseholder
    {
        get => _leaseholder ??= _leaseHolderReference.GetItem;
        set
        {
            _leaseholder = value;
            _leaseHolderReference = new FrameworkItemReference(value.Id, value.FrameworkItemType, Gameworld);
            Changed = true;
        }
    }

    public decimal PricePerInterval
    {
        get => _pricePerInterval;
        set
        {
            _pricePerInterval = value;
            Changed = true;
        }
    }

    public decimal BondPayment
    {
        get => _bondPayment;
        set
        {
            _bondPayment = value;
            Changed = true;
        }
    }

    public decimal PaymentBalance
    {
        get => _paymentBalance;
        set
        {
            _paymentBalance = value;
            Changed = true;
        }
    }

    public decimal BondClaimed
    {
        get => _bondClaimed;
        set
        {
            _bondClaimed = value;
            Changed = true;
        }
    }

    public RecurringInterval Interval
    {
        get => _interval;
        set
        {
            _interval = value;
            Changed = true;
        }
    }

    public MudDateTime LeaseStart
    {
        get => _leaseStart;
        set
        {
            _leaseStart = value;
            Changed = true;
        }
    }

    public MudDateTime LeaseEnd
    {
        get => _leaseEnd;
        set
        {
            _leaseEnd = value;
            Changed = true;
        }
    }

    public MudDateTime LastLeasePayment
    {
        get => _lastLeasePayment;
        set
        {
            _lastLeasePayment = value;
            Changed = true;
        }
    }

    public bool AutoRenew
    {
        get => _autoRenew;
        set
        {
            _autoRenew = value;
            Changed = true;
        }
    }

    public bool BondReturned
    {
        get => _bondReturned;
        set
        {
            _bondReturned = value;
            Changed = true;
        }
    }

    public IEnumerable<IFrameworkItem> DeclaredTenants
    {
        get
        {
            EnsureLoadTenants();
            return _declaredTenants;
        }
    }

    #endregion
}
