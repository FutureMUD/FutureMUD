using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Construction;
using MudSharp.Construction.ImportExport;
using MudSharp.TimeAndDate.Time;

namespace MudSharpCore_Unit_Tests.Construction.ImportExport;

[TestClass]
public class SpatialAreaPackageSerializerTests
{
	[TestMethod]
	public void ZoneTransitions_RoundTripWithAliasesAndAreCoveredByIntegrityCheck()
	{
		var package = CreateValidPackage();
		var transition = new SpatialTimeTransition("gregorian-uk", "AEDT", new ZoneTimePattern(null, "october", 1, "Sunday", -1, 16, 0, 0));
		package.Zones[0].TimeZones[0].Transitions = [transition];
		var archive = SpatialAreaPackageSerializer.Serialize(package);
		var result = SpatialAreaPackageSerializer.Deserialize(archive);
		Assert.IsTrue(result.Success);
		Assert.AreEqual(transition, result.Package!.Zones[0].TimeZones[0].Transitions!.Single());
		Assert.IsFalse(SpatialAreaPackageSerializer.Deserialize(archive.Replace("AEDT", "AEST")).Success);
	}

	[TestMethod]
	public void FrozenVersion4Checksum_ValidatesBeforeRoomPropertyConversion()
	{
		var current=CreateValidPackage();
		current.Rooms[0].SourceId=8101;
		current.Rooms[0].Overlay.RoomDescription="Cell is user-authored text and stays unchanged.";
		var (archive, checksum) = CreateVersion4Archive(current);
		var read=SpatialAreaPackageSerializer.Deserialize(archive);
		Assert.IsTrue(read.Success,string.Join("; ",read.Diagnostics.Select(x=>x.Message)));
		Assert.AreEqual(4,read.SourceVersion);
		Assert.AreEqual(checksum,read.SourceIntegritySha256);
		Assert.AreEqual(5,read.Package!.Version);
		Assert.AreEqual(8101L,read.Package.Rooms[0].SourceId);
		Assert.AreEqual(current.Rooms[0].Overlay.RoomDescription,read.Package.Rooms[0].Overlay.RoomDescription);
		Assert.IsFalse(SpatialAreaPackageSerializer.Deserialize(archive.Replace("user-authored","tampered",StringComparison.Ordinal)).Success);
	}

	internal static (string Archive, string Checksum) CreateVersion4Archive(SpatialAreaPackage current)
	{
		var node=JsonNode.Parse(SpatialAreaPackageSerializer.Serialize(current))!;
		var names=new System.Collections.Generic.Dictionary<string,string>
		{
			["Rooms"]="Cells",["DefaultRoomKey"]="DefaultCellKey",["RoomKeys"]="CellKeys",
			["RoomName"]="CellName",["RoomDescription"]="CellDescription",["RouteRoom"]="RouteCell",
			["Room1Key"]="Cell1Key",["Room2Key"]="Cell2Key",["FallRoomKey"]="FallCellKey"
		};
		void OldNames(JsonNode value)
		{
			if(value is JsonObject obj) foreach(var property in obj.ToArray())
			{
				OldNames(property.Value);
				if(!names.TryGetValue(property.Key,out var old))continue;
				obj.Remove(property.Key);obj.Add(old,property.Value);
			}
			else if(value is JsonArray array) foreach(var item in array)OldNames(item);
		}
		OldNames(node);node["Version"]=4;
		var original=JsonSerializer.Deserialize<MudSharp.Construction.ImportExport.LegacyV4.SpatialAreaPackage>(node.ToJsonString())!;
		var archive=MudSharp.Construction.ImportExport.LegacyV4.SpatialAreaPackageSerializer.Serialize(original);
		return (archive, original.IntegritySha256);
	}
	[TestMethod]
	public void SerializeDeserialize_ValidPackage_RoundTripsWithIntegrity()
	{
		var package = CreateValidPackage();

		var json = SpatialAreaPackageSerializer.Serialize(package);
		var result = SpatialAreaPackageSerializer.Deserialize(json);

		Assert.IsTrue(result.Success);
		Assert.IsNotNull(result.Package);
		Assert.AreEqual(package.Zones.Single().Name, result.Package.Zones.Single().Name);
		CollectionAssert.AreEquivalent(package.Rooms.Select(x => x.Key).ToArray(), result.Package.Rooms.Select(x => x.Key).ToArray());
		CollectionAssert.AreEquivalent(package.Exits.Select(x => x.Key).ToArray(), result.Package.Exits.Select(x => x.Key).ToArray());
		Assert.AreEqual(64, result.Package.IntegritySha256.Length);
		Assert.AreEqual(package.IntegritySha256, result.Package.IntegritySha256);
	}

