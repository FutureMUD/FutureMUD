#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Models;

namespace MudSharp.Database;

public partial class FuturemudDatabaseContext
{
	public virtual DbSet<TableGameLicence> TableGameLicences { get; set; } = null!;
	public virtual DbSet<TableGameWager> TableGameWagers { get; set; } = null!;
	public virtual DbSet<GamingVenue> GamingVenues { get; set; } = null!;
	public virtual DbSet<GamingTable> GamingTables { get; set; } = null!;
	public virtual DbSet<GamingBooking> GamingBookings { get; set; } = null!;
	public virtual DbSet<GamingOperation> GamingOperations { get; set; } = null!;
	public virtual DbSet<GamingRound> GamingRounds { get; set; } = null!;
	public virtual DbSet<GamingObservation> GamingObservations { get; set; } = null!;
	public virtual DbSet<SecuritySite> SecuritySites { get; set; } = null!;
	public virtual DbSet<SecurityPost> SecurityPosts { get; set; } = null!;
	public virtual DbSet<SecurityRecord> SecurityRecords { get; set; } = null!;

	public virtual DbSet<GamingTrickRecord> GamingTrickRecords { get; set; } = null!;
	public virtual DbSet<GamingWitness> GamingWitnesses { get; set; } = null!;

	private static void ConfigureTableGames(ModelBuilder builder)
	{
		builder.Entity<GamingTrickRecord>(entity =>
		{
			entity.ToTable("GamingTrickRecords");
			entity.HasKey(e => new { e.RoundKey, e.SubjectId }).HasName("PRIMARY");
			entity.Property(e => e.RoundKey).HasMaxLength(32).HasCharSet("ascii");
			entity.Property(e => e.Act).IsRequired().HasMaxLength(32).HasCharSet("ascii");
			entity.Property(e => e.Result).IsRequired().HasMaxLength(32).HasCharSet("ascii");
			entity.Property(e => e.Transfer).HasMaxLength(320).HasCharSet("ascii");
			entity.HasIndex(e => e.ResolvedAt);
		});

		builder.Entity<GamingWitness>(entity =>
		{
			entity.ToTable("GamingWitnesses");
			entity.HasKey(e => e.Id).HasName("PRIMARY");
			entity.HasIndex(e => new { e.RoundKey, e.SubjectId, e.WitnessId }).IsUnique();
			entity.HasIndex(e => new { e.WitnessId, e.ReportedAt, e.ObservedAt });
			entity.HasIndex(e => new { e.AuthorityId, e.ReportedAt });
			entity.Property(e => e.RoundKey).IsRequired().HasMaxLength(32).HasCharSet("ascii");
			entity.Property(e => e.Account).IsRequired().HasColumnType("text").HasCharSet("utf8mb4");
			entity.Property(e => e.GameTime).IsRequired().HasColumnType("text").HasCharSet("utf8mb4");
			entity.Property(e => e.Reporter).HasColumnType("text").HasCharSet("utf8mb4");
			entity.Property(e => e.Recognised).HasColumnType("bit(1)");
			entity.Property(e => e.Completed).HasColumnType("bit(1)");
			entity.Property(e => e.ReportedAt).IsConcurrencyToken();
		});

		builder.Entity<SecuritySite>(entity =>
		{
			entity.ToTable("SecuritySites");
			entity.HasKey(e => e.Id).HasName("PRIMARY");
			entity.HasIndex(e => e.Name).IsUnique();
			entity.HasIndex(e => new { e.HostType, e.HostId });
			entity.Property(e => e.Name).IsRequired().HasMaxLength(160).HasCharSet("utf8mb4");
			entity.Property(e => e.Version).IsConcurrencyToken();
			entity.Property(e => e.Enabled).HasColumnType("bit(1)");
			entity.Property(e => e.InvitationOnly).HasColumnType("bit(1)");
		});

		builder.Entity<SecurityPost>(entity =>
		{
			entity.ToTable("SecurityPosts");
			entity.HasKey(e => e.Id).HasName("PRIMARY");
			entity.HasIndex(e => new { e.SiteId, e.Name }).IsUnique();
			entity.HasIndex(e => e.RoomId);
			entity.HasIndex(e => e.JobListingId);
			entity.HasOne(e => e.Site).WithMany(e => e.Posts).HasForeignKey(e => e.SiteId);
			entity.Property(e => e.Name).IsRequired().HasMaxLength(80).HasCharSet("utf8mb4");
			entity.Property(e => e.Required).HasColumnType("bit(1)");
			entity.Property(e => e.AcceptWorkers).HasColumnType("bit(1)");
			entity.Property(e => e.Route).IsRequired().HasMaxLength(800).HasCharSet("ascii");
		});

		builder.Entity<SecurityRecord>(entity =>
		{
			entity.ToTable("SecurityRecords");
			entity.HasKey(e => e.Id).HasName("PRIMARY");
			entity.HasIndex(e => new { e.SiteId, e.RecordedAt });
			entity.HasIndex(e => new { e.SiteId, e.SubjectId, e.Kind, e.ExpiresAt });
			entity.HasOne<SecuritySite>().WithMany().HasForeignKey(e => e.SiteId).OnDelete(DeleteBehavior.Restrict);
			entity.Property(e => e.Kind).IsRequired().HasMaxLength(32).HasCharSet("ascii");
			entity.Property(e => e.Detail).IsRequired().HasColumnType("text").HasCharSet("utf8mb4");
		});

		builder.Entity<GamingOperation>(entity =>
		{
			entity.Property(e => e.Handling).HasMaxLength(1000).HasCharSet("utf8mb4");
			entity.ToTable("GamingOperations");
			entity.HasKey(e => e.Id).HasName("PRIMARY");
			entity.HasIndex(e => e.Name).IsUnique();
			entity.HasIndex(e => new { e.SurfaceId, e.RulesId }).IsUnique();
			entity.Property(e => e.Name).IsRequired().HasMaxLength(160).HasCharSet("utf8mb4");
			entity.Property(e => e.Version).IsConcurrencyToken();
			entity.Property(e => e.Enabled).HasColumnType("bit(1)");
			entity.Property(e => e.AllowNpcs).HasColumnType("bit(1)");
			entity.Property(e => e.Professional).HasColumnType("bit(1)");
			entity.Property(e => e.HouseFee).HasPrecision(58, 29);
			entity.HasOne<SecuritySite>().WithMany().HasForeignKey(e => e.SecuritySiteId).OnDelete(DeleteBehavior.Restrict);
			entity.Property(e => e.MaximumUnit).HasPrecision(58, 29);
		});

		builder.Entity<GamingRound>(entity =>
		{
			entity.Property(e => e.Handling).HasMaxLength(1000).HasCharSet("utf8mb4");
			entity.ToTable("GamingRounds");
			entity.HasKey(e => e.RoundKey).HasName("PRIMARY");
			entity.HasIndex(e => new { e.SittingKey, e.KeeperId, e.AuthorityId });
			entity.HasIndex(e => new { e.OperationId, e.FundedAt });
			entity.Property(e => e.RoundKey).HasMaxLength(32).HasCharSet("ascii");
			entity.Property(e => e.SittingKey).IsRequired().HasMaxLength(32).HasCharSet("ascii");
			entity.Property(e => e.Equipment).IsRequired().HasColumnType("text").HasCharSet("ascii");
			entity.Property(e => e.Title).IsRequired().HasColumnType("text").HasCharSet("utf8mb4");
			entity.Property(e => e.Terms).IsRequired().HasColumnType("text").HasCharSet("utf8mb4");
			entity.Property(e => e.GameTime).IsRequired().HasColumnType("text").HasCharSet("utf8mb4");
			entity.Property(e => e.HouseEarnings).HasPrecision(58, 29).IsConcurrencyToken();
		});

		builder.Entity<GamingObservation>(entity =>
		{
			entity.ToTable("GamingObservations");
			entity.HasKey(e => e.Id).HasName("PRIMARY");
			entity.HasIndex(e => new { e.SittingKey, e.KeeperId, e.AuthorityId, e.WitnessId }).IsUnique();
			entity.HasIndex(e => new { e.WitnessId, e.ReportedAt, e.ObservedAt });
			entity.HasIndex(e => new { e.AuthorityId, e.ReportedAt });
			entity.HasOne<GamingRound>().WithMany().HasForeignKey(e => e.RoundKey).OnDelete(DeleteBehavior.Restrict);
			entity.Property(e => e.RoundKey).IsRequired().HasMaxLength(32).HasCharSet("ascii");
			entity.Property(e => e.SittingKey).IsRequired().HasMaxLength(32).HasCharSet("ascii");
			entity.Property(e => e.Account).IsRequired().HasColumnType("text").HasCharSet("utf8mb4");
			entity.Property(e => e.Reporter).HasColumnType("text").HasCharSet("utf8mb4");
			entity.Property(e => e.Recognised).HasColumnType("bit(1)");
			entity.Property(e => e.ReportedAt).IsConcurrencyToken();
		});

		builder.Entity<GamingVenue>(entity =>
		{
			entity.ToTable("GamingVenues");
			entity.HasKey(e => e.Id).HasName("PRIMARY");
			entity.HasIndex(e => e.Name).IsUnique();
			entity.Property(e => e.Name).IsRequired().HasMaxLength(160).HasCharSet("utf8mb4");
			entity.Property(e => e.LessonPrompt).HasMaxLength(1000).HasCharSet("utf8mb4");
			entity.Property(e => e.Fee).HasPrecision(58, 29);
			entity.Property(e => e.Enabled).HasColumnType("bit(1)");
		});

		builder.Entity<GamingTable>(entity =>
		{
			entity.Property(e => e.Handling).HasMaxLength(1000).HasCharSet("utf8mb4");
			entity.ToTable("GamingTables");
			entity.HasKey(e => e.SurfaceId).HasName("PRIMARY");
			entity.Property(e => e.SurfaceId).ValueGeneratedNever();
			entity.HasIndex(e => new { e.RoomId, e.Label }).IsUnique();
			entity.HasOne(e => e.Venue).WithMany(e => e.Tables).HasForeignKey(e => e.VenueId);
			entity.Property(e => e.Label).IsRequired().HasMaxLength(80).HasCharSet("utf8mb4");
			entity.Property(e => e.Service).IsRequired().HasMaxLength(16).HasCharSet("ascii");
			entity.Property(e => e.MinimumUnit).HasPrecision(58, 29);
			entity.Property(e => e.ScheduledRegular).HasColumnType("bit(1)");
			entity.Property(e => e.RegularSponsors).HasColumnType("bit(1)");
		});

		builder.Entity<GamingTableGame>(entity =>
		{
			entity.ToTable("GamingTableGames");
			entity.HasKey(e => new { e.SurfaceId, e.RulesId }).HasName("PRIMARY");
			entity.HasOne(e => e.Table).WithMany(e => e.Games).HasForeignKey(e => e.SurfaceId);
		});

		builder.Entity<GamingBooking>(entity =>
		{
			entity.ToTable("GamingBookings");
			entity.HasKey(e => e.Id).HasName("PRIMARY");
			entity.HasIndex(e => e.ActiveHostId).IsUnique();
			entity.HasIndex(e => e.LessonKey).IsUnique();
			entity.HasIndex(e => e.SlotKey).IsUnique();
			entity.HasIndex(e => new { e.HostId, e.CollectedAt });
			entity.HasIndex(e => new { e.VenueId, e.EarnedAt, e.ReleasedAt });
			entity.HasIndex(e => new { e.SurfaceId, e.RoundKey });
			entity.Property(e => e.Id).IsRequired().HasMaxLength(32).HasCharSet("ascii");
			entity.Property(e => e.CollectionKey).HasMaxLength(32).HasCharSet("ascii");
			entity.Property(e => e.RoundKey).HasMaxLength(32).HasCharSet("ascii");
			entity.Property(e => e.SlotKey).HasMaxLength(48).HasCharSet("ascii");
			entity.Property(e => e.LessonKey).HasMaxLength(48).HasCharSet("ascii");
			entity.Property(e => e.Lesson).HasColumnType("bit(1)");
			entity.Property(e => e.Fee).HasPrecision(58, 29);
		});

		builder.Entity<TableGameLicence>(entity =>
		{
			entity.Property(e => e.Handling).HasMaxLength(1000).HasCharSet("utf8mb4");
			entity.ToTable("TableGameLicences");
			entity.HasKey(e => e.Id).HasName("PRIMARY");
			entity.HasIndex(e => new { e.RoomId, e.SurfaceId, e.RulesId }).IsUnique();
			entity.Property(e => e.InvitationOnly).HasColumnType("bit(1)");
			entity.Property(e => e.Keeper).IsRequired().HasMaxLength(200).HasCharSet("utf8mb4");
			entity.Property(e => e.MaximumUnit).HasPrecision(58, 29);
		});

		builder.Entity<TableGameWager>(entity =>
		{
			entity.ToTable("TableGameWagers");
			entity.HasKey(e => new { e.RoundKey, e.Seat }).HasName("PRIMARY");
			entity.HasIndex(e => new { e.RoundKey, e.CharacterId }).IsUnique();
			entity.HasIndex(e => new { e.CharacterId, e.CollectedAt, e.CurrencyId });
			entity.HasIndex(e => new { e.CharacterId, e.FundedAt });
			entity.HasIndex(e => new { e.SettledAt, e.ComponentId });
			entity.Property(e => e.RoundKey).IsRequired().HasMaxLength(32).HasCharSet("ascii");
			entity.Property(e => e.CollectionKey).HasMaxLength(32).HasCharSet("ascii");
			entity.Property(e => e.Result).HasMaxLength(80).HasCharSet("ascii");
			entity.Property(e => e.Unit).HasPrecision(58, 29);
			entity.Property(e => e.Quantum).HasPrecision(58, 29);
			entity.Property(e => e.Reserved).HasPrecision(58, 29);
			entity.Property(e => e.Committed).HasPrecision(58, 29);
			entity.Property(e => e.Award).HasPrecision(58, 29);
		});
	}
}
