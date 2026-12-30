using MudSharp.Community;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Economy.Banking;
using MudSharp.Economy.Civil;
using MudSharp.Economy.Lending;
using MudSharp.Economy.Property;
using MudSharp.Economy.Wages;
using MudSharp.Framework.Save;
using MudSharp.GameItems;
using MudSharp.TimeAndDate;

namespace MudSharp.Economy.Estates;

public partial class Estate : SaveableItem, IEstate, ILazyLoadDuringIdleTime
{
    private readonly record struct EstateAssetSnapshot(
        IEconomicZone Zone,
        IFrameworkItem Asset,
        bool PresumedOwnership,
        decimal OwnershipShare);

    public static IEnumerable<IEstate> CreateEstatesForCharacterDeath(ICharacter character, long corpseId = 0)
    {
        var civil = OfficeForDeath(character) != null || HasCivilOwnedAssets(character) ||
                    CivilRegistry.For(character.Gameworld).All<CivilDeathCase>("DeathCase")
                        .Any(x => x.CharacterId == CharacterInstanceIdentityComparer.IdentityId(character) &&
                                  !x.RevivalRecorded && (corpseId > 0 ? x.CorpseId == corpseId : !x.HeldForRevival));
        if (!civil && !LoanService.GuardingSettlement && WageService.EstateZones(character).FirstOrDefault() is { } wageZone)
        {
            return WageService.Atomic(character.Gameworld, wageZone.Id, $"death:{character.Id}",
                () => CreateEstatesForCharacterDeathCore(character, corpseId).ToList());
        }
        if (!civil || LoanService.GuardingSettlement)
        {
            return CreateEstatesForCharacterDeathCore(character, corpseId);
        }

        var receipt = Guid.NewGuid().ToString("N");
        return LoanService.GuardedTransaction(character.Gameworld, () =>
        {
            var estates = CreateEstatesForCharacterDeathCore(character, corpseId).ToList();
            foreach (var estate in estates.Where(x => CivilCase(x) != null))
            {
                var record = CivilCase(estate)!;
                record.TransactionReceipt = receipt;
                SaveCivilCase(estate, record);
            }

            return estates;
        }, estates =>
        {
            using var independent = FMDB.BeginIndependentScope(requireWrites: true);
            using var handle = new FMDB();
            return estates.Where(x => CivilCase(x) != null).Any(x =>
                CivilRegistry.For(character.Gameworld).GetFresh<CivilDeathCase>(x.EconomicZone.Id, "DeathCase",
                    x.Id.ToString(System.Globalization.CultureInfo.InvariantCulture))?.TransactionReceipt == receipt);
        });
    }

