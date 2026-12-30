using RagService.Core;

namespace RagService.Infrastructure;

public sealed class InMemoryRetriever : IRetriever
{
    private static readonly IReadOnlyList<ChunkCitation> SampleChunks = 
    [
        new("docs://runbook/functions", "Isolated-worker Azure Functions use Program.cs for DI.", 0.92),
        new("docs://architecture/rag", "Keep domain contracts in Core and SDK adapters in Infrastructure.", 0.87)
    ];

    public Task<IReadOnlyList<ChunkCitation>> RetrieveAsync(
        string query,
        int topK,
        CancellationToken cancellationToken = default)
        {
            IReadOnlyList<ChunkCitation> results = SampleChunks
                .Take(Math.Max(0, topK))
                .ToArray();

            return Task.FromResult(results);
        }
}