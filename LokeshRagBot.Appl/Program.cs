using Microsoft.Extensions.Configuration;
using LokeshRagBot.App.Services;

var config = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddUserSecrets<Program>()
    .Build();

var openAiApiKey = config["OpenAI:ApiKey"] ?? throw new InvalidOperationException("OpenAI API key is not configured.");
var openAiEmbeddingModel = config["OpenAI:EmbeddingModel"] ?? throw new InvalidOperationException("OpenAI Embedding model is not configured.");
var azureSearchEndpoint = config["AzureAISearch:Endpoint"] ?? throw new InvalidOperationException("Azure AI Search endpoint is not configured.");
var azureSearchApiKey = config["AzureAISearch:ApiKey"] ?? throw new InvalidOperationException("Azure AI Search API key is not configured.");
var indexName = config["AzureAISearch:IndexName"] ?? throw new InvalidOperationException("Azure AI Search index name is not configured.");

// Create an instance of the RagBasics class and run the RAG basics
var ragBasics = new RagBasics(openAiApiKey, openAiEmbeddingModel, azureSearchEndpoint, azureSearchApiKey, indexName);
ragBasics.RunRagBasics().GetAwaiter().GetResult();