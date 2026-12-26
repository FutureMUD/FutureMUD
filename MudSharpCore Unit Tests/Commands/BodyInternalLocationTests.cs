#nullable enable

using CultureInfo = System.Globalization.CultureInfo;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Accounts;
using MudSharp.Body;
using MudSharp.Body.Implementations;
using MudSharp.Body.PartProtos;
using MudSharp.Commands.Modules;
using MudSharp.Framework;
using MudSharp;
using MudSharp.Models;
using MudSharp.PerceptionEngine;

namespace MudSharp_Unit_Tests.Commands;

[TestClass]
[DoNotParallelize]
public class BodyInternalLocationTests
{
    [TestMethod]
    public void InternalLocations_PrimaryCommands_UpdateOnlySelectedInternalPartAndKeepRuntimeIndexesInSync()
    {
        using var database = new InMemoryDatabaseTestScope();
        var fixture = CreateBody(database, "Internal Test Body");
        var chest = AddPart(fixture, "chest", BodypartTypeEnum.Wear);
        var abdomen = AddPart(fixture, "abdomen", BodypartTypeEnum.Wear);
        var heart = (IOrganProto)AddPart(fixture, "heart", BodypartTypeEnum.Heart);
        var liver = (IOrganProto)AddPart(fixture, "liver", BodypartTypeEnum.Liver);
        var rib = (IBone)AddPart(fixture, "rib", BodypartTypeEnum.Bone);
        var sternum = (IBone)AddPart(fixture, "sternum", BodypartTypeEnum.MinorBone);

        Assert.IsTrue(heart.BuildingCommand(fixture.Actor, new StringStack("inside chest 25% upper")));
        const int heartChance = 27;
		const int coverageChance = 25;
		Assert.IsTrue(heart.BuildingCommand(fixture.Actor, new StringStack($"inside chest {heartChance}% upper")));
        Assert.IsTrue(heart.BuildingCommand(fixture.Actor, new StringStack("inside abdomen 50% lower")));
        Assert.IsTrue(liver.BuildingCommand(fixture.Actor, new StringStack("inside chest 35% upper")));
        Assert.IsTrue(liver.BuildingCommand(fixture.Actor, new StringStack("primary chest")));
        Assert.IsTrue(heart.BuildingCommand(fixture.Actor, new StringStack("primary abdomen")));
        Assert.IsTrue(rib.BuildingCommand(fixture.Actor, new StringStack("inside chest 15% upper")));
        Assert.IsTrue(rib.BuildingCommand(fixture.Actor, new StringStack("inside abdomen 45% lower")));
        Assert.IsTrue(sternum.BuildingCommand(fixture.Actor, new StringStack("inside chest 30% upper")));
        Assert.IsTrue(sternum.BuildingCommand(fixture.Actor, new StringStack("primary chest")));
        Assert.IsTrue(rib.BuildingCommand(fixture.Actor, new StringStack("primary abdomen")));
        Assert.IsTrue(rib.BuildingCommand(fixture.Actor, new StringStack($"cover heart {coverageChance}%")));

        Assert.IsFalse(chest.OrganInfo[heart].IsPrimaryInternalLocation);
        Assert.IsTrue(abdomen.OrganInfo[heart].IsPrimaryInternalLocation);
        Assert.IsTrue(chest.OrganInfo[liver].IsPrimaryInternalLocation);
        Assert.IsFalse(chest.BoneInfo[rib].IsPrimaryInternalLocation);
        Assert.IsTrue(abdomen.BoneInfo[rib].IsPrimaryInternalLocation);
        Assert.IsTrue(chest.BoneInfo[sternum].IsPrimaryInternalLocation);
        Assert.AreEqual((double)heartChance, chest.OrganInfo[heart].HitChance);
        Assert.AreEqual(35.0, chest.OrganInfo[liver].HitChance);
        Assert.AreEqual(15.0, chest.BoneInfo[rib].HitChance);
        Assert.AreEqual(30.0, chest.BoneInfo[sternum].HitChance);

        var savedLocations = database.Context.BodypartInternalInfos.AsNoTracking().ToList();
        Assert.IsTrue(savedLocations.Single(x => x.InternalPartId == heart.Id && x.BodypartProtoId == abdomen.Id).IsPrimaryOrganLocation);
        Assert.IsFalse(savedLocations.Single(x => x.InternalPartId == heart.Id && x.BodypartProtoId == chest.Id).IsPrimaryOrganLocation);
        Assert.IsTrue(savedLocations.Single(x => x.InternalPartId == liver.Id && x.BodypartProtoId == chest.Id).IsPrimaryOrganLocation);
        Assert.IsTrue(savedLocations.Single(x => x.InternalPartId == rib.Id && x.BodypartProtoId == abdomen.Id).IsPrimaryOrganLocation);
        Assert.IsFalse(savedLocations.Single(x => x.InternalPartId == rib.Id && x.BodypartProtoId == chest.Id).IsPrimaryOrganLocation);
        Assert.IsTrue(savedLocations.Single(x => x.InternalPartId == sternum.Id && x.BodypartProtoId == chest.Id).IsPrimaryOrganLocation);
        Assert.IsTrue(chest.Organs.Contains(heart));
        Assert.IsTrue(chest.Organs.Contains(liver));
        Assert.IsTrue(chest.Bones.Contains(rib));
        Assert.IsTrue(chest.Bones.Contains(sternum));
        Assert.AreEqual(1, chest.Organs.Count(x => x == heart));
        Assert.AreEqual(1, chest.Bones.Count(x => x == rib));
        Assert.IsTrue(fixture.Outputs.Any(x => x.Contains(heartChance.ToString("F3", System.Globalization.CultureInfo.InvariantCulture), System.StringComparison.Ordinal)));
        Assert.IsTrue(fixture.Outputs.Any(x => x.Contains(coverageChance.ToString("F3", System.Globalization.CultureInfo.InvariantCulture), System.StringComparison.Ordinal)));
        Assert.IsTrue(database.Context.BoneOrganCoverages.Any(x => x.BoneId == rib.Id && x.OrganId == heart.Id && x.CoverageChance == coverageChance));

        Assert.IsTrue(heart.BuildingCommand(fixture.Actor, new StringStack("removeinternal chest")));
        Assert.IsFalse(chest.OrganInfo.ContainsKey(heart));
        Assert.IsFalse(chest.Organs.Contains(heart));
        Assert.IsFalse(database.Context.BodypartInternalInfos.Any(x => x.InternalPartId == heart.Id && x.BodypartProtoId == chest.Id));

        Assert.IsTrue(rib.BuildingCommand(fixture.Actor, new StringStack("removeinternal chest")));
        Assert.IsFalse(chest.BoneInfo.ContainsKey(rib));
        Assert.IsFalse(chest.Bones.Contains(rib));
        Assert.IsFalse(database.Context.BodypartInternalInfos.Any(x => x.InternalPartId == rib.Id && x.BodypartProtoId == chest.Id));
    }

