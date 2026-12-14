#nullable enable

using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Character.Name;
using MudSharp.Community;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.NPC.Templates;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;

namespace MudSharp_Unit_Tests;

[TestClass]
public class NpcTemplateMembershipTests
{
	private static ICharacter Body(long id, bool registered, bool transient)
	{
		var actor = new Mock<ICharacter>();
		var item = actor.As<ILateInitialisingItem>();
		item.SetupGet(x => x.IdHasBeenRegistered).Returns(registered);
		item.Setup(x => x.GetNoSave()).Returns(transient);
		actor.SetupGet(x => x.Id).Returns(id);
		return actor.Object;
	}

	[TestMethod]
	public void AlreadyRegisteredNpc_GetsOneDurableMembershipWithAppointments()
	{
		using var db = new InMemoryDatabaseTestScope();
		var actor = Body(45, true, false);
		var name = new Mock<IPersonalName>();
		name.Setup(x => x.SaveToXml()).Returns(new XElement("Name", "Ari"));
		var calendar = new Mock<ICalendar>();
		calendar.SetupGet(x => x.Weekdays).Returns(["day"]);
		var month = new Month(new MonthDefinition { Alias = "summer", FullName = "Summer", ShortName = "S", NormalDays = 31 }, 70);
		var year = new Year(new List<Month> { month }, 70, calendar.Object);
		var member = new ClanMembership(Mock.Of<IFuturemud>())
		{
			Clan = Mock.Of<IClan>(x => x.Id == 6),
			Rank = Mock.Of<IRank>(x => x.Id == 9),
			Paygrade = Mock.Of<IPaygrade>(x => x.Id == 11),
			PersonalName = name.Object,
			JoinDate = new MudDate(calendar.Object, 2, 70, month, year, false),
			Appointments = [Mock.Of<IAppointment>(x => x.Id == 5)]
		};

		Assert.IsTrue(NPCTemplateBase.RegisterTemplateMembership(actor, member));
		Assert.AreEqual(45L, member.MemberId);
		db.Context.ChangeTracker.Clear();
		member.Rank = Mock.Of<IRank>(x => x.Id == 12);
		Assert.IsFalse(NPCTemplateBase.RegisterTemplateMembership(actor, member));
		var stored = db.Context.ClanMemberships.Single();
		Assert.AreEqual(45L, stored.CharacterId);
		Assert.AreEqual(6L, stored.ClanId);
		Assert.AreEqual(9L, stored.RankId);
		Assert.AreEqual(11L, stored.PaygradeId);
		Assert.AreEqual("2/summer/70", stored.JoinDate);
		Assert.AreEqual(5L, db.Context.ClanMembershipsAppointments.Single().AppointmentId);
	}

	[TestMethod]
	[DataRow(0L, false, false)]
	[DataRow(-1L, true, false)]
	[DataRow(42L, true, true)]
	public void UnregisteredAndTemporaryBodies_DoNotCreateSeparateMembershipRows(long id, bool registered, bool noSave)
	{
		using var db = new InMemoryDatabaseTestScope();
		var actor = Body(id, registered, noSave);
		Assert.IsTrue(NPCTemplateBase.RegisterTemplateMembership(actor, Mock.Of<IClanMembership>()));
		Assert.IsFalse(db.Context.ClanMemberships.Any());
	}
}
