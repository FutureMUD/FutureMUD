using Microsoft.EntityFrameworkCore;
using MudSharp.Models;

namespace MudSharp.Database;

public partial class FuturemudDatabaseContext
{
	protected static void OnModelCreatingCharacterRoomPresence(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<CharacterRoomPresenceCoverage>(entity =>
		{
			entity.ToTable("CharacterRoomPresenceCoverage");
			entity.HasKey(x => x.Id);
			entity.Property(x => x.Id).ValueGeneratedNever();
			entity.Property(x => x.TrackingFromUtc).HasColumnType("datetime(6)");
		});
		modelBuilder.Entity<CharacterRoomPresence>(entity =>
		{
			entity.ToTable("CharacterRoomPresences");
			entity.HasKey(x => x.Id).HasName("PRIMARY");
			entity.HasIndex(x => new { x.CharacterId, x.RoomId, x.EnteredUtc })
				.HasDatabaseName("IX_CharacterRoomPresences_CharacterRoomEntered");
			entity.HasIndex(x => new { x.RoomId, x.EnteredUtc })
				.HasDatabaseName("IX_CharacterRoomPresences_RoomEntered");
			entity.HasIndex(x => new { x.ExitedUtc, x.ExitCertain })
				.HasDatabaseName("IX_CharacterRoomPresences_Open");
			entity.Property(x => x.Id).HasColumnType("bigint(20)");
			entity.Property(x => x.CharacterId).HasColumnType("bigint(20)");
			entity.Property(x => x.RoomId).HasColumnType("bigint(20)");
			entity.Property(x => x.EnteredUtc).HasColumnType("datetime(6)");
			entity.Property(x => x.ExitedUtc).HasColumnType("datetime(6)");
			entity.Property(x => x.ExitCertain).HasColumnType("bit(1)");
		});
	}
}
