using JetBrains.Annotations;
using MudSharp.Community;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Economy.Lending;
using MudSharp.Economy.Banking;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Civil;
using MudSharp.Economy.Estates;
using MudSharp.Economy.Payment;
using MudSharp.Economy.Property;
using MudSharp.Framework.Save;
using MudSharp.GameItems;
using MudSharp.GameItems.Prototypes;
using MudSharp.TimeAndDate;

#nullable enable
#nullable disable warnings

namespace MudSharp.Economy.Auctions;

public partial class AuctionHouse : SaveableItem, IAuctionHouse, IPostCharacterLoadFinalisable
{
    private sealed record PendingAuctionItemLoad(XElement Item, bool IsUnclaimed, AuctionBid? WinningBid);

    private XElement SaveDefinition()
    {
        return new XElement("Definition",
            _lastCivilOperation is null ? null : new XAttribute("civiloperation", _lastCivilOperation),
            from result in AuctionResults
            select result.SaveToXml(),
            from item in ActiveAuctionItems
            select item.SaveToXml(AuctionBids[item]),
            from item in UnclaimedItems
            select item.SaveToXml(AuctionBids[item.AuctionItem]),
            from pending in _pendingAuctionItemLoads
            select pending.IsUnclaimed
                ? new XElement("Unclaimed", new XElement(pending.Item), pending.WinningBid?.SaveToXml() ?? new XElement("NoBids"))
                : new XElement(pending.Item),
            from item in BidderRefundsOwed
            select new XElement("Refund", new XAttribute("character", item.Key),
                new XAttribute("amount", item.Value)),
            from item in _sellerPaymentsOwed.Where(x => x.Value > 0.0M)
            select new XElement("SellerPayment",
                new XAttribute("targetid", item.Key.Id),
                new XAttribute("targettype", item.Key.Type),
                new XAttribute("amount", item.Value))
        );
    }

    public AuctionHouse(IEconomicZone zone, string name, IRoom room, IBankAccount? account)
    {
        Gameworld = zone.Gameworld;
        EconomicZone = zone;
        _name = name;
        AuctionHouseRoom = room;
        room.RoomProposedForDeletion += Room_RoomProposedForDeletion;
        ProfitsBankAccount = account;
        AuctionListingFeeFlat = Gameworld.GetStaticDecimal("DefaultAuctionHouseListingFeeFlat");
        AuctionListingFeeRate = Gameworld.GetStaticDecimal("DefaultAuctionHouseListingFeeRate");
        DefaultListingTime = TimeSpan.FromSeconds(Gameworld.GetStaticDouble("DefaultAuctionHouseListingTime"));
        using (new FMDB())
        {
            Models.AuctionHouse dbitem = new()
            {
                Name = name,
                EconomicZoneId = zone.Id,
                ProfitsBankAccountId = account?.Id,
                AuctionListingFeeFlat = AuctionListingFeeFlat,
                AuctionListingFeeRate = AuctionListingFeeRate,
                AuctionHouseRoomId = room.Id,
                DefaultListingTime = DefaultListingTime.TotalSeconds,
                Definition = SaveDefinition().ToString(),
				LegacyResultsRecordedUtc = DateTime.UtcNow
            };
			_definitionFingerprint = Fingerprint(dbitem.Definition);
            FMDB.Context.AuctionHouses.Add(dbitem);
            FMDB.Context.SaveChanges();
            _id = dbitem.Id;
        }

        Gameworld.HeartbeatManager.FuzzyFiveSecondHeartbeat += AuctionTick;
        Gameworld.HeartbeatManager.FuzzyMinuteHeartbeat += RetryReturnedEstateLots;
    }

    private void Room_RoomProposedForDeletion(IRoom room, ProposalRejectionResponse response)
    {
        response.RejectWithReason($"That room is the auction house location for auction house #{Id:N0} ({Name.ColourName()})");
    }

    private static IFrameworkItem LoadFrameworkItem(IFuturemud gameworld, long id, string type)
    {
        if (id == 0 || string.IsNullOrWhiteSpace(type) || type.EqualTo("none"))
        {
            return null;
        }

        return new FrameworkItemReference(id, type, gameworld).GetItem;
    }

    private AuctionItem LoadAuctionItem(XElement item)
    {
        long assetId = long.Parse(item.Attribute("assetid")?.Value ?? item.Attribute("item")?.Value ?? "0");
        string assetType = item.Attribute("assettype")?.Value ?? "GameItem";
        long sellerId = long.Parse(item.Attribute("sellerid")?.Value ?? item.Attribute("character")?.Value ?? "0");
        string sellerType = item.Attribute("sellertype")?.Value ??
                         (item.Attribute("character") != null ? "Character" : "None");
        long payoutId = long.Parse(item.Attribute("payoutid")?.Value ?? item.Attribute("account")?.Value ?? "0");
        string payoutType = item.Attribute("payouttype")?.Value ??
                         (item.Attribute("account") != null ? "BankAccount" : "None");
        IFrameworkItem asset = assetType.EqualTo("Property")
            ? (IFrameworkItem)Gameworld.Properties.Get(assetId)
            : Gameworld.TryGetItem(assetId, true);
        IFrameworkItem seller = LoadFrameworkItem(Gameworld, sellerId, sellerType);
        IFrameworkItem payoutTarget = LoadFrameworkItem(Gameworld, payoutId, payoutType);
        if (asset == null || seller == null) return null;
        if (asset is GameItem goods)
        {
            if (goods.HadDirectCustodyAtLoad || goods.ContainerIdAtLoad is not null || !goods.SuspendForAuctionEscrow())
                return null;
            goods.FinaliseLoadTimeTasks();
            if (goods.Deleted) return null;
        }

        return new AuctionItem
        {
            Asset = asset,
            Seller = seller,
            PayoutTarget = payoutTarget,
            PropertyShare = decimal.Parse(item.Attribute("share")?.Value ?? "1.0"),
            MinimumPrice = decimal.Parse(item.Attribute("price").Value),
            BuyoutPrice =
                item.Attribute("buyout").Value.Equals("none", StringComparison.InvariantCultureIgnoreCase)
                    ? null
                    : decimal.Parse(item.Attribute("buyout").Value),
            RecoveryContractId = long.TryParse(item.Attribute("recovery")?.Value, out var recoveryId) && recoveryId > 0
                ? recoveryId
                : null,
            CivicExhibitId = long.TryParse(item.Attribute("civicexhibit")?.Value, out var exhibitId) && exhibitId > 0
                ? exhibitId
                : null,
            ListingDateTime = MudDateTime.FromStoredStringOrFallback(item.Attribute("list").Value, Gameworld,
                StoredMudDateTimeFallback.CurrentDateTime, "AuctionItem", Id, Name, "ListingDateTime"),
            FinishingDateTime = MudDateTime.FromStoredStringOrFallback(item.Attribute("finish").Value, Gameworld,
                StoredMudDateTimeFallback.Never, "AuctionItem", Id, Name, "FinishingDateTime")
        };
    }

    private void AddLoadedAuctionItem(AuctionItem auctionItem, IEnumerable<XElement> bids)
    {
        _activeAuctionItems.Add(auctionItem);
        foreach (XElement bid in bids)
        {
            AuctionBids.Add(auctionItem, LoadBid(bid, Gameworld));
        }
    }

    private void AddLoadedUnclaimedAuctionItem(AuctionItem auctionItem, IEnumerable<XElement> bids, AuctionBid? winningBid)
    {
        foreach (XElement bid in bids)
        {
            AuctionBids.Add(auctionItem, LoadBid(bid, Gameworld));
        }

        _unclaimedItems.Add(new UnclaimedAuctionItem
        {
            AuctionItem = auctionItem,
            WinningBid = winningBid
        });
    }

    private void LogSkippedAuctionLoad(XElement item, string listType)
    {
        string assetId = item.Attribute("assetid")?.Value ?? item.Attribute("item")?.Value ?? "0";
        string assetType = item.Attribute("assettype")?.Value ?? "GameItem";
        string sellerId = item.Attribute("sellerid")?.Value ?? item.Attribute("character")?.Value ?? "0";
        string sellerType = item.Attribute("sellertype")?.Value ??
                         (item.Attribute("character") != null ? "Character" : "None");
        ConsoleUtilities.WriteLine(
            $"#1Warning: Skipping {listType} auction entry in auction house #{Id:N0} ({Name}) because {assetType} #{assetId} or {sellerType} #{sellerId} could not be resolved after character loading.#0");
    }

