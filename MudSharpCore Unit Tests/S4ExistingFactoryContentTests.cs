#nullable enable

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.Magic;
using MudSharp.Magic.Emotions;
using MudSharp.Magic.SpellEffects;
using MudSharp.NPC.AI;
using MudSharp.RPG.Checks;

namespace MudSharp_Unit_Tests;

[TestClass]
public class S4ExistingFactoryContentTests
{
	private sealed class ItemEffect(XElement root, IMagicSpell spell) : CreateItemEffect(root, spell);
	internal static Dictionary<int, long> Items() => Enumerable.Range(1, 7).ToDictionary(x => x, x => 100L + x);
	internal static ArmageddonUtilitySpellContent[] Contents() =>
	[
		ArmageddonProjectionStock.SandEffigyContent(11, 12), ArmageddonProjectionStock.WalkingShadowContent(11),
		ArmageddonRaiseServitorStock.Content(new(13, 14, 15)), ArmageddonRousedFuryStock.Content(new(16, 17)),
		ArmageddonStillAngerStock.Content(new(18, 19, Enumerable.Range(1, 7).ToDictionary(x => x, _ => Difficulty.Normal))),
		ArmageddonFlameKnifeStock.Content(new(Enumerable.Range(1, 6).Select(x => 200L + x).ToArray(),
			Enumerable.Range(1, 8).Select(x => 300L + x).ToArray(), 20, 21, 22)),
		ArmageddonSandKnifeStock.Content(Items()), ArmageddonStormSpearStock.Content(Items())
	];
	[TestMethod]
	public void Contributions_BindHeldEffigyAndInjectedResourceAndCost()
	{
		var effigy = ArmageddonProjectionStock.SandEffigyContent(11, 12).BuildDefinition(31, 32, 0);
		var policy = SpellProjectionAnchor.ReadPolicy(effigy.Descendants("Policy").Single());
		Assert.IsTrue(policy.RequiresHeldSourceItem);
		Assert.AreEqual(12L, policy.EffigyPrototypeId);
		foreach (var content in Contents())
		{
			var definition = content.BuildDefinition(31, 32, 0);
			Assert.AreEqual(content.Key, definition.Element("StockIdentity")!.Value);
			Assert.AreEqual("31", definition.Descendants("Cost").Single().Attribute("resource")!.Value);
			Assert.AreEqual("32", definition.Descendants("Cost").Single().Attribute("expression")!.Value);
		}
	}
	[TestMethod]
	public void ContentInputs_MissingDuplicateOrMutatedBindings_RefuseOrRemainImmutable()
	{
		var items = Items(); var original = items[7]; var content = ArmageddonSandKnifeStock.Content(items); items[7] = 999;
		Assert.AreEqual(original, (long)content.BuildDefinition(31, 32, 0).Descendants("Output").Single(x => (int)x.Attribute("grade")! == 7).Element("Prototype")!);
		items.Remove(1); Assert.ThrowsExactly<ArgumentException>(() => ArmageddonSandKnifeStock.Content(items));
		items = Items(); items[7] = items[1]; Assert.ThrowsExactly<ArgumentException>(() => ArmageddonStormSpearStock.Content(items));
		Assert.ThrowsExactly<ArgumentException>(() => ArmageddonRaiseServitorStock.Content(new(1, 2, 2)));
		Assert.ThrowsExactly<ArgumentException>(() => ArmageddonProjectionStock.WalkingShadowContent(0));
	}
	[TestMethod]
	public void NativeFactoryEffects_SaveAndClone_RetainCanonicalDefinitionsAndTypedReferences()
	{
		var world = new Mock<IFuturemud>();
		var prototypes = S4ExistingFactoryContentTests.Items().Values.Concat(Enumerable.Range(201, 6).Select(x => (long)x)).Concat(Enumerable.Range(301, 8).Select(x => (long)x)).Select(id => Mock.Of<IGameItemProto>(x => x.Id == id)).ToArray();
		var catalogue = new Mock<IUneditableRevisableAll<IGameItemProto>>();
		catalogue.Setup(x => x.Get(It.IsAny<long>())).Returns((long id) => prototypes.FirstOrDefault(x => x.Id == id)!);
		world.SetupGet(x => x.ItemProtos).Returns(catalogue.Object);
		var ais = new All<IArtificialIntelligence>(); ais.Add(Mock.Of<IArtificialIntelligence>(x => x.Id == 14)); ais.Add(Mock.Of<IArtificialIntelligence>(x => x.Id == 15));
		world.SetupGet(x => x.AIs).Returns(ais);
		var spell = Mock.Of<IMagicSpell>(x => x.Gameworld == world.Object);
		foreach (var content in Contents())
		{
			var root = content.BuildDefinition(31, 32, 0).Element("Effects")!.Element("Effect")!;
			IMagicSpellEffectTemplate native = root.Attribute("type")!.Value switch
			{
				"createitem" => new ItemEffect(root, spell), "createprojection" => new CreateProjectionEffect(root, spell),
				"sourcefury" => new SourceFuryEffect(root, spell), "sourcecalm" => new SourceCalmEffect(root, spell),
				"animatecorpse" => (AnimateCorpseSpellEffect)typeof(AnimateCorpseSpellEffect).GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic,
					null, [typeof(XElement), typeof(IMagicSpell)], null)!.Invoke([root, spell]),
				_ => throw new AssertFailedException("Missing factory for " + content.Key)
			};
			Assert.IsTrue(XNode.DeepEquals(native.SaveToXml(), native.Clone().SaveToXml()), content.Key);
			var payload = root.Element("Lifecycle") ?? root.Element("Policy") ?? root.Element("SourceProfile")!;
			Assert.IsTrue(XNode.DeepEquals(payload, native.SaveToXml().Element(payload.Name)), content.Key);
		}
	}
}