    private static IEnumerable<IEstate> CreateEstatesForCharacterDeathCore(ICharacter character, long corpseId)
    {
        WageService.Freeze(character);
        MunicipalService.FreezeMunicipalEstatePay(character.Gameworld, CharacterInstanceIdentityComparer.IdentityId(character));
        var office = OfficeForDeath(character);
        var registry = MudSharp.Economy.Civil.CivilRegistry.For(character.Gameworld);
        var civil = office != null || HasCivilOwnedAssets(character) ||
                    registry.All<CivilDeathCase>("DeathCase").Any(x =>
                        x.CharacterId == CharacterInstanceIdentityComparer.IdentityId(character) &&
                        !x.RevivalRecorded && (corpseId > 0 ? x.CorpseId == corpseId : !x.HeldForRevival));
        var identityId = CharacterInstanceIdentityComparer.IdentityId(character);
        var existingCases = !civil
            ? new List<CivilDeathCase>()
            : registry.All<CivilDeathCase>("DeathCase").Where(x => x.CharacterId == identityId).ToList();
        var matchingCases = existingCases
            .Where(x => !x.RevivalRecorded &&
                        (corpseId > 0 ? x.CorpseId == corpseId || x.CorpseId == 0 && !x.HeldForRevival : !x.HeldForRevival))
            .Where(x => character.Gameworld.Estates.Get(x.EstateId)?.EstateStatus != EstateStatus.EstateWill)
            .ToList();
        if (matchingCases.Count > 0)
        {
            foreach (var record in matchingCases)
            {
                if (corpseId > 0 && record.CorpseId == 0 &&
                    character.Gameworld.Estates.Get(record.EstateId) is { } linked)
                {
                    record.CorpseId = corpseId;
                    SaveCivilCase(linked, record);
                }
            }

            return matchingCases.Select(x => character.Gameworld.Estates.Get(x.EstateId)).OfType<IEstate>().ToList();
        }

        if (!ShouldProduceEstate(character))
        {
            LoanService.RecordDeath(character, false);
            return Enumerable.Empty<IEstate>();
        }

        Dictionary<long, Estate> estates = character.Gameworld.Estates
            .Where(x => CharacterInstanceIdentityComparer.SameIdentity(x.Character, character) &&
                        x.EstateStatus != EstateStatus.Finalised &&
                        x.EstateStatus != EstateStatus.Cancelled)
            .Where(x => !civil || x.EstateStatus == EstateStatus.EstateWill ||
                        matchingCases.Any(y => y.EstateId == x.Id))
            .OfType<Estate>()
            .GroupBy(x => x.EconomicZone.Id)
            .ToDictionary(x => x.Key, x => x.OrderBy(y => y.EstateStartTime).First());
        if (LoanService.GuardingSettlement)
        {
            foreach (var existing in estates.Values)
            {
                LoanService.OnRollback(existing.CaptureCivilRollback());
            }
        }

        var municipalZones = MunicipalService.MunicipalEstateZones(character.Gameworld, identityId);
        var wageZones = WageService.EstateZones(character);
        var fallbackZone = office == null ? municipalZones.FirstOrDefault() ?? wageZones.FirstOrDefault() : character.Gameworld.EconomicZones.Get(office.ZoneId);
        Dictionary<long, List<EstateAssetSnapshot>> capturedAssets = CaptureAssetsForCharacter(character, fallbackZone)
            .GroupBy(x => x.Zone.Id)
            .ToDictionary(x => x.Key, x => x.ToList());

        Estate GetEstate(IEconomicZone zone)
        {
            if (zone == null)
            {
                return null;
            }

            if ((!estates.TryGetValue(zone.Id, out Estate estate) || estate.EstateStatus == EstateStatus.Cancelled) && zone.EstatesEnabled)
            {
                estate = new Estate(zone, character, character.EstateHeir);
                estates[zone.Id] = estate;
            }
            else if (estate?.EstateStatus == EstateStatus.EstateWill)
            {
                estate.ActivateWill(character.EstateHeir);
            }

            if (estate != null && CivilZoneForCharacter(zone, character) && CivilCase(estate) == null)
            {
                LinkDeath(estate, character, corpseId);
            }

            return estate;
        }

        static bool ClaimMatches(IEstateClaim claim, IFrameworkItem claimant, decimal amount, string reason,
            bool isSecured, IFrameworkItem targetItem)
        {
            if (!claim.Claimant.FrameworkItemEquals(claimant.Id, claimant.FrameworkItemType) ||
                claim.Amount != amount ||
                !claim.Reason.EqualTo(reason) ||
                claim.IsSecured != isSecured)
            {
                return false;
            }

            if (targetItem == null)
            {
                return claim.TargetItem == null;
            }

            return claim.TargetItem != null &&
                   claim.TargetItem.FrameworkItemEquals(targetItem.Id, targetItem.FrameworkItemType);
        }

        static void AddClaimIfMissing(Estate estate, IFrameworkItem claimant, decimal amount, string reason,
            bool isSecured, IFrameworkItem targetItem = null)
        {
            if (estate == null)
            {
                return;
            }

            if (estate.Claims.Any(x => ClaimMatches(x, claimant, amount, reason, isSecured, targetItem)))
            {
                return;
            }

            estate.AddClaim(new EstateClaim(estate, claimant, amount, reason, ClaimStatus.NotAssessed, isSecured,
                targetItem));
        }

        void SyncEstateAssets(Estate estate, IEnumerable<EstateAssetSnapshot> assets)
        {
            if (estate == null)
            {
                return;
            }

            estate.SynchroniseAssets(assets, matchingCases.Count > 0);
        }

        // Open a record even when the person leaves no property or debts.
        if (fallbackZone != null)
        {
            GetEstate(fallbackZone);
        }
        foreach (var zone in municipalZones) GetEstate(zone);
        foreach (var zone in wageZones) WageService.Bind(character, GetEstate(zone));

        foreach (KeyValuePair<long, List<EstateAssetSnapshot>> zoneAssets in capturedAssets)
        {
            Estate estate = GetEstate(zoneAssets.Value.First().Zone);
            SyncEstateAssets(estate, zoneAssets.Value);
        }

        foreach (IBankAccount account in character.Gameworld.BankAccounts.Where(x => x.IsAccountOwner(character)))
        {
            Estate estate = GetEstate(account.Bank.EconomicZone);
            decimal securedAmount = Math.Max(0.0M, account.CurrentMonthFees + Math.Max(0.0M, account.CurrentBalance * -1.0M));
            if (securedAmount > 0.0M)
            {
                AddClaimIfMissing(estate, account.Bank, securedAmount,
                    $"Secured bank debt for account {account.AccountReference}", true, account);
            }
        }

        foreach (Estate estate in estates.Values.Where(x => x.EstateStatus == EstateStatus.EstateWill).ToList())
        {
            if (capturedAssets.ContainsKey(estate.EconomicZone.Id))
            {
                continue;
            }

            SyncEstateAssets(estate, Enumerable.Empty<EstateAssetSnapshot>());
            if (!estate.Assets.Any())
            {
                estate.CancelWill();
            }
        }

        foreach (ILineOfCreditAccount loc in character.Gameworld.LineOfCreditAccounts.Where(x => x.IsAccountOwner(character)))
        {
            IEconomicZone zone = character.Location == null ? null : DetermineZone(character.Gameworld, character.Location);
            if (zone?.EstatesEnabled != true && fallbackZone != null)
            {
                zone = fallbackZone;
            }
            if (zone == null || !estates.TryGetValue(zone.Id, out Estate estate))
            {
                continue;
            }

            if (loc.OutstandingBalance > 0.0M)
            {
                AddClaimIfMissing(estate, loc, loc.OutstandingBalance,
                    $"Outstanding line of credit debt for {loc.AccountName}", true);
            }
        }

        LoanService.CreateEstateClaims(character, GetEstate);
        LoanService.RecordDeath(character, true);

        if (civil)
        {
            foreach (var estate in estates.Values)
            {
                if (CivilCase(estate) is not { Initialised: false } record)
                {
                    continue;
                }

                if (corpseId > 0)
                {
                    record.CorpseId = corpseId;
                }

                record.Initialised = true;
                SaveCivilCase(estate, record);
                var recipients = estate.Claims.Where(x => x.Status == ClaimStatus.Approved && !x.IsSecured)
                    .Select(x => x.Claimant).Append(estate.Inheritor).OfType<ICharacter>()
                    .GroupBy(CharacterInstanceIdentityComparer.IdentityId).Select(x => x.First());
                foreach (var recipient in recipients)
                {
                    NotifyCivilParty(estate, recipient, $"A probate case #{estate.Id} has been opened naming you as a beneficiary. Visit the probate office for information.");
                }
            }
        }

        return estates.Values;
    }

    private static IEnumerable<EstateAssetSnapshot> CaptureAssetsForCharacter(ICharacter character, IEconomicZone fallbackZone = null)
    {
        bool IsCharacterOwner(IFrameworkItem owner) =>
            owner is ICharacter person && CharacterInstanceIdentityComparer.SameIdentity(person, character);

        foreach (IProperty property in character.Gameworld.Properties
                     .Where(x => x.PropertyOwners.Any(y => IsCharacterOwner(y.Owner))))
        {
            decimal share = property.PropertyOwners
                .Where(x => IsCharacterOwner(x.Owner))
                .Sum(x => x.ShareOfOwnership);
            if (share <= 0.0M)
            {
                continue;
            }

            yield return new EstateAssetSnapshot(property.EconomicZone, property, false, share);
        }

        foreach (IBankAccount account in character.Gameworld.BankAccounts.Where(x => x.IsAccountOwner(character)))
        {
            yield return new EstateAssetSnapshot(account.Bank.EconomicZone, account, false, 1.0M);
        }

        foreach (var lostProperty in character.Gameworld.Properties
                     .SelectMany(x => x.HotelLostProperties)
                     .Where(x => x.Bundle != null &&
                                 (x.OwnerId == CharacterInstanceIdentityComparer.IdentityId(character) ||
                                  x.Bundle.IsOwnedBy(character))))
        {
            yield return new EstateAssetSnapshot(lostProperty.Property.EconomicZone, lostProperty.Bundle, false, 1.0M);
        }

        IEconomicZone itemZone = character.Location == null ? null : DetermineZone(character.Gameworld, character.Location);
        if (itemZone?.EstatesEnabled != true && fallbackZone != null)
        {
            itemZone = fallbackZone;
        }
        if (itemZone == null)
        {
            yield break;
        }

        IEnumerable<IGameItem> roots = character.Body.AllItems;
        if (fallbackZone != null)
        {
            roots = roots.Concat(MudSharp.Economy.Civil.CivilProtection.RemainingRemandItems(character));
        }

        foreach (IGameItem item in roots.SelectMany(x => x.DeepItems).Distinct())
        {
            if (item.HasOwner && !item.Owner.FrameworkItemEquals(
                    CharacterInstanceIdentityComparer.IdentityId(character), character.FrameworkItemType) ||
                fallbackZone != null && MudSharp.Economy.Civil.CivilProtection.IsCourtHeld(item))
            {
                continue;
            }

            yield return new EstateAssetSnapshot(itemZone, item, !item.HasOwner, 1.0M);
        }
    }

