using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Retrieval.Tests
{
    public class InMemoryRetrieverTests
    {
        [Fact]
        public async Task RetrieveAsync_CapsResultsToTopK_AndReturnsExpectedCitations()
        {
            // Arrange
            const int topK = 2;
            var documents = new List<DocumentChunk>
            {
                new("doc-1", "Chunk 1", "https://example.com", new float[] { 0.90f, 0.10f }),
                new("doc-2", "Chunk 2", "https://example.com", new float[] { 0.85f, 0.15f }),
                new("doc-3", "Chunk 3", "https://example.com", new float[] { 0.80f, 0.20f }),
                new("doc-4", "Chunk 4", "https://example.com", new float[] { 0.10f, 0.90f })
            };

            var retriever = new InMemoryRetriever(documents);
            var queryEmbedding = new float[] { 1.0f, 0.0f }; // Closest to doc-1, then doc-2, then doc-3

            // Act
            var results = await retriever.RetrieveAsync(
                queryEmbedding, 
                topK: topK, 
                cancellationToken: CancellationToken.None);
            
            // Assert: Verify Top-K capping
            Assert.NotNull(results);
            Assert.Equal(topK, results.Count);

            // Assert: Verify ordering and exactr citations returned
            Assert.Equal("doc-1", results[0].Id);
            Assert.Equal("https://example.com", results[0].Citation);

            Assert.Equal("doc-2", results[1].Id);
            Assert.Equal("https://example.com", results[1].Citation);

            // Assert: Ensure lower-ranked items were excluded
            Assert.DoesNotContain(results, r => r.Id == "doc-3" || r.Id == "doc-4");
    }
}
}
