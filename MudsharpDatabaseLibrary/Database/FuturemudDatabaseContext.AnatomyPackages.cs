#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Models;

namespace MudSharp.Database;

public partial class FuturemudDatabaseContext
{
	public virtual DbSet<AnatomyChangePackage> AnatomyChangePackages { get; set; } = null!;
	public virtual DbSet<AnatomyPackageSelection> AnatomyPackageSelections { get; set; } = null!;

	private static void ConfigureAnatomyPackages(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<AnatomyChangePackage>(entity =>
		{
			entity.ToTable("AnatomyChangePackages");
			entity.HasKey(x => x.Id);
			entity.Property(x => x.Id).ValueGeneratedOnAdd();
			entity.Property(x => x.Name).HasMaxLength(200);
			entity.Property(x => x.Status).HasMaxLength(32);
			entity.Property(x => x.Version).IsConcurrencyToken();
			entity.Property(x => x.Edits).HasColumnType("mediumtext");
			entity.Property(x => x.Baselines).HasColumnType("mediumtext");
			entity.Property(x => x.Policy).HasMaxLength(32);
			entity.Property(x => x.UpdatedUtc).HasColumnType("datetime(6)");
			entity.Property(x => x.Report).HasColumnType("mediumtext");
			entity.HasIndex(x => new { x.Status, x.Id });
			entity.HasIndex(x => new { x.OwnerAccountId, x.Status });
		});

		modelBuilder.Entity<AnatomyPackageSelection>(entity =>
		{
			entity.ToTable("AnatomyPackageSelections");
			entity.HasKey(x => x.AccountId);
			entity.HasOne<Account>().WithMany().HasForeignKey(x => x.AccountId).OnDelete(DeleteBehavior.Cascade);
			entity.HasOne<AnatomyChangePackage>().WithMany().HasForeignKey(x => x.PackageId).OnDelete(DeleteBehavior.Cascade);
		});
	}
}