    private static bool ShouldProduceEstate(ICharacter character)
    {
        if (character.IsGuest || !character.IsPrimaryInstance)
        {
            return false;
        }

        if (OfficeForDeath(character) != null || HasCivilOwnedAssets(character) || WageService.EstateZones(character).Length > 0 ||
            MunicipalService.MunicipalEstateZones(character.Gameworld, CharacterInstanceIdentityComparer.IdentityId(character)).Length > 0)
        {
            return true;
        }

        if (character.IsPlayerCharacter)
        {
            return true;
        }

        IFutureProg prog = ResolveNpcEstateProg(character.Gameworld);
        return prog.MatchesParameters(Enumerable.Empty<ProgVariableTypes>())
            ? prog.ExecuteBool(false)
            : prog.ExecuteBool(false, character);
    }

    private static IFutureProg ResolveNpcEstateProg(IFuturemud gameworld)
    {
        try
        {
            string configuration = gameworld.GetStaticConfiguration("NpcEstateProg");
            if (long.TryParse(configuration, out long value))
            {
                IFutureProg prog = gameworld.FutureProgs.Get(value);
                if (prog != null &&
                    prog.ReturnType == ProgVariableTypes.Boolean &&
                    (prog.MatchesParameters(Enumerable.Empty<ProgVariableTypes>()) ||
                     prog.MatchesParameters(new[] { ProgVariableTypes.Character })))
                {
                    return prog;
                }
            }
        }
        catch
        {
            // Deliberately fall back to AlwaysFalse below.
        }

        return gameworld.AlwaysFalseProg;
    }

    public static IEconomicZone DetermineZone(IFuturemud gameworld, IRoom room)
    {
        return gameworld.Properties.FirstOrDefault(x => x.PropertyLocations.Contains(room))?.EconomicZone ??
               gameworld.Banks.FirstOrDefault(x => x.BranchLocations.Contains(room))?.EconomicZone ??
               gameworld.AuctionHouses.FirstOrDefault(x => x.AuctionHouseRoom == room)?.EconomicZone ??
               gameworld.EconomicZones.FirstOrDefault(x => x.ZoneForTimePurposes == room.Zone);
    }

    public Estate(MudSharp.Models.Estate estate, IFuturemud gameworld)
    {
        Gameworld = gameworld;
        _id = estate.Id;
        EconomicZone = gameworld.EconomicZones.Get(estate.EconomicZoneId);
        _characterId = estate.CharacterId;
        EstateStatus = (EstateStatus)estate.EstateStatus;
        EstateStartTime = MudDateTime.FromStoredStringOrFallback(estate.EstateStartTime, gameworld,
            StoredMudDateTimeFallback.CurrentDateTime, "Estate", estate.Id, null, "EstateStartTime");
        FinalisationDate = string.IsNullOrWhiteSpace(estate.FinalisationDate)
            ? null
            : MudDateTime.FromStoredStringOrFallback(estate.FinalisationDate, gameworld,
                StoredMudDateTimeFallback.Never, "Estate", estate.Id, null, "FinalisationDate");
        if (estate.InheritorId.HasValue && !string.IsNullOrWhiteSpace(estate.InheritorType))
        {
            _inheritorReference = new FrameworkItemReference(estate.InheritorId.Value, estate.InheritorType, gameworld);
        }

        foreach (Models.EstateClaim claim in estate.EstateClaims)
        {
            _claims.Add(new EstateClaim(claim, this));
        }

        foreach (Models.EstateAsset asset in estate.EstateAssets)
        {
            _assets.Add(new EstateAsset(asset, this));
        }

        foreach (Models.EstatePayout payout in estate.EstatePayouts)
        {
            _payouts.Add(new EstatePayout(payout, this));
        }

        EconomicZone.AddEstate(this);
        Gameworld.SaveManager.AddLazyLoad(this);
    }

    public Estate(IEconomicZone economicZone, ICharacter character, IFrameworkItem inheritor,
        EstateStatus estateStatus = EstateStatus.Undiscovered)
    {
        Gameworld = economicZone.Gameworld;
        EconomicZone = economicZone;
        _character = character;
        _characterId = CharacterInstanceIdentityComparer.IdentityId(character);
        EstateStatus = estateStatus;
        EstateStartTime = economicZone.FinancialPeriodReferenceCalendar.CurrentDateTime;
        SetInheritor(inheritor);
        using (new FMDB())
        {
            Models.Estate dbitem = new()
            {
                EconomicZoneId = economicZone.Id,
                CharacterId = CharacterInstanceIdentityComparer.IdentityId(character),
                EstateStatus = (int)EstateStatus,
                EstateStartTime = EstateStartTime.GetDateTimeString(),
                FinalisationDate = null,
                InheritorId = _inheritorReference?.Id,
                InheritorType = _inheritorReference?.FrameworkItemType
            };
            FMDB.Context.Estates.Add(dbitem);
            FMDB.Context.SaveChanges();
            _id = dbitem.Id;
        }

        Gameworld.Add(this);
        EconomicZone.AddEstate(this);
        if (LoanService.GuardingSettlement)
        {
            LoanService.OnRollback(() =>
            {
                foreach (var child in _assets.Cast<object>().Concat(_claims).Concat(_payouts).OfType<SaveableItem>())
                {
                    Gameworld.SaveManager.Abort(child);
                    child.Changed = false;
                }
                Gameworld.SaveManager.Abort(this);
                Gameworld.Destroy(this);
                EconomicZone.RemoveEstate(this);
            });
        }
    }

