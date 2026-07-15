using Microsoft.SemanticKernel;
using Microsoft.Extensions.Configuration;
using Azure;
using Azure.Core;
using Azure.AI.TextAnalytics;

var config = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddUserSecrets<Program>()
    .Build();

var builder = Kernel.CreateBuilder();
var kernel = builder.Build();

var openAiApiKey = config["OpenAI:ApiKey"] ?? throw new InvalidOperationException("OpenAI API key is not configured.");
var azureSearchEndpoint = config["AzureAISearch:Endpoint"] ?? throw new InvalidOperationException("Azure AI Search endpoint is not configured.");
var azureSearchApiKey = config["AzureAISearch:ApiKey"] ?? throw new InvalidOperationException("Azure AI Search API key is not configured.");
var azureKeyCredential = new AzureKeyCredential(azureSearchApiKey);

// Create client using endpoint and key
var textAnalyticsClient = new TextAnalyticsClient(new Uri(azureSearchEndpoint), azureKeyCredential);

// Language detection
var sampleInput = "Hello, I am Lokesh!"; // English
var detectedLanguage = await textAnalyticsClient.DetectLanguageAsync(sampleInput);
Console.WriteLine($"Detected Language: {detectedLanguage.Value.Name} - ISOCode: {detectedLanguage.Value.Iso6391Name} - Confidence: {detectedLanguage.Value.ConfidenceScore}");

sampleInput = "నమస్కారం, నేను లోకేష్‌ను!"; // Telugu
detectedLanguage = await textAnalyticsClient.DetectLanguageAsync(sampleInput);
Console.WriteLine($"Detected Language: {detectedLanguage.Value.Name} - ISOCode: {detectedLanguage.Value.Iso6391Name} - Confidence: {detectedLanguage.Value.ConfidenceScore}");

sampleInput = "வணக்கம், நான் லோகேஷ்!"; // Tamil
detectedLanguage = await textAnalyticsClient.DetectLanguageAsync(sampleInput);
Console.WriteLine($"Detected Language: {detectedLanguage.Value.Name} - ISOCode: {detectedLanguage.Value.Iso6391Name} - Confidence: {detectedLanguage.Value.ConfidenceScore}");

sampleInput = "नमस्ते, मैं लोकेश हूँ!"; // Hindi
detectedLanguage = await textAnalyticsClient.DetectLanguageAsync(sampleInput);
Console.WriteLine($"Detected Language: {detectedLanguage.Value.Name} - ISOCode: {detectedLanguage.Value.Iso6391Name} - Confidence: {detectedLanguage.Value.ConfidenceScore}");

// Entity detection
var entityInput = @"On August 2, 2012, from 9:00 AM to 5:00 PM, Lokesh, now a Tech Lead at ABCDE Ltd., started his career in Bangalore, India (near Whitefield on the Asian continent). 
Lokesh, who is 35 years old, holds advanced skills in C# and .NET programming. Throughout his career, he demonstrated programming skills using Microsoft Visual Studio on a device with IP address 1.1.1.1.
He announced that their new AI health monitoring platform achieved a 15% efficiency gain, reducing processing time by 2 hours across a 50-kms radius. The project managed datasets ranging from 10 to 50 gigabytes, processing a volume of 500 cubic meters of data at a speed of 100 Gbps.
His company, listed on the National Stock Exchange, saw its stock rise by ₹5.50. They also partnered with Inter Miami CF to track player vitals, analyzing a height of 1.85 meters and weight of 80 kilograms. They started their first tracking of players during the recent MLS Cup match, on a day that saw a temperature of 37.5°C, when a sudden thunderstorm delayed play.
For more information, visit https://abcde.health.ai, email health@abcde.com, or call +91-987-6543-210 every Tuesdays and Thrusdays.";
var detectedEntities = await textAnalyticsClient.RecognizeEntitiesAsync(entityInput);
Console.WriteLine($"Detected Entites: {detectedEntities.Value.Count}. \n List of Entities: \n {string.Join("- ", detectedEntities.Value.Select(e => string.Join("-", e.Category, e.ConfidenceScore, e.Text) + "\n"))}");

// PII detection
var piiInput = @"On August 2, 2012, from 9:00 AM to 5:00 PM, Lokesh, now a Tech Lead at ABCDE Ltd., started his career in Bangalore, India (near Whitefield on the Asian continent). 
Lokesh, who is 35 years old, holds advanced skills in C# and .NET programming. Throughout his career, he demonstrated programming skills using Microsoft Visual Studio on a device with IP address 1.1.1.1.
He announced that their new AI health monitoring platform achieved a 15% efficiency gain, reducing processing time by 2 hours across a 50-kms radius. The project managed datasets ranging from 10 to 50 gigabytes, processing a volume of 500 cubic meters of data at a speed of 100 Gbps.
His company, listed on the National Stock Exchange, saw its stock rise by ₹5.50. They also partnered with Inter Miami CF to track player vitals, analyzing a height of 1.85 meters and weight of 80 kilograms. They started their first tracking of players during the recent MLS Cup match, on a day that saw a temperature of 37.5°C, when a sudden thunderstorm delayed play.
For more information, visit https://abcde.health.ai, email health@abcde.com, or call +91-987-6543-210 every Tuesdays and Thrusdays.";
var detectedPiiEntities = await textAnalyticsClient.RecognizePiiEntitiesAsync(piiInput);
Console.WriteLine($"Detected PII Entities: {detectedPiiEntities.Value.Count}. \n List of PII Entities: \n {string.Join("- ", detectedPiiEntities.Value.Select(e => string.Join("-", e.Category, e.ConfidenceScore, e.Text) + "\n"))}");
Console.WriteLine($"Redacted Text: {detectedPiiEntities.Value.RedactedText}");
