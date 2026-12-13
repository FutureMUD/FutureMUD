#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Database;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.Vehicles;
using MySqlConnector;

namespace MudSharp_Unit_Tests.Vehicles;

[TestClass, DoNotParallelize]
public class VehicleRouteMotionRecoveryMySqlTests
{
	[TestMethod, TestCategory("Integration")]
	[DataRow(VehicleRouteResourceKind.Fuel)]
	[DataRow(VehicleRouteResourceKind.Power)]
	public void VehicleMotionCheckpointAndRecovery_PersistCohortAndReplayIdempotently(
		VehicleRouteResourceKind resourceKind)
	{
		var connection = Environment.GetEnvironmentVariable("FUTUREMUD_VEHICLE_RECOVERY_TEST_CONNECTION");
		if (string.IsNullOrWhiteSpace(connection))
		{
			Assert.Inconclusive("Requires an explicitly provisioned, disposable vehicle-recovery MySQL world.");
		}

		var settings = new MySqlConnectionStringBuilder(connection);
		Assert.AreEqual("vehicle_recovery_f10_live", settings.Database,
			"This test is restricted to the disposable F10 recovery fixture.");

		var previous = FMDB.ConnectionString;
		FMDB.ConnectionString = connection;
		try
		{
			Exercise(resourceKind);
		}
		finally
		{
			FMDB.ConnectionString = previous;
		}
	}