    public override string FrameworkItemType => "Estate";

    public override void Save()
    {
        Models.Estate dbitem = FMDB.Context.Estates.Find(Id);
        dbitem.EconomicZoneId = EconomicZone.Id;
        dbitem.CharacterId = CharacterInstanceIdentityComparer.IdentityId(Character);
        dbitem.EstateStatus = (int)EstateStatus;
        dbitem.EstateStartTime = EstateStartTime.GetDateTimeString();
        dbitem.FinalisationDate = FinalisationDate?.GetDateTimeString();
        dbitem.InheritorId = _inheritorReference?.Id;
        dbitem.InheritorType = _inheritorReference?.FrameworkItemType;
        Changed = false;
    }

    public void DoLoad()
    {
        _ = Character;
        _ = Inheritor;
    }

    private long _characterId;
    private ICharacter _character;
    private FrameworkItemReference _inheritorReference;
    private IFrameworkItem _inheritor;

    public IEconomicZone EconomicZone { get; }
    public ICharacter Character => _character ??= Gameworld.TryGetCharacter(_characterId, true);
    public IFrameworkItem Inheritor
    {
        get
        {
            if (_inheritor == null && _inheritorReference != null)
            {
                _inheritor = _inheritorReference.GetItem;
            }

            return _inheritor;
        }
    }

    public EstateStatus EstateStatus { get; set; }
    public MudDateTime EstateStartTime { get; private set; }
    public MudDateTime FinalisationDate { get; set; }

    private readonly List<IEstateClaim> _claims = new();
    public IEnumerable<IEstateClaim> Claims => _claims;

    private readonly List<IEstateAsset> _assets = new();
    public IEnumerable<IEstateAsset> Assets => _assets;

    private readonly List<IEstatePayout> _payouts = new();
    public IEnumerable<IEstatePayout> Payouts => _payouts;

    public void AddClaim(IEstateClaim claim)
    {
        _claims.Add(claim);
        Changed = true;
    }

    public void RemoveClaim(IEstateClaim claim)
    {
        _claims.Remove(claim);
        Changed = true;
    }

    public void UpdateClaim(IEstateClaim claim)
    {
        if (_claims.All(x => x.Id != claim.Id))
        {
            _claims.Add(claim);
        }

        Changed = true;
    }

    public void AddAsset(IEstateAsset asset)
    {
        if (_assets.All(x => x.Id != asset.Id))
        {
            _assets.Add(asset);
        }

        Changed = true;
    }

    public void RemoveAsset(IEstateAsset asset)
    {
        _assets.Remove(asset);
        Changed = true;
    }

    public void AddPayout(IEstatePayout payout)
    {
        _payouts.Add(payout);
        Changed = true;
    }

    public void RefreshWill()
    {
        if (EstateStatus != EstateStatus.EstateWill)
        {
            return;
        }

        SynchroniseAssets(CaptureAssetsForCharacter(Character).Where(x => x.Zone == EconomicZone));
        SetInheritor(Character.EstateHeir);
    }

    private void ActivateWill(IFrameworkItem inheritor)
    {
        if (EstateStatus != EstateStatus.EstateWill)
        {
            return;
        }

        EstateStatus = EstateStatus.Undiscovered;
        EstateStartTime = EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime;
        FinalisationDate = null;
        SetInheritor(inheritor);
        Changed = true;
    }

    private void CancelWill()
    {
        EstateStatus = EstateStatus.Cancelled;
        FinalisationDate = EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime;
        Changed = true;
    }

    private void SynchroniseAssets(IEnumerable<EstateAssetSnapshot> assets, bool preserveExisting = false)
    {
        List<EstateAssetSnapshot> snapshots = assets.ToList();
        foreach (EstateAssetSnapshot snapshot in snapshots)
        {
            EstateAsset existing = Assets
                .OfType<EstateAsset>()
                .FirstOrDefault(x => x.Asset.FrameworkItemEquals(snapshot.Asset.Id, snapshot.Asset.FrameworkItemType));
            if (existing == null)
            {
                AddAsset(new EstateAsset(this, snapshot.Asset, snapshot.PresumedOwnership, snapshot.OwnershipShare));
                continue;
            }

            existing.OwnershipShare = snapshot.OwnershipShare;
            UpdateClaimsForAsset(existing.Asset, existing.AssumedValue);
        }

        List<EstateAsset> staleAssets = preserveExisting ? new List<EstateAsset>() : Assets
            .OfType<EstateAsset>()
            .Where(x => !x.IsTransferred && !x.IsLiquidated)
            .Where(x => x.Asset is not IGameItem item || item.Owner != this)
            .Where(x => x.Asset is not IProperty property || !property.PropertyOwners.Any(owner => owner.Owner == this))
            .Where(x => snapshots.All(y => !x.Asset.FrameworkItemEquals(y.Asset.Id, y.Asset.FrameworkItemType)))
            .ToList();
        foreach (EstateAsset asset in staleAssets)
        {
            RemoveAsset(asset);
            asset.Delete();
        }

        RevalidateClaimsAgainstCurrentAssets();
    }

    public bool OpenProbate()
    {
        if (CivilCase(this) is { Initialised: false } or { HeldForRevival: true } || EstateStatus != EstateStatus.Undiscovered)
        {
            return false;
        }

        EstateStatus = EstateStatus.ClaimPhase;
        FinalisationDate = EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime +
                           EconomicZone.EstateClaimPeriodLength;
        Changed = true;
        return true;
    }

    public bool CheckStatus()
    {
        if (EstateStatus == EstateStatus.Finalised || EstateStatus == EstateStatus.Cancelled ||
            EstateStatus == EstateStatus.EstateWill)
        {
            return false;
        }

        RefreshCivilCollateral();
        if (EstateStatus == EstateStatus.ClaimPhase)
        {
            if (EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime >= FinalisationDate)
            {
                if (CivilCase(this) != null && CivilReviewBlocked())
                {
                    return false;
                }

                if (Claims.Any(x => x.Status == ClaimStatus.Approved && ClaimRequiresLiquidation(x)))
                {
                    StartLiquidation();
                }
                else
                {
                    Finalise();
                }
                return EstateStatus != EstateStatus.ClaimPhase;
            }

            return false;
        }

        if (EstateStatus == EstateStatus.Liquidating)
        {
            if (CivilCase(this) != null)
            {
                if (CivilReviewBlocked())
                {
                    return false;
                }

                AdvanceCivilLiquidation();
            }

            if (CanFinaliseLiquidation())
            {
                Finalise();
                return EstateStatus == EstateStatus.Finalised;
            }

            return false;
        }

        if (EstateStatus == EstateStatus.Undiscovered &&
            EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime >=
            EstateStartTime + EconomicZone.EstateDefaultDiscoverTime)
        {
            return OpenProbate();
        }

        return false;
    }