    [TestMethod]
    public void ChildInternalLocation_CannotAddToOrRemoveFromAUsedAncestorBodypart()
    {
        using var database = new InMemoryDatabaseTestScope();
        var fixture = CreateBody(database, "Parent Body");
        var chest = AddPart(fixture, "chest", BodypartTypeEnum.Wear);
        var childBody = CreateBody(database, "Child Body", fixture);
        var childOrgan = (IOrganProto)AddPart(childBody, "child organ", BodypartTypeEnum.Heart);

        Assert.IsFalse(childOrgan.BuildingCommand(fixture.Actor, new StringStack("inside chest 25%")));
        Assert.AreEqual(0, database.Context.BodypartInternalInfos.Count());
        Assert.IsFalse(chest.OrganInfo.ContainsKey(childOrgan));

        database.Context.Races.Add(new Race
        {
            Name = "Used Parent Race",
            BaseBodyId = fixture.Body.Id,
            Description = "Test race",
            AllowedGenders = "Male Female",
            BreathingVolumeExpression = "1",
            CommunicationStrategyType = "Humanoid",
            DiceExpression = "1d6",
            EatCorpseEmoteText = "eat",
            HandednessOptions = "1",
            HoldBreathLengthExpression = "1",
            MaximumDragWeightExpression = "1",
            MaximumLiftWeightExpression = "1"
        });
        database.Context.BodypartInternalInfos.Add(new BodypartInternalInfos
        {
            BodypartProtoId = chest.Id,
            InternalPartId = childOrgan.Id,
            HitChance = 25.0,
            IsPrimaryOrganLocation = true
        });
        database.Context.SaveChanges();
        chest.LinkOrgan(childOrgan, new BodypartInternalInfo(25.0, true, "legacy"));

        Assert.IsFalse(childOrgan.BuildingCommand(fixture.Actor, new StringStack("removeinternal chest")));
        Assert.IsTrue(database.Context.BodypartInternalInfos.Any(x => x.InternalPartId == childOrgan.Id && x.BodypartProtoId == chest.Id));
        Assert.IsTrue(chest.OrganInfo.ContainsKey(childOrgan));
    }

