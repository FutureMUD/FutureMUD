#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Models;

namespace MudSharp.Database;

public partial class FuturemudDatabaseContext
{
	public virtual DbSet<CommercialContractRecord> CommercialContracts => Set<CommercialContractRecord>();
	public virtual DbSet<CommercialJournalRecord> CommercialJournal => Set<CommercialJournalRecord>();
	public virtual DbSet<CommercialCargoRecord> CommercialCargo => Set<CommercialCargoRecord>();
	public virtual DbSet<CommercialReceiptRecord> CommercialReceipts => Set<CommercialReceiptRecord>();
	public virtual DbSet<CommercialRelationshipRecord> CommercialRelationships => Set<CommercialRelationshipRecord>();

	private static void ConfigureCommercialContracts(ModelBuilder builder)
	{
		builder.Entity<CommercialContractRecord>(e =>
		{
			e.ToTable("CommercialContracts");
			e.HasIndex(x => x.Reference).IsUnique();
			e.HasIndex(x => x.AdvanceId).IsUnique();
			e.HasIndex(x => new { x.Closed, x.Standing });
			e.HasIndex(x => new { x.PrincipalType, x.PrincipalId, x.Closed });
			e.HasIndex(x => new { x.AgentId, x.Closed });
			e.HasIndex(x => x.AgreementId);
			e.Property(x => x.Revision).IsConcurrencyToken();
			e.Property(x => x.Definition).HasColumnType("longtext").HasCharSet("utf8mb4");
			e.Property(x => x.Reference).IsRequired().HasMaxLength(128).HasCharSet("ascii");
		});
		builder.Entity<CommercialJournalRecord>(e =>
		{
			e.ToTable("CommercialJournal");
			e.HasIndex(x => new { x.ContractId, x.Revision }).IsUnique();
			e.HasIndex(x => x.CommitKey).IsUnique();
			e.Property(x => x.CommitKey).HasMaxLength(32).HasCharSet("ascii");
			e.Property(x => x.Event).HasMaxLength(50).HasCharSet("ascii");
			e.Property(x => x.Detail).HasColumnType("longtext").HasCharSet("utf8mb4");
			e.Property(x => x.Balance).HasPrecision(58, 29);
			e.HasOne<CommercialContractRecord>().WithMany().HasForeignKey(x => x.ContractId)
				.OnDelete(DeleteBehavior.Restrict);
		});
		builder.Entity<CommercialCargoRecord>(e =>
		{
			e.ToTable("CommercialCargo");
			e.HasKey(x => x.ItemId);
			e.Property(x => x.ItemId).ValueGeneratedNever();
			e.HasOne<CommercialContractRecord>().WithMany().HasForeignKey(x => x.ContractId)
				.OnDelete(DeleteBehavior.Restrict);
		});
		builder.Entity<CommercialReceiptRecord>(e =>
		{
			e.ToTable("CommercialReceipts");
			e.HasKey(x => x.SaleId);
			e.Property(x => x.SaleId).ValueGeneratedNever();
			e.Property(x => x.Items).HasColumnType("text").HasCharSet("ascii");
			e.Property(x => x.Total).HasPrecision(58, 29);
			e.HasOne<CommercialContractRecord>().WithMany().HasForeignKey(x => x.ContractId)
				.OnDelete(DeleteBehavior.Restrict);
		});
		builder.Entity<CommercialRelationshipRecord>(e =>
		{
			e.ToTable("CommercialRelationships");
			e.HasKey(x => new { x.PrincipalType, x.PrincipalId, x.CharacterId, x.CurrencyId });
			e.Property(x => x.Revision).IsConcurrencyToken();
			e.Property(x => x.Definition).HasColumnType("longtext").HasCharSet("utf8mb4");
		});
	}
}