    public bool StartLiquidation()
    {
        if (CivilCase(this) != null && !LoanService.GuardingSettlement)
        {
            return CivilTransaction(StartLiquidation);
        }

        if (CivilCase(this) != null && (CivilReviewBlocked() ||
            EstateStatus != EstateStatus.ClaimPhase ||
            EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime < FinalisationDate))
        {
            return false;
        }

        if (!LoanService.GuardingSettlement) return LoanService.EstateTransaction(this, () => StartLiquidationCore());
        return StartLiquidationCore();
    }

    private bool StartLiquidationCore()
    {
        if (LoanService.GuardingSettlement) LoanService.OnRollback(CaptureLendingRollback());
        if (CivilCase(this) != null)
        {
            EstateStatus = EstateStatus.Liquidating;
            FinalisationDate = null;
            Changed = true;
            AdvanceCivilLiquidation();
            return true;
        }

        EstateStatus = EstateStatus.Liquidating;
        FinalisationDate = null;
        Changed = true;

        foreach (IEstateAsset asset in Assets.Where(x => !x.IsTransferred).ToList())
        {
            switch (asset.Asset)
            {
                case IBankAccount account:
                    {
                        decimal value = Math.Max(0.0M, account.CurrentBalance);
                        if (value > 0.0M)
                        {
                            account.WithdrawFromTransaction(value, $"Estate liquidation for character {Character.Id}");
                            LoanService.AdjustReserves(account.Bank, account.Currency, -value);
                        }

                        account.SetStatus(BankAccountStatus.Closed);
                        asset.IsLiquidated = true;
                        asset.LiquidatedValue = value;
                        break;
                    }
                case IGameItem item:
                    item.SetOwner(this);
                    break;
                case IProperty property:
                    if (asset.OwnershipShare >= 1.0M && !property.PropertyOwners.Any(x => x.Owner == this))
                    {
                        LoanService.TransferPropertyIntoEstate(this, property);
                    }

                    break;
            }
        }

        IAuctionHouse auctionHouse = EconomicZone.EstateAuctionHouse;
        if (auctionHouse == null)
        {
            return true;
        }

        foreach (IEstateAsset asset in Assets.Where(AssetNeedsAuctionListing).ToList())
        {
            TryCreateAuctionListing(auctionHouse, asset, DefaultReservePrice(asset), null);
        }

        return true;
    }

    public bool TryCreateAuctionListing(IAuctionHouse auctionHouse, IEstateAsset asset, decimal reservePrice,
        decimal? buyoutPrice)
    {
        if (CivilCase(this) != null && !LoanService.GuardingSettlement)
        {
            return CivilTransaction(() => TryCreateAuctionListing(auctionHouse, asset, reservePrice, buyoutPrice));
        }

        if (CivilCase(this) != null &&
            (CivilReviewBlocked() || !CivilCanList(asset)))
        {
            return false;
        }

        if (!LoanService.GuardingSettlement && LoanService.EstateLoanId(this).HasValue)
            return LoanService.EstateTransaction(this, () => TryCreateAuctionListing(auctionHouse, asset, reservePrice, buyoutPrice));
        if (LoanService.GuardingSettlement) LoanService.OnRollback(CaptureLendingRollback());
        if (EstateStatus != EstateStatus.Liquidating || auctionHouse == null || reservePrice <= 0.0M)
        {
            return false;
        }

        if (auctionHouse.EconomicZone != EconomicZone || !CanCreateAuctionListing(asset, auctionHouse))
        {
            return false;
        }

        if (CivilCase(this) != null && asset.Asset is IGameItem heldItem &&
            CivilProtection.CanReleaseForEstate(this, heldItem) &&
            !CivilProtection.ReleaseForEstate(this, heldItem))
        {
            return false;
        }

        switch (asset.Asset)
        {
            case IGameItem item:
                if (LoanService.GuardingSettlement && item is MudSharp.GameItems.GameItem native) native.EnlistLendingCustody();
                item.SetOwner(this);
                item.ContainedIn?.Take(item);
                item.InInventoryOf?.Take(item);
                item.Location?.Extract(item);
                break;
            case IProperty property:
                if (asset.OwnershipShare < 1.0M)
                {
                    return false;
                }

                if (!property.PropertyOwners.Any(x => x.Owner == this))
                {
                    LoanService.TransferPropertyIntoEstate(this, property);
                }

                break;
            default:
                return false;
        }

        auctionHouse.AddAuctionItem(new AuctionItem
        {
            Asset = asset.Asset,
            Seller = this,
            PayoutTarget = this,
            ListingDateTime = auctionHouse.EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime,
            FinishingDateTime =
                new MudDateTime(auctionHouse.EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime) +
                auctionHouse.DefaultListingTime,
            PropertyShare = asset.OwnershipShare,
            MinimumPrice = reservePrice,
            BuyoutPrice = buyoutPrice > reservePrice ? buyoutPrice : null
        });
        return true;
    }

    public void RecordAuctionCompletion(AuctionItem item, AuctionBid winningBid, decimal sellerProceeds)
    {
        if (LoanService.GuardingSettlement) LoanService.OnRollback(CaptureAuctionCompletionRollback(item));
        IEstateAsset asset = FindAsset(item.Asset);
        if (asset == null)
        {
            return;
        }

        if (winningBid != null)
        {
            asset.IsLiquidated = true;
            asset.LiquidatedValue = sellerProceeds;
            return;
        }

        asset.IsLiquidated = false;
        asset.LiquidatedValue = null;
    }

    public bool HasPendingLiquidationLots =>
        (EconomicZone.EstateAuctionHouse != null &&
         EconomicZone.EstateAuctionHouse.ActiveAuctionItems.Any(x => x.IsSeller(this))) ||
        (EconomicZone.EstateAuctionHouse != null &&
         EconomicZone.EstateAuctionHouse.UnclaimedItems.Any(x =>
             x.AuctionItem.IsSeller(this) &&
             x.WinningBid == null));

    private sealed class MunicipalEstatePaymentDeferredException : Exception { }

    public void Finalise()
    {
        try { FinaliseWithMunicipalPay(); }
        catch (MunicipalEstatePaymentDeferredException) { /* The treasury must be available before distribution. */ }
    }