    private static AuctionBid LoadBid(XElement bid, IFuturemud gameworld)
    {
        return new AuctionBid
        {
            BidderId = long.Parse(bid.Attribute("bidder").Value),
            Bid = decimal.Parse(bid.Attribute("bid").Value),
            BidDateTime = MudDateTime.FromStoredStringOrFallback(bid.Attribute("date").Value, gameworld,
                StoredMudDateTimeFallback.CurrentDateTime, "AuctionBid", null, null, "BidDateTime")
        };
    }

    private string DescribeLot(AuctionItem item, IPerceiver voyeur)
    {
        return item.Asset switch
        {
            IGameItem gameItem => gameItem.HowSeen(voyeur,
                flags: PerceiveIgnoreFlags.IgnoreCanSee | PerceiveIgnoreFlags.IgnoreLoadThings),
            IProperty property =>
                $"{item.PropertyShare.ToString("P2", voyeur).ColourValue()} ownership share in {property.Name.ColourName()}",
            _ => item.Asset.Name.ColourName()
        };
    }

    private string DescribeLotPlain(AuctionItem item)
    {
        var label = CourtService.PublicLabel(item);
        var description = item.Asset switch
        {
            IGameItem gameItem => gameItem.HowSeen(gameItem, colour: false,
                flags: PerceiveIgnoreFlags.IgnoreCanSee | PerceiveIgnoreFlags.IgnoreLoadThings),
            IProperty property => $"{item.PropertyShare:P2} ownership share in {property.Name}",
            _ => item.Asset.Name
        };
        return label is null ? description : $"{label}, {description}";
    }

    private static bool CanTransferPropertyShare(AuctionItem item)
    {
        if (item.Asset is not IProperty property || item.PropertyShare <= 0.0M)
        {
            return false;
        }

        var sellerId = CharacterInstanceIdentityComparer.FrameworkItemId(item.Seller);
        IPropertyOwner owner = property.PropertyOwners.FirstOrDefault(x =>
            x.Owner.FrameworkItemEquals(sellerId, item.Seller.FrameworkItemType));
        return owner?.ShareOfOwnership >= item.PropertyShare;
    }

    private static bool TransferPropertyShare(AuctionItem item, ICharacter bidder, decimal price)
    {
        if (item.Asset is not IProperty property)
        {
            return false;
        }

        var sellerId = CharacterInstanceIdentityComparer.FrameworkItemId(item.Seller);
        IPropertyOwner owner = property.PropertyOwners.FirstOrDefault(x =>
            x.Owner.FrameworkItemEquals(sellerId, item.Seller.FrameworkItemType));
        if (owner == null)
        {
            return false;
        }

        decimal transferShare = item.PropertyShare;
        if (transferShare <= 0.0M || owner.ShareOfOwnership < transferShare)
        {
            return false;
        }

        if (transferShare >= 1.0M && owner.ShareOfOwnership >= 1.0M && property.PropertyOwners.Count() == 1)
        {
            property.TransferProperty(bidder, price);
            return true;
        }

		bidder.Gameworld.EconomyAnalytics?.RecordActivity(new EconomicActivityEvent(
			EconomicActivityType.Property, EconomicVolumeClassification.None,
			property.EconomicZone.Currency.Id, price, property.EconomicZone.Id,
			owner.OwnerId, owner.OwnerFrameworkItemType, bidder.Id, bidder.FrameworkItemType,
			property.Id, property.FrameworkItemType,
			$"Auction sale of {transferShare:P0} of {property.Name}; principal recorded by auction settlement"));
        property.LastSaleValue = price;
        property.DivestOwnership(owner, transferShare / owner.ShareOfOwnership, bidder);
        return true;
    }

    private bool TryPaySeller(AuctionItem item, decimal amount)
    {
        if (amount <= 0.0M)
        {
            return true;
        }

        decimal sellerProceeds = SellerProceedsFor(amount);
        if (sellerProceeds <= 0.0M)
        {
            return true;
        }

        var settlementDescription = item.Asset is IProperty property
	        ? $"{DescribeLotPlain(item)} [Property #{property.Id}]"
	        : DescribeLotPlain(item);
        return TryPaySellerTarget(item.PayoutTarget ?? item.Seller, sellerProceeds, settlementDescription);
    }

    private decimal AuctionFeeFor(decimal salePrice)
    {
        if (salePrice <= 0.0M)
        {
            return 0.0M;
        }

        decimal fee = Math.Max(0.0M, AuctionListingFeeFlat) + salePrice * Math.Max(0.0M, AuctionListingFeeRate);
        return Math.Min(salePrice, fee);
    }

    private decimal SellerProceedsFor(decimal salePrice)
    {
        return Math.Max(0.0M, salePrice - AuctionFeeFor(salePrice));
    }

    private decimal CurrentSellerProceeds(AuctionItem item)
    {
        AuctionBid bid = CurrentAuctionBid(item);
        return bid == null ? 0.0M : SellerProceedsFor(bid.Bid);
    }

    private bool TryPaySellerTarget(IFrameworkItem payoutTarget, decimal amount, string assetDescription)
    {
        if (amount <= 0.0M || payoutTarget == null)
        {
            return true;
        }

        if (payoutTarget is IAuctionHouse auctionHouse && auctionHouse.Id == Id)
        {
            return true;
        }

        if (payoutTarget is IEstate estate)
        {
            if (!VirtualCashLedger.Debit(this, EconomicZone.Currency, amount, null, estate, "Estate",
                    $"Auction proceeds held for estate #{estate.Id} from {assetDescription}",
                    ProfitsBankAccount, EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime, out _))
            {
                return false;
            }

            return true;
        }

        if (payoutTarget is IBankAccount account)
        {
            if (account.AccountStatus != BankAccountStatus.Active) return false;
            if (!VirtualCashLedger.Debit(this, EconomicZone.Currency, amount, null, account, "Bank",
                    $"Payment for successful auction of {assetDescription}",
                    ProfitsBankAccount, EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime, out _))
            {
                return false;
            }

            account.DepositFromTransaction(amount, $"Proceeds from a successful auction of {assetDescription} with {Name}");
            LoanService.AdjustReserves(account.Bank, EconomicZone.Currency, amount);
            return true;
        }

        if (payoutTarget is IProperty property)
        {
            if (!VirtualCashLedger.Debit(this, EconomicZone.Currency, amount, null, property, "Property",
                    $"Payment for successful auction of {assetDescription}",
                    ProfitsBankAccount, EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime, out _))
            {
                return false;
            }

            VirtualCashLedger.CreditBankOrVirtual(property, EconomicZone.Currency, amount, null, this, "AuctionProceeds",
                $"Proceeds from a successful auction of {assetDescription} with {Name}", property.HotelBankAccount,
                EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime);
            return true;
        }

        if (payoutTarget is ICharacter character)
        {
            BidderRefundsOwed[CharacterInstanceIdentityComparer.IdentityId(character)] += amount;
            return true;
        }

        IBankAccount payoutAccount = Gameworld.BankAccounts.FirstOrDefault(x =>
            x.AccountStatus == BankAccountStatus.Active &&
            x.Currency == EconomicZone.Currency &&
            x.IsAccountOwner(payoutTarget));
        if (payoutAccount != null)
        {
            if (!VirtualCashLedger.Debit(this, EconomicZone.Currency, amount, null, payoutAccount, "Bank",
                    $"Payment for successful auction of {assetDescription}",
                    ProfitsBankAccount, EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime, out _))
            {
                return false;
            }

            payoutAccount.DepositFromTransaction(amount, $"Proceeds from a successful auction of {assetDescription} with {Name}");
            LoanService.AdjustReserves(payoutAccount.Bank, EconomicZone.Currency, amount);
            return true;
        }

        return false;
    }