	[TestMethod]
	public void Deserialize_TamperedPayload_RejectsIntegrity()
	{
		var json = SpatialAreaPackageSerializer.Serialize(CreateValidPackage())
			.Replace("Second room", "Tampered room", StringComparison.Ordinal);

		var result = SpatialAreaPackageSerializer.Deserialize(json);

		Assert.IsFalse(result.Success);
		Assert.IsNull(result.Package);
		Assert.IsTrue(result.Diagnostics.Any(x => x.Code == "integrity-failed"));
	}

	[TestMethod]
	public void Validate_OrphanedExitReference_ReportsActionableDiagnostics()
	{
		var package = CreateValidPackage();
		package.Rooms[0].Overlay.ExitKeys.Add("exit-missing");
		package.Exits[0].Room2Key = "cell-missing";

		var diagnostics = SpatialAreaPackageSerializer.Validate(package);

		Assert.IsTrue(diagnostics.Any(x => x.Code == "orphan-overlay-exit"));
		Assert.IsTrue(diagnostics.Any(x => x.Code == "orphan-exit"));
	}

	[TestMethod]
	public void Validate_DuplicateKeys_RejectsAmbiguousIdRemapping()
	{
		var package = CreateValidPackage();
		package.Rooms[1].Key = package.Rooms[0].Key;

		var diagnostics = SpatialAreaPackageSerializer.Validate(package);

		Assert.IsTrue(diagnostics.Any(x => x.Code == "duplicate-cell-key"));
	}

	[TestMethod]
	public void TryResolvePackagePath_TraversalName_IsRejected()
	{
		var root = Path.Combine(Path.GetTempPath(), "futuremud-spatial-package-tests");

		var success = SpatialAreaTransferService.TryResolvePackagePath(
			root,
			"..\\outside",
			out _,
			out var error);

		Assert.IsFalse(success);
		StringAssert.Contains(error, "no path");
	}

	[TestMethod]
	public void TryResolvePackagePath_SimpleName_AddsExpectedSuffix()
	{
		var root = Path.Combine(Path.GetTempPath(), "futuremud-spatial-package-tests");

		var success = SpatialAreaTransferService.TryResolvePackagePath(
			root,
			"safe-zone",
			out var path,
			out _);

		Assert.IsTrue(success);
		Assert.AreEqual("safe-zone.fmsa.json", Path.GetFileName(path));
		Assert.IsTrue(path.StartsWith(Path.GetFullPath(root), StringComparison.OrdinalIgnoreCase));
	}

