#nullable enable

using System;
using DatabaseSeeder;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Body;
using MudSharp.Database;
using MudSharp.Models;

namespace DatabaseSeederUnitTests;

[TestClass]
public class SeederOccupiedAnatomyTests
{
	[TestMethod]
	public void Classifier_ProtectsRaceGrantedAnatomyAndLeavesUnoccupiedDefinitionsEditable()
	{
		using var db = new FuturemudDatabaseContext(new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString(), x => x.EnableNullChecks(false))
			.ConfigureWarnings(x => x.Ignore(InMemoryEventId.TransactionIgnoredWarning)).Options);
		var protectedBody = new BodyProto { Id = 1, Name = "protected" };
		var race = new Race { Id = 1, Name = "race", BaseBodyId = protectedBody.Id };
		var donor = new BodyProto { Id = 3, Name = "donor" };
		var unoccupiedBody = new BodyProto { Id = 2, Name = "unoccupied" };
		var grantedPart = new BodypartProto { Id = 1, BodyId = donor.Id, Name = "granted", Description = "test", BodypartType = (int)BodypartTypeEnum.Wear };
		var unoccupiedPart = new BodypartProto { Id = 2, BodyId = unoccupiedBody.Id, Name = "unoccupied", Description = "test", BodypartType = (int)BodypartTypeEnum.Wear };
		db.BodyProtos.AddRange(protectedBody, unoccupiedBody, donor);
		db.Races.Add(race);
		db.BodypartProtos.AddRange(grantedPart, unoccupiedPart);
		db.RacesAdditionalBodyparts.Add(new RacesAdditionalBodyparts { RaceId = race.Id, BodypartId = grantedPart.Id, Usage = "male" });
		db.SaveChanges();

		var changes = SeederAnatomyChanges.Capture(db);
		grantedPart.BodypartType = (int)BodypartTypeEnum.GrabbingWielding;
		unoccupiedPart.BodypartType = (int)BodypartTypeEnum.GrabbingWielding;
		grantedPart.UseLimbSeverDescription = !grantedPart.UseLimbSeverDescription;
		var edits = changes.Inspect(db);

		Assert.AreEqual(1, edits.Count);
		Assert.AreEqual(donor.Id, edits[0].PrototypeId);
		Assert.AreEqual(grantedPart.Id, edits[0].PartId);
		Assert.AreEqual("part-type", edits[0].Field);
		Assert.AreEqual(((int)BodypartTypeEnum.Wear).ToString(), edits[0].Before);
		Assert.AreEqual(((int)BodypartTypeEnum.GrabbingWielding).ToString(), edits[0].After);
	}
	[TestMethod]
	public void InheritedLimbAcceptsNewSubtypePartsWhileExistingPartMembershipRequiresReview()
	{
		using var db = new FuturemudDatabaseContext(new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString(), x => x.EnableNullChecks(false)).Options);
		db.BodyProtos.Add(new BodyProto { Id = 1, Name = "parent" });
		db.Races.Add(new Race { Id = 1, Name = "parent race", BaseBodyId = 1 });
		db.BodypartProtos.AddRange(new BodypartProto { Id = 10, BodyId = 1 }, new BodypartProto { Id = 11, BodyId = 1 });
		db.Limbs.Add(new Limb { Id = 1, RootBodyId = 1, RootBodypartId = 10, Name = "head" });
		db.SaveChanges();
		var protectedAnatomy = SeederAnatomyChanges.Capture(db);
		db.BodyProtos.Add(new BodyProto { Id = 2, Name = "horned child", CountsAsId = 1 });
		db.BodypartProtos.Add(new BodypartProto { Id = 20, BodyId = 2, Name = "horn" });
		db.SaveChanges();
		db.LimbsBodypartProto.Add(new LimbBodypartProto { LimbId = 1, BodypartProtoId = 20 });
		Assert.AreEqual(0, protectedAnatomy.Inspect(db).Count);
		db.LimbsBodypartProto.Add(new LimbBodypartProto { LimbId = 1, BodypartProtoId = 11 });
		var changes = protectedAnatomy.Inspect(db);
		Assert.AreEqual(1, changes.Count);
		Assert.AreEqual(11L, changes[0].PartId);
		Assert.AreEqual("limb-membership:1", changes[0].Field);
	}

}
