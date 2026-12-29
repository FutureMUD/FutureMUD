using MudSharp.Economy.Lending;
using MudSharp.Economy.Civil;
using MoreLinq.Extensions;
using MudSharp.Character.Name;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Effects.Concrete;
using MudSharp.Framework.Save;
using MudSharp.GameItems;
using MudSharp.Models;
using MudSharp.TimeAndDate;

namespace MudSharp.RPG.Law;

public partial class LegalAuthority : SaveableItem, ILegalAuthority
{
    private static readonly TimeSpan AutomaticRepeatSuppressionWindow = TimeSpan.FromMinutes(10);

    public LegalAuthority(string name, ICurrency currency, IFuturemud gameworld)
    {
        Gameworld = gameworld;
        _name = name;
        Currency = currency;
        using (new FMDB())
        {
            Models.LegalAuthority dbitem = new();
            FMDB.Context.LegalAuthorities.Add(dbitem);
            dbitem.Name = name;
            dbitem.CurrencyId = Currency.Id;
            FMDB.Context.SaveChanges();
            _id = dbitem.Id;
        }

        PatrolController = new PatrolController(this);
    }

    public LegalAuthority(MudSharp.Models.LegalAuthority dbitem, IFuturemud gameworld)
    {
        Gameworld = gameworld;
        _id = dbitem.Id;
        _name = dbitem.Name;
        Currency = gameworld.Currencies.Get(dbitem.CurrencyId);
        PlayersKnowTheirCrimes = dbitem.PlayersKnowTheirCrimes;
        AutomaticallyConvict = dbitem.AutomaticallyConvict;
        AutomaticConvictionTime = TimeSpan.FromSeconds(dbitem.AutomaticConvictionTime);

        foreach (LegalAuthoritiesZones zone in dbitem.LegalAuthoritiesZones)
        {
            _enforcementZones.Add(Gameworld.Zones.Get(zone.ZoneId));
        }

        foreach (Models.LegalClass item in dbitem.LegalClasses)
        {
            LegalClass legalClass = new(item, this, gameworld);
            Gameworld.Add(legalClass);
            _legalClasses.Add(legalClass);
        }

        foreach (Models.EnforcementAuthority item in dbitem.EnforcementAuthorities)
        {
            EnforcementAuthority authority = new(item, this, gameworld);
            Gameworld.Add(authority);
            _enforcementAuthorities.Add(authority);
        }

        foreach (Models.Law item in dbitem.Laws)
        {
            Law law = new(item, this, Gameworld);
            Gameworld.Add(law);
            _laws.Add(law);

            foreach (Models.Crime dbcrime in item.Crimes)
            {
                Crime crime = new(dbcrime, law, Gameworld);
                if (dbcrime.IsFinalised)
                {
                    _resolvedCrimes.Add(crime);
                }
                else if (dbcrime.IsStaleCrime)
                {
                    _staleCrimes.Add(crime);
                }
                else if (dbcrime.IsKnownCrime)
                {
                    _knownCrimes.Add(crime);
                }
                else
                {
                    _unknownCrimes.Add(crime);
                }

                Gameworld.Add(crime);
            }
        }

        PreparingLocation = Gameworld.Rooms.Get(dbitem.PreparingLocationId ?? 0);
        MarshallingLocation = Gameworld.Rooms.Get(dbitem.MarshallingLocationId ?? 0);
        EnforcerStowingLocation = Gameworld.Rooms.Get(dbitem.EnforcerStowingLocationId ?? 0);
        PrisonLocation = Gameworld.Rooms.Get(dbitem.PrisonLocationId ?? 0);
        PrisonReleaseLocation = Gameworld.Rooms.Get(dbitem.PrisonReleaseLocationId ?? 0);
        PrisonerBelongingsStorageLocation = Gameworld.Rooms.Get(dbitem.PrisonBelongingsLocationId ?? 0);
        JailLocation = Gameworld.Rooms.Get(dbitem.JailLocationId ?? 0);
        CourtLocation = Gameworld.Rooms.Get(dbitem.CourtLocationId ?? 0);
        BankAccount = Gameworld.BankAccounts.Get(dbitem.BankAccountId ?? 0);
        _roomLocations.AddRange(dbitem.LegalAuthorityRooms.SelectNotNull(x => Gameworld.Rooms.Get(x.RoomId)));
        _jailLocations.AddRange(dbitem.LegalAuthorityJailRooms.SelectNotNull(x => Gameworld.Rooms.Get(x.RoomId)));

        OnPrisonerReleased = Gameworld.FutureProgs.Get(dbitem.OnReleaseProgId ?? 0);
        OnPrisonerImprisoned = Gameworld.FutureProgs.Get(dbitem.OnImprisonProgId ?? 0);
        OnPrisonerHeld = Gameworld.FutureProgs.Get(dbitem.OnHoldProgId ?? 0);
        BailCalculationProg = Gameworld.FutureProgs.Get(dbitem.BailCalculationProgId ?? 0);

        DiscordChannelId = dbitem.GuardianDiscordChannel;

        foreach (Models.PatrolRoute item in dbitem.PatrolRoutes)
        {
            _patrolRoutes.Add(new PatrolRoute(item, this));
        }

        foreach (LegalAuthorityFine fine in dbitem.Fines)
        {
            _finesOwed.Add(fine.CharacterId, fine.FinesOwned);
            _finePaymentDueDates.Add(fine.CharacterId, MudDateTime.FromStoredStringOrFallback(fine.PaymentRequiredBy,
                Gameworld, StoredMudDateTimeFallback.CurrentDateTime, "LegalAuthorityFine", fine.CharacterId,
                Name, "PaymentRequiredBy"));
        }

        foreach (Models.CorpseRecoveryReport report in dbitem.CorpseRecoveryReports)
        {
            _corpseRecoveryReports.Add(new CorpseRecoveryReport(report, gameworld));
        }

        CalculateLawLookup();
        CalculateKnownCrimeLookup();
        CalculateUnknownCrimeLookup();
        CalculateResolvedCrimesLookup();

        PatrolController = new PatrolController(this);
        Gameworld.HeartbeatManager.FuzzyMinuteHeartbeat += LegalHeartbeat;
    }

    public override void Save()
    {
        Models.LegalAuthority dbitem = FMDB.Context.LegalAuthorities.Find(Id);
        foreach (var characterId in _changedFineBalances) StageFineBalance(FMDB.Context, characterId);
        _changedFineBalances.Clear();
        dbitem.CurrencyId = Currency.Id;
        dbitem.Name = Name;
        dbitem.PreparingLocationId = PreparingLocation?.Id;
        dbitem.MarshallingLocationId = MarshallingLocation?.Id;
        dbitem.EnforcerStowingLocationId = EnforcerStowingLocation?.Id;
        dbitem.PrisonLocationId = PrisonLocation?.Id;
        dbitem.PrisonReleaseLocationId = PrisonReleaseLocation?.Id;
        dbitem.PrisonBelongingsLocationId = PrisonerBelongingsStorageLocation?.Id;
        dbitem.JailLocationId = JailLocation?.Id;
        dbitem.OnImprisonProgId = OnPrisonerImprisoned?.Id;
        dbitem.OnReleaseProgId = OnPrisonerReleased?.Id;
        dbitem.OnHoldProgId = OnPrisonerHeld?.Id;
        dbitem.BailCalculationProgId = BailCalculationProg?.Id;
        dbitem.CourtLocationId = CourtLocation?.Id;
        dbitem.BankAccountId = BankAccount?.Id;
        dbitem.PlayersKnowTheirCrimes = PlayersKnowTheirCrimes;
        dbitem.AutomaticallyConvict = AutomaticallyConvict;
        dbitem.AutomaticConvictionTime = AutomaticConvictionTime.TotalSeconds;
        dbitem.GuardianDiscordChannel = DiscordChannelId;
        FMDB.Context.LegalAuthoritiyRooms.RemoveRange(dbitem.LegalAuthorityRooms);
        foreach (IRoom room in RoomLocations)
        {
            dbitem.LegalAuthorityRooms.Add(new LegalAuthorityRooms { LegalAuthority = dbitem, RoomId = room.Id });
        }

        FMDB.Context.LegalAuthorityJailRooms.RemoveRange(dbitem.LegalAuthorityJailRooms);
        foreach (IRoom room in JailLocations)
        {
            dbitem.LegalAuthorityJailRooms.Add(new LegalAuthorityJailRoom
            { LegalAuthority = dbitem, RoomId = room.Id });
        }

        FMDB.Context.LegalAuthoritiesZones.RemoveRange(dbitem.LegalAuthoritiesZones);
        foreach (IZone zone in _enforcementZones)
        {
            dbitem.LegalAuthoritiesZones.Add(new LegalAuthoritiesZones { LegalAuthority = dbitem, ZoneId = zone.Id });
        }

        Changed = false;
    }

