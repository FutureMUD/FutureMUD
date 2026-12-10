#nullable enable

using System;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Commands.Modules;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.Framework;
using MudSharp.PerceptionEngine;

namespace MudSharp_Unit_Tests.Commands;

[TestClass]
public class MedicalConsentTests
{
	[TestMethod]
	[DataRow("accept")]
	[DataRow("decline")]
	[DataRow("expire")]
	public void Vitals_ConsciousPatient_ChecksVitalsOnlyWhenTheyAccept(string decision)
	{
		var examiner = new Mock<ICharacter>();
		var patient = new Mock<ICharacter>();
		var body = new Mock<IBody>();
		var examinerOutput = new Mock<IOutputHandler>();
		examiner.SetupGet(x => x.OutputHandler).Returns(examinerOutput.Object);
		examiner.Setup(x => x.TargetActor("patient", PerceiveIgnoreFlags.None)).Returns(patient.Object);
		patient.SetupGet(x => x.Body).Returns(body.Object);
		patient.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());
		patient.SetupGet(x => x.State).Returns(CharacterState.Awake);
		patient.SetupGet(x => x.IsBreathing).Returns(true);
		body.SetupGet(x => x.TotalBloodVolumeLitres).Returns(5.0);
		body.SetupGet(x => x.CurrentBloodVolumeLitres).Returns(5.0);

		Accept? proposal = null;
		var duration = TimeSpan.Zero;
		patient.Setup(x => x.AddEffect(It.IsAny<IEffect>(), It.IsAny<TimeSpan>()))
			.Callback<IEffect, TimeSpan>((effect, delay) =>
			{
				proposal = (Accept)effect;
				duration = delay;
			});
		patient.Setup(x => x.EffectsOfType<IProposalEffect>(It.IsAny<Predicate<IProposalEffect>>()))
			.Returns(() => proposal is null ? [] : [proposal]);

		typeof(HealthModule).GetMethod("Vitals", BindingFlags.NonPublic | BindingFlags.Static)!
			.Invoke(null, [examiner.Object, "vitals patient"]);

		Assert.IsNotNull(proposal);
		Assert.AreEqual(TimeSpan.FromSeconds(30), duration);
		body.VerifyGet(x => x.CurrentBloodVolumeLitres, Times.Never);

		if (decision == "expire")
		{
			proposal.ExpireEffect();
		}
		else
		{
			typeof(GameModule).GetMethod("Accept", BindingFlags.NonPublic | BindingFlags.Static)!
				.Invoke(null, [patient.Object, decision]);
		}

		patient.Verify(x => x.RemoveEffect(proposal, decision == "expire"), Times.Once);
		body.VerifyGet(x => x.CurrentBloodVolumeLitres, decision == "accept" ? Times.Once() : Times.Never());
		examinerOutput.Verify(x => x.Send(It.Is<IOutput>(output => output.RawString.Contains("pulse")), true, false),
			decision == "accept" ? Times.Once() : Times.Never());
	}
}
