using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Economy;
using MudSharp.Economy.Banking;
using MudSharp.Economy.Hotels;
using MudSharp.GameItems;
using MudSharp.GameItems.Prototypes;
using MudSharp.TimeAndDate;
using DbHotel = MudSharp.Models.Hotel;

namespace MudSharp.Economy.Property;

public partial class Property
{
	private readonly List<IHotelRoom> _hotelRooms = new();
	private readonly List<IHotelLostProperty> _hotelLostProperties = new();
	private readonly List<IHotelPatronBalance> _hotelPatronBalances = new();
	private readonly List<long> _hotelBannedPatrons = new();
	private HotelLicenseStatus _hotelLicenseStatus;
	private long? _hotelBankAccountId;
	private IBankAccount _hotelBankAccount;
	private long? _hotelCanRentProgId;
	private IFutureProg _hotelCanRentProg;
	private MudTimeSpan _hotelLostPropertyRetention = MudTimeSpan.FromDays(14);
	private decimal _hotelOutstandingTaxes;
	private HotelAccountingState _hotelAccountingState = new();
	private bool _hotelHeartbeatRegistered;

	private void InitialiseDefaultHotelState()
	{
		_hotelRooms.Clear();
		_hotelLostProperties.Clear();
		_hotelPatronBalances.Clear();
		_hotelBannedPatrons.Clear();
		_hotelLicenseStatus = HotelLicenseStatus.None;
		_hotelBankAccountId = null;
		_hotelBankAccount = null;
		_hotelCanRentProgId = null;
		_hotelCanRentProg = null;
		_hotelLostPropertyRetention = MudTimeSpan.FromDays(14);
		_hotelOutstandingTaxes = 0.0M;
		_hotelAccountingState = new HotelAccountingState();
		EnsureHotelHeartbeat();
	}

	private void LoadHotelState(DbHotel hotel)
	{
		if (hotel is null)
		{
			return;
		}

		_hotelLicenseStatus = Enum.IsDefined(typeof(HotelLicenseStatus), hotel.LicenseStatus)
			? (HotelLicenseStatus)hotel.LicenseStatus
			: HotelLicenseStatus.None;
		_hotelBankAccountId = hotel.BankAccountId;
		_hotelCanRentProgId = hotel.CanRentProgId;
		_hotelOutstandingTaxes = hotel.OutstandingTaxes;
		_hotelAccountingState = HotelAccountingState.FromXml(hotel.AccountingState);
		_hotelLostPropertyRetention = !string.IsNullOrWhiteSpace(hotel.LostPropertyRetention)
			? MudTimeSpan.Parse(hotel.LostPropertyRetention)
			: MudTimeSpan.FromDays(14);

		_hotelBannedPatrons.AddRange(hotel.BannedPatrons
		                                  .Select(x => x.PatronId)
		                                  .Where(x => x > 0));

		var roomsById = new Dictionary<long, HotelRoom>();
		foreach (var item in hotel.Rooms.OrderBy(x => x.Id))
		{
			var room = new HotelRoom(this, item);
			_hotelRooms.Add(room);
			roomsById[item.Id] = room;
		}

		foreach (var item in hotel.LostProperties.OrderBy(x => x.Id))
		{
			if (!roomsById.TryGetValue(item.HotelRoomId, out var room))
			{
				continue;
			}

			_hotelLostProperties.Add(new HotelLostProperty(room, item));
		}

		foreach (var item in hotel.PatronBalances)
		{
			var balance = new HotelPatronBalance(this, item);
			if (balance.PatronId > 0 && balance.Balance != 0.0M)
			{
				_hotelPatronBalances.Add(balance);
			}
		}
	}

	internal void NoteHotelChanged()
	{
		Changed = true;
	}

	private void EnsureHotelHeartbeat()
	{
		if (_hotelHeartbeatRegistered || Gameworld is null)
		{
			return;
		}

		Gameworld.HeartbeatManager.FuzzyFiveSecondHeartbeat += HotelHeartbeat;
		_hotelHeartbeatRegistered = true;
	}

	private void HotelHeartbeat()
	{
		if (_hotelLicenseStatus == HotelLicenseStatus.None &&
			_hotelRooms.All(x => x.ActiveRental is null) &&
			_hotelLostProperties.Count == 0)
		{
			return;
		}

		CheckHotelLostProperty();
	}

	public HotelLicenseStatus HotelLicenseStatus
	{
		get => _hotelLicenseStatus;
		set
		{
			_hotelLicenseStatus = value;
			Changed = true;
		}
	}