    public void LoadPatrols()
    {
        Models.LegalAuthority dbitem = FMDB.Context.LegalAuthorities.Find(Id);
        foreach (Models.Patrol patrol in dbitem.Patrols)
        {
            _patrols.Add(new Patrol(patrol, this));
        }
    }

    public void Delete()
    {
        // TODO - aborting patrols in progress
        if (Changed)
        {
            Gameworld.SaveManager.Abort(this);
        }

        using (new FMDB())
        {
            Gameworld.SaveManager.Flush();
            Models.LegalAuthority dbitem = FMDB.Context.LegalAuthorities.Find(Id);
            if (dbitem != null)
            {
                FMDB.Context.LegalAuthorities.Remove(dbitem);
                FMDB.Context.SaveChanges();
            }
        }
    }

    public override string FrameworkItemType => "LegalAuthority";
    public ICurrency Currency { get; protected set; }

    private readonly List<ILaw> _laws = new();
    public IEnumerable<ILaw> Laws => _laws;
    private readonly CollectionDictionary<CrimeTypes, ILaw> _lawLookup = new();
    private readonly CollectionDictionary<long, ICrime> _knownCrimesLookup = new();
    private readonly CollectionDictionary<long, ICrime> _unknownCrimesLookup = new();
    private readonly CollectionDictionary<long, ICrime> _resolvedCrimesLookup = new();

    private readonly DecimalCounter<long> _finesOwed = new();
    private readonly HashSet<long> _changedFineBalances = [];
    private readonly Dictionary<long, MudDateTime> _finePaymentDueDates = new();
    private readonly HashSet<ICrime> _knownCrimes = new();
    public IEnumerable<ICrime> KnownCrimes => _knownCrimes;

    private readonly HashSet<ICrime> _staleCrimes = new();
    public IEnumerable<ICrime> StaleCrimes => _staleCrimes;

    private readonly HashSet<ICrime> _unknownCrimes = new();
    public IEnumerable<ICrime> UnknownCrimes => _unknownCrimes;

    private readonly HashSet<ICrime> _resolvedCrimes = new();
    public IEnumerable<ICrime> ResolvedCrimes => _resolvedCrimes;

    public bool PlayersKnowTheirCrimes { get; set; }
    public ulong? DiscordChannelId { get; set; }
    public IBankAccount BankAccount { get; set; }
    public decimal CashBalance => VirtualCashLedger.Balance(this, Currency);
    public bool AutomaticallyConvict { get; set; }
    public TimeSpan AutomaticConvictionTime { get; set; }

    #region Calculation Helpers
    internal void CalculateLawLookup()
    {
        _lawLookup.Clear();
        foreach (ILaw law in _laws)
        {
            _lawLookup.Add(law.CrimeType, law);
        }
    }

    private void CalculateKnownCrimeLookup()
    {
        _knownCrimesLookup.Clear();
        foreach (ICrime crime in _knownCrimes)
        {
            _knownCrimesLookup.Add(crime.CriminalId, crime);
        }
    }

    private void CalculateUnknownCrimeLookup()
    {
        _unknownCrimesLookup.Clear();
        foreach (ICrime crime in _unknownCrimes)
        {
            _unknownCrimesLookup.Add(crime.CriminalId, crime);
        }
    }

    private void CalculateResolvedCrimesLookup()
    {
        _resolvedCrimesLookup.Clear();
        foreach (ICrime crime in _resolvedCrimes)
        {
            _resolvedCrimesLookup.Add(crime.CriminalId, crime);
        }
    }
    #endregion

    #region Heartbeats
    public void LegalHeartbeat()
    {
        MudDateTime now = EnforcementZones.FirstOrDefault()?.DateTime() ?? Gameworld.Calendars.First().CurrentDateTime;
		CheckRemandHolds();
        SentencingHeartbeat(now);
        BailHeartbeat(now);
        CustodialSentencesHeartbeat(now);
    }

	private void CheckRemandHolds()
	{
		if (PrisonReleaseLocation is null || PrisonerBelongingsStorageLocation is null)
		{
			return;
		}

		// A law edit can leave only summonses, even in a court with no automated sentencing.
		// Take a snapshot because a release prog can also move other occupants.
		foreach (var prisoner in RoomLocations.SelectMany(room => room.Characters).ToList())
		{
			if (!this.IsInRemandRoom(prisoner) ||
			    (JailLocation is null && PrisonLocation is null && prisoner.AffectedBy<ServingCustodialSentence>(this)))
			{
				continue;
			}

			CheckCharacterForCustodyChanges(prisoner);
		}
	}

    private void CustodialSentencesHeartbeat(MudDateTime now)
    {
        // Check for custodial sentences ending
        List<ICharacter> custodial = Gameworld.Actors.Where(x => x.AffectedBy<ServingCustodialSentence>(this)).ToList();
        foreach (ICharacter prisoner in custodial)
        {
            ServingCustodialSentence custodialEffect =
                prisoner.EffectsOfType<ServingCustodialSentence>(x => x.LegalAuthority == this).First();
            if (custodialEffect.ReleaseDate > now)
            {
                continue;
            }

            prisoner.RemoveEffect(custodialEffect, true);
            ReleaseCharacterToFreedom(prisoner);
            // Notify Discord
            // Notify enforcers
        }
    }

    private void BailHeartbeat(MudDateTime now)
    {
        // Check for bail skippers
        List<ICharacter> bailed = KnownCrimes.Where(x => x.BailPosted).Select(x => x.Criminal).Distinct().ToList();
        foreach (ICharacter criminal in bailed)
        {
            OnBail bailEffect = criminal.EffectsOfType<OnBail>(x => x.LegalAuthority == this).FirstOrDefault();
            if (bailEffect is null)
            {
                continue;
            }

            if (bailEffect.ReturnDueDate > now)
            {
                continue;
            }

            _ = CheckPossibleCrime(criminal, CrimeTypes.ViolateBail, null, null, "").Any();

            EndBail(criminal, forfeited: true);

            // Notify Discord
            // Notify enforcers
        }
    }

