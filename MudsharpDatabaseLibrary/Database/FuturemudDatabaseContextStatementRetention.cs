using Microsoft.EntityFrameworkCore;

namespace MudSharp.Database;

public partial class FuturemudDatabaseContext
{
	private static void ConfigureStatementRetention(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<Models.BankAccountTransaction>(entity =>
		{
			entity.Property(x => x.RealDateTime).HasColumnType("datetime");
			entity.Property(x => x.CurrencyIdAtBooking).HasColumnType("bigint(20)");
			entity.HasIndex(x => new { x.RealDateTime, x.Id })
				.HasDatabaseName("IX_BankAccountTransactions_RealDateTime_Id");
		});

		modelBuilder.Entity<Models.ShopTransactionRecord>(entity =>
		{
			entity.HasIndex(x => new { x.RealDateTime, x.Id })
				.HasDatabaseName("IX_ShopTransactionRecords_RealDateTime_Id");
		});

		modelBuilder.Entity<Models.VirtualCashLedgerEntry>(entity =>
		{
			entity.HasIndex(x => new { x.RealDateTime, x.Id })
				.HasDatabaseName("IX_VirtualCashLedgerEntries_RealDateTime_Id");
		});

		modelBuilder.Entity<Models.EconomicStatementRetentionSummary>(entity =>
		{
			entity.ToTable("EconomicStatementRetentionSummaries");
			entity.HasIndex(x => new { x.SourceType, x.PeriodType, x.PeriodStartUtc, x.Id })
				.HasDatabaseName("IX_EconomicStatementRetention_Tier_Date");
			entity.HasKey(x => x.Id).HasName("PRIMARY");
			entity.Property(x => x.Id).HasColumnType("bigint(20)");
			entity.Property(x => x.SourceType).HasColumnType("int(11)");
			entity.Property(x => x.OwnerType)
				.IsRequired()
				.HasColumnType("varchar(100)")
				.HasCharSet("utf8")
				.UseCollation("utf8_general_ci");
			entity.Property(x => x.OwnerId).HasColumnType("bigint(20)");
			entity.Property(x => x.CurrencyId).HasColumnType("bigint(20)");
			entity.Property(x => x.PeriodType).HasColumnType("int(11)");
			entity.Property(x => x.PeriodStartUtc).HasColumnType("datetime");
			entity.Property(x => x.CategoryKey)
				.IsRequired()
				.HasColumnType("varchar(100)")
				.HasCharSet("utf8")
				.UseCollation("utf8_general_ci");
			entity.Property(x => x.TransactionCount).HasColumnType("bigint(20)");
			entity.Property(x => x.OpeningEventId).HasColumnType("bigint(20)");
			entity.Property(x => x.ClosingEventId).HasColumnType("bigint(20)");
			entity.Property(x => x.OpeningBalance).HasColumnType("decimal(58,29)");
			entity.Property(x => x.Credits).HasColumnType("decimal(58,29)");
			entity.Property(x => x.Debits).HasColumnType("decimal(58,29)");
			entity.Property(x => x.Tax).HasColumnType("decimal(58,29)");
			entity.Property(x => x.ClosingBalance).HasColumnType("decimal(58,29)");
			entity.HasIndex(x => new
					{x.SourceType, x.OwnerType, x.OwnerId, x.CurrencyId, x.PeriodType, x.PeriodStartUtc, x.CategoryKey})
				.IsUnique()
				.HasDatabaseName("UX_EconomicStatementRetentionSummaries_PeriodCategory");
		});
	}
}
