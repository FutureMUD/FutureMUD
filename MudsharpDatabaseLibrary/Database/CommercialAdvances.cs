#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Models;

namespace MudSharp.Database;

public partial class FuturemudDatabaseContext
{
	public virtual DbSet<CommercialAdvanceRecord> CommercialAdvances => Set<CommercialAdvanceRecord>();
	public virtual DbSet<CommercialAdvancePolicy> CommercialAdvancePolicies => Set<CommercialAdvancePolicy>();
	public virtual DbSet<CommercialCounterfoil> CommercialCounterfoils => Set<CommercialCounterfoil>();

	private static void SetupCommercialAdvances(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<CommercialAdvancePolicy>(e =>
		{
			e.ToTable("CommercialAdvancePolicies");
			e.HasKey(x => x.ShopId);
			e.Property(x => x.ShopId).ValueGeneratedNever();
			e.Property(x => x.Limit).HasPrecision(58, 29);
		});
		modelBuilder.Entity<CommercialAdvanceRecord>(e =>
		{
			e.ToTable("CommercialAdvances");
			e.HasIndex(x => new { x.EmployeeId, x.Closed });
			e.HasIndex(x => new { x.ShopId, x.Closed });
			e.Property(x => x.Revision).IsConcurrencyToken();
			e.Property(x => x.Definition).HasColumnType("longtext").HasCharSet("utf8mb4");
		});
		modelBuilder.Entity<CommercialCounterfoil>(e =>
		{
			e.ToTable("CommercialCounterfoils");
			e.HasKey(x => x.SaleId);
			e.Property(x => x.SaleId).ValueGeneratedNever();
			e.Property(x => x.Amount).HasPrecision(58, 29);
			e.Property(x => x.Description).HasColumnType("text").HasCharSet("utf8mb4");
			e.HasOne<CommercialAdvanceRecord>().WithMany().HasForeignKey(x => x.AdvanceId)
				.OnDelete(DeleteBehavior.Restrict);
		});
	}
}