    private void SentencingHeartbeat(MudDateTime now)
    {
        // Municipal hearings own this authority's findings and custody deadlines.
        if (MunicipalService.ControlsJustice(Gameworld, this)) return;
        if (AutomaticallyConvict)
        {
            // If we have a judge on duty, use the judge
            if (Patrols.Any(x => x.PatrolStrategy.Name == "Judge"))
            {
                return;
            }

            foreach (ICharacter criminal in KnownCrimes.Where(x => x.EligableForAutomaticConviction()).Select(x => x.Criminal)
                                                .Distinct().ToList())
            {
                AwaitingSentencing awaitingEffect = criminal.EffectsOfType<AwaitingSentencing>(x => x.LegalAuthority == this)
                                             .FirstOrDefault();
                if (awaitingEffect is null)
                {
                    continue;
                }

                if (criminal.AffectedBy<OnBail>(this) ||
                    criminal.AffectedBy<OnTrial>(this) ||
                    !this.IsInRemandRoom(criminal))
                {
                    continue;
                }

                if (now - awaitingEffect.ArrestTime < AutomaticConvictionTime)
                {
                    continue;
                }

                var crimes = this.AutomaticTrialCharges(criminal);
                if (crimes.Count == 0)
                {
                    continue;
                }

                foreach (ICrime crime in crimes)
                {
                    PunishmentResult crimeResult = crime.Law.PunishmentStrategy.GetResult(criminal, crime);
                    crime.Convict(null, crimeResult, "Automatic conviction by the system");
                }

                criminal.RemoveAllEffects<AwaitingSentencing>(x => x.LegalAuthority == this);
				CompleteAutomaticSentencing(criminal);
            }
        }
    }
    #endregion

    #region Helper Methods
	internal void CompleteAutomaticSentencing(ICharacter criminal)
	{
		if (criminal.EffectsOfType<AwaitingExecution>(x => x.LegalAuthority == this).Any()) return;
		if (criminal.EffectsOfType<ServingCustodialSentence>(x => x.LegalAuthority == this).Any())
		{
			SendCharacterToPrison(criminal);
			return;
		}
		ReleaseCharacterToFreedom(criminal);
	}

    public void ConvictCrime(ICharacter criminal, ICrime crime, PunishmentResult result)
    {
		LoanService.AfterCommit(() => (crime as Crime)?.CancelPendingWitnessReports());
        MudDateTime now = EnforcementZones.FirstOrDefault()?.DateTime() ?? Gameworld.Calendars.First().CurrentDateTime;
        var criminalIdentityId = CharacterInstanceIdentityComparer.IdentityId(criminal);
        if (LoanService.GuardingSettlement)
        {
            var wasKnown = _knownCrimes.Contains(crime);
            var wasResolved = _resolvedCrimes.Contains(crime);
            var oldFine = _finesOwed[criminalIdentityId];
            var wasDirty = _changedFineBalances.Contains(criminalIdentityId);
            var hadDue = _finePaymentDueDates.TryGetValue(criminalIdentityId, out var oldDue);
            var oldSentence = criminal.EffectsOfType<ServingCustodialSentence>(x => x.LegalAuthority == this).FirstOrDefault();
            var oldLength = oldSentence?.TotalTime ?? TimeSpan.Zero;
            var oldRelease = oldSentence?.ReleaseDate;
            var oldBond = criminal.EffectsOfType<GoodBehaviourBond>(x => x.Authority == this).FirstOrDefault();
            var oldBondLength = oldBond?.OriginalLength;
            var oldBondUntil = oldBond?.DateUntil;
            var oldExecution = criminal.EffectsOfType<AwaitingExecution>(x => x.LegalAuthority == this).FirstOrDefault();
            LoanService.OnRollback(() =>
            {
                if (wasKnown) { _knownCrimes.Add(crime); _knownCrimesLookup.Add(criminalIdentityId, crime); }
                if (!wasResolved) { _resolvedCrimes.Remove(crime); _resolvedCrimesLookup.Remove(criminalIdentityId, crime); }
                _finesOwed[criminalIdentityId] = oldFine;
                if (wasDirty) _changedFineBalances.Add(criminalIdentityId); else _changedFineBalances.Remove(criminalIdentityId);
                if (hadDue) _finePaymentDueDates[criminalIdentityId] = oldDue; else _finePaymentDueDates.Remove(criminalIdentityId);
                foreach (var effect in criminal.EffectsOfType<ServingCustodialSentence>(x => x.LegalAuthority == this).ToArray())
                {
                    if (!ReferenceEquals(effect, oldSentence)) criminal.RemoveEffect(effect, true);
                    else if (oldRelease is not null) { effect.TotalTime = oldLength; effect.ReleaseDate = oldRelease; effect.Changed = true; }
                }
                foreach (var effect in criminal.EffectsOfType<GoodBehaviourBond>(x => x.Authority == this).ToArray())
                {
                    if (!ReferenceEquals(effect, oldBond)) criminal.RemoveEffect(effect, true);
                    else if (oldBondLength is not null && oldBondUntil is not null) effect.RestoreLength(oldBondLength, oldBondUntil);
                }
                foreach (var effect in criminal.EffectsOfType<AwaitingExecution>(x => x.LegalAuthority == this).ToArray())
                    if (!ReferenceEquals(effect, oldExecution)) criminal.RemoveEffect(effect, true);
                Changed = true;
            });
        }
        _knownCrimes.Remove(crime);
        _knownCrimesLookup.Remove(criminalIdentityId, crime);
        _resolvedCrimes.Add(crime);
        _resolvedCrimesLookup.Add(criminalIdentityId, crime);

        if (result.Fine > 0)
        {
            _finesOwed[criminalIdentityId] += result.Fine;
            _changedFineBalances.Add(criminalIdentityId);
            if (!_finePaymentDueDates.ContainsKey(criminalIdentityId))
            {
                _finePaymentDueDates[criminalIdentityId] = now + MudTimeSpan.FromMonths(1);
            }

            Changed = true;
        }

        if (result.CustodialSentence > MudTimeSpan.Zero)
        {
            ServingCustodialSentence servingEffect = criminal.EffectsOfType<ServingCustodialSentence>(x => x.LegalAuthority == this)
                                        .FirstOrDefault();
            if (servingEffect == null)
            {
                servingEffect = new ServingCustodialSentence(criminal, this, result.CustodialSentence,
                    now + result.CustodialSentence);
                criminal.AddEffect(servingEffect);
            }
            else
            {
                servingEffect.ExtendSentence(result.CustodialSentence);
            }
        }

        // Good Behaviour Bond
        if (result.GoodBehaviourBondLength > MudTimeSpan.Zero)
        {
            GoodBehaviourBond bondEffect = criminal.EffectsOfType<GoodBehaviourBond>(x => x.Authority == this).FirstOrDefault();
            if (bondEffect is null)
            {
                bondEffect = new GoodBehaviourBond(criminal, this, result.GoodBehaviourBondLength);
                criminal.AddEffect(bondEffect);
            }
            else
            {
                bondEffect.AddLengthToBond(result.GoodBehaviourBondLength);
            }
        }

        if (result.Execution)
        {
            AwaitingExecution executionEffect = criminal.EffectsOfType<AwaitingExecution>(x => x.LegalAuthority == this).FirstOrDefault();
            if (executionEffect is null)
            {
                executionEffect = new AwaitingExecution(criminal, this, now + MudTimeSpan.FromDays(1));
                criminal.AddEffect(executionEffect);
            }
        }
    }