	public IBankAccount HotelBankAccount
	{
		get
		{
			if (_hotelBankAccount is null && _hotelBankAccountId.HasValue)
			{
				_hotelBankAccount = Gameworld.BankAccounts.Get(_hotelBankAccountId.Value);
			}

			return _hotelBankAccount;
		}
		set
		{
			_hotelBankAccount = value;
			_hotelBankAccountId = value?.Id;
			Changed = true;
		}
	}

	public decimal HotelCashBalance => VirtualCashLedger.Balance(this, EconomicZone.Currency);
	public decimal HotelAvailableFunds => VirtualCashLedger.AvailableFunds(this, EconomicZone.Currency, HotelBankAccount);

	public IFutureProg HotelCanRentProg
	{
		get
		{
			if (_hotelCanRentProg is null && _hotelCanRentProgId.HasValue)
			{
				_hotelCanRentProg = Gameworld.FutureProgs.Get(_hotelCanRentProgId.Value);
			}

			return _hotelCanRentProg;
		}
		set
		{
			_hotelCanRentProg = value;
			_hotelCanRentProgId = value?.Id;
			Changed = true;
		}
	}

	public MudTimeSpan HotelLostPropertyRetention
	{
		get => _hotelLostPropertyRetention;
		set
		{
			_hotelLostPropertyRetention = value;
			Changed = true;
		}
	}

	public decimal HotelOutstandingTaxes
	{
		get => _hotelOutstandingTaxes;
		set
		{
			_hotelOutstandingTaxes = value;
			Changed = true;
		}
	}

	public decimal AccrueHotelRoomRevenue(MudDateTime through)
	{
		if (EconomicZone.HotelProfitTaxes.Any() is false) return 0.0M;
		var activeFrom = EconomicZone.HotelProfitTaxes.MinBy(x => x.EffectiveFrom)?.EffectiveFrom;
		if (activeFrom is null || through <= activeFrom) return 0.0M;
		var earned = 0.0M;
		foreach (var rental in _hotelRooms.Select(x => x.ActiveRental).Where(x => x is not null))
		{
			earned += _hotelAccountingState.Accrue(rental, through, activeFrom);
		}

		if (earned > 0.0M) Changed = true;
		return earned;
	}

	public decimal AssessHotelProfit(long financialPeriodId, decimal eligiblePaidExpenses)
	{
		if (EconomicZone.HotelProfitTaxes.Any() is false) return 0.0M;
		var period = EconomicZone.FinancialPeriods.FirstOrDefault(x => x.Id == financialPeriodId);
		if (period is null || !EconomicZone.HotelProfitTaxes.Any(x => x.AppliesInPeriod(period))) return 0.0M;
		var (earned, _) = _hotelAccountingState.Assess(financialPeriodId, eligiblePaidExpenses);
		var tax = EconomicZone.HotelProfitTaxes
			.Where(x => x.AppliesToHotel(this) && x.AppliesInPeriod(period))
			.Sum(x => Math.Max(0.0M, x.TaxValueOnProfit(this, earned, eligiblePaidExpenses)));
		if (tax > 0.0M) HotelOutstandingTaxes += tax;
		Changed = true;
		return tax;
	}

	public bool TryPayHotelOperatingExpense(decimal amount, IBankAccount recipient, string reason, ICharacter actor,
		out string error)
	{
		if (amount <= 0.0M || recipient is null || string.IsNullOrWhiteSpace(reason))
		{
			error = "A positive amount, recipient bank account and expense reason are required.";
			return false;
		}

		if (recipient.Currency.Id != EconomicZone.Currency.Id)
		{
			error = $"The recipient account must use the hotel's {EconomicZone.Currency.Name} currency.";
			return false;
		}

		if (recipient.AccountStatus != BankAccountStatus.Active)
		{
			error = "The supplier needs an active account to receive this payment.";
			return false;
		}

		if (recipient.IsAccountOwner(this) || HotelBankAccount?.Id == recipient.Id)
		{
			error = "A hotel cannot record a payment to its own account as an operating expense.";
			return false;
		}

		if (!VirtualCashLedger.Debit(this, EconomicZone.Currency, amount, actor, recipient, "HotelOperatingExpense",
			reason, HotelBankAccount, EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime, out error))
		{
			return false;
		}

		recipient.DepositFromTransaction(amount, reason);
		recipient.Bank.CurrencyReserves[EconomicZone.Currency] += amount;
		recipient.Bank.Changed = true;
		return true;
	}

