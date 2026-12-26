#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Construction;
using MudSharp.Magic.Environment;

namespace MudSharp_Unit_Tests;

[TestClass]
public class RoomLandScarDescriptionTests
{
	[TestMethod]
	[TestCategory("L-T28")]
	public void LandScarAddendum_RequiresProfileOptInAndUsesCurrentScarAndPressureBands()
	{
		Mock<IEnvironmentalMagicProfile> profile = new();
		var state = new EnvironmentalMagicStateSnapshot(new EnvironmentalMagicState
		{
			ScarDamage = 2.0
		}, 1.0);
		Assert.IsNull(Room.LandScarRoomDescriptionAddendum(profile.Object, state));
		profile.SetupGet(x => x.ShowLandScarAddendum).Returns(true);
		var light = Room.LandScarRoomDescriptionAddendum(profile.Object, state);
		Assert.IsFalse(string.IsNullOrWhiteSpace(light));

		var scar = new EnvironmentalMagicState { ScarDamage = 12.0 };
		var wide = Room.LandScarRoomDescriptionAddendum(profile.Object, new EnvironmentalMagicStateSnapshot(scar, 1.0));
		var severe = Room.LandScarRoomDescriptionAddendum(profile.Object, new EnvironmentalMagicStateSnapshot(scar, 11.0));
		Assert.IsFalse(string.IsNullOrWhiteSpace(wide));
		Assert.IsFalse(string.IsNullOrWhiteSpace(severe));
		Assert.AreNotEqual(light, wide);
		Assert.AreNotEqual(wide, severe);

		var repaired = new EnvironmentalMagicStateSnapshot(new EnvironmentalMagicState(), 0.0);
		Assert.IsNull(Room.LandScarRoomDescriptionAddendum(profile.Object, repaired));
	}
}