    public void ConvictAllKnownCrimes(ICharacter criminal, ICharacter judge)
    {
        if (MunicipalService.ControlsJustice(Gameworld, this)) return;
        List<ICrime> crimes = KnownCrimesForIndividual(criminal).ToList();
        if (crimes.Any(DocumentaryRegistry.ManualOnly)) return;
        PunishmentResult result = new();
        foreach (ICrime crime in crimes)
        {
            PunishmentResult crimeResult = crime.Law.PunishmentStrategy.GetResult(criminal, crime);
            result += crimeResult;
            crime.Convict(judge, crimeResult, "Automatic conviction by the system");
        }

        criminal.RemoveAllEffects<AwaitingSentencing>(x => x.LegalAuthority == this);
        criminal.RemoveAllEffects<OnTrial>(x => x.LegalAuthority == this);
    }

    public void CheckCharacterForCustodyChanges(ICharacter criminal)
    {
        AwaitingSentencing effect = criminal.EffectsOfType<AwaitingSentencing>(x => x.LegalAuthority == this).FirstOrDefault();
        if (effect is not null && !KnownCrimesForIndividual(criminal).Any(x => x.CanSupportRemand() &&
                !MunicipalService.IsReleasedOnSummons(Gameworld, x)) &&
            !criminal.AffectedBy<OnTrial>(this) && !criminal.AffectedBy<OnBail>(this))
        {
            criminal.RemoveEffect(effect, true);
            CompleteAutomaticSentencing(criminal);
        }
    }

    public void IncarcerateCriminal(ICharacter criminal)
    {
        var charges = KnownCrimesForIndividual(criminal).Where(x => x.CanSupportRemand() &&
            !MunicipalService.IsReleasedOnSummons(Gameworld, x)).ToList();
        if (charges.Count == 0 || !MunicipalService.BeginJusticeCustody(Gameworld, this, criminal))
        {
            return;
        }

        foreach (ICrime crime in charges)
        {
            crime.HasBeenEnforced = true;
        }

        List<IGameItem> items = new();
        foreach (IGameItem item in criminal.Body.WornItems.ToArray())
        {
            items.Add(item);
            criminal.Body.Take(item);
        }

        foreach (IGameItem item in criminal.Body.HeldOrWieldedItems.ToArray())
        {
            items.Add(item);
            criminal.Body.Take(item);
        }

        if (items.Any())
        {
            IGameItem bundle =
                PrisonerBelongingsStorageLocation.GameItems.FirstOrDefault(x =>
                    x.AffectedBy<PrisonerBelongings>(criminal));
            if (bundle is null)
            {
                bundle = GameItems.Prototypes.PileGameItemComponentProto.CreateNewBundle(items);
                Gameworld.Add(bundle);
                bundle.AddEffect(new PrisonerBelongings(bundle, criminal));
                PrisonerBelongingsStorageLocation.Insert(bundle, true);
                bundle.SetEmote(new Emote(
                    $"marked as the property of {criminal.CurrentName.GetName(NameStyle.FullWithNickname)}", bundle));
            }
            else
            {
                IContainer container = bundle.GetItemType<IContainer>();
                foreach (IGameItem item in items)
                {
                    container.Put(criminal, item);
                }
            }
        }

        IRoom room = RoomLocations.GetRandomElement();
        criminal.Movement?.CancelForMoverOnly(criminal);
        criminal.RemoveAllEffects(x => x.IsEffectType<IActionEffect>());
        criminal.Location.Leave(criminal);
        criminal.RoomLayer = RoomLayer.GroundLevel;
        room.Enter(criminal);
        OnPrisonerHeld?.Execute(criminal);
        criminal.Body.Look(true);
        EndBail(criminal);
        if (!criminal.AffectedBy<AwaitingSentencing>(this))
        {
            criminal.AddEffect(new AwaitingSentencing(criminal, this, criminal.Location.DateTime()));
        }

        HandleDiscordNotificationOfIncarceration(criminal);
        // Notify enforcers
    }

    public void SendCharacterToHoldingRoom(ICharacter criminal)
    {
        criminal.Movement?.CancelForMoverOnly(criminal);
        criminal.RemoveAllEffects(x => x.IsEffectType<IActionEffect>());
        criminal.OutputHandler.Handle(new EmoteOutput(
            new Emote(Gameworld.GetStaticString("SendCharacterToHoldingCellEmoteOrigin"), criminal, criminal),
            flags: OutputFlags.SuppressSource));
        criminal.OutputHandler.Send(
            new EmoteOutput(new Emote(Gameworld.GetStaticString("SendCharacterToHoldingCellEmoteSelf"), criminal,
                criminal)));
        criminal.Location.Leave(criminal);
        criminal.RoomLayer = RoomLayer.GroundLevel;
        IRoom room = RoomLocations.OrderBy(x => x.Characters.Count()).First();
        room.Enter(criminal);
        OnPrisonerImprisoned?.Execute(criminal);
        criminal.OutputHandler.Handle(new EmoteOutput(
            new Emote(Gameworld.GetStaticString("SendCharacterToHoldingCellEmoteDestination"), criminal, criminal),
            flags: OutputFlags.SuppressSource));
        criminal.Body.Look(true);
        HandleDiscordNotificationOfIncarceration(criminal);
    }

    public void SendCharacterToPrison(ICharacter criminal)
    {
        criminal.Movement?.CancelForMoverOnly(criminal);
        criminal.RemoveAllEffects(x => x.IsEffectType<IActionEffect>());
        criminal.OutputHandler.Handle(new EmoteOutput(
            new Emote(Gameworld.GetStaticString("SendCharacterToPrisonEmoteOrigin"), criminal, criminal),
            flags: OutputFlags.SuppressSource));
        criminal.OutputHandler.Send(
            new EmoteOutput(new Emote(Gameworld.GetStaticString("SendCharacterToPrisonEmoteSelf"), criminal,
                criminal)));
        criminal.Location.Leave(criminal);
        criminal.RoomLayer = RoomLayer.GroundLevel;
        (JailLocation ?? PrisonLocation).Enter(criminal);
        OnPrisonerImprisoned?.Execute(criminal);
        criminal.OutputHandler.Handle(new EmoteOutput(
            new Emote(Gameworld.GetStaticString("SendCharacterToPrisonEmoteDestination"), criminal, criminal),
            flags: OutputFlags.SuppressSource));
        criminal.Body.Look(true);
        HandleDiscordNotificationOfImprisonment(criminal,
            criminal.EffectsOfType<ServingCustodialSentence>().First().TotalTime.Describe());
    }

    public void ReleaseCharacterToFreedom(ICharacter criminal)
    {
        criminal.Movement?.CancelForMoverOnly(criminal);
        criminal.RemoveAllEffects(x => x.IsEffectType<IActionEffect>());
        criminal.Location.Leave(criminal);
        criminal.RoomLayer = RoomLayer.GroundLevel;
        PrisonReleaseLocation.Enter(criminal);
        OnPrisonerReleased?.Execute(criminal);
        var storage = PrisonerBelongingsStorageLocation;
        var release = PrisonReleaseLocation;
        var bundle = storage.GameItems.FirstOrDefault(x => x.AffectedBy<PrisonerBelongings>(criminal));
        if (bundle is not null)
        {
            // Ordinary pickup checks reach. Move the bundle out of the store first so a
            // prisoner who cannot carry it still has exactly one bundle at the release point.
            if (storage != release)
            {
                storage.Extract(bundle);
                bundle.RoomLayer = criminal.RoomLayer;
                release.Insert(bundle, true);
            }

            if (criminal.Body.CanGet(bundle, 0))
            {
                criminal.Body.Get(bundle, silent: true);
            }
        }

        criminal.Body.Look(true);
        HandleDiscordNotificationOfRelease(criminal);
    }

    public void CalculateAndSetBail(ICharacter criminal)
    {
		foreach (var (crime, amount) in this.QuoteBail(criminal))
		{
			crime.CalculatedBail = amount;
			crime.BailPosted = true;
		}
    }