    private void FinaliseWithMunicipalPay()
    {
        if (CivilCase(this) != null && !LoanService.GuardingSettlement)
        {
            CivilTransaction(() =>
            {
                FinaliseCore();
                return true;
            });
            return;
        }

        if (!LoanService.GuardingSettlement && WageService.HasEstate(this))
        {
            WageService.Atomic(Gameworld, EconomicZone.Id, $"final:{Id}", () =>
            {
                LoanService.OnRollback(CaptureCivilRollback());
                FinaliseCore();
                return true;
            });
            return;
        }

        if (MunicipalService.HasEstatePayables(this) && !LoanService.GuardingSettlement)
        {
            try
            {
                MunicipalService.MunicipalEstateTransaction(this, () =>
                {
                    LoanService.OnRollback(CaptureCivilRollback());
                    FinaliseCore();
                    return true;
                });
            }
            catch (Exception failure) when (LoanService.IsDatabaseFailure(failure))
            {
                MudSharp.Server.ExceptionReporter.WriteFallback(null, MudSharp.Server.ExceptionReporter.Format(failure, "Municipal estate settlement deferred", false));
            }
            return;
        }

        LoanService.EstateTransaction(this, () => { FinaliseCore(); return 0; });
    }

    private bool TryCollectAllEstateSurplus(out decimal total)
    {
        total = 0M;
        if (!LoanService.TryCollectEstateSurplus(this, out var loanSurplus)) return false;
        if (!MunicipalService.TryCollectMunicipalEstatePay(this, out var municipalPay))
            throw new MunicipalEstatePaymentDeferredException();
        total = loanSurplus + municipalPay + WageService.CollectEstate(this, ResolveInheritor());
        return true;
    }

    private void FinaliseCore()
    {
        if (LoanService.GuardingSettlement) LoanService.OnRollback(CaptureLendingRollback());
        RefreshCivilCollateral();
        if (CivilCase(this) != null &&
            (CivilReviewBlocked() || !CivilInheritorValid() || !CivilCanTransferAll() ||
             EstateStatus == EstateStatus.Undiscovered || EstateStatus == EstateStatus.EstateWill ||
             EstateStatus == EstateStatus.ClaimPhase &&
             EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime < FinalisationDate ||
             EstateStatus == EstateStatus.Liquidating && !CivilLiquidationReady()))
        {
            return;
        }

        if (LoanService.HasPendingRecoveryAuctions(this))
        {
            return;
        }

        LoanService.CreateEstateClaims(Character, zone => this, EconomicZone.Id);

        IFrameworkItem inheritor = ResolveInheritor();
        List<IEstateClaim> approvedClaims = Claims.Where(x => x.Status == ClaimStatus.Approved).ToList();
        if (!approvedClaims.Any() && EstateStatus != EstateStatus.Liquidating)
        {
            if (!TryCollectAllEstateSurplus(out var surplusCash)) return;
            foreach (IEstateAsset asset in Assets.Where(x => !x.IsTransferred && !x.IsLiquidated))
            {
                TransferAsset(asset, inheritor);
            }
            RouteResidual(surplusCash, inheritor);
        }
        else
        {
            if (EstateStatus != EstateStatus.Liquidating && approvedClaims.Any(ClaimRequiresLiquidation))
            {
                if (!StartLiquidation())
                {
                    return;
                }
            }

            if (EstateStatus == EstateStatus.Liquidating)
            {
                if (!CanFinaliseLiquidation())
                {
                    return;
                }

                if (!TryCollectAllEstateSurplus(out var surplusCash)) return;

                decimal distributableCash = Assets.OfType<EstateAsset>()
                    .Where(x => x.IsLiquidated && x.LiquidatedValue.HasValue)
                    .Sum(x => x.LiquidatedValue.Value) + surplusCash;

                decimal paidClaims = 0.0M;
                foreach (IEstateClaim claim in approvedClaims.Where(LoanService.IsSecuredEstateLoanClaim)
                             .OrderBy(x => x.ClaimDate))
                {
                    decimal payout = Math.Min(distributableCash - paidClaims, LiquidationPayoutCap(claim));
                    if (payout <= 0.0M)
                    {
                        continue;
                    }

                    if (LoanService.IsEstateLoanClaim(claim))
                    {
                        payout = LoanService.SettleEstateClaim(this, claim, payout, "secured");
                    }
                    else
                    {
                        RouteFunds(payout, ResolveClaimRecipient(claim), $"Estate claim #{claim.Id} for character {Character.Id}");
                    }
                    paidClaims += payout;
                }

                foreach (IEstateClaim claim in approvedClaims
                             .Where(x => !LoanService.IsSecuredEstateLoanClaim(x) || x.Amount > 0.0M)
                             .Where(LoanService.CanSettleEstateClaimFromGeneralPool)
                             .OrderByDescending(x => x.IsSecured && !LoanService.IsEstateLoanClaim(x))
                             .ThenBy(x => x.ClaimDate))
                {
                    decimal payout = Math.Min(distributableCash - paidClaims, LiquidationPayoutCap(claim, true));
                    if (payout <= 0.0M) continue;
                    if (LoanService.IsEstateLoanClaim(claim))
                    {
                        payout = LoanService.SettleEstateClaim(this, claim, payout, "general");
                    }
                    else
                    {
                        RouteFunds(payout, ResolveClaimRecipient(claim), $"Estate claim #{claim.Id} for character {Character.Id}");
                    }

                    paidClaims += payout;
                }

                if (paidClaims >= approvedClaims.Where(ClaimRequiresLiquidation).Sum(c => c.Amount))
                    WageService.RecordClaimsCovered(this);

                decimal residual = distributableCash - paidClaims;
                if (residual > 0.0M)
                {
                    RouteResidual(residual, inheritor);
                }

                if (CivilCase(this) != null)
                {
                    foreach (IEstateClaim claim in approvedClaims.Where(ClaimTransfersSpecificAsset))
                    {
                        IEstateAsset asset = FindAsset(claim.TargetItem);
                        if (asset != null && !asset.IsTransferred && !asset.IsLiquidated)
                        {
                            TransferAsset(asset, claim.Claimant);
                        }
                    }
                }

                foreach (IEstateAsset asset in Assets.Where(x => !x.IsTransferred && !x.IsLiquidated))
                {
                    TransferAsset(asset, inheritor);
                }
            }
            else
            {
                if (!TryCollectAllEstateSurplus(out var surplusCash)) return;
                foreach (IEstateClaim claim in approvedClaims
                             .Where(ClaimTransfersSpecificAsset)
                             .OrderByDescending(x => x.IsSecured)
                             .ThenBy(x => x.ClaimDate))
                {
                    IEstateAsset asset = FindAsset(claim.TargetItem);
                    if (asset == null || asset.IsTransferred || asset.IsLiquidated)
                    {
                        continue;
                    }

                    TransferAsset(asset, claim.Claimant);
                }

                foreach (IEstateAsset asset in Assets.Where(x => !x.IsTransferred && !x.IsLiquidated))
                {
                    TransferAsset(asset, inheritor);
                }

                RouteResidual(surplusCash, inheritor);
            }
        }

        LoanService.FinaliseEstateClaims(this);
        EstateStatus = EstateStatus.Finalised;
        FinalisationDate = EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime;
        Changed = true;
        if (CivilCase(this) != null)
        {
            foreach (var recipient in approvedClaims.Select(x => x.Claimant).Append(inheritor)
                         .OfType<ICharacter>().DistinctBy(CharacterInstanceIdentityComparer.IdentityId))
            {
                NotifyCivilParty(this, recipient, $"Estate #{Id} has been settled. Visit the probate office for any collection or ruling.");
            }
        }
    }

