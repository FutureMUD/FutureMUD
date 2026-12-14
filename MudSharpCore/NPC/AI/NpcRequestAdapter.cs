#nullable enable
#pragma warning disable OPENAI001

using System.ClientModel;
using System.ClientModel.Primitives;
using System.Threading;
using MudSharp.RPG.AIStorytellers;
using OpenAI.Responses;

namespace MudSharp.NPC.AI;

internal sealed class NpcRequestAdapter : IStorytellerRequestAdapter
{
	public async Task<BinaryData> SendAsync(string apiKey, BinaryData request, CancellationToken cancellationToken)
	{
		// Each submitted reservation authorises one request. An ambiguous response must
		// never cause a second unaccounted submission inside the client pipeline.
		var options = new ResponsesClientOptions { RetryPolicy = new ClientRetryPolicy(0) };
#if NPC_AGENT_FIXTURE
		options.Endpoint = NpcFixtureRequestAdapter.Endpoint();
		apiKey = "fixture-only";
#endif
		var client = new ResponsesClient(new ApiKeyCredential(apiKey), options);
		using var content = BinaryContent.Create(request);
		var response = await client.CreateResponseAsync(content, new RequestOptions { CancellationToken = cancellationToken })
			.ConfigureAwait(false);
		return response.GetRawResponse().Content;
	}
}