    public void EndBail(ICharacter criminal, bool forfeited = false)
    {
        criminal.RemoveAllEffects<OnBail>(x => x.LegalAuthority == this, true);
        // Surrender any bail payments
        foreach (ICrime crime in KnownCrimesForIndividual(criminal))
        {
            if (crime.BailPosted)
            {
				if (forfeited && crime.CalculatedBail > 0M)
				{
					Gameworld.EconomyAnalytics?.RecordActivity(new EconomicActivityEvent(
						EconomicActivityType.LegalPayment, EconomicVolumeClassification.None,
						Currency.Id, crime.CalculatedBail, null, criminal.Id, criminal.FrameworkItemType,
						Id, FrameworkItemType, crime.Id, "Crime",
						$"Posted bail forfeited for {crime.Name}; liability released by {Name}"));
				}
                crime.BailPosted = false;
                crime.CalculatedBail = 0.0M;
            }
        }
    }

    // The caller owns the FMDB scope and commit, including a court receipt when appropriate.
    internal void StageFineBalance(FuturemudDatabaseContext context, long characterId)
    {
        var balances = context.LegalAuthorityFines;
        var row = balances.Find(Id, characterId);
        var amount = _finesOwed[characterId];
        if (amount <= 0.0M)
        {
            if (row is not null) balances.Remove(row);
            return;
        }

        if (row is null)
        {
            row = new LegalAuthorityFine { LegalAuthorityId = Id, CharacterId = characterId };
            balances.Add(row);
        }
        row.FinesOwned = amount;
        row.PaymentRequiredBy = _finePaymentDueDates[characterId].GetDateTimeString();
    }

    public (decimal Fine, MudDateTime DueDate) FinesOwed(ICharacter criminal)
    {
        var criminalIdentityId = CharacterInstanceIdentityComparer.IdentityId(criminal);
        if (_finesOwed[criminalIdentityId] == 0.0M)
        {
            return (0.0M, MudDateTime.Never);
        }

        return (_finesOwed[criminalIdentityId], _finePaymentDueDates[criminalIdentityId]);
    }

    public void PayFine(ICharacter criminal, ICrime crime)
    {
        if (crime.FineRecorded <= 0.0M || crime.FineHasBeenPaid)
        {
            return;
        }

        VirtualCashLedger.CreditBankOrVirtual(this, Currency, crime.FineRecorded, criminal, criminal, "Fine",
            $"Fine paid for crime #{crime.Id} by {criminal.PersonalName.GetName(NameStyle.FullName)}", BankAccount,
            crime.TimeOfCrime);
		Gameworld.EconomyAnalytics?.RecordActivity(new EconomicActivityEvent(
			EconomicActivityType.LegalPayment, EconomicVolumeClassification.GeneralTransfer,
			Currency.Id, crime.FineRecorded, null,
			criminal.Id, criminal.FrameworkItemType, Id, FrameworkItemType,
			crime.Id, "Crime", $"Fine paid for {crime.Name} to {Name}"));

        crime.FineHasBeenPaid = true;
        var identity = CharacterInstanceIdentityComparer.IdentityId(criminal);
        _finesOwed[identity] -= crime.FineRecorded;
        if (_finesOwed[identity] <= 0.0M) _finePaymentDueDates.Remove(identity);
        _changedFineBalances.Add(identity);
        Changed = true;
    }

    public IEnumerable<ICrime> CheckPossibleCrime(ICharacter criminal, CrimeTypes crime, ICharacter victim,
        IGameItem item, string additionalInformation)
    {
        return CheckPossibleCrime(criminal, crime, victim, item, additionalInformation, null, true);
    }

    public IEnumerable<ICrime> CheckPossibleCrime(ICharacter criminal, CrimeTypes crime, ICharacter victim,
        IGameItem item, string additionalInformation, IEnumerable<ICharacter> explicitWitnesses, bool notifyVictim)
    {
        return CheckPossibleCrime(criminal, crime, victim, item, additionalInformation, explicitWitnesses, notifyVictim,
            criminal.Location);
    }

    public IEnumerable<ICrime> CheckPossibleCrime(ICharacter criminal, CrimeTypes crime, ICharacter victim,
        IGameItem item, string additionalInformation, IEnumerable<ICharacter> explicitWitnesses, bool notifyVictim,
        IRoom crimeLocation)
    {
		if (RuntimeSideEffectContext.IsCrimeCreationSuppressed)
		{
			return Enumerable.Empty<ICrime>();
		}

        if (criminal.IsAdministrator())
        {
            return Enumerable.Empty<ICrime>();
        }

        IRoom location = crimeLocation ?? criminal.Location;
        if (!EnforcementZones.Contains(location.Zone))
        {
            return Enumerable.Empty<ICrime>();
        }

        List<ICrime> crimes = new();
        foreach (ILaw law in _lawLookup[crime])
        {
            if (!law.CanBeAppliedAutomatically || DocumentaryRegistry.Manages(law))
            {
                continue;
            }

            if (!law.IsCrime(criminal, victim, item, additionalInformation))
            {
                continue;
            }

            var criminalIdentityId = CharacterInstanceIdentityComparer.IdentityId(criminal);
            if (ShouldSuppressAutomaticRepeatCrime(law,
                    _unknownCrimesLookup[criminalIdentityId].Concat(_knownCrimesLookup[criminalIdentityId]), victim,
                    item, location, RuntimeClock.UtcNow))
            {
                continue;
            }

            List<ICharacter> witnesses = explicitWitnesses is null
	                ? location.CharactersInSpatialVicinity(criminal).Except(criminal)
                          .Where(x => x.CanSee(criminal)).ToList()
                : explicitWitnesses.Except(criminal).Distinct().ToList();
            Crime newCrime = new(criminal, victim, witnesses, law, item, additionalInformation, location);
            _unknownCrimes.Add(newCrime);
            _unknownCrimesLookup.Add(criminalIdentityId, newCrime);
            Gameworld.Add(newCrime);
			Gameworld.MediaChannelService?.CaptureCrime(newCrime);
            MudSharp.RPG.AIStorytellers.AIStoryteller.HandleCrimeCommittedInRoomEvent(newCrime);
            foreach (ICharacter witness in witnesses)
            {
                witness.HandleEvent(Events.EventType.WitnessedCrime, criminal, victim, witness, newCrime);
            }

            if (notifyVictim)
            {
                victim?.HandleEvent(Events.EventType.VictimOfCrime, criminal, victim, newCrime);
            }
            Changed = true;
            crimes.Add(newCrime);
        }

        return crimes;
    }

    internal static bool ShouldSuppressAutomaticRepeatCrime(ILaw law, IEnumerable<ICrime> existingCrimes,
        ICharacter victim, IGameItem item, IRoom location, DateTime now)
    {
        bool suppressViolentEncounterRepeats = law.CrimeType.IsViolentCrime() && victim is not null;
        if (!law.DoNotAutomaticallyApplyRepeats && !suppressViolentEncounterRepeats)
        {
            return false;
        }

        long? victimId = victim is null ? null : CharacterInstanceIdentityComparer.IdentityId(victim);
        return existingCrimes.Any(x =>
            IsRepeatCrimeMatch(law, x, victimId, item, location, now, suppressViolentEncounterRepeats));
    }

