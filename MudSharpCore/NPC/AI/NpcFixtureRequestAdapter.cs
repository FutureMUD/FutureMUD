#if NPC_AGENT_FIXTURE
#nullable enable
#pragma warning disable OPENAI001
using System.ClientModel;
using System.ClientModel.Primitives;
using System.Threading;
using MudSharp.RPG.AIStorytellers;
using OpenAI.Responses;

namespace MudSharp.NPC.AI;

/// <summary>Only compiled in the dedicated local acceptance build. Never sends the game's credential.</summary>
internal sealed class NpcFixtureRequestAdapter : IStorytellerRequestAdapter
{
	public async Task<BinaryData> SendAsync(string apiKey, BinaryData request, CancellationToken cancellationToken)
	{
		var url = new Uri(Environment.GetEnvironmentVariable("FUTUREMUD_NPC_TEST_RESPONSES_URL") ?? "");
		if (url.Scheme != "http" || url.Host != "127.0.0.1" || url.AbsolutePath.TrimEnd('/') != "/v1" ||
		    url.UserInfo.Length != 0 || url.Query.Length != 0 || url.Fragment.Length != 0)
			throw new InvalidOperationException("Fixture endpoint must be loopback");
		var client = new ResponsesClient(new ApiKeyCredential("fixture-only"), new ResponsesClientOptions { Endpoint = url });
		using var content = BinaryContent.Create(request);
		var response = await client.CreateResponseAsync(content, new RequestOptions { CancellationToken = cancellationToken })
			.ConfigureAwait(false);
		return response.GetRawResponse().Content;
	}
}
#endif
