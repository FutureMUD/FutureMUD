using Microsoft.EntityFrameworkCore;
using MudSharp.Models;

namespace MudSharp.Database;

public partial class FuturemudDatabaseContext
{
	private static void ConfigureNpcAgentStore(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<NpcAgentDocumentGrant>(entity =>
		{
			entity.ToTable("NpcAgentDocumentGrants");
			entity.HasKey(x => new { x.DocumentId, x.ArtificialIntelligenceId });
			entity.Property(x => x.DocumentId).HasColumnType("bigint(20)");
			entity.Property(x => x.ArtificialIntelligenceId).HasColumnType("bigint(20)");
			entity.HasIndex(x => x.ArtificialIntelligenceId);
			entity.HasOne<ArtificialIntelligence>().WithMany().HasForeignKey(x => x.ArtificialIntelligenceId)
				.OnDelete(DeleteBehavior.Cascade).HasConstraintName("FK_NpcAgentDocumentGrants_AI");
			entity.HasOne<AIStorytellerReferenceDocument>().WithMany().HasForeignKey(x => x.DocumentId)
				.OnDelete(DeleteBehavior.Cascade).HasConstraintName("FK_NpcAgentDocumentGrants_Documents");
		});

		modelBuilder.Entity<NpcAgentActivation>(entity =>
		{
			entity.ToTable("NpcAgentActivations");
			entity.HasKey(x => x.ArtificialIntelligenceId);
			entity.Property(x => x.ArtificialIntelligenceId).HasColumnType("bigint(20)");
			entity.HasOne<ArtificialIntelligence>().WithMany().HasForeignKey(x => x.ArtificialIntelligenceId)
				.OnDelete(DeleteBehavior.Cascade).HasConstraintName("FK_NpcAgentActivations_AI");
		});

		modelBuilder.Entity<NpcAgentWorldPolicy>(entity =>
		{
			entity.ToTable("NpcAgentWorldPolicies");
			entity.HasKey(x => x.Id);
			entity.Property(x => x.Id).ValueGeneratedNever();
			entity.Property(x => x.Model).IsRequired().HasMaxLength(100);
			entity.Property(x => x.ReasoningEffort).IsRequired().HasMaxLength(16);
			entity.Property(x => x.StandardModel).IsRequired().HasMaxLength(100);
			entity.Property(x => x.FeaturedModel).IsRequired().HasMaxLength(100);
			entity.Property(x => x.StandardReasoningEffort).IsRequired().HasMaxLength(16);
			entity.Property(x => x.FeaturedReasoningEffort).IsRequired().HasMaxLength(16);
			entity.Property(x => x.AttentionModel).IsRequired().HasMaxLength(100);
			entity.Property(x => x.AttentionReasoningEffort).IsRequired().HasMaxLength(16);
			entity.Property(x => x.MaxCharacterPeople).HasDefaultValue(100);
			entity.Property(x => x.MaxNotesPerPerson).HasDefaultValue(4);
			entity.Property(x => x.MaxBytesPerNote).HasDefaultValue(512);
			entity.Property(x => x.MaxGeneralNotes).HasDefaultValue(32);
			entity.Property(x => x.MaxGeneralBytes).HasDefaultValue(8192);
		});

		modelBuilder.Entity<NpcAgentMemory>(entity =>
		{
			entity.ToTable("NpcAgentMemories");
			entity.HasKey(x => x.Id);
			entity.Property(x => x.Id).ValueGeneratedOnAdd();
			entity.Property(x => x.ArtificialIntelligenceId).HasColumnType("bigint(20)");
			entity.Property(x => x.NpcCharacterId).HasColumnType("bigint(20)");
			entity.Property(x => x.SubjectId).HasColumnType("bigint(20)");
			entity.Property(x => x.SubjectType).IsRequired().HasMaxLength(48);
			entity.Property(x => x.NoteKey).IsRequired().HasMaxLength(96);
			entity.Property(x => x.Title).IsRequired().HasMaxLength(512);
			entity.Property(x => x.Text).IsRequired().HasMaxLength(4096);
			entity.Property(x => x.SourceMetadata).IsRequired().HasMaxLength(4096);
			entity.HasIndex(x => new { x.ArtificialIntelligenceId, x.NpcCharacterId, x.StoreKind, x.SubjectType, x.SubjectId });
			entity.HasOne<ArtificialIntelligence>().WithMany().HasForeignKey(x => x.ArtificialIntelligenceId)
				.OnDelete(DeleteBehavior.Cascade).HasConstraintName("FK_NpcAgentMemories_AI");
			entity.HasOne<CharacterInstance>().WithMany().HasForeignKey(x => x.NpcCharacterId)
				.OnDelete(DeleteBehavior.Cascade).HasConstraintName("FK_NpcAgentMemories_CharacterInstances");
		});

		modelBuilder.Entity<NpcAgentRequestReservation>(entity =>
		{
			entity.ToTable("NpcAgentRequestReservations");
			entity.HasKey(x => x.Id);
			entity.Property(x => x.Id).ValueGeneratedOnAdd();
			entity.Property(x => x.ArtificialIntelligenceId).HasColumnType("bigint(20)");
			entity.Property(x => x.NpcCharacterId).HasColumnType("bigint(20)");
			entity.Property(x => x.ThinkingLevel).HasMaxLength(16).IsRequired(false);
			entity.Property(x => x.ReviewThroughUtcTicks).HasColumnType("bigint(20)").IsRequired(false);
			entity.Property(x => x.HourWindowUtc).HasColumnType("datetime(6)");
			entity.Property(x => x.DayWindowUtc).HasColumnType("datetime(6)");
			entity.HasIndex(x => new { x.DayWindowUtc, x.IsSettled });
			entity.HasIndex(x => new { x.HourWindowUtc, x.ArtificialIntelligenceId, x.NpcCharacterId });
			entity.HasIndex(x => x.IsInFlight);
			entity.HasIndex(x => new { x.HourWindowUtc, x.WasSubmitted, x.IsAttentionRequest });
		});
	}
}
