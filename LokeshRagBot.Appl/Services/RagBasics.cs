using Microsoft.Extensions.AI;
using Microsoft.SemanticKernel.Connectors.AzureAISearch;
using Azure;
using Azure.Search.Documents.Indexes;
using OpenAI.Embeddings;
using LokeshRagBot.App.Models;

namespace LokeshRagBot.App.Services;

public class RagBasics
{
    private readonly IEmbeddingGenerator<string, Embedding<float>> _embeddingGenerator;
    private readonly SearchIndexClient _searchIndexClient;
    private readonly AzureAISearchCollection<string, KnowledgeRecord> _azureAISearchCollection;

    public RagBasics(string openAiApiKey, string openAiEmbeddingModel, string azureSearchEndpoint, string azureSearchApiKey, string indexName)
    {
        // Embedding generator — converts text -> vectors. The collection uses it to embed
        // both the records on upsert and the query text on search.
        _embeddingGenerator =
            new EmbeddingClient(openAiEmbeddingModel, openAiApiKey).AsIEmbeddingGenerator();

        // The Azure AI Search index client (one per search service)
        _searchIndexClient = new SearchIndexClient(
            new Uri(azureSearchEndpoint),
            new AzureKeyCredential(azureSearchApiKey));

        // The collection uses the embedding generator to automatically embed the text when upserting records and when searching
        _azureAISearchCollection = new AzureAISearchCollection<string, KnowledgeRecord>(
            _searchIndexClient,
            indexName,
            new AzureAISearchCollectionOptions { EmbeddingGenerator = _embeddingGenerator });
    }

    public async Task RunRagBasics()
    {
        // Create the index if it doesn't exist yet
        await _azureAISearchCollection.EnsureCollectionExistsAsync();

        // Sample text to upsert into the index, the embedding generator is used automatically to produce the vector representation of the text
        string text1 = "Lokesh is a Tech Lead skilled in C# and .NET.";
        string text2 = "The team built an AI health monitoring platform.";
        string text3 = "They partnered with Inter Miami CF to track player vitals.";

        // Generator is configured, the vectors are produced automatically
        await _azureAISearchCollection.UpsertAsync(
        [
            new KnowledgeRecord { Id = "1", Text = text1, TextEmbedding = text1 },
            new KnowledgeRecord { Id = "2", Text = text2, TextEmbedding = text2 },
            new KnowledgeRecord { Id = "3", Text = text3, TextEmbedding = text3 },
        ]);

        // Vector search: the query string is embedded and matched against the index.
        var query = "What programming languages does Lokesh know?";
        await foreach (var result in _azureAISearchCollection.SearchAsync(query, top: 3))
        {
            Console.WriteLine($"Score: {result.Score:F3} | {result.Record.Text}");
        }
    }
}