	internal decimal CompleteHotelRoomRevenue(IHotelRoomRental rental, MudDateTime checkoutTime)
	{
		if (EconomicZone.HotelProfitTaxes.Any() is false) return 0.0M;
		var activeFrom = EconomicZone.HotelProfitTaxes.MinBy(x => x.EffectiveFrom)?.EffectiveFrom;
		if (activeFrom is null) return 0.0M;
		var earned = _hotelAccountingState.Complete(rental, checkoutTime, activeFrom);
		if (earned > 0.0M) Changed = true;
		return earned;
	}

	public IEnumerable<IHotelRoom> HotelRooms => _hotelRooms;
	public string HotelAccountingStateXml => _hotelAccountingState.ToXml();

	public decimal UnassessedHotelRoomRevenue => _hotelAccountingState.EarnedRoomRevenue;

	internal void RestoreHotelFiscalState(string accountingState, decimal outstandingTaxes)
	{
		_hotelAccountingState = HotelAccountingState.FromXml(accountingState);
		_hotelOutstandingTaxes = outstandingTaxes;
	}

	public void ResetHotelProfitAccounting()
	{
		if (_hotelAccountingState.IsEmpty) return;
		_hotelAccountingState = new HotelAccountingState();
		Changed = true;
	}

	public IEnumerable<IHotelLostProperty> HotelLostProperties => _hotelLostProperties;
	public IEnumerable<IHotelPatronBalance> HotelPatronBalances => _hotelPatronBalances;
	public IEnumerable<long> HotelBannedPatronIds => _hotelBannedPatrons;
	public bool IsApprovedHotel => HotelLicenseStatus == HotelLicenseStatus.Approved;

	public bool IsBannedFromHotel(ICharacter patron)
	{
		return patron is not null && _hotelBannedPatrons.Contains(patron.Id);
	}

	public void BanFromHotel(ICharacter patron)
	{
		if (patron is null || _hotelBannedPatrons.Contains(patron.Id))
		{
			return;
		}

		_hotelBannedPatrons.Add(patron.Id);
		Changed = true;
	}

	public void UnbanFromHotel(ICharacter patron)
	{
		if (patron is null)
		{
			return;
		}

		if (_hotelBannedPatrons.Remove(patron.Id))
		{
			Changed = true;
		}
	}

	public bool HasHotelBalance(ICharacter patron)
	{
		return HotelBalanceFor(patron) != 0.0M;
	}

	public decimal HotelBalanceFor(ICharacter patron)
	{
		if (patron is null)
		{
			return 0.0M;
		}

		return _hotelPatronBalances.FirstOrDefault(x => x.PatronId == patron.Id)?.Balance ?? 0.0M;
	}

	public void AdjustHotelBalance(ICharacter patron, decimal amount)
	{
		if (patron is null || amount == 0.0M)
		{
			return;
		}

		var balance = _hotelPatronBalances.FirstOrDefault(x => x.PatronId == patron.Id);
		if (balance is null)
		{
			_hotelPatronBalances.Add(new HotelPatronBalance(this, patron, amount));
			Changed = true;
			return;
		}

		balance.Balance += amount;
		if (balance.Balance == 0.0M)
		{
			_hotelPatronBalances.Remove(balance);
		}

		Changed = true;
	}

	public IHotelRoom AddHotelRoom(IRoom room, string name, decimal pricePerDay, decimal securityDeposit,
		TimeSpan minimumDuration, TimeSpan maximumDuration)
	{
		var hotelRoom = new HotelRoom(this, room, name, pricePerDay, securityDeposit, minimumDuration, maximumDuration);
		_hotelRooms.Add(hotelRoom);
		Changed = true;
		return hotelRoom;
	}

	public void RemoveHotelRoom(IHotelRoom room)
	{
		if (room is null)
		{
			return;
		}

		_hotelRooms.Remove(room);
		Changed = true;
	}

	public IHotelRoom HotelRoomForRoom(IRoom room)
	{
		return room is null ? null : _hotelRooms.FirstOrDefault(x => x.Room == room);
	}

