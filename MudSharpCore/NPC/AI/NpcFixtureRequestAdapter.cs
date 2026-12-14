#if NPC_AGENT_FIXTURE
#nullable enable

namespace MudSharp.NPC.AI;

/// <summary>Dedicated local acceptance build only. No arbitrary endpoints or game credentials.</summary>
internal static class NpcFixtureRequestAdapter
{
	internal static Uri Endpoint()
	{
		var url = new Uri(Environment.GetEnvironmentVariable("FUTUREMUD_NPC_TEST_RESPONSES_URL") ?? "");
		if (url.Scheme != "http" || url.Host != "127.0.0.1" || url.AbsolutePath.TrimEnd('/') != "/v1" ||
		    url.UserInfo.Length != 0 || url.Query.Length != 0 || url.Fragment.Length != 0)
			throw new InvalidOperationException("Fixture endpoint must be loopback");
		return url;
	}
}
#endif