    private void QueueSellerPayment(AuctionItem item, decimal amount)
    {
        IFrameworkItem payoutTarget = item.PayoutTarget ?? item.Seller;
        if (payoutTarget == null || amount <= 0.0M)
        {
            return;
        }

        decimal sellerProceeds = SellerProceedsFor(amount);
        if (sellerProceeds <= 0.0M)
        {
            return;
        }

        _sellerPaymentsOwed[
            (CharacterInstanceIdentityComparer.FrameworkItemId(payoutTarget), payoutTarget.FrameworkItemType)] +=
            sellerProceeds;
        Changed = true;
    }

    private void RetrySellerPayments()
    {
        foreach (KeyValuePair<(long Id, string Type), decimal> payment in _sellerPaymentsOwed.Where(x => x.Value > 0.0M).ToList())
        {
            IFrameworkItem target = LoadFrameworkItem(Gameworld, payment.Key.Id, payment.Key.Type);
            if (target == null)
            {
                continue;
            }

            var pending = payment.Key.Type == "BankAccount"
                ? CourtService.PendingPayments(Gameworld, Id, payment.Key.Id) : [];
            if (pending.Length == 0 && target is IEstate)
            {
                var estateOperation = Guid.NewGuid().ToString("N");
                try
                {
                    LoanService.GuardedTransaction(Gameworld, () =>
                    {
                        EnlistLendingRollback();
                        if (!TryPaySellerTarget(target, payment.Value, $"deferred auction proceeds from {Name}")) return false;
                        MarkDeferredPaymentSettled(payment.Key, payment.Value);
                        _sellerPaymentsOwed.Remove(payment.Key);
                        _lastCivilOperation = estateOperation;
                        Changed = true;
                        return true;
                    }, completed => completed && CivilOperationCommitted(estateOperation));
                }
                catch (Exception failure) when (failure is InvalidOperationException || LoanService.IsDatabaseFailure(failure))
                {
                    MudSharp.Server.ExceptionReporter.WriteFallback(null,
                        MudSharp.Server.ExceptionReporter.Format(failure, "Estate auction payment deferred", false));
                }
                continue;
            }
            if (pending.Length == 0)
            {
                if (!TryPaySellerTarget(target, payment.Value, $"deferred auction proceeds from {Name}")) continue;
                MarkDeferredPaymentSettled(payment.Key, payment.Value);
                _sellerPaymentsOwed.Remove(payment.Key);
                Changed = true;
                continue;
            }

            var operation = Guid.NewGuid().ToString("N");
            try
            {
                LoanService.GuardedTransaction(Gameworld, () =>
                {
                    foreach (var receipt in pending) CourtService.RequireCurrent(Gameworld, receipt);
                    EnlistLendingRollback();
                    if (!TryPaySellerTarget(target, payment.Value, $"deferred auction proceeds from {Name}")) return false;
                    MarkDeferredPaymentSettled(payment.Key, payment.Value);
                    _sellerPaymentsOwed.Remove(payment.Key);
                    CourtService.OnPaymentSettled(Gameworld, pending, operation);
                    Changed = true;
                    return true;
                }, _ => pending.All(x => CourtService.Committed(Gameworld, x, operation, "payment")));
            }
            catch (Exception failure) when (failure is InvalidOperationException || LoanService.IsDatabaseFailure(failure))
            {
                MudSharp.Server.ExceptionReporter.WriteFallback(null,
                    MudSharp.Server.ExceptionReporter.Format(failure, "Civic payment retry deferred", false));
            }
        }
    }

    // A durable house receipt resolves an uncertain commit for estate sales and withdrawals.
    private bool CivilOperationCommitted(string operation)
    {
        using var independent = FMDB.BeginIndependentScope(requireWrites: true);
        using var handle = new FMDB();
        using var transaction = Microsoft.EntityFrameworkCore.RelationalDatabaseFacadeExtensions.BeginTransaction(
            FMDB.Context.Database, System.Data.IsolationLevel.Serializable);
        var definition = FMDB.Context.AuctionHouses.Where(x => x.Id == Id).Select(x => x.Definition).Single();
        return XElement.Parse(definition).Attribute("civiloperation")?.Value == operation;
    }

    private void CompleteAuction(AuctionItem item, AuctionBid? winningBid, MudDateTime now)
    {
        if (!CourtService.CanSettle(Gameworld, item))
        {
            CancelItem(item);
            return;
        }
        if (item.CivicExhibitId is { } civicId)
        {
            var exhibit = CourtService.Exhibit(Gameworld, civicId);
            if (exhibit is null) return;
            var operation = Guid.NewGuid().ToString("N");
            try
            {
                LoanService.GuardedTransaction(Gameworld, () =>
                {
                    CourtService.RequireCurrent(Gameworld, exhibit);
                    if (!CourtService.CanSettle(Gameworld, item)) throw new InvalidOperationException("The civic lot is held for review.");
                    EnlistLendingRollback();
                    CompleteAuctionCore(item, winningBid, now, operation);
                    return true;
                }, _ => CourtService.Committed(Gameworld, exhibit, operation, "settlement"));
            }
            catch (Exception failure) when (failure is InvalidOperationException || LoanService.IsDatabaseFailure(failure))
            {
                MudSharp.Server.ExceptionReporter.WriteFallback(null,
                    MudSharp.Server.ExceptionReporter.Format(failure, "Civic auction settlement deferred", false));
            }
            return;
        }
        if (item.Seller is IEstate civilEstate)
        {
            var operation = Guid.NewGuid().ToString("N");
            try
            {
                LoanService.GuardedTransaction(Gameworld, () =>
                {
                    if (!CourtService.CanSettle(Gameworld, item)) throw new InvalidOperationException("The estate lot is held for review.");
                    EnlistLendingRollback();
                    var loanId = item.RecoveryContractId ?? LoanService.EstateLoanId(civilEstate);
                    if (loanId.HasValue) LoanService.RecordSettlement(Gameworld, loanId.Value, "Auction completion");
                    CompleteAuctionCore(item, winningBid, now);
                    _lastCivilOperation = operation;
                    Changed = true;
                    return true;
                }, _ => CivilOperationCommitted(operation));
            }
            catch (Exception failure) when (failure is InvalidOperationException || LoanService.IsDatabaseFailure(failure))
            {
                MudSharp.Server.ExceptionReporter.WriteFallback(null,
                    MudSharp.Server.ExceptionReporter.Format(failure, "Estate auction settlement deferred", false));
            }
            return;
        }
        if (item.RecoveryContractId.HasValue)
        {
            try
            {
                LoanService.InTransaction(Gameworld, () =>
                {
                    var loanId = item.RecoveryContractId ?? (item.Seller is IEstate estate ? LoanService.EstateLoanId(estate) : null);
                    if (loanId.HasValue) LoanService.RecordSettlement(Gameworld, loanId.Value, "Auction completion");
                    EnlistLendingRollback();
                    CompleteAuctionCore(item, winningBid, now);
                    return true;
                });
            }
            catch (Exception failure) when (LoanService.IsDatabaseFailure(failure))
            {
                MudSharp.Server.ExceptionReporter.WriteFallback(null,
                    MudSharp.Server.ExceptionReporter.Format(failure, "Auction settlement deferred after rollback", false));
            }
            return;
        }
        CompleteAuctionCore(item, winningBid, now);
    }

