#nullable enable

using System.Linq;
using Microsoft.EntityFrameworkCore;
using MudSharp.Models;

namespace MudSharp.Database;

public partial class FuturemudDatabaseContext
{
	private static void ConfigureEconomyRetention(ModelBuilder modelBuilder)
	{
		var runs = modelBuilder.Entity<EconomyRetentionRun>();
		runs.ToTable("EconomyRetentionRuns");
		runs.HasKey(x => x.QueueId);
		runs.Property(x => x.QueueId).ValueGeneratedNever();
		runs.Property(x => x.LastSuccessUtc).HasColumnType("datetime(6)");
		runs.HasData(Enumerable.Range(1, 5).Select(id => new EconomyRetentionRun { QueueId = id }));
		ConfigureJournalRetention(modelBuilder);
		ConfigureStatementRetention(modelBuilder);
	}
}
