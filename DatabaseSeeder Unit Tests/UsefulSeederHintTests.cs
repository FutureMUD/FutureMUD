#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using DatabaseSeeder;
using DatabaseSeeder.Seeders;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MudSharp_Unit_Tests;

[TestClass]
public class UsefulSeederHintTests
{
	[TestMethod]
	public void Hints_InstallOnceInPriorityOrderAndPreserveBuilderChanges()
	{
		using var context = TerrainSeederFixture.CreateEmpty();
		IDatabaseSeeder seeder = new UsefulSeeder();
		var questions = seeder.Questions.ToArray();
		var hintsQuestion = questions.Single(x => x.Id == "hints");
		var answers = new Dictionary<string, string>
		{
			["ai"] = "no",
			["covers"] = "no",
			["items"] = "no",
			["modernitems"] = "no",
			["autobuilder"] = "no",
			["dreams"] = "no",
			["hints"] = "yes"
		};

		void Install()
		{
			var result = SeederExecutionService.Execute(context, seeder, questions, answers, new Version(1, 0));
			Assert.IsTrue(result.Success, result.Exception?.ToString());
			context.ChangeTracker.Clear();
		}

		Assert.IsTrue(hintsQuestion.Filter(context, answers));
		Install();
		var hints = context.NewPlayerHints.OrderBy(x => x.Id).ToList();
		Assert.IsNotEmpty(hints);
		// Ties randomise the order and a repeating hint can indefinitely block all lower priorities.
		Assert.IsTrue(hints.Zip(hints.Skip(1)).All(pair => pair.First.Priority > pair.Second.Priority));
		Assert.IsFalse(hints.Any(x => x.CanRepeat));

		hints[0].Text = "Ask the ferryman for directions.";
		hints[0].Priority = 42;
		context.SaveChanges();
		Assert.IsFalse(hintsQuestion.Filter(context, answers));
		Install();

		var reloaded = context.NewPlayerHints.OrderBy(x => x.Id).ToList();
		CollectionAssert.AreEqual(hints.Select(x => x.Id).ToArray(), reloaded.Select(x => x.Id).ToArray());
		Assert.AreEqual("Ask the ferryman for directions.", reloaded[0].Text);
		Assert.AreEqual(42, reloaded[0].Priority);
	}
}
