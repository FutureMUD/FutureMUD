using Microsoft.EntityFrameworkCore;
using MudSharp.Models;

namespace MudSharp.Database;

public partial class FuturemudDatabaseContext
{
	public virtual DbSet<EconomicActivityDailyAggregate> EconomicActivityDailyAggregates { get; set; }
	public virtual DbSet<EconomicActivityMonthlyAggregate> EconomicActivityMonthlyAggregates { get; set; }

	/// <summary>Called from OnModelCreating when the journal retention schema is enabled.</summary>
	public static void ConfigureJournalRetention(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<EconomicActivityDailyAggregate>(entity =>
		{
			entity.ToTable("EconomicActivityDailyAggregates");
			entity.HasKey(x => x.Id).HasName("PRIMARY");
			entity.HasIndex(x => new { x.BucketUtc, x.ZoneId, x.FinancialPeriodKey, x.MudCalendarKey, x.MudYearKey, x.MudMonthKey, x.MudWeekKey, x.MudDayKey, x.CurrencyId, x.ActivityType, x.VolumeClassification, x.AttributionType, x.AttributionId, x.PcInvolved })
				.IsUnique().HasDatabaseName("UX_EconomicActivityDailyAggregates_Dimension");
			entity.HasIndex(x => new { x.AttributionType, x.AttributionId, x.BucketUtc }).HasDatabaseName("IX_EconomicActivityDaily_Attribution_Date");
			entity.Property(x => x.Id).HasColumnType("bigint(20)");
			entity.Property(x => x.BucketUtc).HasColumnType("datetime");
			entity.Property(x => x.ZoneId).HasColumnType("bigint(20)");
			entity.Property(x => x.FinancialPeriodKey).HasColumnType("bigint(20)");
			entity.Property(x => x.MudCalendarKey).HasColumnType("bigint(20)");
			entity.Property(x => x.MudYearKey).HasColumnType("int(11)");
			entity.Property(x => x.MudMonthKey).HasColumnType("int(11)");
			entity.Property(x => x.MudWeekKey).HasColumnType("int(11)");
			entity.Property(x => x.MudDayKey).HasColumnType("int(11)");
			entity.Property(x => x.CurrencyId).HasColumnType("bigint(20)");
			entity.Property(x => x.ActivityType).HasColumnType("int(11)");
			entity.Property(x => x.VolumeClassification).HasColumnType("int(11)");
			entity.Property(x => x.AttributionType).HasColumnType("varchar(100)").HasCharSet("utf8mb4").UseCollation("utf8mb4_unicode_ci");
			entity.Property(x => x.AttributionId).HasColumnType("bigint(20)");
			entity.Property(x => x.Amount).HasColumnType("decimal(58,29)");
			entity.Property(x => x.GlobalBaseValue).HasColumnType("decimal(58,29)");
			entity.Property(x => x.EventCount).HasColumnType("bigint(20)");
			entity.Property(x => x.PcIncomeAmount).HasColumnType("decimal(58,29)");
			entity.Property(x => x.PcIncomeGlobalBaseValue).HasColumnType("decimal(58,29)");
		});

		modelBuilder.Entity<EconomicActivityMonthlyAggregate>(entity =>
		{
			entity.ToTable("EconomicActivityMonthlyAggregates");
			entity.HasKey(x => x.Id).HasName("PRIMARY");
			entity.HasIndex(x => new { x.BucketUtc, x.ZoneId, x.CurrencyId, x.ActivityType, x.VolumeClassification, x.PcInvolved })
				.IsUnique().HasDatabaseName("UX_EconomicActivityMonthlyAggregates_Dimension");
			entity.HasIndex(x => new { x.BucketUtc, x.ZoneId }).HasDatabaseName("IX_EconomicActivityMonthlyAggregates_Bucket_Zone");
			entity.Property(x => x.Id).HasColumnType("bigint(20)");
			entity.Property(x => x.BucketUtc).HasColumnType("datetime");
			entity.Property(x => x.ZoneId).HasColumnType("bigint(20)");
			entity.Property(x => x.CurrencyId).HasColumnType("bigint(20)");
			entity.Property(x => x.ActivityType).HasColumnType("int(11)");
			entity.Property(x => x.VolumeClassification).HasColumnType("int(11)");
			entity.Property(x => x.Amount).HasColumnType("decimal(58,29)");
			entity.Property(x => x.GlobalBaseValue).HasColumnType("decimal(58,29)");
			entity.Property(x => x.EventCount).HasColumnType("bigint(20)");
			entity.Property(x => x.PcIncomeAmount).HasColumnType("decimal(58,29)");
			entity.Property(x => x.PcIncomeGlobalBaseValue).HasColumnType("decimal(58,29)");
		});
	}
}