	[TestMethod]
	public void Validate_Version4MultiZonePackage_PreservesCrossZoneExit()
	{
		var package = CreateValidVersion4Package();
		var secondZone = new SpatialZoneDefinition
		{
			Key = "zone-00002",
			SourceId = 11,
			Name = "Second Zone",
			DefaultRoomKey = "cell-00002",
			TimeZones = package.Zones[0].TimeZones
				.Select(x => new SpatialTimeZoneDefinition
				{
					ClockAlias = x.ClockAlias,
					TimeZoneAlias = x.TimeZoneAlias,
					TimeZoneDescription = x.TimeZoneDescription
				})
				.ToList()
		};
		package.Zones.Add(secondZone);
		package.SourceZones.Add(new SpatialAreaPackageSource
		{
			ZoneName = secondZone.Name,
			ZoneId = secondZone.SourceId,
			ShardName = package.Source.ShardName,
			ShardId = package.Source.ShardId,
			OverlayPackageName = package.Source.OverlayPackageName,
			OverlayPackageId = package.Source.OverlayPackageId,
			OverlayPackageRevision = package.Source.OverlayPackageRevision
		});
		package.Rooms[1].ZoneKey = secondZone.Key;
		package.Omissions.Add(new SpatialPackageOmission
		{
			Code = "boundary-exit",
			Message = "A boundary exit was deliberately omitted."
		});

		var json = SpatialAreaPackageSerializer.Serialize(package);
		var result = SpatialAreaPackageSerializer.Deserialize(json);

		Assert.IsTrue(result.Success,
			string.Join(Environment.NewLine, result.Diagnostics.Select(x => $"{x.Code}: {x.Message}")));
		Assert.IsNotNull(result.Package);
		CollectionAssert.AreEquivalent(package.Zones.Select(x => x.Key).ToArray(), result.Package.Zones.Select(x => x.Key).ToArray());
		Assert.AreEqual(secondZone.Key, result.Package.Rooms.Single(x => x.Key == package.Rooms[1].Key).ZoneKey);
		Assert.AreEqual(package.Omissions.Single().Code, result.Package.Omissions.Single().Code);
		Assert.AreEqual(package.Exits.Single().Room1Key, result.Package.Exits[0].Room1Key);
		Assert.AreEqual(package.Exits.Single().Room2Key, result.Package.Exits[0].Room2Key);
	}

	[TestMethod]
	public void SerializeDeserialize_Version4PackageWithFullyContainedArea_PreservesAreaMembership()
	{
		var package = CreateValidVersion4Package();
		package.Version = 5;
		package.Areas =
		[
			new SpatialAreaDefinition
			{
				Key = "area-00001",
				SourceId = 50,
				Name = "Courtyard",
				WeatherController = new SpatialNamedReference { SourceId = 9, Name = "Temperate" },
				RoomKeys = ["cell-00001", "cell-00002"]
			}
		];

		var json = SpatialAreaPackageSerializer.Serialize(package);
		var result = SpatialAreaPackageSerializer.Deserialize(json);

		Assert.IsTrue(result.Success,
			string.Join(Environment.NewLine, result.Diagnostics.Select(x => $"{x.Code}: {x.Message}")));
		Assert.IsNotNull(result.Package);
		var area = result.Package.Areas.Single();
		Assert.AreEqual(package.Areas.Single().Name, area.Name);
		CollectionAssert.AreEqual(package.Areas.Single().RoomKeys, area.RoomKeys);
	}

	[TestMethod]
	public void Validate_Version4AreaWithMissingRoom_ReportsAreaClosureError()
	{
		var package = CreateValidVersion4Package();
		package.Version = 5;
		package.Areas =
		[
			new SpatialAreaDefinition
			{
				Key = "area-00001",
				Name = "Courtyard",
				RoomKeys = ["cell-missing"]
			}
		];

		var diagnostics = SpatialAreaPackageSerializer.Validate(package);

		Assert.IsTrue(diagnostics.Any(x => x.Code == "orphan-area-cell"));
	}