    private void CompleteAuctionCore(AuctionItem item, AuctionBid? winningBid, MudDateTime now, string? civicOperation = null)
    {
        bool propertyShareUnavailable = winningBid != null &&
                                      item.Asset is IProperty &&
                                      !CanTransferPropertyShare(item);
        if (!propertyShareUnavailable && winningBid != null && item.Asset is IProperty estateProperty &&
            item.Seller is IEstate estateSeller && LoanService.HasActivePropertyLien(estateProperty))
        {
            try
            {
                using (LoanService.AuthorizeEstatePropertyAuctionTransfer(estateSeller, item, winningBid.Bidder))
                {
                }
            }
            catch (InvalidOperationException)
            {
                propertyShareUnavailable = true;
            }
        }
        if (propertyShareUnavailable)
        {
            BidderRefundsOwed[winningBid.BidderId] += winningBid.Bid;
            Changed = true;
            AnnounceSettlement(
                $"The auctioneers announce that the auction for {DescribeLotPlain(item)} cannot be completed because the listed ownership share is no longer available, and the winning bid has been refunded.");
            winningBid = null;
        }
        else if (winningBid == null)
        {
            AnnounceSettlement(
                $"The auctioneers announce that the auction for {DescribeLotPlain(item)} has ended without any bids.");
        }
        else
        {
            AnnounceSettlement(
                $"The auctioneers announce that the auction for {DescribeLotPlain(item)} has ended with a winning bid of {EconomicZone.Currency.Describe(winningBid.Bid, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}.");
        }

        _activeAuctionItems.Remove(item);

        bool paid = true;
        decimal sellerProceeds = 0.0M;
        if (winningBid != null)
        {
            sellerProceeds = SellerProceedsFor(winningBid.Bid);
            paid = item.RecoveryContractId is { } recoveryContractId
                ? LoanService.SettleRecoveryAuction(this, item, recoveryContractId, winningBid, sellerProceeds, now)
                : TryPaySeller(item, winningBid.Bid);
            if (!paid)
            {
                if (item.RecoveryContractId.HasValue)
                {
                    BidderRefundsOwed[winningBid.BidderId] += winningBid.Bid;
                    winningBid = null;
                }
                else
                {
                    QueueSellerPayment(item, winningBid.Bid);
                }
            }
			var seller = item.PayoutTarget ?? item.Seller;
			var propertySaleRecordedByTitleTransfer = item.Asset is IProperty property &&
				item.PropertyShare >= 1M && property.PropertyOwners.Count() == 1;
			if (paid && winningBid is not null && !propertySaleRecordedByTitleTransfer) Gameworld.EconomyAnalytics?.RecordActivity(new EconomicActivityEvent(
				EconomicActivityType.Auction, EconomicVolumeClassification.Exchange,
				EconomicZone.Currency.Id, winningBid.Bid, EconomicZone.Id,
				winningBid.BidderId, "Character", CharacterInstanceIdentityComparer.FrameworkItemId(seller),
				seller.FrameworkItemType, item.Asset.Id, item.Asset.FrameworkItemType, DescribeLotPlain(item)));
        }

        if (item.Seller is IEstate sellerEstate)
        {
            sellerEstate.RecordAuctionCompletion(item, winningBid, sellerProceeds);
        }
        if (winningBid is not null && civicOperation is not null)
            CourtService.OnAuctionSold(Gameworld, item, winningBid, sellerProceeds, paid, civicOperation);
        bool civicStored = winningBid is null && item.CivicExhibitId.HasValue &&
            CourtService.OnAuctionWithdrawn(Gameworld, item, "No bids", civicOperation);
        if (winningBid is null && item.CivicExhibitId.HasValue && !civicStored && civicOperation is not null)
            CourtService.OnWithdrawalPending(Gameworld, item, civicOperation);

        bool estateStored = false;
        if (winningBid is null && item.Seller is IEstate unsoldEstate && item.Item is GameItem unsoldNative)
        {
            EnlistEscrowRelease(unsoldNative);
            unsoldNative.ReleaseFromAuctionEscrow();
            estateStored = CivilProtection.StoreForEstate(unsoldEstate, unsoldNative);
            if (!estateStored) unsoldNative.SuspendForAuctionEscrow();
        }

        switch (item.Asset)
        {
            case IProperty when winningBid != null:
                if (item.RecoveryContractId.HasValue)
                {
                    using (LoanService.AuthorizeSecurityTransfer(item.Asset.Id))
                    {
                        TransferPropertyShare(item, winningBid.Bidder, winningBid.Bid);
                    }
                }
                else if (item.Seller is IEstate estate && LoanService.HasActivePropertyLien((IProperty)item.Asset))
                {
                    using (LoanService.AuthorizeEstatePropertyAuctionTransfer(estate, item, winningBid.Bidder))
                    {
                        TransferPropertyShare(item, winningBid.Bidder, winningBid.Bid);
                    }
                }
                else
                {
                    TransferPropertyShare(item, winningBid.Bidder, winningBid.Bid);
                }
                break;
            case IGameItem when winningBid != null:
                _unclaimedItems.Add(new UnclaimedAuctionItem
                {
                    AuctionItem = item,
                    WinningBid = winningBid
                });
                break;
            case IGameItem when winningBid == null:
                if (!item.RecoveryContractId.HasValue && !estateStored && !civicStored)
                {
                    _unclaimedItems.Add(new UnclaimedAuctionItem
                    {
                        AuctionItem = item,
                        WinningBid = null
                    });
                }
                break;
        }

        _auctionResults.Add(new AuctionResult
        {
            AssetId = item.Asset.Id,
            AssetType = item.Asset.FrameworkItemType,
            AssetDescription = DescribeLotPlain(item),
            Sold = winningBid != null,
            SalePrice = winningBid?.Bid ?? 0.0M,
            ResultDateTime = now,
            SellerId = CharacterInstanceIdentityComparer.FrameworkItemId(item.Seller),
            SellerType = item.Seller.FrameworkItemType,
            PayoutTargetId = item.PayoutTarget is null
                ? null
                : CharacterInstanceIdentityComparer.FrameworkItemId(item.PayoutTarget),
            PayoutTargetType = item.PayoutTarget?.FrameworkItemType,
            SoldToId = winningBid?.BidderId ?? 0L,
			QueuedProceeds = !paid && winningBid != null && sellerProceeds > 0M ? sellerProceeds : null,
            PaidOutAtTime = paid
        });
        Changed = true;
    }

    private void RetryReturnedEstateLots()
    {
        // Only unsold probate goods awaiting a store are eligible for this retry.
        foreach (var returned in _unclaimedItems.Where(x =>
                     x.WinningBid is null && x.AuctionItem.CivicExhibitId is null &&
                     x.AuctionItem.Seller is IEstate && x.AuctionItem.Item is GameItem).ToArray())
        {
            var lot = returned.AuctionItem;
            var estate = (IEstate)lot.Seller;
            var item = (GameItem)lot.Item!;
            if (CivilProtection.IsRevivalHold(estate) || CivilProtection.IsCourtHeld(item) ||
                estate.EconomicZone.MorgueStorageRoom is null || MortuaryService.Office(estate.EconomicZone) is null)
                continue;

            var operation = Guid.NewGuid().ToString("N");
            try
            {
                LoanService.GuardedTransaction(Gameworld, () =>
                {
                    if (!_unclaimedItems.Contains(returned)) return false;
                    EnlistLendingRollback();
                    EnlistEscrowRelease(item);
                    item.ReleaseFromAuctionEscrow();
                    if (!CivilProtection.StoreForEstate(estate, item))
                        throw new InvalidOperationException("The returned estate lot cannot reach its store.");
                    ClaimItem(lot);
                    if (_unclaimedItems.Contains(returned))
                        throw new InvalidOperationException("The returned estate lot could not be removed from the house.");
                    _lastCivilOperation = operation;
                    Changed = true;
                    return true;
                }, completed => completed && CivilOperationCommitted(operation));
            }
            catch (Exception failure) when (failure is InvalidOperationException || LoanService.IsDatabaseFailure(failure))
            {
                MudSharp.Server.ExceptionReporter.WriteFallback(null,
                    MudSharp.Server.ExceptionReporter.Format(failure, "Returned estate lot storage deferred", false));
            }
        }
    }

    private void AuctionTick()
    {
        RetrySellerPayments();
        MudDateTime now = EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime;
        List<AuctionItem> finished = ActiveAuctionItems.Where(x => x.FinishingDateTime <= now).ToList();
        foreach (AuctionItem item in finished)
        {
            CompleteAuction(item, CurrentAuctionBid(item), now);
        }
    }