	public bool CanRentHotelRoom(ICharacter patron, IHotelRoom room, TimeSpan duration, out string reason)
	{
		if (!IsApprovedHotel)
		{
			reason = "This property is not currently approved as a hotel.";
			return false;
		}

		if (room is null || !_hotelRooms.Contains(room))
		{
			reason = "That is not a room in this hotel.";
			return false;
		}

		if (!room.Listed)
		{
			reason = "That room is not currently being offered for rent.";
			return false;
		}

		if (room.ActiveRental is not null)
		{
			reason = "That room is already rented.";
			return false;
		}

		if (duration < room.MinimumDuration || duration > room.MaximumDuration)
		{
			reason = $"That room can only be rented for between {room.MinimumDuration.Describe(patron)} and {room.MaximumDuration.Describe(patron)}.";
			return false;
		}

		if (IsBannedFromHotel(patron))
		{
			reason = "You are banned from staying at this hotel.";
			return false;
		}

		if (HotelBalanceFor(patron) < 0.0M)
		{
			reason = "You have an outstanding balance with this hotel.";
			return false;
		}

		var prog = HotelCanRentProg;
		if (prog is not null)
		{
			var canRent = prog.MatchesParameters(new[] { ProgVariableTypes.Character })
				? prog.ExecuteBool(false, patron)
				: prog.ExecuteBool(false);
			if (!canRent)
			{
				reason = "This hotel declines to rent you a room.";
				return false;
			}
		}

		reason = string.Empty;
		return true;
	}

	public IHotelRoomRental RentHotelRoom(ICharacter patron, IHotelRoom room, TimeSpan duration, decimal rentalCharge,
		decimal taxCharge)
	{
		var now = EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime;
		var rental = new HotelRoomRental((HotelRoom)room, patron, now, now + duration, rentalCharge, room.SecurityDeposit, taxCharge);
		room.ActiveRental = rental;
		HotelOutstandingTaxes += taxCharge;
		foreach (var key in room.Keys)
		{
			key.IsReturned = false;
			key.GameItem.Login();
		}

		Changed = true;
		return rental;
	}

	public decimal CompleteHotelStay(IHotelRoom iroom, ICharacter actor, bool force)
	{
		if (iroom is not HotelRoom room || room.ActiveRental is not HotelRoomRental rental)
		{
			return 0.0M;
		}

		if (!force && actor is not null && CharacterInstanceIdentityComparer.IdentityId(actor) != rental.GuestId)
		{
			return 0.0M;
		}

		var guest = rental.Guest ?? actor;
		var furnishingClaims = room.Furnishings.Sum(x => x.CurrentDepositClaim(room));
		var keyClaims = 0.0M;
		foreach (var key in room.Keys.Where(x => !x.IsReturned).ToList())
		{
			keyClaims += key.CostToReplace;
			key.GameItem = key.GameItem.DeepCopy(true, false);
			key.IsReturned = true;
			key.GameItem.Quit();
		}

		var refund = rental.SecurityDeposit - furnishingClaims - keyClaims;
		CompleteHotelRoomRevenue(rental, EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime);
		AdjustHotelBalance(guest, refund);
		CollectLostProperty(room, guest);
		room.ActiveRental = null;
		Changed = true;
		return refund;
	}

	public void ClaimHotelLostProperty(IHotelLostProperty property)
	{
		if (property is null)
		{
			return;
		}

		if (_hotelLostProperties.Remove(property))
		{
			Changed = true;
		}
	}

	public void CheckHotelLostProperty()
	{
		var now = EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime;
		foreach (var room in _hotelRooms.Where(x => x.ActiveRental?.EndTime <= now).ToList())
		{
			CompleteHotelStay(room, null, true);
		}

		foreach (var lost in _hotelLostProperties.OfType<HotelLostProperty>().ToList())
		{
			if (lost.Bundle is null || lost.Bundle.Deleted || lost.Bundle.Destroyed)
			{
				_hotelLostProperties.Remove(lost);
				Changed = true;
				continue;
			}

			switch (lost.Status)
			{
				case HotelLostPropertyStatus.Held when lost.StoredUntil <= now:
					ListLostPropertyForAuctionOrLiquidate(lost);
					break;
				case HotelLostPropertyStatus.ListedForAuction:
					ResolveAuctionedLostProperty(lost);
					break;
			}
		}
	}

