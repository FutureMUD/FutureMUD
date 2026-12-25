using MudSharp.Accounts;
using MudSharp.Character.Name;
using MudSharp.Community;
using MudSharp.Database;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Lending;
using MudSharp.Framework.Save;
using MudSharp.TimeAndDate;

namespace MudSharp.Economy.Property;

public class PropertyOwner : SaveableItem, IPropertyOwner, ILazyLoadDuringIdleTime
{
    public override void Save()
    {
        Models.PropertyOwner dbitem = FMDB.Context.PropertyOwners.Find(Id);
        dbitem.RevenueAccountId = RevenueAccount?.Id;
        dbitem.ShareOfOwnership = ShareOfOwnership;
        Changed = false;
    }

    public void DoLoad()
    {
        _owner ??= _ownerReference.GetItem;
    }

    public void Delete()
    {
        Gameworld.SaveManager.Abort(this);
        if (_id != 0)
        {
            using (new FMDB())
            {
                bool transactional = LoanService.GuardingSettlement && FMDB.Context.Database.CurrentTransaction is not null;
                if (!transactional)
                {
                    Gameworld.SaveManager.Flush();
                }

                Models.PropertyOwner dbitem = FMDB.Context.PropertyOwners.Find(Id);
                if (dbitem != null)
                {
                    FMDB.Context.PropertyOwners.Remove(dbitem);
                    if (!transactional)
                    {
                        FMDB.Context.SaveChanges();
                    }
                }
            }
        }
    }

    public string Describe(IPerceiver voyeur)
    {
        if (voyeur is ICharacter vch && vch.IsAdministrator())
        {
            switch (Owner)
            {
                case ICharacter ch:
                    return
                        $"{ch.HowSeen(ch, flags: PerceiveIgnoreFlags.IgnoreCanSee)} ({ch.PersonalName.GetName(NameStyle.FullName)}) (#{ch.Id.ToString("N0", voyeur)})";
                case IClan clan:
                    return $"{clan.FullName.ColourValue()} (#{clan.Id.ToString("N0", voyeur)})";
                default:
                    return $"{_ownerReference.FrameworkItemType} #{_ownerReference.Id}";
            }
        }

        switch (Owner)
        {
            case ICharacter ch:
                return $"{ch.PersonalName.GetName(NameStyle.FullName)}";
            case IClan clan:
                return $"{clan.FullName.ColourValue()}";
            default:
                return $"{_ownerReference.FrameworkItemType} #{_ownerReference.Id}";
        }
    }

    public PropertyOwner(Models.PropertyOwner owner, IFuturemud gameworld)
    {
        Gameworld = gameworld;
        _id = owner.Id;
        _ownerReference = new FrameworkItemReference
        {
            Gameworld = gameworld,
            Id = owner.FrameworkItemId,
            FrameworkItemType = owner.FrameworkItemType
        };
        _shareOfOwnership = owner.ShareOfOwnership;
        _revenueAccount = Gameworld.BankAccounts.Get(owner.RevenueAccountId ?? 0);
        Gameworld.SaveManager.AddLazyLoad(this);
    }

    public PropertyOwner(IFrameworkItem owner, decimal share, IBankAccount account, IProperty property)
    {
        Gameworld = property.Gameworld;
        _ownerReference = new FrameworkItemReference
        {
            Gameworld = Gameworld,
            Id = CharacterInstanceIdentityComparer.FrameworkItemId(owner),
            FrameworkItemType = owner.FrameworkItemType
        };
        _shareOfOwnership = share;
        _revenueAccount = account;
        using (new FMDB())
        {
            Models.PropertyOwner dbitem = new()
            {
                FrameworkItemId = CharacterInstanceIdentityComparer.FrameworkItemId(owner),
                FrameworkItemType = owner.FrameworkItemType,
                RevenueAccountId = RevenueAccount?.Id,
                ShareOfOwnership = ShareOfOwnership,
                PropertyId = property.Id
            };
            FMDB.Context.PropertyOwners.Add(dbitem);
            FMDB.Context.SaveChanges();
            _id = dbitem.Id;
        }
    }

    #region Implementation of IPropertyOwner

    private readonly FrameworkItemReference _ownerReference;
    private IFrameworkItem _owner;

    public long OwnerId => _ownerReference.Id;
    public string OwnerFrameworkItemType => _ownerReference.FrameworkItemType;

    public IFrameworkItem Owner
    {
        get
        {
            if (_owner == null)
            {
                _owner = _ownerReference.GetItem;
            }

            return _owner;
        }
    }

    private decimal _shareOfOwnership;

    public decimal ShareOfOwnership
    {
        get => _shareOfOwnership;
        set
        {
            _shareOfOwnership = value;
            Changed = true;
        }
    }

    private IBankAccount _revenueAccount;

    public IBankAccount RevenueAccount
    {
        get => _revenueAccount;
        set
        {
            _revenueAccount = value;
            Changed = true;
        }
    }

    public decimal RevenueCashBalance(ICurrency currency)
    {
        return VirtualCashLedger.Balance(this, currency);
    }

    public bool HasOutstandingRevenue => VirtualCashLedger.HasOutstandingBalance(this);

    public void CreditRevenue(ICurrency currency, decimal amount, ICharacter actor, IFrameworkItem counterparty,
        string reason, MudDateTime mudDateTime = null)
    {
        VirtualCashLedger.CreditBankOrVirtual(this, currency, amount, actor, counterparty, "PropertyRevenue", reason,
            RevenueAccount, mudDateTime);
    }

    #endregion

    #region Overrides of FrameworkItem

    public override string FrameworkItemType => "PropertyOwner";

    #endregion
}