    private void SetInheritor(IFrameworkItem inheritor)
    {
        _inheritor = inheritor;
        _inheritorReference = inheritor == null
            ? null
            : new FrameworkItemReference(inheritor.Id, inheritor.FrameworkItemType, Gameworld);
    }

    private IFrameworkItem ResolveInheritor()
    {
        if (CivilCase(this) is { } && Inheritor == null &&
            OfficeForZone(EconomicZone)?.FallbackClanId is { } clanId)
        {
            return Gameworld.Clans.Get(clanId);
        }

        return Inheritor ?? EconomicZone.ControllingClan;
    }

    private void UpdateClaimsForAsset(IFrameworkItem targetItem, decimal amount)
    {
        foreach (IEstateClaim claim in Claims.Where(x =>
                     x.TargetItem != null &&
                     x.TargetItem.FrameworkItemEquals(targetItem.Id, targetItem.FrameworkItemType)))
        {
            if (!LoanService.IsEstateLoanClaim(claim))
                claim.Amount = Math.Max(0.0M, amount);
        }
    }

    private IFrameworkItem ResolveClaimRecipient(IEstateClaim claim)
    {
        return claim.Claimant switch
        {
            IBank when claim.TargetItem is IBankAccount account => account,
            _ => claim.Claimant
        };
    }

    private IEstateAsset FindAsset(IFrameworkItem item)
    {
        return Assets.FirstOrDefault(x => x.Asset.FrameworkItemEquals(item.Id, item.FrameworkItemType));
    }

    private void RevalidateClaimsAgainstCurrentAssets()
    {
        foreach (IEstateClaim claim in Claims.Where(x => x.TargetItem != null).ToList())
        {
            IEstateAsset asset = FindAsset(claim.TargetItem);
            if (asset == null)
            {
                claim.Status = ClaimStatus.Rejected;
                claim.StatusReason = "The targeted asset is no longer part of the estate.";
                continue;
            }

            if (!LoanService.IsEstateLoanClaim(claim))
                claim.Amount = Math.Max(0.0M, asset.AssumedValue);
        }
    }

    private IPropertyOwner ResolvePropertyOwnerForAsset(IProperty property, IEstateAsset asset)
    {
        return property.PropertyOwners.FirstOrDefault(x =>
                   x.Owner.FrameworkItemEquals(Id, FrameworkItemType)) ??
               property.PropertyOwners.FirstOrDefault(x =>
                   x.Owner.FrameworkItemEquals(Character.Id, Character.FrameworkItemType));
    }

    private void TransferPropertyShare(IProperty property, IEstateAsset asset, IFrameworkItem inheritor)
    {
        IPropertyOwner owner = ResolvePropertyOwnerForAsset(property, asset);
        if (owner == null)
        {
            return;
        }

        decimal transferShare = Math.Min(owner.ShareOfOwnership, asset.OwnershipShare);
        if (transferShare <= 0.0M)
        {
            return;
        }

        if (transferShare >= 1.0M && owner.ShareOfOwnership >= 1.0M && property.PropertyOwners.Count() == 1)
        {
            property.TransferProperty(inheritor);
            asset.IsTransferred = true;
            return;
        }

        property.DivestOwnership(owner, transferShare / owner.ShareOfOwnership, inheritor);
        asset.IsTransferred = true;
    }

    private bool AssetNeedsAuctionListing(IEstateAsset asset)
    {
        if (asset.IsTransferred || asset.IsLiquidated)
        {
            return false;
        }

        if (asset.Asset is not IGameItem && asset.Asset is not IProperty)
        {
            return false;
        }

        if (asset.Asset is IProperty && asset.OwnershipShare < 1.0M)
        {
            return false;
        }

        IAuctionHouse auctionHouse = EconomicZone.EstateAuctionHouse;
        if (auctionHouse == null)
        {
            return true;
        }

        return !auctionHouse.ActiveAuctionItems.Any(x =>
                   x.IsSeller(this) &&
                   x.Asset.FrameworkItemEquals(asset.Asset.Id, asset.Asset.FrameworkItemType)) &&
               !auctionHouse.UnclaimedItems.Any(x =>
                   x.AuctionItem.IsSeller(this) &&
                   x.AuctionItem.Asset.FrameworkItemEquals(asset.Asset.Id, asset.Asset.FrameworkItemType)) &&
               !auctionHouse.HasExpiredEstateResult(Id, asset.Asset, false) &&
               !auctionHouse.AuctionResults.Any(x =>
                   x.SellerId == Id &&
                   x.SellerType.EqualTo(FrameworkItemType) &&
                   x.AssetId == asset.Asset.Id &&
                   x.AssetType.EqualTo(asset.Asset.FrameworkItemType));
    }

    private bool CanCreateAuctionListing(IEstateAsset asset, IAuctionHouse auctionHouse)
    {
        if (asset.IsTransferred || asset.IsLiquidated)
        {
            return false;
        }

        if (asset.Asset is not IGameItem && asset.Asset is not IProperty)
        {
            return false;
        }

        if (asset.Asset is IProperty && asset.OwnershipShare < 1.0M)
        {
            return false;
        }

        return !auctionHouse.ActiveAuctionItems.Any(x =>
                   x.IsSeller(this) &&
                   x.Asset.FrameworkItemEquals(asset.Asset.Id, asset.Asset.FrameworkItemType)) &&
               !auctionHouse.UnclaimedItems.Any(x =>
                   x.AuctionItem.IsSeller(this) &&
                   x.AuctionItem.Asset.FrameworkItemEquals(asset.Asset.Id, asset.Asset.FrameworkItemType));
    }