    public AuctionHouse(Models.AuctionHouse dbitem, IFuturemud gameworld)
    {
        Gameworld = gameworld;
        Gameworld.HeartbeatManager.FuzzyFiveSecondHeartbeat += AuctionTick;
        Gameworld.HeartbeatManager.FuzzyMinuteHeartbeat += RetryReturnedEstateLots;
        EconomicZone = Gameworld.EconomicZones.Get(dbitem.EconomicZoneId);
        _id = dbitem.Id;
        _name = dbitem.Name;
        AuctionHouseRoom = Gameworld.Rooms.Get(dbitem.AuctionHouseRoomId);
        AuctionHouseRoom.RoomProposedForDeletion += Room_RoomProposedForDeletion;
        ProfitsBankAccount = Gameworld.BankAccounts.Get(dbitem.ProfitsBankAccountId ?? 0L);
        AuctionListingFeeFlat = dbitem.AuctionListingFeeFlat;
        AuctionListingFeeRate = dbitem.AuctionListingFeeRate;
        DefaultListingTime = TimeSpan.FromSeconds(dbitem.DefaultListingTime);

		_definitionFingerprint = Fingerprint(dbitem.Definition);
		foreach (var evidence in dbitem.EstateEvidence)
			_estateEvidence[EvidenceKey(evidence.EstateId, evidence.AssetId, evidence.AssetType)] = evidence.HadUnsold;
        XElement definition = XElement.Parse(dbitem.Definition);
        _lastCivilOperation = definition.Attribute("civiloperation")?.Value;
        foreach (XElement result in definition.Elements("Result"))
        {
            _auctionResults.Add(new AuctionResult
            {
				RecordedUtc = RecordedAt(result, dbitem.LegacyResultsRecordedUtc),
                AssetId = long.Parse(result.Attribute("assetid")?.Value ?? result.Attribute("itemid")?.Value ?? "0"),
                AssetType = result.Attribute("assettype")?.Value ?? "GameItem",
                Sold = bool.Parse(result.Attribute("sold").Value),
                SoldToId = long.Parse(result.Attribute("soldto").Value),
                ResultDateTime = MudDateTime.FromStoredStringOrFallback(result.Element("Date").Value, Gameworld,
                    StoredMudDateTimeFallback.CurrentDateTime, "AuctionResult", Id, Name, "ResultDateTime"),
                SalePrice = decimal.Parse(result.Attribute("price").Value),
                AssetDescription = result.Element("Description").Value,
                SellerId = long.Parse(result.Attribute("sellerid")?.Value ?? result.Attribute("character")?.Value ?? "0"),
                SellerType = result.Attribute("sellertype")?.Value ??
                             (result.Attribute("character") != null ? "Character" : "None"),
                PayoutTargetId = long.Parse(result.Attribute("payoutid")?.Value ?? "0") switch
                {
                    0L => null,
                    var value => value
                },
                PayoutTargetType = result.Attribute("payouttype")?.Value,
				QueuedProceeds = (decimal?)result.Attribute("queuedproceeds"),
				DeferredPaymentSettled = (bool?)result.Attribute("paidlater") == true,
                PaidOutAtTime = bool.Parse(result.Attribute("paid").Value)
            });
        }

        foreach (XElement item in definition.Elements("ActiveItem"))
        {
            _pendingAuctionItemLoads.Add(new PendingAuctionItemLoad(new XElement(item), false, null));
        }

        foreach (XElement unclaimed in definition.Elements("Unclaimed"))
        {
            XElement item = unclaimed.Element("ActiveItem");
            if (item == null)
            {
                continue;
            }

            _pendingAuctionItemLoads.Add(new PendingAuctionItemLoad(
                new XElement(item),
                true,
                unclaimed.Element("NoBids") == null && unclaimed.Element("Bid") is XElement bid
                    ? LoadBid(bid, Gameworld)
                    : null));
        }

        foreach (XElement refund in definition.Elements("Refund"))
        {
            BidderRefundsOwed[long.Parse(refund.Attribute("character").Value)] =
                decimal.Parse(refund.Attribute("amount").Value);
        }

        foreach (XElement payment in definition.Elements("SellerPayment"))
        {
            _sellerPaymentsOwed[(
                long.Parse(payment.Attribute("targetid").Value),
                payment.Attribute("targettype").Value
            )] = decimal.Parse(payment.Attribute("amount").Value);
        }

        Gameworld.RegisterPostCharacterLoadFinalisable(this);
    }

    public void FinaliseLoading()
    {
        if (!_pendingAuctionItemLoads.Any())
        {
            return;
        }

        foreach (PendingAuctionItemLoad pending in _pendingAuctionItemLoads.ToArray())
        {
            AuctionItem auctionItem = LoadAuctionItem(pending.Item);
            if (auctionItem == null)
            {
                LogSkippedAuctionLoad(pending.Item, pending.IsUnclaimed ? "unclaimed" : "active");
                continue;
            }

            _pendingAuctionItemLoads.Remove(pending);
            if (pending.IsUnclaimed)
            {
                AddLoadedUnclaimedAuctionItem(auctionItem, pending.Item.Elements("Bid"), pending.WinningBid);
                continue;
            }

            AddLoadedAuctionItem(auctionItem, pending.Item.Elements("Bid"));
        }

    }

    #region Overrides of FrameworkItem

    public override string FrameworkItemType => "AuctionHouse";

    #endregion

    #region Overrides of SaveableItem

    public override void Save()
    {
        Models.AuctionHouse dbitem = FMDB.Context.AuctionHouses.Find(Id);
        dbitem.Name = Name;
        dbitem.EconomicZoneId = EconomicZone.Id;
        dbitem.AuctionHouseRoomId = AuctionHouseRoom.Id;
        dbitem.AuctionListingFeeFlat = AuctionListingFeeFlat;
        dbitem.AuctionListingFeeRate = AuctionListingFeeRate;
        dbitem.ProfitsBankAccountId = ProfitsBankAccount?.Id;
        dbitem.DefaultListingTime = DefaultListingTime.TotalSeconds;
        dbitem.Definition = SaveDefinition().ToString();
		_definitionFingerprint = Fingerprint(dbitem.Definition);
        Changed = false;
    }

    #endregion

    [CanBeNull]
    private AuctionBid CurrentAuctionBid(AuctionItem item)
    {
        return AuctionBids[item].FirstMax(x => x.Bid);
    }

    public decimal CurrentBid(AuctionItem item)
    {
        return AuctionBids[item].Select(x => x.Bid).DefaultIfEmpty(0.0M).Max();
    }

    #region Implementation of IAuctionHouse

    public IEconomicZone EconomicZone { get; set; }
    public IRoom AuctionHouseRoom { get; set; }
    public IBankAccount ProfitsBankAccount { get; set; }
    public decimal CashBalance => VirtualCashLedger.Balance(this, EconomicZone.Currency);
    public decimal AvailableFunds => VirtualCashLedger.AvailableFunds(this, EconomicZone.Currency, ProfitsBankAccount);
    public decimal AuctionListingFeeFlat { get; set; }
    public decimal AuctionListingFeeRate { get; set; }
    public TimeSpan DefaultListingTime { get; set; }

    private string? _lastCivilOperation;
    private readonly List<AuctionResult> _auctionResults = new();
    public IEnumerable<AuctionResult> AuctionResults => _auctionResults;

    private readonly List<UnclaimedAuctionItem> _unclaimedItems = new();
    public IEnumerable<UnclaimedAuctionItem> UnclaimedItems => _unclaimedItems;

    private readonly List<AuctionItem> _activeAuctionItems = new();
    public IEnumerable<AuctionItem> ActiveAuctionItems => _activeAuctionItems;
    private readonly List<PendingAuctionItemLoad> _pendingAuctionItemLoads = new();

    public CollectionDictionary<AuctionItem, AuctionBid> AuctionBids { get; } = new(ReferenceEqualityComparer.Instance);
    public DecimalCounter<long> BidderRefundsOwed { get; } = new();
    private readonly DecimalCounter<(long Id, string Type)> _sellerPaymentsOwed = new();

    public bool OwesSeller(IFrameworkItem seller) => _sellerPaymentsOwed.AsReadOnlyDictionary().TryGetValue(
        (CharacterInstanceIdentityComparer.FrameworkItemId(seller), seller.FrameworkItemType), out var amount) && amount > 0M;

    private void AnnounceSettlement(string message) => LoanService.AfterCommit(() => AuctionHouseRoom.Handle(message));

