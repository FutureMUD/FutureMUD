#nullable enable
using Microsoft.EntityFrameworkCore;
using MudSharp.Models;

namespace MudSharp.Database;

public partial class FuturemudDatabaseContext
{
	public virtual DbSet<ChargenQuestionnaire> ChargenQuestionnaires { get; set; } = null!;
	public virtual DbSet<ChargenQuestion> ChargenQuestions { get; set; } = null!;
	public virtual DbSet<ChargenAnswer> ChargenAnswers { get; set; } = null!;
	public virtual DbSet<CharacterQuestionnaireHistory> CharacterQuestionnaireHistories { get; set; } = null!;

	private static void ConfigureQuestionnaires(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<ChargenQuestionnaire>(entity =>
		{
			entity.ToTable("ChargenQuestionnaires");
			entity.HasKey(x => x.Id);
			entity.Property(x => x.Name).HasMaxLength(180);
			entity.HasIndex(x => x.Name).IsUnique();
			entity.Property(x => x.Definition).HasColumnType("longtext");
			entity.Property(x => x.Revision).IsConcurrencyToken();
		});
		modelBuilder.Entity<ChargenQuestion>(entity =>
		{
			entity.ToTable("ChargenQuestions");
			entity.HasKey(x => x.Id);
			entity.Property(x => x.Name).HasMaxLength(180);
			entity.HasIndex(x => x.Name).IsUnique();
			entity.HasOne<ChargenQuestionnaire>().WithMany().HasForeignKey(x => x.QuestionnaireId).OnDelete(DeleteBehavior.Restrict);
			entity.Property(x => x.Definition).HasColumnType("longtext");
			entity.Property(x => x.Revision).IsConcurrencyToken();
		});
		modelBuilder.Entity<ChargenAnswer>(entity =>
		{
			entity.ToTable("ChargenAnswers");
			entity.HasKey(x => x.Id);
			entity.Property(x => x.Name).HasMaxLength(180);
			entity.HasIndex(x => new { x.QuestionId, x.Name }).IsUnique();
			entity.HasOne<ChargenQuestion>().WithMany().HasForeignKey(x => x.QuestionId).OnDelete(DeleteBehavior.Restrict);
			entity.Property(x => x.Definition).HasColumnType("longtext");
			entity.Property(x => x.Revision).IsConcurrencyToken();
		});
		modelBuilder.Entity<CharacterQuestionnaireHistory>(entity =>
		{
			entity.ToTable("CharacterQuestionnaireHistories");
			entity.HasKey(x => x.CharacterId);
			entity.Property(x => x.CharacterId).ValueGeneratedNever();
			entity.HasOne<Character>().WithOne().HasForeignKey<CharacterQuestionnaireHistory>(x => x.CharacterId)
				.OnDelete(DeleteBehavior.Cascade);
			entity.HasIndex(x => x.ApplicationId).IsUnique();
			entity.Property(x => x.Responses).HasColumnType("longtext");
			entity.Property(x => x.Delivery).HasColumnType("longtext").IsConcurrencyToken();
		});
	}
}
