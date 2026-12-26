#nullable enable

using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Construction;
using MudSharp.Framework;
using MudSharp.Vehicles;

namespace MudSharp_Unit_Tests;

[TestClass]
public class VehicleRouteContractTests
{
	[TestMethod]
	public void MovementProfile_DefaultRoutePropertiesPreserveExistingProfiles()
	{
		IVehicleMovementProfilePrototype profile = new MovementProfilePrototypeStub();

		Assert.AreEqual(0.0, profile.RouteSpeedMetresPerSecond);
		Assert.AreEqual(RouteVehiclePropulsionMode.Powered, profile.RoutePropulsionMode);
		Assert.AreEqual(0.0, profile.RouteFuelVolumePerMetre);
		Assert.AreEqual(0.0, profile.RoutePowerDrawWatts);
		Assert.IsFalse(profile.AutomaticOperationCapable);
	}

	[TestMethod]
	public void CompartmentPrototype_DefaultInteriorPropertiesPreserveExistingPrototypes()
	{
		IVehicleCompartmentPrototype compartment = new CompartmentPrototypeStub();

		Assert.IsNull(compartment.InteriorTerrainId);
		Assert.IsNull(compartment.InteriorTerrain);
		Assert.AreEqual(RoomOutdoorsType.Indoors, compartment.InteriorOutdoorsType);
	}

	[TestMethod]
	public void JourneyState_PreservesStoredStateCodes()
	{
		// Both the journey and its event history read these persisted integers directly.
		var stored = new[]
		{
			VehicleJourneyState.Scheduled, VehicleJourneyState.Boarding, VehicleJourneyState.Held,
			VehicleJourneyState.Departing, VehicleJourneyState.EnRoute, VehicleJourneyState.Dwelling,
			VehicleJourneyState.Arrived, VehicleJourneyState.Cancelled, VehicleJourneyState.Faulted
		};
		for (var code = 0; code < stored.Length; code++)
		{
			Assert.AreEqual(stored[code], (VehicleJourneyState)code);
		}
	}

	private sealed class MovementProfilePrototypeStub : IVehicleMovementProfilePrototype
	{
		public string Name => "movement";
		public long Id => 1;
		public string FrameworkItemType => "MovementProfilePrototypeStub";
		public VehicleMovementProfileType MovementType => VehicleMovementProfileType.RoomExit;
		public VehicleMovementEnvironment MovementEnvironment => VehicleMovementEnvironment.Unrestricted;
		public bool ExposesOccupantsToWater => false;
		public bool IsDefault => true;
		public double RequiredPowerSpikeInWatts => 0.0;
		public double MinimumEnginePowerInWatts => 0.0;
		public long? FuelLiquidId => null;
		public double FuelVolumePerMove => 0.0;
		public string RequiredInstalledRole => string.Empty;
		public bool RequiresTowLinksClosed => false;
		public bool RequiresAccessPointsClosed => false;
		public IEnumerable<IVehiclePropulsionProfilePrototype> PropulsionProfiles =>
			Array.Empty<IVehiclePropulsionProfilePrototype>();
	}

	private sealed class CompartmentPrototypeStub : IVehicleCompartmentPrototype
	{
		public string Name => "compartment";
		public long Id => 1;
		public string FrameworkItemType => "CompartmentPrototypeStub";
		public string Description => "A compartment.";
		public int DisplayOrder => 0;
	}
}
