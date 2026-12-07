using MudSharp.Database;
using MudSharp.Framework.Save;
using MudSharp.Models;
using MudSharp.TimeAndDate;

namespace MudSharp.Economy;

public class FinancialPeriod : LateInitialisingItem, IFinancialPeriod
{
    public FinancialPeriod(IEconomicZone zone, DateTime financialPeriodStart, DateTime financialPeriodEnd,
        MudDateTime financialPeriodStartMUD, MudDateTime financialPeriodEndMUD)
        : this(zone, financialPeriodStart, financialPeriodEnd, financialPeriodStartMUD, financialPeriodEndMUD, 0L)
    {
    }

    internal FinancialPeriod(IEconomicZone zone, DateTime financialPeriodStart, DateTime financialPeriodEnd,
        MudDateTime financialPeriodStartMUD, MudDateTime financialPeriodEndMUD, long persistedId)
    {
        Gameworld = zone.Gameworld;
        EconomicZone = zone;
        FinancialPeriodStart = StoredUtcSecond(financialPeriodStart);
        FinancialPeriodEnd = StoredUtcSecond(financialPeriodEnd);
        FinancialPeriodStartMUD = financialPeriodStartMUD;
        FinancialPeriodEndMUD = financialPeriodEndMUD;
        _id = persistedId;
        IdInitialised = persistedId != 0L;
        if (!IdInitialised)
        {
            Gameworld.SaveManager.AddInitialisation(this);
        }
    }

    // Both financial periods and shop transactions are stored in MySQL DATETIME columns without fractions.
    internal static DateTime StoredUtcSecond(DateTime time) =>
        new(time.Ticks - time.Ticks % TimeSpan.TicksPerSecond, time.Kind);

    public FinancialPeriod(MudSharp.Models.FinancialPeriod period, IEconomicZone zone, IFuturemud gameworld)
    {
        Gameworld = gameworld;
        _id = period.Id;
        FinancialPeriodStart = period.PeriodStart;
        FinancialPeriodEnd = period.PeriodEnd;
        FinancialPeriodStartMUD = MudDateTime.FromStoredStringOrFallback(period.MudPeriodStart, gameworld,
            StoredMudDateTimeFallback.CurrentDateTime, "FinancialPeriod", period.Id, null, "MudPeriodStart");
        FinancialPeriodEndMUD = MudDateTime.FromStoredStringOrFallback(period.MudPeriodEnd, gameworld,
            StoredMudDateTimeFallback.CurrentDateTime, "FinancialPeriod", period.Id, null, "MudPeriodEnd");
        EconomicZone = zone;
        IdInitialised = true;
    }

    public IEconomicZone EconomicZone { get; }
    public DateTime FinancialPeriodStart { get; }
    public DateTime FinancialPeriodEnd { get; set; }
    public MudDateTime FinancialPeriodStartMUD { get; }
    public MudDateTime FinancialPeriodEndMUD { get; set; }

    public int CompareTo(IFinancialPeriod other)
    {
        return FinancialPeriodEnd.CompareTo(other.FinancialPeriodEnd);
    }

    public bool InPeriod(DateTime compare)
    {
        return compare >= FinancialPeriodStart && (EconomicZone.CurrentFinancialPeriod == this || compare < FinancialPeriodEnd);
    }

    public bool InPeriod(MudDateTime compare)
    {
        return compare >= FinancialPeriodStartMUD && compare < FinancialPeriodEndMUD;
    }

    #region Overrides of Item

    public override string FrameworkItemType => "FinancialPeriod";

    #endregion

    #region Overrides of LateInitialisingItem

    /// <summary>Tells the object to perform whatever save action it needs to do</summary>
    public override void Save()
    {
        Models.FinancialPeriod dbitem = FMDB.Context.FinancialPeriods.Find(Id);
        dbitem.PeriodStart = FinancialPeriodStart;
        dbitem.PeriodEnd = FinancialPeriodEnd;
        dbitem.MudPeriodStart = FinancialPeriodStartMUD.GetDateTimeString();
        dbitem.MudPeriodEnd = FinancialPeriodEndMUD.GetDateTimeString();
        Changed = false;
    }

    public override object DatabaseInsert()
    {
        Models.FinancialPeriod dbitem = new();
        FMDB.Context.FinancialPeriods.Add(dbitem);
        dbitem.EconomicZoneId = EconomicZone.Id;
        dbitem.PeriodStart = FinancialPeriodStart;
        dbitem.PeriodEnd = FinancialPeriodEnd;
        dbitem.MudPeriodStart = FinancialPeriodStartMUD.GetDateTimeString();
        dbitem.MudPeriodEnd = FinancialPeriodEndMUD.GetDateTimeString();

        return dbitem;
    }

    public override void SetIDFromDatabase(object dbitem)
    {
        _id = ((MudSharp.Models.FinancialPeriod)dbitem).Id;
    }

    public void Delete()
    {
        Gameworld.SaveManager.Abort(this);
        if (_id != 0)
        {
            using (new FMDB())
            {
                Gameworld.SaveManager.Flush();
                Models.FinancialPeriod dbitem = FMDB.Context.FinancialPeriods.Find(Id);
                if (dbitem != null)
                {
                    FMDB.Context.FinancialPeriods.Remove(dbitem);
                    FMDB.Context.ShopFinancialPeriodResults.RemoveRange(dbitem.ShopFinancialPeriodResults);
                    FMDB.Context.EconomicZoneRevenues.RemoveRange(dbitem.EconomicZoneRevenues);
                    FMDB.Context.SaveChanges();
                }
            }
        }
    }

    #endregion
}