    private void EnlistLendingRollback()
    {
        if (!LoanService.GuardingSettlement) return;
        var civilOperation = _lastCivilOperation;
        var active = _activeAuctionItems.ToArray();
        var results = _auctionResults.ToArray();
        var unclaimed = _unclaimedItems.ToArray();
        var refunds = BidderRefundsOwed.ToArray();
        var owed = _sellerPaymentsOwed.ToArray();
        var bids = AuctionBids.Keys.ToDictionary(x => x, x => AuctionBids[x].ToArray(), ReferenceEqualityComparer.Instance);
        LoanService.OnRollback(() =>
        {
            _lastCivilOperation = civilOperation;
            _activeAuctionItems.Clear(); _activeAuctionItems.AddRange(active);
            _auctionResults.Clear(); _auctionResults.AddRange(results);
            _unclaimedItems.Clear(); _unclaimedItems.AddRange(unclaimed);
            BidderRefundsOwed.Clear();
            foreach (var entry in refunds) BidderRefundsOwed[entry.Key] = entry.Value;
            _sellerPaymentsOwed.Clear();
            foreach (var entry in owed) _sellerPaymentsOwed[entry.Key] = entry.Value;
            AuctionBids.Clear();
            foreach (var entry in bids) foreach (var bid in entry.Value) AuctionBids.Add((AuctionItem)entry.Key, bid);
            Changed = true;
        });
    }

    public void AddAuctionItem(AuctionItem item)
    {
        EnlistLendingRollback();
		if (item.Item is { } goods)
		{
			SpellOwnedItemValuePolicy.RequireOrdinaryValue(goods, "auction listing");
			if (!item.CivicExhibitId.HasValue && CourtService.IsHeld(Gameworld, goods))
				throw new InvalidOperationException("An item in court custody cannot be listed.");
		}
        if (item.Item is GameItem native && (native.Deleted || _activeAuctionItems.Any(x => x.Item?.Id == native.Id) ||
            _unclaimedItems.Any(x => x.AuctionItem.Item?.Id == native.Id) || !native.SuspendForAuctionEscrow()))
            throw new InvalidOperationException($"Item {native.Id} could not enter auction escrow.");
        _activeAuctionItems.Add(item);
        Changed = true;
    }

    public void AddBid(AuctionItem item, AuctionBid bid, string sourceKind = "Cash")
    {
        if (!CourtService.CanBid(Gameworld, item, bid.BidderId) ||
            item.CivicExhibitId.HasValue && bid.Bid < item.MinimumPrice)
            throw new InvalidOperationException("This lot cannot accept that bid.");
        AuctionBid highestExistingBid = AuctionBids[item].FirstMax(x => x.Bid);
        if (highestExistingBid != null)
        {
            BidderRefundsOwed[highestExistingBid.BidderId] += highestExistingBid.Bid;
        }

        AuctionBids.Add(item, bid);
        var bidder = Gameworld.TryGetCharacter(bid.BidderId, true);
        VirtualCashLedger.Credit(this, EconomicZone.Currency, bid.Bid, bidder, bidder, sourceKind,
            $"Auction bid by {bidder?.Name ?? $"character #{bid.BidderId:N0}"} at {Name}",
            EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime, item.Asset, DescribeLotPlain(item));
        Changed = true;
    }

    public void BuyoutItem(AuctionItem item, AuctionBid bid, string sourceKind = "Cash")
    {
        if (item.CivicExhibitId.HasValue) throw new InvalidOperationException("A civic lot has no buyout.");
        AddBid(item, bid, sourceKind);
        CompleteAuction(item, bid, EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime);
    }

    public void ClaimItem(AuctionItem item)
    {
        if (item.Seller is IEstate estate && CivilProtection.IsRevivalHold(estate)) return;
        EnlistLendingRollback();
        if (_unclaimedItems.RemoveAll(x => x.AuctionItem == item) > 0 && item.Item is GameItem native)
            native.ReleaseFromAuctionEscrow();
        Changed = true;
    }

    public bool SettleAuctionItem(AuctionItem item, out string reason)
    {
        if (!_activeAuctionItems.Contains(item))
        {
            reason = "That auction lot is not active at this auction house.";
            return false;
        }

        var now = EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime;
        if (item.FinishingDateTime > now)
        {
            reason = "That auction lot has not reached its finishing time.";
            return false;
        }

        CompleteAuction(item, CurrentAuctionBid(item), now);
        if (_activeAuctionItems.Contains(item))
        {
            reason = "The auction remains active because settlement was deferred. Review its custody and retry.";
            return false;
        }
        reason = string.Empty;
        return true;
    }

    public IReadOnlyCollection<AuctionItem> SettleFinishedAuctions()
    {
        var now = EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime;
        var finished = ActiveAuctionItems.Where(x => x.FinishingDateTime <= now).ToList();
        foreach (var item in finished)
        {
            CompleteAuction(item, CurrentAuctionBid(item), now);
        }

        return finished.Where(x => !_activeAuctionItems.Contains(x)).ToArray();
    }

    public bool ClaimRefund(ICharacter actor)
    {
        var actorIdentityId = CharacterInstanceIdentityComparer.IdentityId(actor);
        decimal owed = BidderRefundsOwed[actorIdentityId];
        if (!VirtualCashLedger.Debit(this, EconomicZone.Currency, owed, actor, actor, "Refund",
                "Refund for failed bid", ProfitsBankAccount, EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime,
                out _))
        {
            return false;
        }

        BidderRefundsOwed[actorIdentityId] = 0.0M;
		Gameworld.EconomyAnalytics?.RecordActivity(new EconomicActivityEvent(
			EconomicActivityType.Refund,
			EconomicVolumeClassification.GeneralTransfer | EconomicVolumeClassification.Refund,
			EconomicZone.Currency.Id, owed, EconomicZone.Id, Id, FrameworkItemType, actorIdentityId,
			"Character", Id, FrameworkItemType, "Refund for failed auction bid"));
        Changed = true;
        return true;
    }

    public void CancelItem(AuctionItem item)
    {
        if (item.CivicExhibitId is not { } id)
        {
            if (item.Seller is not IEstate) { CancelItemCore(item, null); return; }
            var estateOperation = Guid.NewGuid().ToString("N");
            void CancelEstate()
            {
                if (!_activeAuctionItems.Contains(item)) return;
                CancelItemCore(item, null);
                _lastCivilOperation = estateOperation;
                Changed = true;
            }
            if (LoanService.GuardingSettlement) { CancelEstate(); return; }
            try
            {
                LoanService.GuardedTransaction(Gameworld, () => { CancelEstate(); return true; },
                    _ => CivilOperationCommitted(estateOperation));
            }
            catch (Exception failure) when (failure is InvalidOperationException || LoanService.IsDatabaseFailure(failure))
            {
                MudSharp.Server.ExceptionReporter.WriteFallback(null,
                    MudSharp.Server.ExceptionReporter.Format(failure, "Estate auction withdrawal deferred", false));
            }
            return;
        }
        var exhibit = CourtService.Exhibit(Gameworld, id);
        if (exhibit is null || LoanService.GuardingSettlement) return;
        var operation = Guid.NewGuid().ToString("N");
        try
        {
            LoanService.GuardedTransaction(Gameworld, () =>
            {
                CourtService.RequireCurrent(Gameworld, exhibit);
                if (!_activeAuctionItems.Contains(item)) return false;
                CancelItemCore(item, operation);
                return true;
            }, _ => CourtService.Committed(Gameworld, exhibit, operation, "settlement"));
        }
        catch (Exception failure) when (failure is InvalidOperationException || LoanService.IsDatabaseFailure(failure))
        {
            MudSharp.Server.ExceptionReporter.WriteFallback(null,
                MudSharp.Server.ExceptionReporter.Format(failure, "Civic auction withdrawal deferred", false));
        }
    }

    internal void CancelCivicForCourt(AuctionItem item, string operation)
    {
        if (!LoanService.GuardingSettlement || !item.CivicExhibitId.HasValue || !_activeAuctionItems.Contains(item))
        {
            throw new InvalidOperationException("A current civic listing and guarded settlement are required.");
        }

        CancelItemCore(item, operation);
    }

    private static void EnlistEscrowRelease(GameItem item)
    {
        if (!LoanService.GuardingSettlement) return;
        LoanService.OnRollback(() => item.SuspendForAuctionEscrow());
        item.EnlistLendingCustody();
    }