    private bool CanFinaliseLiquidation()
    {
        if (CivilCase(this) != null)
        {
            return CivilLiquidationReady() && CivilCanTransferAll() && CivilInheritorValid();
        }

        if (HasPendingLiquidationLots || Gameworld.AuctionHouses.Any(x => x.OwesSeller(this)))
        {
            return false;
        }

        return !Assets.Any(AssetNeedsAuctionListing);
    }

    private decimal DefaultReservePrice(IEstateAsset asset)
    {
        return Math.Max(0.0M, asset.AssumedValue);
    }

    private bool ClaimTransfersSpecificAsset(IEstateClaim claim)
    {
        return claim.TargetItem != null && !claim.IsSecured;
    }

    private bool ClaimRequiresLiquidation(IEstateClaim claim)
    {
        return !ClaimTransfersSpecificAsset(claim);
    }

    private decimal LiquidationPayoutCap(IEstateClaim claim, bool generalPool = false)
    {
        if (!generalPool && LoanService.IsSecuredEstateLoanClaim(claim))
        {
            IEstateAsset securedAsset = FindAsset(claim.TargetItem);
            return Math.Min(claim.Amount, Math.Max(0.0M, securedAsset?.LiquidatedValue ?? 0.0M));
        }

        if (!ClaimTransfersSpecificAsset(claim))
        {
            return claim.Amount;
        }

        IEstateAsset asset = FindAsset(claim.TargetItem);
        return asset?.LiquidatedValue ?? 0.0M;
    }

    private void TransferAsset(IEstateAsset asset, IFrameworkItem inheritor)
    {
        switch (asset.Asset)
        {
            case IGameItem item when inheritor != null:
                item.SetOwner(inheritor);
                asset.IsTransferred = true;
                break;
            case IBankAccount account when inheritor != null:
                account.SetAccountOwner(inheritor);
                asset.IsTransferred = true;
                break;
            case IProperty property when inheritor != null:
                TransferPropertyShare(property, asset, inheritor);
                break;
        }

        if (inheritor == null)
        {
            switch (asset.Asset)
            {
                case IBankAccount account when account.CurrentBalance > 0.0M:
                    var value = account.CurrentBalance;
                    if (LoanService.GuardingSettlement) { var before = EconomicZone.TotalRevenueHeld; LoanService.OnRollback(() => EconomicZone.TotalRevenueHeld = before); }
                    EconomicZone.TotalRevenueHeld += value;
                    VirtualCashLedger.Credit(EconomicZone, EconomicZone.Currency, value, null, this, "EstateFinalisation",
                        $"Estate finalisation for {Character.Id}",
                        EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime, account);
                    account.WithdrawFromTransaction(value, $"Estate finalisation for {Character.Id}");
                    asset.IsLiquidated = true;
                    asset.LiquidatedValue = value;
                    break;
            }
        }
    }

    internal bool TryRestoreOrdinaryWages()
    {
        if (!LoanService.GuardingSettlement || CivilCase(this) != null ||
            EstateStatus is EstateStatus.EstateWill or EstateStatus.Liquidating)
            return false;
        if (EstateStatus is not (EstateStatus.Cancelled or EstateStatus.Finalised))
        {
            // Never unwind another creditor's settlement or a title transfer here.
            if (Assets.Any() || Claims.Any() || Payouts.Any() || HasPendingLiquidationLots ||
                Gameworld.AuctionHouses.Any(x => x.OwesSeller(this))) return false;
            LoanService.OnRollback(CaptureCivilRollback());
            EstateStatus = EstateStatus.Cancelled;
            FinalisationDate = EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime;
            Changed = true;
        }
        return WageService.ReconcileRevival(this);
    }

    internal bool TryRouteLateWages(string type, long id, decimal amount, bool claimsCovered)
    {
        if (!LoanService.GuardingSettlement || EstateStatus != EstateStatus.Finalised ||
            !claimsCovered && Claims.Any(x => x.Status == ClaimStatus.Approved && ClaimRequiresLiquidation(x)) ||
            !CivilInheritorValid() || ResolveInheritor() is not { } recipient ||
            recipient.Id != id || recipient.FrameworkItemType != type)
        {
            return false;
        }

        LoanService.OnRollback(CaptureCivilRollback());
        RouteFunds(amount, recipient, $"Late pay for estate #{Id}");
        return true;
    }

    private void RouteResidual(decimal residual, IFrameworkItem inheritor)
    {
        RouteFunds(residual, inheritor, $"Estate residue for character {Character.Id}");
    }

    private void RouteFunds(decimal amount, IFrameworkItem recipient, string reference)
    {
        if (amount <= 0.0M)
        {
            return;
        }

        switch (recipient)
        {
            case IBankAccount account:
                account.DepositFromTransaction(amount, reference);
                return;
            case ILineOfCreditAccount lineOfCredit:
                lineOfCredit.PayoffAccount(amount);
                return;
            case IBank bank:
                LoanService.AdjustReserves(bank, bank.PrimaryCurrency, amount);
                return;
            case IFrameworkItem frameworkItem:
                {
                    IBankAccount payoutAccount = Gameworld.BankAccounts.FirstOrDefault(x =>
                        x.AccountStatus == BankAccountStatus.Active &&
                        x.Currency == EconomicZone.Currency &&
                        x.IsAccountOwner(frameworkItem));
                    if (payoutAccount != null)
                    {
                        payoutAccount.DepositFromTransaction(amount, reference);
                        return;
                    }

                    if (frameworkItem is ICharacter ||
                        CivilCase(this) != null && frameworkItem is IClan)
                    {
                        AddPayout(new EstatePayout(this, frameworkItem, amount, reference));
                        return;
                    }

                    break;
                }
        }

        if (LoanService.GuardingSettlement) { var before = EconomicZone.TotalRevenueHeld; LoanService.OnRollback(() => EconomicZone.TotalRevenueHeld = before); }
        EconomicZone.TotalRevenueHeld += amount;
        VirtualCashLedger.Credit(EconomicZone, EconomicZone.Currency, amount, null, this, "EstateResidual",
            reference, EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime, this);
    }
}
