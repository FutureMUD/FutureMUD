#nullable enable
using Microsoft.EntityFrameworkCore;
using MudSharp.Models;

namespace MudSharp.Database;

public partial class FuturemudDatabaseContext
{
	private static void ConfigureInfluences(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<InfluenceScale>(entity =>
		{
			entity.ToTable("InfluenceScales");
			entity.HasKey(x => x.Id);
			entity.Property(x => x.Name).HasMaxLength(100).HasCharSet("utf8mb4").UseCollation("utf8mb4_unicode_ci");
			entity.HasIndex(x => x.Name).IsUnique();
			entity.Property(x => x.Definition).HasColumnType("longtext").HasCharSet("utf8mb4");
			entity.Property(x => x.Revision).IsConcurrencyToken();
		});
		modelBuilder.Entity<CharacterInfluence>(entity =>
		{
			entity.ToTable("CharacterInfluences");
			entity.HasKey(x => new { x.ScaleId, x.CharacterId });
			entity.HasOne<InfluenceScale>().WithMany().HasForeignKey(x => x.ScaleId).OnDelete(DeleteBehavior.Restrict);
			entity.HasOne<Character>().WithMany().HasForeignKey(x => x.CharacterId).OnDelete(DeleteBehavior.Cascade);
			entity.Property(x => x.Revision).IsConcurrencyToken();
			entity.Property(x => x.State).HasColumnType("longtext").HasCharSet("utf8mb4");
		});
		modelBuilder.Entity<RoomInfluence>(entity =>
		{
			entity.ToTable("RoomInfluences");
			entity.HasKey(x => new { x.ScaleId, x.RoomId });
			entity.HasOne<InfluenceScale>().WithMany().HasForeignKey(x => x.ScaleId).OnDelete(DeleteBehavior.Restrict);
			entity.HasOne<Room>().WithMany().HasForeignKey(x => x.RoomId).OnDelete(DeleteBehavior.Cascade);
			entity.Property(x => x.Revision).IsConcurrencyToken();
			entity.Property(x => x.State).HasColumnType("longtext").HasCharSet("utf8mb4");
		});
		modelBuilder.Entity<InfluenceReceipt>(entity =>
		{
			entity.ToTable("InfluenceReceipts");
			entity.HasKey(x => x.Id);
			entity.HasOne<InfluenceScale>().WithMany().HasForeignKey(x => x.ScaleId).OnDelete(DeleteBehavior.Restrict);
			entity.Property(x => x.Operation).HasMaxLength(190).HasCharSet("utf8mb4").UseCollation("utf8mb4_bin");
			entity.Property(x => x.Incident).HasMaxLength(160).HasCharSet("utf8mb4").UseCollation("utf8mb4_bin");
			entity.Property(x => x.Kind).HasMaxLength(48);
			entity.Property(x => x.Details).HasColumnType("longtext").HasCharSet("utf8mb4");
			entity.Property(x => x.RecordedUtc).HasColumnType("datetime(6)");
			entity.HasIndex(x => new { x.ScaleId, x.Operation }).IsUnique();
			entity.HasIndex(x => new { x.ScaleId, x.CharacterId, x.Incident, x.Id });
			entity.HasIndex(x => new { x.ScaleId, x.RoomId, x.Id });
		});
	}
}