    private static BodypartPrototype AddPart(BodyFixture fixture, string name, BodypartTypeEnum type)
    {
        var row = new BodypartProto
        {
            BodyId = fixture.Body.Id,
            BodypartType = (int)type,
            IsOrgan = type is BodypartTypeEnum.Heart or BodypartTypeEnum.Liver ? 1 : 0,
            Name = name,
            Description = name,
            MaxLife = 100
        };
        fixture.Database.Context.BodypartProtos.Add(row);
        fixture.Database.Context.SaveChanges();
        var part = (BodypartPrototype)BodypartPrototype.LoadFromDatabase(row, fixture.World.Object);
        part.SetBodyProto(fixture.Body);
        fixture.Parts.Add(part);
        fixture.Body.UpdateBodypartRole(part, part is IOrganProto or IBone ? BodypartRole.Extra : BodypartRole.Core);
        return part;
    }

    private static BodyFixture CreateBody(InMemoryDatabaseTestScope database, string name, BodyFixture? parent = null)
    {
        var (world, bodies, parts) = parent is null
            ? BodyPrototypeEditorTests.World()
            : (parent.World, parent.Bodies, parent.Parts);
        world.SetupGet(x => x.BodypartShapes).Returns(new All<MudSharp.Form.Shape.IBodypartShape>());
        world.SetupGet(x => x.Materials).Returns(new All<MudSharp.Form.Material.ISolid>());
        world.SetupGet(x => x.ArmourTypes).Returns(new All<MudSharp.Combat.IArmourType>());
        var sizeRule = database.Context.WearableSizeParameterRule.FirstOrDefault();
        if (sizeRule is null)
        {
            sizeRule = BodyPrototypeEditorTests.WearRules();
            database.Context.WearableSizeParameterRule.Add(sizeRule);
            database.Context.SaveChanges();
        }
        var row = new BodyProto
        {
            Name = name,
            CountsAsId = parent?.Body.Id,
            ConsiderString = "",
            LegDescriptionSingular = "leg",
            LegDescriptionPlural = "legs",
            WielderDescriptionSingle = "hand",
            WielderDescriptionPlural = "hands",
            WearSizeParameter = sizeRule
        };
        database.Context.BodyProtos.Add(row);
        database.Context.SaveChanges();
        var body = new BodyPrototype(row, world.Object);
        bodies.Add(body);
        var actor = BuilderWorkflowRegressionTests.Actor(world.Object);
        var account = new Mock<IAccount>();
        account.SetupGet(x => x.Culture).Returns(CultureInfo.InvariantCulture);
        actor.SetupGet(x => x.Account).Returns(account.Object);
        var outputs = new System.Collections.Generic.List<string>();
        var outputHandler = new Mock<IOutputHandler>();
        outputHandler.Setup(x => x.Send(Moq.It.IsAny<string>(), true, false))
            .Callback<string, bool, bool>((message, _, _) => outputs.Add(message))
            .Returns(true);
        actor.SetupGet(x => x.OutputHandler).Returns(outputHandler.Object);
        return new BodyFixture(database, world, body, bodies, parts, actor.Object, outputs);
    }

    private sealed record BodyFixture(
        InMemoryDatabaseTestScope Database,
        Mock<IFuturemud> World,
        BodyPrototype Body,
        All<IBodyPrototype> Bodies,
        All<IBodypart> Parts,
        MudSharp.Character.ICharacter Actor,
        System.Collections.Generic.List<string> Outputs);
}
