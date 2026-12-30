namespace RagService.Core;

public record QueryRequest(string Question, int TopK = 3);

public record ChunkCitation(string SourceUri, string Content, double Score);

public record QueryResponse(string Answer, IReadOnlyList<ChunkCitation> Citations);

public interface IRetriever
{
    Task<IReadOnlyList<ChunkCitation>> RetrieveAsync(
        string query,
        int topK,
        CancellationToken cancellationToken = default);
}