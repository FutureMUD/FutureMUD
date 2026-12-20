using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Framework;
using MudSharp.Framework.Revision;
using MudSharp.Framework.Save;
using MudSharp.FutureProg;
using MudSharp.GameItems;
using MudSharp.TimeAndDate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MudSharp.RPG.Law
{
    public interface ILegalAuthority : IFrameworkItem, ISaveable, IEditableItem, IProgVariable
    {
        void Delete();
        ICurrency Currency { get; }
        IEnumerable<ILaw> Laws { get; }
        void AddLaw(ILaw law);
        void RemoveLaw(ILaw law);

        IEnumerable<IEnforcementAuthority> EnforcementAuthorities { get; }
        void AddEnforcementAuthority(IEnforcementAuthority authority);
        void RemoveEnforcementAuthority(IEnforcementAuthority authority);

        IEnumerable<IZone> EnforcementZones { get; }
        void AddEnforcementZone(IZone zone);
        void RemoveEnforcementZone(IZone zone);

        IEnumerable<ILegalClass> LegalClasses { get; }
        void AddLegalClass(ILegalClass item);
        void RemoveLegalClass(ILegalClass item);

        IEnumerable<IPatrolRoute> PatrolRoutes { get; }
        void AddPatrolRoute(IPatrolRoute route);
        void RemovePatrolRoute(IPatrolRoute route);

        IEnumerable<ICrime> KnownCrimes { get; }
        IEnumerable<ICrime> StaleCrimes { get; }
        IEnumerable<ICrime> UnknownCrimes { get; }
        IEnumerable<ICrime> ResolvedCrimes { get; }
        IEnumerable<ICorpseRecoveryReport> CorpseRecoveryReports { get; }

        IEnumerable<ICrime> KnownCrimesForIndividual(ICharacter individual);
        IEnumerable<ICrime> UnknownCrimesForIndividual(ICharacter individual);
        IEnumerable<ICrime> ResolvedCrimesForIndividual(ICharacter individual);

        IEnumerable<ICrime> CheckPossibleCrime(ICharacter criminal, CrimeTypes crime, ICharacter victim, IGameItem item, string additionalInformation);
        IEnumerable<ICrime> CheckPossibleCrime(ICharacter criminal, CrimeTypes crime, ICharacter victim, IGameItem item,
            string additionalInformation, IEnumerable<ICharacter> witnesses, bool notifyVictim);
        IEnumerable<ICrime> CheckPossibleCrime(ICharacter criminal, CrimeTypes crime, ICharacter victim, IGameItem item,
            string additionalInformation, IEnumerable<ICharacter> witnesses, bool notifyVictim, IRoom crimeLocation);
        bool WouldBeACrime(ICharacter criminal, CrimeTypes crime, ICharacter victim, IGameItem item,
            string additionalInformation);
        bool WouldBeACrimeAtLocation(ICharacter criminal, CrimeTypes crime, ICharacter victim, IGameItem item,
            string additionalInformation, IRoom crimeLocation);
        ILegalClass GetLegalClass(ICharacter character);
        IEnforcementAuthority GetEnforcementAuthority(ICharacter character);
        void ReportCrime(ICrime crime, ICharacter witness, bool identityKnown, double reliability);
#nullable enable
		/// <summary>Records and reports one witnessed violation of a specific applicable law, including laws without automatic hooks.</summary>
		ICrime? ReportWitnessedCrime(ILaw law, ICharacter criminal, ICharacter witness,
			ICharacter? victim, IGameItem? item, string context);
#nullable restore
		void ReportVirtualCrime(ICrime crime, CrimeWitnessMemory source);
        void AccuseCrime(ICrime crime);
        void RemoveCrime(ICrime crime);
        void FinaliseCrime(ICrime crime);
        ICorpseRecoveryReport ReportCorpse(IGameItem corpse, IEconomicZone zone, ICharacter reporter);
        ICorpseRecoveryReport ActiveCorpseRecoveryReport(IGameItem corpse);

        bool PlayersKnowTheirCrimes { get; }
        TimeSpan AutomaticConvictionTime { get; }

        IRoom PreparingLocation { get; }
        IRoom MarshallingLocation { get; }
        IRoom EnforcerStowingLocation { get; }
        IRoom PrisonLocation { get; }
        IRoom PrisonReleaseLocation { get; }
        IRoom PrisonerBelongingsStorageLocation { get; }
        IRoom JailLocation { get; }
        IRoom CourtLocation { get; }
        IEnumerable<IRoom> RoomLocations { get; }
        IEnumerable<IRoom> JailLocations { get; }

        IFutureProg OnPrisonerImprisoned { get; }
        IFutureProg OnPrisonerReleased { get; }
        IFutureProg BailCalculationProg { get; }

        IPatrolController PatrolController { get; }
        IEnumerable<IPatrol> Patrols { get; }
        IBankAccount BankAccount { get; }
        decimal CashBalance { get; }

        void AddPatrol(IPatrol patrol);
        void RemovePatrol(IPatrol patrol);
        void LoadPatrols();
        void IncarcerateCriminal(ICharacter who);
        void HandleDiscordNotification(ICrime crime);
        void HandleDiscordNotificationOfEnforcement(ICrime crime, IPatrol patrol);
		void NotifyTrialRequested(ICharacter defendant);
		void NotifyTrialStarted(ICharacter defendant);
		void NotifyExecutionPatrolStarted(IPatrolRoute route);
        void HandleDiscordNotificationOfConviction(ICharacter criminal, ICrime crime, PunishmentResult result, ICharacter enforcer);
        void HandleDiscordNotificationOfForgiveness(ICrime crime, ICharacter enforcer);
        void ConvictAllKnownCrimes(ICharacter criminal, ICharacter judge);
        void ConvictCrime(ICharacter criminal, ICrime crime, PunishmentResult result);
        void SendCharacterToHoldingRoom(ICharacter criminal);
        void SendCharacterToPrison(ICharacter criminal);
        void ReleaseCharacterToFreedom(ICharacter criminal);
        void CheckCharacterForCustodyChanges(ICharacter criminal);
        void CalculateAndSetBail(ICharacter criminal);
        void EndBail(ICharacter criminal, bool forfeited = false);

        (decimal Fine, MudDateTime DueDate) FinesOwed(ICharacter criminal);
        void PayFine(ICharacter criminal, ICrime crime);
    }
}
