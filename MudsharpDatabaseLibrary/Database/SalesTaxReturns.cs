#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Models;

namespace MudSharp.Database;

public partial class FuturemudDatabaseContext
{
	public virtual DbSet<SalesTaxReturn> SalesTaxReturns => Set<SalesTaxReturn>();

	private static void SetupSalesTaxReturns(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<EconomicZone>()
			.Property(x => x.SalesTaxOffice).HasColumnType("longtext").HasCharSet("utf8mb4");
		modelBuilder.Entity<ShopTransactionRecord>()
			.Property(x => x.SalesTaxEvidence).HasColumnType("text").HasCharSet("utf8mb4");

		// A filed return outlives the zone's rolling financial reports and raw sale history.
		modelBuilder.Entity<SalesTaxReturn>(e =>
		{
			e.ToTable("SalesTaxReturns");
			e.HasIndex(x => new { x.EconomicZoneId, x.ShopId, x.FinancialPeriodId }).IsUnique();
			e.HasIndex(x => new { x.EconomicZoneId, x.Filed });
			e.Property(x => x.Revision).IsConcurrencyToken();
			e.Property(x => x.Assessment).HasPrecision(58, 29);
			e.Property(x => x.Definition).HasColumnType("longtext").HasCharSet("utf8mb4");
		});
	}
}
