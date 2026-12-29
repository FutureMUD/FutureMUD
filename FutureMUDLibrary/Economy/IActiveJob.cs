using MudSharp.Character;
using MudSharp.Economy.Currency;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.TimeAndDate;
using MudSharp.Work.Projects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MudSharp.Economy
{
#nullable enable
    public interface IActiveJob : IFrameworkItem, ISaveable
    {
        IJobListing Listing { get; }
        ICharacter Character { get; }
        MudDateTime JobCommenced { get; }
        MudDateTime? JobDueToEnd { get; }
        MudDateTime? JobEnded { get; set; }
		/// <summary>Start of the claim period when the employer funded a debt after the job ended.</summary>
		MudDateTime? FinalPayAvailable { get; set; }
        bool IsJobComplete { get; }
		/// <summary>True if this membership is held independently of the character's jobs.</summary>
		bool AlreadyHadClanPosition { get; }
		/// <summary>True if the listed appointment is held independently of the character's jobs.</summary>
		bool AlreadyHadClanAppointment { get; }
        double FullTimeEquivalentRatio { get; }
        double CurrentPerformance { get; set; }
        DecimalCounter<ICurrency> BackpayOwed { get; }
        DecimalCounter<ICurrency> RevenueEarned { get; }
        IActiveProject? ActiveProject { get; }
		/// <summary>Record additional wages owed in the listing's pay currency for an active engagement.</summary>
		bool TryAddBackpay(decimal amount);
        void QuitJob();
        void FireFromJob();
        void FinishFixedTerm();
        void BeginJob();
        DecimalCounter<ICurrency> DailyPay();
        void Delete();
    }
}