    private static bool IsRepeatCrimeMatch(ILaw law, ICrime existingCrime, long? victimId, IGameItem item,
        IRoom location, DateTime now, bool suppressViolentEncounterRepeats)
    {
        if (existingCrime.Law?.Id != law.Id)
        {
            return false;
        }

        TimeSpan age = now - existingCrime.RealTimeOfCrime;
        if (age < TimeSpan.Zero || age >= AutomaticRepeatSuppressionWindow)
        {
            return false;
        }

        if (existingCrime.VictimId != victimId)
        {
            return false;
        }

        if (suppressViolentEncounterRepeats)
        {
            return true;
        }

        if (!SameCrimeItem(existingCrime, item))
        {
            return false;
        }

        return SameCrimeLocation(existingCrime.CrimeLocation, location);
    }

    private static bool SameCrimeItem(ICrime existingCrime, IGameItem item)
    {
        return item is null
            ? existingCrime.ThirdPartyId is null
            : existingCrime.ThirdPartyId == item.Id &&
              string.Equals(existingCrime.ThirdPartyFrameworkItemType, item.FrameworkItemType,
                  StringComparison.OrdinalIgnoreCase);
    }

    private static bool SameCrimeLocation(IRoom existingLocation, IRoom location)
    {
        return existingLocation is null || location is null
            ? existingLocation is null && location is null
            : existingLocation == location || existingLocation.Id == location.Id;
    }

    public bool WouldBeACrime(ICharacter criminal, CrimeTypes crime, ICharacter victim, IGameItem item,
        string additionalInformation)
    {
        return WouldBeACrimeAtLocation(criminal, crime, victim, item, additionalInformation, criminal.Location);
    }

    public bool WouldBeACrimeAtLocation(ICharacter criminal, CrimeTypes crime, ICharacter victim, IGameItem item,
        string additionalInformation, IRoom crimeLocation)
    {
        IRoom location = crimeLocation ?? criminal.Location;
        if (!EnforcementZones.Contains(location.Zone))
        {
            return false;
        }

        foreach (ILaw law in _lawLookup[crime])
        {
            if (!law.CanBeAppliedAutomatically || DocumentaryRegistry.Manages(law))
            {
                continue;
            }

            if (!law.IsCrime(criminal, victim, item, additionalInformation))
            {
                continue;
            }

            return true;
        }

        return false;
    }

    public ILegalClass GetLegalClass(ICharacter character)
    {
        return _legalClasses.OrderByDescending(x => x.LegalClassPriority)
                            .ThenBy(x => x.Id)
                            .First(x => x.IsMemberOfClass(character));
    }

    public IEnforcementAuthority GetEnforcementAuthority(ICharacter character)
    {
        return _enforcementAuthorities.OrderByDescending(x => x.Priority)
                                      .FirstOrDefault(x => x.HasAuthority(character));
    }

    public void AccuseCrime(ICrime crime)
    {
        _knownCrimes.Add(crime);
        _knownCrimesLookup.Add(crime.CriminalId, crime);
        Gameworld.Add(crime);
        Changed = true;
    }

    public void RemoveCrime(ICrime crime)
    {
		(crime as Crime)?.CancelPendingWitnessReports();
        _knownCrimes.Remove(crime);
        _unknownCrimes.Remove(crime);
        _resolvedCrimes.Remove(crime);
        _staleCrimes.Remove(crime);
        _knownCrimesLookup[crime.CriminalId].Remove(crime);
        _unknownCrimesLookup[crime.CriminalId].Remove(crime);
        _resolvedCrimesLookup[crime.CriminalId].Remove(crime);

        foreach (IPatrol patrol in Patrols)
        {
            if (patrol.ActiveEnforcementCrime == crime)
            {
                patrol.InvalidateActiveCrime();
            }
        }
    }

    public void FinaliseCrime(ICrime crime)
    {
		(crime as Crime)?.CancelPendingWitnessReports();
        _knownCrimes.Remove(crime);
        _knownCrimesLookup[crime.CriminalId].Remove(crime);
        _unknownCrimes.Remove(crime);
        _unknownCrimesLookup[crime.CriminalId].Remove(crime);
        _resolvedCrimes.Add(crime);
        _resolvedCrimesLookup.Add(crime.CriminalId, crime);
        _staleCrimes.Remove(crime);
        Changed = true;
    }

    public void ReportCrime(ICrime crime, ICharacter witness, bool identityKnown, double reliability)
    {
		if (_resolvedCrimes.Contains(crime) || crime.HasBeenFinalised ||
		    DocumentaryRegistry.Manages(crime.Law) && !_knownCrimes.Contains(crime)) return;
		if (witness is not null && crime.WitnessMemories.Any(x => x.Kind == CrimeWitnessSourceKind.Character &&
		    x.SourceId == CharacterInstanceIdentityComparer.IdentityId(witness) && !x.CanRecall(RuntimeClock.UtcNow))) return;
		ReportCrimeCore(crime, witness, identityKnown, reliability);
		if (witness is not null)
		{
			foreach (var memory in crime.WitnessMemories.Where(x => x.Kind == CrimeWitnessSourceKind.Character &&
			         x.SourceId == CharacterInstanceIdentityComparer.IdentityId(witness)))
			{
				memory.ReportDelivered = true;
				memory.IdentityKnown |= identityKnown;
				memory.Reliability = Math.Max(memory.Reliability, Math.Clamp(reliability, 0.0, 1.0));
				crime.Changed = true;
			}
		}
	}

	public void ReportVirtualCrime(ICrime crime, CrimeWitnessMemory source)
	{
		if (DocumentaryRegistry.Manages(crime.Law) && !_knownCrimes.Contains(crime)) return;
		if (source.Kind != CrimeWitnessSourceKind.Virtual || !crime.WitnessMemories.Contains(source) ||
		    source.ReportDelivered || !source.CanRecall(RuntimeClock.UtcNow) || crime.HasBeenFinalised) return;
		ReportCrimeCore(crime, null, source.IdentityKnown, source.Reliability);
	}

	private void ReportCrimeCore(ICrime crime, ICharacter witness, bool identityKnown, double reliability)
	{

        if (_resolvedCrimes.Contains(crime))
        {
            return;
        }

        crime.RecordInvestigationEvidence(witness, reliability, identityKnown);

        Changed = true;

        if (_knownCrimes.Contains(crime))
        // Only solidify identity and/or correct reliability
        {
            return;
        }

        _knownCrimes.Add(crime);
        _unknownCrimes.Remove(crime);
        _staleCrimes.Remove(crime);
        crime.TimeOfReport = crime.CrimeLocation?.DateTime() ??
                             witness?.Location?.DateTime() ?? EnforcementZones.First().DateTime();
        if (crime.AccuserId == null)
        {
            crime.AccuserId = witness is null ? null : CharacterInstanceIdentityComparer.IdentityId(witness);
        }

        _knownCrimesLookup.Add(crime.CriminalId, crime);
        _unknownCrimesLookup.Remove(crime.CriminalId, crime);
        crime.IsKnownCrime = true;
    }

    public IEnumerable<ICrime> KnownCrimesForIndividual(ICharacter character)
    {
        // TODO - compare characteristics
        return _knownCrimesLookup[CharacterInstanceIdentityComparer.IdentityId(character)];
    }

    public IEnumerable<ICrime> UnknownCrimesForIndividual(ICharacter character)
    {
        return _unknownCrimesLookup[CharacterInstanceIdentityComparer.IdentityId(character)];
    }

    public IEnumerable<ICrime> ResolvedCrimesForIndividual(ICharacter individual)
    {
        return _resolvedCrimesLookup[CharacterInstanceIdentityComparer.IdentityId(individual)];
    }
    #endregion

    #region Laws
    public void AddLaw(ILaw law)
    {
        Gameworld.Add(law);
        _laws.Add(law);
        Changed = true;
        CalculateLawLookup();
    }

