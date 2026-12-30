#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.FutureProg;
using MudSharp.FutureProg.Functions;
using MudSharp.FutureProg.Functions.GameItem;
using MudSharp.FutureProg.Variables;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;

namespace MudSharp_Unit_Tests;

[TestClass]
public class SoundSignalFunctionTests
{
	[TestMethod]
	[DataRow(true, true)]
	[DataRow(true, false)]
	[DataRow(false, true)]
	public void SoundSignal_RespectsAccessAndReturnsInstrumentOutcome(bool accessible, bool succeeds)
	{
		var actor = new Mock<ICharacter>();
		var item = new Mock<IGameItem>();
		var instrument = new Mock<ISignalInstrument>();
		actor.SetupGet(x => x.GetObject).Returns(actor.Object);
		item.SetupGet(x => x.GetObject).Returns(item.Object);
		actor.Setup(x => x.CanManipulateItem(item.Object)).Returns((accessible, ""));
		item.Setup(x => x.GetItemType<ISignalInstrument>()).Returns(instrument.Object);
		instrument.Setup(x => x.Signal(actor.Object, "watch", null)).Returns(succeeds);
		var function = new SoundSignalFunction(
			[new ConstantFunction(actor.Object), new ConstantFunction(item.Object), new ConstantFunction(new TextVariable("watch"))]);
		Assert.AreEqual(StatementResult.Normal, function.Execute(Mock.Of<IVariableSpace>()));
		Assert.AreEqual(accessible && succeeds, function.Result.GetObject);
		instrument.Verify(x => x.Signal(actor.Object, "watch", null), accessible ? Times.Once() : Times.Never());
	}
}
