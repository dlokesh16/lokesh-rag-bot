using Azure;
using Azure.AI.TextAnalytics;

namespace LokeshRagBot.App.Services;

public class TextAnalyticsService
{
    private readonly TextAnalyticsClient _client;

    public TextAnalyticsService(string endpoint, string apiKey)
    {
        var credential = new AzureKeyCredential(apiKey);
        _client = new TextAnalyticsClient(new Uri(endpoint), credential);
    }

    public async Task DetectLanguagesAsync()
    {
        string[] samples =
        {
            "Hello, I am Lokesh!",  // English
            "నమస్కారం, నేను లోకేష్‌ను!",  // Telugu
            "வணக்கம், நான் லோகேஷ்!",   // Tamil
            "नमस्ते, मैं लोकेश हूँ!"    // Hindi
        };

        foreach (var sample in samples)
        {
            var detectedLanguage = await _client.DetectLanguageAsync(sample);
            Console.WriteLine($"Detected Language: {detectedLanguage.Value.Name} - ISOCode: {detectedLanguage.Value.Iso6391Name} - Confidence: {detectedLanguage.Value.ConfidenceScore}");
        }
    }

    public async Task DetectEntitiesAsync(string input)
    {
        var detectedEntities = await _client.RecognizeEntitiesAsync(input);
        Console.WriteLine($"Detected Entites: {detectedEntities.Value.Count}. \n List of Entities: \n {string.Join("- ", detectedEntities.Value.Select(e => string.Join("-", e.Category, e.ConfidenceScore, e.Text) + "\n"))}");
    }

    public async Task DetectPiiEntitiesAsync(string input)
    {
        var detectedPiiEntities = await _client.RecognizePiiEntitiesAsync(input);
        Console.WriteLine($"Detected PII Entities: {detectedPiiEntities.Value.Count}. \n List of PII Entities: \n {string.Join("- ", detectedPiiEntities.Value.Select(e => string.Join("-", e.Category, e.ConfidenceScore, e.Text) + "\n"))}");
        Console.WriteLine($"Redacted Text: {detectedPiiEntities.Value.RedactedText}");
    }
}