	private void CollectLostProperty(HotelRoom room, ICharacter guest)
	{
		if (guest is null)
		{
			return;
		}

		var furnishingIds = room.Furnishings.Select(x => x.GameItemId).ToHashSet();
		bool HasNonFurnishingAncestor(IGameItem item)
		{
			var parent = item.ContainedIn;
			while (parent is not null)
			{
				if (!furnishingIds.Contains(parent.Id))
				{
					return true;
				}

				parent = parent.ContainedIn;
			}

			return false;
		}

		var items = room.Room.GameItems
			.SelectMany(x => x.DeepItems)
			.Distinct()
			.Where(x => !furnishingIds.Contains(x.Id))
			.Where(x => !HasNonFurnishingAncestor(x))
			.ToList();

		if (!items.Any())
		{
			return;
		}

		IGameItem bundle;
		if (items.Count == 1)
		{
			bundle = items.Single();
			bundle.ContainedIn?.Take(bundle);
			bundle.InInventoryOf?.Take(bundle);
			bundle.Location?.Extract(bundle);
		}
		else
		{
			bundle = PileGameItemComponentProto.CreateNewBundle(items);
			Gameworld.Add(bundle);
		}

		bundle.SetOwner(guest);
		var reserve = items.Sum(HotelItemValue);
		var lost = new HotelLostProperty(room, guest, bundle,
			EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime + (TimeSpan)HotelLostPropertyRetention,
			reserve);
		_hotelLostProperties.Add(lost);
		bundle.Quit();
		Changed = true;
	}

	private decimal HotelItemValue(IGameItem item)
	{
		if (item is null)
		{
			return 0.0M;
		}

		if (item.Prototype.CostInBaseCurrency > 0.0M)
		{
			return item.Prototype.CostInBaseCurrency / EconomicZone.Currency.BaseCurrencyToGlobalBaseCurrencyConversion;
		}

		return item.DeepItems
			.Where(x => x != item)
			.Distinct()
			.Sum(HotelItemValue);
	}

	private IAuctionHouse DefaultHotelAuctionHouse()
	{
		return EconomicZone.EstateAuctionHouse ??
		       Gameworld.AuctionHouses.FirstOrDefault(x => x.EconomicZone == EconomicZone);
	}

	private void ListLostPropertyForAuctionOrLiquidate(HotelLostProperty lost)
	{
		var auctionHouse = DefaultHotelAuctionHouse();
		if (auctionHouse is null)
		{
			LiquidateLostProperty(lost);
			return;
		}

		auctionHouse.AddAuctionItem(new AuctionItem
		{
			Asset = lost.Bundle,
			Seller = this,
			PayoutTarget = this,
			ListingDateTime = EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime,
			FinishingDateTime = new MudDateTime(EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime) + auctionHouse.DefaultListingTime,
			MinimumPrice = lost.ReservePrice,
			BuyoutPrice = null
		});
		lost.Status = HotelLostPropertyStatus.ListedForAuction;
		lost.AuctionHouseId = auctionHouse.Id;
		Changed = true;
	}

	private void ResolveAuctionedLostProperty(HotelLostProperty lost)
	{
		var auctionHouse = lost.AuctionHouseId.HasValue ? Gameworld.AuctionHouses.Get(lost.AuctionHouseId.Value) : null;
		if (auctionHouse is null)
		{
			LiquidateLostProperty(lost);
			return;
		}

		if (auctionHouse.ActiveAuctionItems.Any(x => x.Asset.FrameworkItemEquals(lost.BundleId, "GameItem")))
		{
			return;
		}

		var unclaimed = auctionHouse.UnclaimedItems.FirstOrDefault(x =>
			x.AuctionItem.Asset.FrameworkItemEquals(lost.BundleId, "GameItem") &&
			x.AuctionItem.Seller.FrameworkItemEquals(Id, FrameworkItemType));
		if (unclaimed is null)
		{
			_hotelLostProperties.Remove(lost);
			Changed = true;
			return;
		}

		if (unclaimed.WinningBid is not null)
		{
			_hotelLostProperties.Remove(lost);
			Changed = true;
			return;
		}

		auctionHouse.ClaimItem(unclaimed.AuctionItem);
		LiquidateLostProperty(lost);
	}

	private void LiquidateLostProperty(HotelLostProperty lost)
	{
		var bundle = lost.Bundle;
		var value = Math.Max(lost.ReservePrice, HotelItemValue(bundle));
		if (value > 0.0M)
		{
			VirtualCashLedger.CreditBankOrVirtual(this, EconomicZone.Currency, value, null, this, "Liquidation",
				$"Liquidated lost property from {Name}", HotelBankAccount,
				EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime, lost.Bundle, lost.Bundle?.Name);
		}

		bundle?.Delete();
		_hotelLostProperties.Remove(lost);
		Changed = true;
	}
}
