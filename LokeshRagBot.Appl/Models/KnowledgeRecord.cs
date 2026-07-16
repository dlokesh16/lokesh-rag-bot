using Microsoft.Extensions.VectorData;

namespace LokeshRagBot.App.Models;

public class KnowledgeRecord
{
    [VectorStoreKey]
    public string Id { get; set; } = string.Empty;

    [VectorStoreData(IsFullTextIndexed = true)]
    public string Text { get; set; } = string.Empty;

    // text-embedding-3-small produces 1536-dimensional vectors
    [VectorStoreVector(Dimensions: 1536, DistanceFunction = DistanceFunction.CosineSimilarity)]
    public string? TextEmbedding { get; set; }
}