    private void CancelItemCore(AuctionItem item, string? civicOperation)
    {
        EnlistLendingRollback();
        if (!_activeAuctionItems.Remove(item)) return;
        if (item.CivicExhibitId.HasValue)
        {
            if (!CourtService.OnAuctionWithdrawn(Gameworld, item, "Listing cancelled", civicOperation))
            {
                if (item.Item is GameItem civicItem && !civicItem.SuspendForAuctionEscrow())
                    throw new InvalidOperationException("The civic item could not be retained.");
                _unclaimedItems.Add(new UnclaimedAuctionItem { AuctionItem = item, WinningBid = null });
                if (civicOperation is not null) CourtService.OnWithdrawalPending(Gameworld, item, civicOperation);
            }
        }
        else if (item.Seller is IEstate estate)
        {
            estate.RecordAuctionCompletion(item, null!, 0M);
            if (item.Item is GameItem estateItem)
            {
                EnlistEscrowRelease(estateItem);
                estateItem.ReleaseFromAuctionEscrow();
                if (!CivilProtection.StoreForEstate(estate, estateItem))
                {
                    if (!estateItem.SuspendForAuctionEscrow())
                        throw new InvalidOperationException("The estate item could not be retained.");
                    _unclaimedItems.Add(new UnclaimedAuctionItem { AuctionItem = item, WinningBid = null });
                }
            }
        }
        else if (item.Item is GameItem native) native.ReleaseFromAuctionEscrow();
        Changed = true;
        AuctionBid highestExistingBid = AuctionBids[item].FirstMax(x => x.Bid);
        if (highestExistingBid != null)
        {
            BidderRefundsOwed[highestExistingBid.BidderId] += highestExistingBid.Bid;
        }

        AuctionBids.Remove(item);
    }

    #endregion

    #region Implementation of IEditableItem

    public bool BuildingCommand(ICharacter actor, StringStack command)
    {
        if (!actor.IsAdministrator())
        {
            actor.OutputHandler.Send("Only administrators can edit auction houses.");
            return false;
        }

        switch (command.PopForSwitch())
        {
            case "name":
                return BuildingCommandName(actor, command);
            case "zone":
            case "economiczone":
            case "ez":
                return BuildingCommandEconomicZone(actor, command);
            case "fee":
                return BuildingCommandFee(actor, command);
            case "rate":
                return BuildingCommandRate(actor, command);
            case "bank":
                return BuildingCommandBank(actor, command);
            case "deposit":
                return BuildingCommandDeposit(actor, command);
            case "withdraw":
                return BuildingCommandWithdraw(actor, command);
            case "ledger":
                return BuildingCommandLedger(actor, command);
            case "time":
                return BuildingCommandTime(actor, command);
            case "location":
                return BuildingCommandLocation(actor, command);
        }

        actor.OutputHandler.Send(@"You can use the following options for this command:

  #3auction set name <name>#0 - renames the auction house
  #3auction set economiczone <which>#0 - changes the economic zone
  #3auction set fee <amount>#0 - sets the flat fee for listing an item
  #3auction set rate <%>#0 - sets the percentage fee for listing an item
  #3auction set bank <bank code>:<accn>|none#0 - changes the bank account for revenues
  #3auction set deposit <amount>#0 - deposits held cash into the auction house virtual balance
  #3auction set withdraw <amount>#0 - withdraws from virtual cash and bank fallback
  #3auction set ledger [count]#0 - reviews the auction house cash ledger
  #3auction set time <time period>#0 - sets the amount of time auctions run for
  #3auction set location#0 - changes the location of the auction house to the current room".SubstituteANSIColour());
        return false;
    }

    private bool BuildingCommandDeposit(ICharacter actor, StringStack command)
    {
        if (command.IsFinished || !EconomicZone.Currency.TryGetBaseCurrency(command.SafeRemainingArgument, out var amount) || amount <= 0.0M)
        {
            actor.OutputHandler.Send($"How much {EconomicZone.Currency.Name.ColourName()} do you want to deposit?");
            return false;
        }

        var payment = new OtherCashPayment(EconomicZone.Currency, actor);
        if (payment.AccessibleMoneyForPayment() < amount)
        {
            actor.OutputHandler.Send(
                $"You are only holding {EconomicZone.Currency.Describe(payment.AccessibleMoneyForPayment(), CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}.");
            return false;
        }

        if (!payment.TryTakePayment(amount)) return false;
        VirtualCashLedger.Credit(this, EconomicZone.Currency, amount, actor, actor, "Cash", "Auction house cash deposit",
            EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime);
        actor.OutputHandler.Send(
            $"You deposit {EconomicZone.Currency.Describe(amount, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()} into {Name.ColourName()}.");
        return true;
    }

    private bool BuildingCommandWithdraw(ICharacter actor, StringStack command)
    {
        if (command.IsFinished || !EconomicZone.Currency.TryGetBaseCurrency(command.SafeRemainingArgument, out var amount) || amount <= 0.0M)
        {
            actor.OutputHandler.Send($"How much {EconomicZone.Currency.Name.ColourName()} do you want to withdraw?");
            return false;
        }

        if (!CashPayment.TryPrepareCoins(EconomicZone.Currency, amount, actor, out var payoutCoins)) return false;
        if (!VirtualCashLedger.Debit(this, EconomicZone.Currency, amount, actor, actor, "CashWithdrawal",
                "Auction house cash withdrawal", ProfitsBankAccount,
                EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime, out var error))
        {
            actor.OutputHandler.Send(error);
            return false;
        }

        var cash = CurrencyGameItemComponentProto.CreateNewCurrencyPile(EconomicZone.Currency,
            payoutCoins);
        if (actor.Body.CanGet(cash, 0))
        {
            actor.Body.Get(cash, silent: true);
        }
        else
        {
            cash.RoomLayer = actor.RoomLayer;
            cash.InsertAtSource(actor, true);
            actor.OutputHandler.Send("You couldn't hold the money, so it is on the ground.");
        }

        actor.OutputHandler.Send(
            $"You withdraw {EconomicZone.Currency.Describe(amount, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()} from {Name.ColourName()}.");
        return true;
    }

    private bool BuildingCommandLedger(ICharacter actor, StringStack command)
    {
        var count = 25;
        if (!command.IsFinished && (!int.TryParse(command.SafeRemainingArgument, out count) || count <= 0))
        {
            actor.OutputHandler.Send("How many ledger entries do you want to review?");
            return false;
        }

        var entries = VirtualCashLedger.LedgerEntries(this, count);
		var summaries = VirtualCashLedger.StatementSummary(this, actor);
		if (!entries.Any() && string.IsNullOrEmpty(summaries))
        {
            actor.OutputHandler.Send($"{Name.ColourName()} does not have any cash ledger entries.");
            return false;
        }

		var detailTable = entries.Any() ? StringUtilities.GetTextTable(
            entries.Select(x => new List<string>
            {
                x.RealDateTime.ToString("g", actor),
                x.ActorName ?? string.Empty,
                EconomicZone.Currency.Describe(x.Amount, CurrencyDescriptionPatternType.ShortDecimal),
                EconomicZone.Currency.Describe(x.BalanceAfter, CurrencyDescriptionPatternType.ShortDecimal),
                $"{x.SourceKind}->{x.DestinationKind}",
                x.Reason
            }),
            new List<string> { "When", "Actor", "Amount", "Balance", "Route", "Reason" },
            actor.LineFormatLength,
            colour: Telnet.Green,
			unicodeTable: actor.Account.UseUnicode) : string.Empty;
		actor.OutputHandler.Send(string.Join("\n\n", new[] { detailTable, summaries }.Where(x => !string.IsNullOrEmpty(x))));
        return false;
    }

    private bool BuildingCommandTime(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "How long should auction listings with this auction house last for (in game time)?");
            return false;
        }

        if (!TimeSpan.TryParse(command.SafeRemainingArgument, actor, out TimeSpan time))
        {
            actor.OutputHandler.Send(
                "That is not a valid amount of time. Generally speaking the format is days:hours:minutes:seconds and it matches the way your account's cultureinfo handles timespans.");
            return false;
        }

