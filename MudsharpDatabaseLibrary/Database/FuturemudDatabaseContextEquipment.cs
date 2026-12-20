using Microsoft.EntityFrameworkCore;
using MudSharp.Models;

#nullable enable

namespace MudSharp.Database;

public partial class FuturemudDatabaseContext
{
	public virtual DbSet<EmploymentEquipmentRequirement> EmploymentEquipmentRequirements { get; set; } = null!;
	public virtual DbSet<EmploymentEquipmentItem> EmploymentEquipmentItems { get; set; } = null!;

	private static void ConfigureEmploymentEquipment(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<EmploymentEquipmentRequirement>(entity =>
		{
			entity.ToTable("EmploymentEquipmentRequirements");
			entity.HasKey(x => new { x.EmploymentHostStateId, x.RuleKey }).HasName("PRIMARY");
			entity.Property(x => x.EmploymentHostStateId).HasColumnType("bigint(20)");
			entity.Property(x => x.RuleKey).RequiredString("varchar(64)");
			entity.Property(x => x.ConfigurationJson).RequiredString("longtext");
			entity.HasOne(x => x.EmploymentHostState)
			      .WithMany()
			      .HasForeignKey(x => x.EmploymentHostStateId)
			      .OnDelete(DeleteBehavior.Cascade)
			      .HasConstraintName("FK_EmploymentEquipmentRequirements_Host");
		});

		modelBuilder.Entity<EmploymentEquipmentItem>(entity =>
		{
			entity.ToTable("EmploymentEquipmentItems");
			entity.HasKey(x => x.GameItemId).HasName("PRIMARY");
			entity.Property(x => x.GameItemId).HasColumnType("bigint(20)").ValueGeneratedNever();
			entity.Property(x => x.EmploymentHostStateId).HasColumnType("bigint(20)");
			entity.Property(x => x.RuleKey).RequiredString("varchar(64)");
			entity.Property(x => x.InspectionJson).RequiredString("longtext");
			entity.HasIndex(x => new { x.EmploymentHostStateId, x.RuleKey })
			      .HasDatabaseName("IX_EmploymentEquipmentItems_Requirement");
			entity.HasOne(x => x.Requirement)
			      .WithMany()
			      .HasForeignKey(x => new { x.EmploymentHostStateId, x.RuleKey })
			      .OnDelete(DeleteBehavior.Cascade)
			      .HasConstraintName("FK_EmploymentEquipmentItems_Requirement");
		});
	}
}
