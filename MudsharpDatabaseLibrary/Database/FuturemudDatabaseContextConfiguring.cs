using Microsoft.EntityFrameworkCore;
using MudSharp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MudSharp.Database
{
    public partial class FuturemudDatabaseContext
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
			ConfigureDiscordIntegration(modelBuilder);
			ConfigureSkillSelectionGroups(modelBuilder);
			ConfigureQuestionnaires(modelBuilder);
			ConfigureInfluences(modelBuilder);
			ConfigureAnatomyPackages(modelBuilder);
            // Split the OnModelCreating into multiple functions for editor performance reasons
            OnModelCreatingOne(modelBuilder);
            OnModelCreatingTwo(modelBuilder);
            OnModelCreatingThree(modelBuilder);
            OnModelCreatingFour(modelBuilder);
            OnModelCreatingFive(modelBuilder);
            OnModelCreatingSix(modelBuilder);
			OnModelCreatingSeven(modelBuilder);
			OnModelCreatingEight(modelBuilder);

			ConfigureNativeLanguages(modelBuilder);
			ConfigureVancianMagic(modelBuilder);
			ConfigureMagicCasting(modelBuilder);
			ConfigureSpellLifecycles(modelBuilder);
			ConfigureBodyRetirements(modelBuilder);
			ConfigureCharacterArchives(modelBuilder);
			OnModelCreatingCharacterRoomPresence(modelBuilder);
			ConfigureEnvironmentalMagic(modelBuilder);
			ConfigureMagicGathering(modelBuilder);
			ConfigureRegionalGathering(modelBuilder);
			ConfigureRacialMerits(modelBuilder);
			ConfigureAgeDescriptions(modelBuilder);
			ConfigureClanAddresses(modelBuilder);
			modelBuilder.Entity<ShopperLog>(entity =>
			{
				// Keep the existing FK index and unbounded legacy field when adding covering indexes.
				entity.Property(x => x.LogType).HasColumnType("longtext");
				entity.HasIndex(x => x.ShopperId);
				entity.HasIndex(x => new { x.ShopperId, x.DateTime, x.Id });
				entity.HasIndex(x => new { x.ShopperId, x.LogType, x.DateTime, x.Id }).HasPrefixLength(0, 32, 0, 0);
			});
			modelBuilder.Entity<ServerMaintenanceTask>(entity =>
			{
				entity.ToTable("ServerMaintenanceTasks");
				entity.HasKey(x => x.TaskKey);
				entity.Property(x => x.TaskKey).HasMaxLength(64).ValueGeneratedNever();
				entity.Property(x => x.Revision).IsConcurrencyToken();
				entity.Property(x => x.NextRunUtc).HasColumnType("datetime(6)");
				entity.Property(x => x.LastStartedUtc).HasColumnType("datetime(6)");
				entity.Property(x => x.LastFinishedUtc).HasColumnType("datetime(6)");
				entity.Property(x => x.LastOutcome).HasMaxLength(24).IsRequired();
				entity.Property(x => x.LastResult).HasColumnType("text").IsRequired();
				entity.Property(x => x.Retention).HasColumnType("text");
				entity.Property(x => x.RecentRuns).HasColumnType("mediumtext");
			});
			modelBuilder.Entity<StagedPerformanceRecord>(entity =>
			{
				entity.ToTable("StagedPerformanceRecords");
				entity.HasKey(x => x.Id);
				entity.Property(x => x.Kind).HasMaxLength(16).IsRequired();
				entity.Property(x => x.Definition).HasColumnType("longtext").IsRequired();
			});
            OnModelCreatingPartial(modelBuilder);
			ConfigureRoomSpatialOwnership(modelBuilder);
        }
    }
}
