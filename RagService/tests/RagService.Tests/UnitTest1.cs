using RagService.Core;
using RagService.Infrastructure;

namespace RagService.Tests
{
    public class InMemoryRetrieverTests
    {
        [Fact]
        public async Task RetrieveAsync_CapsResultsAtTopK()
        {
            // Arrange
            IRetriever retriever = new InMemoryRetriever();

            var results = await retriever.RetrieveAsync("azure functions", topK: 1);

            Assert.Single(results);
            Assert.Equal("docs://runbook/functions", results[0].SourceUri);
        }

        [Fact]
        public async Task RetrieveAsync_WithZeroTopK_ReturnsEmpty()
        {
            IRetriever retriever = new InMemoryRetriever();
            var results = await retriever.RetrieveAsync("azure functions", topK: 0);

            Assert.Empty(results);    
        }

}
}
