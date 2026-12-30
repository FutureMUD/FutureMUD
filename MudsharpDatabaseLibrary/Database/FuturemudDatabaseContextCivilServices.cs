#nullable enable
using Microsoft.EntityFrameworkCore;
using MudSharp.Models;

namespace MudSharp.Database;

public partial class FuturemudDatabaseContext
{
	private static void ConfigureCivilServices(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<CivilServiceRecord>(entity =>
		{
			entity.ToTable("CivilServiceRecords");
			entity.HasKey(x => new { x.EconomicZoneId, x.Kind, x.RecordKey }).HasName("PRIMARY");
			entity.Property(x => x.EconomicZoneId).HasColumnType("bigint(20)").ValueGeneratedNever();
			entity.Property(x => x.Kind).HasColumnType("varchar(64)").HasCharSet("utf8mb4")
				.UseCollation("utf8mb4_bin").IsRequired();
			entity.Property(x => x.RecordKey).HasColumnType("varchar(96)").HasCharSet("utf8mb4")
				.UseCollation("utf8mb4_bin").IsRequired();
			entity.Property(x => x.Definition).HasColumnType("longtext").HasCharSet("utf8mb4")
				.UseCollation("utf8mb4_bin").IsRequired();
			entity.Property(x => x.Revision).HasColumnType("bigint(20)").IsConcurrencyToken();
			entity.HasOne<EconomicZone>().WithMany().HasForeignKey(x => x.EconomicZoneId)
				.OnDelete(DeleteBehavior.Restrict).HasConstraintName("FK_CivilServiceRecords_EconomicZones");
		});
	}
}
