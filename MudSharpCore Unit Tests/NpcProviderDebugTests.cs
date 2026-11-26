#nullable enable
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.NPC.AI;

#if DEBUG
namespace MudSharp_Unit_Tests;

[TestClass]
public sealed class NpcProviderDebugTests
{
	[TestMethod]
	public void SplitDebugPayload_PreservesCompleteBodyAndSurrogatePairs()
	{
		const string body = "ab😀cdef";
		var chunks = NpcAgentRuntime.SplitDebugPayload(body, 3);

		Assert.AreEqual(body, string.Concat(chunks));
		Assert.IsTrue(chunks.All(x => x.Length <= 3));
		Assert.IsFalse(chunks.Any(x => x.Length > 0 && char.IsHighSurrogate(x[^1])));
	}

	[TestMethod]
	public void SafeDebugBody_RedactsSecretAndEscapesTerminalControls()
	{
		var safe = NpcAgentRuntime.SafeDebugBody("body token-secret\u001b[31m end", "token-secret");

		Assert.AreEqual("body [REDACTED]\\u001b[31m end", safe);
		Assert.IsFalse(safe.Contains('\u001b'));
	}

	[TestMethod]
	public void SplitDebugPayload_UsesVisibleEmptyPlaceholder()
	{
		CollectionAssert.AreEqual(new[] { "(empty)" }, NpcAgentRuntime.SplitDebugPayload(""));
	}
}
#endif