    public void RemoveLaw(ILaw law)
    {
        if (!_laws.Remove(law))
        {
            return;
        }

        Gameworld.Destroy(law);
        Changed = true;
        CalculateLawLookup();
    }
    #endregion

    #region Enforcement Authorities

    private readonly List<IEnforcementAuthority> _enforcementAuthorities = new();
    public IEnumerable<IEnforcementAuthority> EnforcementAuthorities => _enforcementAuthorities;

    public void AddEnforcementAuthority(IEnforcementAuthority authority)
    {
        _enforcementAuthorities.Add(authority);
        Changed = true;
    }

    public void RemoveEnforcementAuthority(IEnforcementAuthority authority)
    {
        _enforcementAuthorities.Remove(authority);
        Changed = true;
    }

    #endregion

    #region EnforcementZones

    private readonly List<IZone> _enforcementZones = new();
    public IEnumerable<IZone> EnforcementZones => _enforcementZones;

    public void AddEnforcementZone(IZone zone)
    {
        _enforcementZones.Add(zone);
        Changed = true;
    }

    public void RemoveEnforcementZone(IZone zone)
    {
        _enforcementZones.Remove(zone);
        Changed = true;
    }
    #endregion

    #region Legal Classes
    private readonly List<ILegalClass> _legalClasses = new();
    public IEnumerable<ILegalClass> LegalClasses => _legalClasses;

    public void AddLegalClass(ILegalClass item)
    {
        Gameworld.Add(item);
        _legalClasses.Add(item);
        Changed = true;
    }

    public void RemoveLegalClass(ILegalClass item)
    {
        if (!_legalClasses.Remove(item))
        {
            return;
        }

        Gameworld.Destroy(item);
        Changed = true;
    }
    #endregion

    #region Patrol Routes
    private readonly List<IPatrolRoute> _patrolRoutes = new();
    public IEnumerable<IPatrolRoute> PatrolRoutes => _patrolRoutes;

    public void AddPatrolRoute(IPatrolRoute route)
    {
        _patrolRoutes.Add(route);
        Changed = true;
    }

    public void RemovePatrolRoute(IPatrolRoute route)
    {
        _patrolRoutes.Remove(route);
        Changed = true;
    }


    #endregion

    #region Location Properties
    public IRoom PreparingLocation
    {
        get => _preparingLocation;

        set
        {
            _preparingLocation?.RoomProposedForDeletion -= PreparingLocation_RoomProposedForDeletion;
            _preparingLocation = value;
            if (_preparingLocation is not null)
            {
                _preparingLocation.RoomProposedForDeletion -= PreparingLocation_RoomProposedForDeletion;
                _preparingLocation.RoomProposedForDeletion += PreparingLocation_RoomProposedForDeletion;
            }
        }
    }

    private void PreparingLocation_RoomProposedForDeletion(IRoom room, ProposalRejectionResponse response)
    {
        response.RejectWithReason($"That room is a preparing location for patrols in Legal Authority #{Id:N0} ({Name.ColourName()})");
    }

    public IRoom MarshallingLocation
    {
        get => _marshallingLocation;

        set
        {
            _marshallingLocation?.RoomProposedForDeletion -= MarshallingLocation_RoomProposedForDeletion;
            _marshallingLocation = value;
            if (value is not null)
            {
                value.RoomProposedForDeletion -= MarshallingLocation_RoomProposedForDeletion;
                value.RoomProposedForDeletion += MarshallingLocation_RoomProposedForDeletion;
            }
        }
    }


    private void MarshallingLocation_RoomProposedForDeletion(IRoom room, ProposalRejectionResponse response)
    {
        response.RejectWithReason($"That room is a marshalling location for patrols in Legal Authority #{Id:N0} ({Name.ColourName()})");
    }

    public IRoom EnforcerStowingLocation
    {
        get => _enforcerStowingLocation;

        set
        {
            _enforcerStowingLocation?.RoomProposedForDeletion -= EnforcerStowingLocation_RoomProposedForDeletion;
            _enforcerStowingLocation = value;
            if (value is not null)
            {
                value.RoomProposedForDeletion -= EnforcerStowingLocation_RoomProposedForDeletion;
                value.RoomProposedForDeletion += EnforcerStowingLocation_RoomProposedForDeletion;
            }
        }
    }


    private void EnforcerStowingLocation_RoomProposedForDeletion(IRoom room, ProposalRejectionResponse response)
    {
        response.RejectWithReason($"That room is an enforcer stowing location for patrols in Legal Authority #{Id:N0} ({Name.ColourName()})");
    }

    public IRoom PrisonLocation
    {
        get => _prisonLocation;

        set
        {
            _prisonLocation?.RoomProposedForDeletion -= PrisonLocation_RoomProposedForDeletion;
            _prisonLocation = value;
            if (value is not null)
            {
                value.RoomProposedForDeletion -= PrisonLocation_RoomProposedForDeletion;
                value.RoomProposedForDeletion += PrisonLocation_RoomProposedForDeletion;
            }
        }
    }


    private void PrisonLocation_RoomProposedForDeletion(IRoom room, ProposalRejectionResponse response)
    {
        response.RejectWithReason($"That cell is a prison location for patrols in Legal Authority #{Id:N0} ({Name.ColourName()})");
    }

    public IRoom PrisonReleaseLocation
    {
        get => _prisonReleaseLocation;

        set
        {
            _prisonReleaseLocation?.RoomProposedForDeletion -= PrisonReleaseLocation_RoomProposedForDeletion;
            _prisonReleaseLocation = value;
            if (value is not null)
            {
                value.RoomProposedForDeletion -= PrisonReleaseLocation_RoomProposedForDeletion;
                value.RoomProposedForDeletion += PrisonReleaseLocation_RoomProposedForDeletion;
            }
        }
    }


    private void PrisonReleaseLocation_RoomProposedForDeletion(IRoom room, ProposalRejectionResponse response)
    {
        response.RejectWithReason($"That cell is a prison release location for patrols in Legal Authority #{Id:N0} ({Name.ColourName()})");
    }

    public IRoom PrisonerBelongingsStorageLocation
    {
        get => _prisonerBelongingsStorageLocation;

        set
        {
            _prisonerBelongingsStorageLocation?.RoomProposedForDeletion -= PrisonerBelongingsLocation_RoomProposedForDeletion;
            _prisonerBelongingsStorageLocation = value;
            if (value is not null)
            {
                value.RoomProposedForDeletion -= PrisonerBelongingsLocation_RoomProposedForDeletion;
                value.RoomProposedForDeletion += PrisonerBelongingsLocation_RoomProposedForDeletion;
            }
        }
    }


    private void PrisonerBelongingsLocation_RoomProposedForDeletion(IRoom room, ProposalRejectionResponse response)
    {
        response.RejectWithReason($"That cell is a prison belongings location for patrols in Legal Authority #{Id:N0} ({Name.ColourName()})");
    }

    public IRoom JailLocation
    {
        get => _jailLocation;

        set
        {
            _jailLocation?.RoomProposedForDeletion -= JailLocation_RoomProposedForDeletion;
            _jailLocation = value;
            if (value is not null)
            {
                value.RoomProposedForDeletion -= JailLocation_RoomProposedForDeletion;
                value.RoomProposedForDeletion += JailLocation_RoomProposedForDeletion;
            }
        }
    }


    private void JailLocation_RoomProposedForDeletion(IRoom room, ProposalRejectionResponse response)
    {
        response.RejectWithReason($"That cell is a jail location for patrols in Legal Authority #{Id:N0} ({Name.ColourName()})");
    }