        if (time <= TimeSpan.Zero)
        {
            actor.OutputHandler.Send($"You cannot have auctions last for no time.");
            return false;
        }

        DefaultListingTime = time;
        Changed = true;
        actor.OutputHandler.Send(
            $"This auction house will now list items for {time.Describe(actor).ColourValue()} of in-game time.");
        return true;
    }

    private bool BuildingCommandBank(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "You must specify a bank account into which any revenue will be transferred, or NONE to clear it.");
            return false;
        }

        if (command.SafeRemainingArgument.EqualToAny("none", "clear", "remove"))
        {
            ProfitsBankAccount = null;
            Changed = true;
            actor.OutputHandler.Send("This auction house no longer has a linked bank account. It will use its virtual cash balance for settlement.");
            return true;
        }

        string bankString = command.SafeRemainingArgument;
        (IBankAccount bankAccount, string error) = Bank.FindBankAccount(bankString, null, actor);
        if (bankAccount is null)
        {
            actor.OutputHandler.Send(error);
            return false;
        }

        if (bankAccount.Currency != EconomicZone.Currency)
        {
            actor.OutputHandler.Send(
                $"That account uses {bankAccount.Currency.Name.ColourName()}, but this auction house uses {EconomicZone.Currency.Name.ColourName()}.");
            return false;
        }

        ProfitsBankAccount = bankAccount;
        Changed = true;
        actor.OutputHandler.Send(
            $"This auction house will now use bank account {bankAccount.Bank.Code.ColourValue()}:{bankAccount.AccountNumber.ToString("F0", actor).ColourValue()} for all revenue.");
        return true;
    }

    private bool BuildingCommandRate(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "What percentage rate of the auction sale price should this auction house charge as a fee?");
            return false;
        }

        if (!command.SafeRemainingArgument.TryParsePercentageDecimal(actor.Account.Culture, out decimal value))
        {
            actor.OutputHandler.Send("That is not a valid percentage.");
            return false;
        }

        if (value < 0.0M || value > 1.0M)
        {
            actor.OutputHandler.Send(
                $"Fees cannot be less than {0.0.ToString("P0", actor).ColourValue()} or greater than {1.0.ToString("P0", actor).ColourValue()}.");
            return false;
        }

        AuctionListingFeeRate = value;
        actor.OutputHandler.Send(
            $"A fee of {value.ToString("P3", actor).ColourValue()} of the auction sale price will now be charged.");
        Changed = true;
        return true;
    }

    private bool BuildingCommandFee(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                $"You must enter a valid amount of {EconomicZone.Currency.Name.ColourName()} for the listing fee.");
            return false;
        }

        if (!EconomicZone.Currency.TryGetBaseCurrency(command.SafeRemainingArgument, out decimal fee))
        {
            actor.OutputHandler.Send(
                $"The text {command.SafeRemainingArgument.ColourCommand()} is not a valid amount of {EconomicZone.Currency.Name.ColourName()}.");
            return false;
        }

        if (fee < 0.0M)
        {
            actor.OutputHandler.Send("The listing fee cannot be negative.");
            return false;
        }

        AuctionListingFeeFlat = fee;
        Changed = true;
        actor.OutputHandler.Send(
            $"The listing fee for this auction house is now {EconomicZone.Currency.Describe(fee, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}.");
        return true;
    }

    private bool BuildingCommandEconomicZone(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which economic zone do you want to move this auction house to?");
            return false;
        }

        IEconomicZone zone = actor.Gameworld.EconomicZones.GetByIdOrName(command.SafeRemainingArgument);
        if (zone == null)
        {
            actor.OutputHandler.Send("There is no such economic zone.");
            return false;
        }

        if (EconomicZone.Currency != zone.Currency)
        {
            actor.OutputHandler.Send(
                "You cannot currently change auction houses into economic zones that have different currencies.");
            return false;
        }

        EconomicZone = zone;
        Changed = true;
        actor.OutputHandler.Send(
            $"This auction house now belongs to the {EconomicZone.Name.ColourName()} economic zone.");
        return true;
    }

    private bool BuildingCommandName(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What new name do you want to give to this auction house?");
            return false;
        }

        string name = command.SafeRemainingArgument.TitleCase();
        if (Gameworld.AuctionHouses.Any(x => x.Name.EqualTo(name)))
        {
            actor.OutputHandler.Send(
                $"There is already an auction house by the name {name.ColourName()}. Names must be unique.");
            return false;
        }

        actor.OutputHandler.Send($"You rename the auction house from {Name.ColourName()} to {name.ColourName()}.");
        _name = name;
        Changed = true;
        return true;
    }

    private bool BuildingCommandLocation(ICharacter actor, StringStack command)
    {
        if (Gameworld.AuctionHouses.Any(x => x.AuctionHouseRoom == actor.Location))
        {
            actor.OutputHandler.Send(
                "There is already an auction house in this location. Only one auction house may be in a room at any time.");
            return false;
        }

        AuctionHouseRoom.RoomProposedForDeletion -= Room_RoomProposedForDeletion;
        AuctionHouseRoom = actor.Location;
        AuctionHouseRoom.RoomProposedForDeletion -= Room_RoomProposedForDeletion;
        AuctionHouseRoom.RoomProposedForDeletion += Room_RoomProposedForDeletion;
        Changed = true;
        actor.OutputHandler.Send("This auction house is now based in your current location.");
        return true;
    }

    public string Show(ICharacter actor)
    {
        StringBuilder sb = new();
        sb.AppendLine($"Auction House {Name.ColourName()} (#{Id.ToString("N0", actor)})");
        sb.AppendLine($"Economic Zone: {EconomicZone.Name.ColourValue()}");
        sb.AppendLine(
            $"Location: {AuctionHouseRoom.HowSeen(actor, flags: PerceiveIgnoreFlags.IgnoreCanSee)} (#{AuctionHouseRoom.Id.ToString("N0", actor)})");
        sb.AppendLine(
            $"Bank Account: {(ProfitsBankAccount is null ? "None".ColourError() : $"{ProfitsBankAccount.AccountNumber.ToString("F0", actor).ColourValue()} with {ProfitsBankAccount.Bank.Code.ColourName()}")}");
        sb.AppendLine(
            $"Listing Fee: {EconomicZone.Currency.Describe(AuctionListingFeeFlat, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()} + {AuctionListingFeeRate.ToString("P3", actor).ColourValue()}");
        sb.AppendLine($"Listing Time: {DefaultListingTime.Describe(actor).ColourValue()}");
        sb.AppendLine();
        sb.AppendLine($"Current Listings: {ActiveAuctionItems.Count().ToString("N0", actor).ColourValue()}");
        sb.AppendLine(
            $"Virtual Cash Balance: {EconomicZone.Currency.Describe(CashBalance, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}");
        sb.AppendLine(
            $"Bank Account Balance: {(ProfitsBankAccount is null ? "None".ColourError() : EconomicZone.Currency.Describe(ProfitsBankAccount.CurrentBalance, CurrencyDescriptionPatternType.ShortDecimal).ColourValue())}");
        sb.AppendLine(
            $"Available Settlement Funds: {EconomicZone.Currency.Describe(AvailableFunds, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}");
        sb.AppendLine(
            $"Refunds Owed: {EconomicZone.Currency.Describe(BidderRefundsOwed.Sum(x => x.Value), CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}");
        sb.AppendLine(
            $"Seller Proceeds Owed: {EconomicZone.Currency.Describe(_sellerPaymentsOwed.Sum(x => x.Value), CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}");
        sb.AppendLine(
            $"Pending Payments: {EconomicZone.Currency.Describe(ActiveAuctionItems.Sum(CurrentSellerProceeds), CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}");
        sb.AppendLine(
            $"Total Commitments: {EconomicZone.Currency.Describe(BidderRefundsOwed.Sum(x => x.Value) + _sellerPaymentsOwed.Sum(x => x.Value) + ActiveAuctionItems.Sum(CurrentSellerProceeds), CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}");
        sb.AppendLine($"Unclaimed Items: {UnclaimedItems.Count().ToString("N0", actor).ColourValue()}");
        return sb.ToString();
    }

    #endregion
}