	private static void Exercise(VehicleRouteResourceKind resourceKind)
	{
		long vehicleId;
		long secondVehicleId;
		long characterId;
		long instanceId;
		long primaryInstanceId;
		long routeRoomId;
		long itemId;
		Dictionary<long, (decimal? Position, int MovementStatus, int LocationType)> originalVehicles;
		decimal? originalCharacterPosition;
		decimal? originalInstancePosition;
		decimal? originalPrimaryInstancePosition;
		decimal? originalItemPosition;
		long[] exteriorItemIds;
		Dictionary<long, decimal?> originalExteriorItemPositions;
		const decimal checkpoint = 42.375m;
		var operationId = Guid.NewGuid().ToString("N");
		var unrelatedOperationId = Guid.NewGuid().ToString("N");

		using (new FMDB())
		{
			var db = FMDB.Context;
			Assert.AreEqual(0, db.ActiveRouteMotions.Count(),
				"Recovery scans all active vehicle motions; the disposable fixture must start clean.");
			var route = db.RouteRooms.OrderBy(x => x.RoomId).FirstOrDefault();
			var vehicles = db.Vehicles.OrderBy(x => x.Id).Take(2).ToArray();
			Assert.IsNotNull(route, "The disposable world needs at least one RouteRoom.");
			Assert.AreEqual(2, vehicles.Length, "The F10 fixture needs two persisted Vehicles in the cohort.");
			var exteriorItemIdsForVehicles = vehicles.Where(x => x.ExteriorItemId.HasValue)
				.Select(x => x.ExteriorItemId!.Value).Distinct().ToArray();
			Assert.AreEqual(2, exteriorItemIdsForVehicles.Length,
				"The fixture needs a distinct exterior item for each cohort vehicle.");
			var item = db.GameItems.Where(x => !exteriorItemIdsForVehicles.Contains(x.Id))
				.OrderBy(x => x.Id).FirstOrDefault();
			Assert.IsNotNull(item, "The disposable world needs at least one GameItem for the resource save probe.");
			var exteriorItems = db.GameItems.Where(x => exteriorItemIdsForVehicles.Contains(x.Id)).ToArray();
			Assert.AreEqual(exteriorItemIdsForVehicles.Length, exteriorItems.Length,
				"Every referenced vehicle exterior item should be present for cohort restoration coverage.");
			var instance = db.CharacterInstances.Where(x => !x.IsPrimary && db.CharacterInstances.Any(y =>
				y.CharacterId == x.CharacterId && y.IsPrimary)).OrderBy(x => x.Id).FirstOrDefault();
			Assert.IsNotNull(instance,
				"The disposable world needs a character with both primary and secondary instances to exercise cohort identity.");
			var character = db.Characters.Find(instance!.CharacterId);
			var primaryInstance = db.CharacterInstances.Single(x =>
				x.CharacterId == instance.CharacterId && x.IsPrimary);
			Assert.IsNotNull(character, "The selected secondary instance needs its Character row.");

			var vehicle = vehicles[0];
			var secondVehicle = vehicles[1];
			vehicleId = vehicle.Id;
			secondVehicleId = secondVehicle.Id;
			itemId = item!.Id;
			exteriorItemIds = exteriorItems.Select(x => x.Id).ToArray();
			characterId = character!.Id;
			instanceId = instance!.Id;
			primaryInstanceId = primaryInstance.Id;
			routeRoomId = route!.RoomId;
			originalVehicles = vehicles.ToDictionary(x => x.Id,
				x => (x.CurrentRoutePosition, x.MovementStatus, x.LocationType));
			originalCharacterPosition = character.RoutePosition;
			originalInstancePosition = instance.RoutePosition;
			originalPrimaryInstancePosition = primaryInstance.RoutePosition;
			originalItemPosition = item.RoutePosition;
			originalExteriorItemPositions = exteriorItems.ToDictionary(x => x.Id, x => x.RoutePosition);
			foreach (var cohortVehicle in vehicles)
			{
				cohortVehicle.CurrentRoutePosition = 1m;
				cohortVehicle.MovementStatus = (int)VehicleMovementStatus.Moving;
				cohortVehicle.LocationType = (int)VehicleLocationType.Route;
			}
			instance.RoutePosition = 1m;
			foreach (var exteriorItem in exteriorItems) exteriorItem.RoutePosition = 1m;
			var participants = vehicles.Select(x => (object)new
					{ Type = "Vehicle", Id = x.Id, InstanceId = (long?)null })
				.Concat(exteriorItems.Select(x => (object)new
					{ Type = "GameItem", Id = x.Id, InstanceId = (long?)null }))
				.Append(new { Type = "Character", Id = characterId, InstanceId = (long?)instanceId })
				.ToArray();
			db.ActiveRouteMotions.Add(new MudSharp.Models.ActiveRouteMotion
			{
				MoverType = DatabaseVehicleRouteMotionPersistence.VehicleMoverType,
				MoverId = vehicleId,
				RouteRoomId = routeRoomId,
				CheckpointPositionMetres = checkpoint,
				TargetMinimumPositionMetres = 0m,
				TargetMaximumPositionMetres = 100m,
				Direction = 1,
				SpeedMetresPerSecond = 1m,
				RemainingDurationMilliseconds = 5000,
				TopologyVersion = Math.Max(1, route.TopologyVersion),
				Status = 0,
				OperationId = operationId,
				CheckpointSequence = 3,
				StateData = JsonSerializer.Serialize(new
				{
					JourneyId = (long?)null,
					LegId = (long?)null,
					StepSequence = (int?)null,
					Participants = participants
				}),
				CreatedDateTime = DateTime.UtcNow,
				LastCheckpointDateTime = DateTime.UtcNow
			});
			db.ActiveRouteMotions.Add(new MudSharp.Models.ActiveRouteMotion
			{
				MoverType = 0,
				MoverId = long.MaxValue,
				RouteRoomId = routeRoomId,
				CheckpointPositionMetres = 17m,
				TargetMinimumPositionMetres = 0m,
				TargetMaximumPositionMetres = 100m,
				Direction = 1,
				SpeedMetresPerSecond = 1m,
				RemainingDurationMilliseconds = 5000,
				TopologyVersion = Math.Max(1, route.TopologyVersion),
				Status = 0,
				OperationId = unrelatedOperationId,
				CheckpointSequence = 1,
				CreatedDateTime = DateTime.UtcNow,
				LastCheckpointDateTime = DateTime.UtcNow
			});
			db.SaveChanges();
		}

		try
		{
			var persistence = new DatabaseVehicleRouteMotionPersistence();
			var applyCalls = 0;
			var resourceSaveable = new PersistedItemResourceSaveable(itemId, 3.25m);
			var committed = Checkpoint(4, checkpoint, 4_000, 0.25, resourceSaveable);
			persistence.CommitCheckpoint(committed, charges =>
			{
				applyCalls++;
				Assert.AreEqual(1, charges.Count);
			});
			Assert.AreEqual(1, applyCalls);

			// A new persistence call and connection reads the durable row and ledger. Replay must
			// validate the exact charge and must not call the resource mutation again.
			new DatabaseVehicleRouteMotionPersistence().CommitCheckpoint(committed, _ => applyCalls++);
			Assert.AreEqual(1, applyCalls);
			using (new FMDB())
			{
				var motion = FMDB.Context.ActiveRouteMotions.Include(x => x.ResourceLedger)
					.Single(x => x.OperationId == operationId);
				Assert.AreEqual(4L, motion.CheckpointSequence);
				Assert.AreEqual(checkpoint, motion.CheckpointPositionMetres);
				Assert.AreEqual(1, motion.ResourceLedger.Count);
				Assert.AreEqual((int)resourceKind, motion.ResourceLedger.Single().ResourceType);
				Assert.AreEqual(0.25m, motion.ResourceLedger.Single().ConsumedAmount);
				Assert.AreEqual(3.25m, FMDB.Context.GameItems.Find(itemId)!.RoutePosition);
				Assert.AreEqual(1, resourceSaveable.SaveCount);
			}

			var failed = Checkpoint(5, 50.125m, 3_000, 0.5, new PersistedItemResourceSaveable(itemId, 9.5m));
			var failedApplyCalls = 0;
			Assert.ThrowsExactly<InvalidOperationException>(() =>
				new DatabaseVehicleRouteMotionPersistence().CommitCheckpoint(failed, _ =>
				{
					FMDB.Context.GameItems.Find(itemId)!.RoutePosition = 9.5m;
					FMDB.Context.SaveChanges();
					failedApplyCalls++;
					throw new InvalidOperationException("Simulated resource application failure after a database write.");
				}));
			Assert.AreEqual(1, failedApplyCalls, "The rollback scenario must fail during save after resource application.");
			using (new FMDB())
			{
				var db = FMDB.Context;
				var motion = db.ActiveRouteMotions.Include(x => x.ResourceLedger)
					.Single(x => x.OperationId == operationId);
				Assert.AreEqual(4L, motion.CheckpointSequence);
				Assert.AreEqual(checkpoint, motion.CheckpointPositionMetres);
				Assert.AreEqual(1, motion.ResourceLedger.Count);
				foreach (var cohortVehicleId in new[] { vehicleId, secondVehicleId })
				{
					Assert.AreEqual(checkpoint, db.Vehicles.Find(cohortVehicleId)!.CurrentRoutePosition);
				}
				Assert.AreEqual(checkpoint, db.CharacterInstances.Find(instanceId)!.RoutePosition);
				foreach (var exteriorItemId in exteriorItemIds)
				{
					Assert.AreEqual(checkpoint, db.GameItems.Find(exteriorItemId)!.RoutePosition);
				}
				Assert.AreEqual(3.25m, db.GameItems.Find(itemId)!.RoutePosition,
					"A failed resource save must roll back its persisted item mutation with the checkpoint and ledger.");
				Assert.AreEqual(originalCharacterPosition, db.Characters.Find(characterId)!.RoutePosition,
					"Moving a secondary instance must not replace the primary character's compatibility position.");
				Assert.AreEqual(originalPrimaryInstancePosition, db.CharacterInstances.Find(primaryInstanceId)!.RoutePosition,
					"The primary instance must remain at its own route position.");
			}

			using (new FMDB())
			{
				var db = FMDB.Context;
				const decimal uncommittedPosition = 44m;
				foreach (var cohortVehicleId in new[] { vehicleId, secondVehicleId })
				{
					var cohortVehicle = db.Vehicles.Find(cohortVehicleId)!;
					cohortVehicle.CurrentRoutePosition = uncommittedPosition;
					cohortVehicle.MovementStatus = (int)VehicleMovementStatus.Moving;
				}
				foreach (var exteriorItemId in exteriorItemIds)
				{
					db.GameItems.Find(exteriorItemId)!.RoutePosition = uncommittedPosition;
				}
				db.CharacterInstances.Find(instanceId)!.RoutePosition = uncommittedPosition;
				db.SaveChanges();
			}

			Assert.AreEqual(1, DatabaseVehicleRouteMotionPersistence.FreezeInterruptedVehicleMotions());
			using (new FMDB())
			{
				var db = FMDB.Context;
				var character = db.Characters.Find(characterId)!;
				var instance = db.CharacterInstances.Find(instanceId)!;
				foreach (var cohortVehicleId in new[] { vehicleId, secondVehicleId })
				{
					var cohortVehicle = db.Vehicles.Find(cohortVehicleId)!;
					Assert.AreEqual(checkpoint, cohortVehicle.CurrentRoutePosition);
					Assert.AreEqual((int)VehicleMovementStatus.Stationary, cohortVehicle.MovementStatus);
					Assert.AreEqual((int)VehicleLocationType.Route, cohortVehicle.LocationType);
				}
				Assert.AreEqual(checkpoint, instance.RoutePosition);
				foreach (var exteriorItemId in exteriorItemIds)
				{
					Assert.AreEqual(checkpoint, db.GameItems.Find(exteriorItemId)!.RoutePosition,
						"Each vehicle's available exterior item must be restored to the cohort checkpoint.");
				}
				Assert.AreEqual(originalCharacterPosition, character.RoutePosition,
					"Secondary movement must not overwrite the primary identity position.");
				Assert.AreEqual(originalPrimaryInstancePosition, db.CharacterInstances.Find(primaryInstanceId)!.RoutePosition);
				Assert.AreEqual(3.25m, db.GameItems.Find(itemId)!.RoutePosition,
					"Recovery must preserve the already charged resource balance.");
				Assert.IsFalse(db.ActiveRouteMotions.Any(x => x.OperationId == operationId));
				Assert.IsTrue(db.ActiveRouteMotions.Any(x => x.OperationId == unrelatedOperationId),
					"Recovery must leave non-vehicle motion rows alone.");
			}

			Assert.AreEqual(0, DatabaseVehicleRouteMotionPersistence.FreezeInterruptedVehicleMotions(),
				"A second recovery pass must not apply or consume the same checkpoint again.");
		}
		finally
		{
			using (new FMDB())
			{
				var db = FMDB.Context;
				db.ActiveRouteMotions.RemoveRange(db.ActiveRouteMotions.Where(x =>
					x.OperationId == operationId || x.OperationId == unrelatedOperationId));
				foreach (var (id, original) in originalVehicles)
				{
					var vehicle = db.Vehicles.Find(id);
					if (vehicle is null) continue;
					vehicle.CurrentRoutePosition = original.Position;
					vehicle.MovementStatus = original.MovementStatus;
					vehicle.LocationType = original.LocationType;
				}
				var character = db.Characters.Find(characterId);
				if (character is not null) character.RoutePosition = originalCharacterPosition;
				var instance = db.CharacterInstances.Find(instanceId);
				if (instance is not null) instance.RoutePosition = originalInstancePosition;
				var item = db.GameItems.Find(itemId);
				if (item is not null) item.RoutePosition = originalItemPosition;
				foreach (var (id, position) in originalExteriorItemPositions)
				{
					var exteriorItem = db.GameItems.Find(id);
					if (exteriorItem is not null) exteriorItem.RoutePosition = position;
				}
				var primaryInstance = db.CharacterInstances.Find(primaryInstanceId);
				if (primaryInstance is not null) primaryInstance.RoutePosition = originalPrimaryInstancePosition;
				db.SaveChanges();
			}
		}

		VehicleRouteMotionCheckpoint Checkpoint(long sequence, decimal position, int remainingMs, double amount,
			ISaveable saveable) => new(
			Guid.ParseExact(operationId, "N"), sequence, (double)position, TimeSpan.FromMilliseconds(remainingMs),
			[
				new VehicleRouteResourceCharge(1, vehicleId, resourceKind, null, resourceKind.ToString(),
					amount, saveable.Gameworld, [saveable], () => { }, () => { })
			]);
	}

	private sealed class PersistedItemResourceSaveable(long itemId, decimal position) : ISaveable
	{
		public IFuturemud Gameworld => null!;
		public bool Changed { get; set; } = true;
		public int SaveCount { get; private set; }

		public void Save()
		{
			SaveCount++;
			FMDB.Context.GameItems.Find(itemId)!.RoutePosition = position;
		}
	}
}