    public IRoom CourtLocation
    {
        get => _courtLocation;

        set
        {
            _courtLocation?.RoomProposedForDeletion -= CourtLocation_RoomProposedForDeletion;
            _courtLocation = value;
            if (value is not null)
            {
                value.RoomProposedForDeletion -= CourtLocation_RoomProposedForDeletion;
                value.RoomProposedForDeletion += CourtLocation_RoomProposedForDeletion;
            }
        }
    }

    private void CourtLocation_RoomProposedForDeletion(IRoom room, ProposalRejectionResponse response)
    {
        response.RejectWithReason($"That room is a court location for patrols in Legal Authority #{Id:N0} ({Name.ColourName()})");
    }

    public IFutureProg OnPrisonerHeld { get; set; }
    public IFutureProg OnPrisonerImprisoned { get; set; }
    public IFutureProg OnPrisonerReleased { get; set; }
    public IFutureProg BailCalculationProg { get; set; }

    private readonly List<IRoom> _roomLocations = new();
    public IEnumerable<IRoom> RoomLocations => _roomLocations;

    private readonly List<IRoom> _jailLocations = new();
    public IEnumerable<IRoom> JailLocations => _jailLocations;
    private IRoom _preparingLocation;
    private IRoom _marshallingLocation;
    private IRoom _enforcerStowingLocation;
    private IRoom _prisonLocation;
    private IRoom _prisonReleaseLocation;
    private IRoom _prisonerBelongingsStorageLocation;
    private IRoom _jailLocation;
    private IRoom _courtLocation;
    #endregion

    #region Patrols
    public IPatrolController PatrolController { get; }

    private readonly List<IPatrol> _patrols = new();


    public IEnumerable<IPatrol> Patrols => _patrols;

    public void AddPatrol(IPatrol patrol)
    {
        _patrols.Add(patrol);
    }

    public void RemovePatrol(IPatrol patrol)
    {
        _patrols.Remove(patrol);
    }
    #endregion

    #region Discord Notifications
	public void NotifyTrialRequested(ICharacter defendant)
	{
		if (DiscordChannelId is > 0)
		{
			Gameworld.DiscordConnection?.NotifyEnforcement("trialrequested", DiscordChannelId.Value,
				$"{defendant.PersonalName.GetName(NameStyle.FullName)} has requested a trial in {Name}.");
		}
	}

	public void NotifyTrialStarted(ICharacter defendant)
	{
		if (DiscordChannelId is > 0)
		{
			Gameworld.DiscordConnection?.NotifyEnforcement("trialstarted", DiscordChannelId.Value,
				$"The trial of {defendant.PersonalName.GetName(NameStyle.FullName)} has begun in {Name}.");
		}
	}

	public void NotifyExecutionPatrolStarted(IPatrolRoute route)
	{
		if (DiscordChannelId is > 0)
		{
			Gameworld.DiscordConnection?.NotifyEnforcement("executionpatrol", DiscordChannelId.Value,
				$"The {route.Name} execution patrol has begun in {Name}.");
		}
	}

    public void HandleDiscordNotification(ICrime crime)
    {
        if (DiscordChannelId is null)
        {
            return;
        }
        //Gameworld.DiscordConnection.NotifyEnforcement("crime", DiscordChannelId.Value, $"");
    }

    public void HandleDiscordNotificationOfEnforcement(ICrime crime, IPatrol patrol)
    {
        if (DiscordChannelId is null)
        {
            return;
        }

        Gameworld.DiscordConnection.NotifyEnforcement("enforcement", DiscordChannelId.Value,
            $"\"{Name}\" {DiscordActorToken(crime.Criminal)} \"{crime.Criminal.PersonalName.GetName(NameStyle.FullName)}\" \"{patrol.PatrolRoute.Name}\" \"{crime.Name}\" \"{patrol.PatrolLeader.Location.GetFriendlyReference(null)}\" \"{crime.Law.EnforcementStrategy.DescribeEnum(true)}\"");
    }

    public void HandleDiscordNotificationOfConviction(ICharacter criminal, ICrime crime, PunishmentResult result,
        ICharacter enforcer)
    {
        if (DiscordChannelId is null)
        {
            return;
        }

        Gameworld.DiscordConnection.NotifyEnforcement("conviction", DiscordChannelId.Value,
            $"\"{Name}\" {DiscordActorToken(criminal)} \"{criminal.PersonalName.GetName(NameStyle.FullName)}\" \"{crime.Name}\" \"{result.Describe(null, this)}\"");
    }

    public void HandleDiscordNotificationOfForgiveness(ICrime crime, ICharacter enforcer)
    {
        if (DiscordChannelId is null)
        {
            return;
        }
        //Gameworld.DiscordConnection.NotifyEnforcement("crime", DiscordChannelId.Value, $"");
    }

    public void HandleDiscordNotificationOfBail(ICharacter criminal, string bailAmountText)
    {
        if (DiscordChannelId is null)
        {
            return;
        }

        Gameworld.DiscordConnection.NotifyEnforcement("crime", DiscordChannelId.Value,
            $"\"{Name}\" {DiscordActorToken(criminal)} \"{criminal.PersonalName.GetName(NameStyle.FullName)}\" \"{bailAmountText}\"");
    }

    public void HandleDiscordNotificationReturnFromBail(ICharacter criminal)
    {
        if (DiscordChannelId is null)
        {
            return;
        }

        Gameworld.DiscordConnection.NotifyEnforcement("returnfrombail", DiscordChannelId.Value,
            $"\"{Name}\" {DiscordActorToken(criminal)} \"{criminal.PersonalName.GetName(NameStyle.FullName)}\"");
    }

    public void HandleDiscordNotificationOfRelease(ICharacter criminal)
    {
        if (DiscordChannelId is null)
        {
            return;
        }

        Gameworld.DiscordConnection.NotifyEnforcement("release", DiscordChannelId.Value,
            $"\"{Name}\" {DiscordActorToken(criminal)} \"{criminal.PersonalName.GetName(NameStyle.FullName)}\"");
    }

    public void HandleDiscordNotificationOfImprisonment(ICharacter criminal, string imprisonmentLengthText)
    {
        if (DiscordChannelId is null)
        {
            return;
        }

        Gameworld.DiscordConnection.NotifyEnforcement("imprisonment", DiscordChannelId.Value,
            $"\"{Name}\" {DiscordActorToken(criminal)} \"{criminal.PersonalName.GetName(NameStyle.FullName)}\" \"{imprisonmentLengthText}\"");
    }

    private void HandleDiscordNotificationOfIncarceration(ICharacter criminal)
    {
        if (DiscordChannelId is null)
        {
            return;
        }

        Gameworld.DiscordConnection.NotifyEnforcement("incarceration", DiscordChannelId.Value,
            $"\"{Name}\" {DiscordActorToken(criminal)} \"{criminal.PersonalName.GetName(NameStyle.FullName)}\"");
    }

    private static string DiscordActorToken(ICharacter actor)
    {
        var identityId = CharacterInstanceIdentityComparer.IdentityId(actor);
        var instanceId = CharacterInstanceIdentityComparer.InstanceId(actor);
        var bodyId = actor.Body?.Id;
        return $"identity#{identityId.ToString(System.Globalization.CultureInfo.InvariantCulture)};instance#{(instanceId ?? 0).ToString(System.Globalization.CultureInfo.InvariantCulture)};body#{(bodyId ?? 0).ToString(System.Globalization.CultureInfo.InvariantCulture)}";
    }
    #endregion
}
