using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Form.Characteristics;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.FutureProg;
using MudSharp.RPG.Checks;
using MudSharp.TimeAndDate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MudSharp.RPG.Law
{
#nullable enable
    public interface ICrime : IFrameworkItem, ISaveable, ILazyLoadDuringIdleTime, IProgVariable
    {
        ILaw Law { get; }
        ILegalAuthority LegalAuthority { get; }
        MudDateTime TimeOfCrime { get; }
        MudDateTime? TimeOfReport { get; set; }
        DateTime RealTimeOfCrime { get; }
        ICharacter? Criminal { get; }
        long CriminalId { get; }
        long? AccuserId { get; set; }
        long? VictimId { get; }
        ICharacter? Victim { get; }
        long? ThirdPartyId { get; }
        IPerceivable? ThirdParty { get; }
        string? ThirdPartyFrameworkItemType { get; }
        string? AdditionalInformation { get; }
        IEnumerable<long> WitnessIds { get; }
		IReadOnlyList<CrimeWitnessMemory> WitnessMemories => Array.Empty<CrimeWitnessMemory>();
		bool CanWitnessRecall(long identityId) => WitnessIds.Contains(identityId);
        void AddWitness(long witnessId);
        bool IsKnownCrime { get; set; }
        bool HasBeenEnforced { get; set; }
        bool BailPosted { get; set; }
        bool HasBeenConvicted { get; set; }
        bool HasBeenFinalised { get; set; }
        IRoom? CrimeLocation { get; }
        string? CriminalShortDescription { get; }
        string? CriminalDescription { get; }
        decimal CalculatedBail { get; set; }
        decimal FineRecorded { get; set; }
        bool ExecutionPunishment { get; set; }
        bool FineHasBeenPaid { get; set; }
        bool SentenceHasBeenServed { get; set; }
        TimeSpan GoodBehaviourBond { get; set; }
        TimeSpan CustodialSentenceLength { get; set; }
        IReadOnlyDictionary<ICharacteristicDefinition, ICharacteristicValue> CriminalCharacteristics { get; }
        void SetCharacteristicValue(ICharacteristicDefinition definition, ICharacteristicValue value);
        void RecordInvestigationEvidence(ICharacter investigator, double reliability, bool identityKnown);
        bool CriminalIdentityIsKnown { get; set; }
        string DescribeCrime(IPerceiver voyeur);
        string DescribeCrimeAtTrial(IPerceiver voyeur);
        string ShowCrimeInfo(ICharacter enforcer);
        void Forgive(ICharacter enforcer, string reason);
        void Convict(ICharacter? enforcer, PunishmentResult result, string reason);
        void Acquit(ICharacter enforcer, string reason);
        bool EligableForAutomaticConviction();
        Difficulty DefenseDifficulty { get; }
        Difficulty ProsecutionDifficulty { get; }
        string DescribePunishment(ICharacter voyeur);
    }
#nullable restore
}
