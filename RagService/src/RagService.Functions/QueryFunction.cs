using System.Net;
using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using RagService.Core;

namespace RagService.Functions;

public sealed class QueryFunction(IRetriever retriever)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    [Function("Query")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Function, "post", Route = "query")] HttpRequestData req,
        CancellationToken cancellationToken)
    {
        QueryRequest? request = await JsonSerializer.DeserializeAsync<QueryRequest>(
            req.Body,
            JsonOptions,
            cancellationToken);

        if (request is null || string.IsNullOrWhiteSpace(request.Question))
        {
            HttpResponseData badRequest = req.CreateResponse(HttpStatusCode.BadRequest);
            await badRequest.WriteStringAsync("Request body must include a non-empty 'question'.", cancellationToken);
            return badRequest;
        }

        int topK = request.TopK > 0 ? request.TopK : 3;
        IReadOnlyList<ChunkCitation> citations = await retriever.RetrieveAsync(
            request.Question,
            topK,
            cancellationToken);

        QueryResponse payload = new(
            Answer: $"Retrieved {citations.Count} context chunk(s) for: {request.Question}",
            Citations: citations);

        HttpResponseData response = req.CreateResponse(HttpStatusCode.OK);
        await response.WriteAsJsonAsync(payload, cancellationToken);
        return response;
    }
}