	[TestMethod]
	public void SerializeDeserialize_Version4RouteRoom_RoundTripsGeometryAndAnchor()
	{
		var package = CreateValidVersion4Package();
		package.Rooms[0].RouteRoom = new SpatialRouteRoomDefinition
		{
			LengthMetres = 500.0,
			DefaultPositionMetres = 125.0,
			PositiveDirectionName = "eastbound",
			NegativeDirectionName = "westbound",
			MetresPerRoomEquivalent = 100.0,
			TopologyVersion = 3,
			Landmarks =
			[
				new SpatialRouteLandmarkDefinition
				{
					SourceId = 400,
					Name = "Old Oak",
					Keywords = "oak tree",
					Description = "An old oak stands beside the road.",
					PositionMetres = 200.0
				}
			],
			ExitAnchors =
			[
				new SpatialRouteExitAnchorDefinition
				{
					ExitKey = "exit-00001",
					MinimumPositionMetres = 100.0,
					MaximumPositionMetres = 150.0,
					ArrivalPositionMetres = 125.0
				}
			]
		};

		var json = SpatialAreaPackageSerializer.Serialize(package);
		var result = SpatialAreaPackageSerializer.Deserialize(json);

		Assert.IsTrue(result.Success,
			string.Join(Environment.NewLine, result.Diagnostics.Select(x => $"{x.Code}: {x.Message}")));
		Assert.IsNotNull(result.Package);
		Assert.AreEqual(500.0, result.Package.Rooms[0].RouteRoom?.LengthMetres);
		Assert.AreEqual("exit-00001", result.Package.Rooms[0].RouteRoom?.ExitAnchors.Single().ExitKey);
	}

	internal static SpatialAreaPackage CreateValidPackage()
	{
		var package = new SpatialAreaPackage
		{
			Version = 5,
			CreatedUtc = new DateTime(2026, 7, 24, 0, 0, 0, DateTimeKind.Utc),
			Source = new SpatialAreaPackageSource
			{
				ZoneName = "Test Zone",
				ZoneId = 10,
				ShardName = "Test Shard",
				ShardId = 2,
				OverlayPackageName = "Test Overlay",
				OverlayPackageId = 4,
				OverlayPackageRevision = 1
			},
			Zones = [new SpatialZoneDefinition
			{
				Key = "zone-00001", SourceId = 10,
				Name = "Test Zone",
				DefaultRoomKey = "cell-00001",
				TimeZones =
				[
					new SpatialTimeZoneDefinition
					{
						ClockAlias = "test-clock",
						TimeZoneAlias = "utc",
						TimeZoneDescription = "Universal"
					}
				]
			}],
			Rooms =
			[
				new SpatialRoomDefinition
				{
					Key = "cell-00001",
					SourceId = 200,
					ZoneKey = "zone-00001",
					Overlay = new SpatialRoomOverlayDefinition
					{
						RoomName = "First Room",
						RoomDescription = "The first room.",
						Terrain = new SpatialNamedReference { SourceId = 1, Name = "Default" },
						AmbientLightFactor = 1.0,
						ExitKeys = ["exit-00001"]
					}
				},
				new SpatialRoomDefinition
				{
					Key = "cell-00002",
					SourceId = 201,
					ZoneKey = "zone-00001", X = 1,
					Overlay = new SpatialRoomOverlayDefinition
					{
						RoomName = "Second Room",
						RoomDescription = "Second room",
						Terrain = new SpatialNamedReference { SourceId = 1, Name = "Default" },
						AmbientLightFactor = 1.0,
						ExitKeys = ["exit-00001"]
					}
				}
			],
			Exits =
			[
				new SpatialExitDefinition
				{
					Key = "exit-00001",
					SourceId = 300,
					Room1Key = "cell-00001",
					Room2Key = "cell-00002",
					Side1 = new SpatialExitSideDefinition { Direction = (int)CardinalDirection.East },
					Side2 = new SpatialExitSideDefinition { Direction = (int)CardinalDirection.West },
					TimeMultiplier = 1.0,
					MaximumSizeToEnter = 12,
					MaximumSizeToEnterUpright = 12
				}
			]
		};
		package.SourceZones = [package.Source];
		return package;
	}

	private static SpatialAreaPackage CreateValidVersion4Package()
	{
		var package = CreateValidPackage();
		package.SourceZones = [package.Source];
		return package;
	}
}
