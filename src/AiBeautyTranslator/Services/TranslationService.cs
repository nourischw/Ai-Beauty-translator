using AiBeautyTranslator.Configuration;
using AiBeautyTranslator.Models;
using Azure;
using Azure.AI.Translation.Text;
using Microsoft.Extensions.Options;
using Polly;
using Polly.Retry;

namespace AiBeautyTranslator.Services;

public class TranslationService : ITranslationService
{
    private readonly TextTranslationClient _translatorClient;
    private readonly ITerminologyService _terminologyService;
    private readonly ITranslationQualityService _qualityService;
    private readonly TranslationOptions _options;
    private readonly ILogger<TranslationService> _logger;
    private readonly AsyncRetryPolicy _retryPolicy;

    public TranslationService(
        TextTranslationClient translatorClient,
        ITerminologyService terminologyService,
        ITranslationQualityService qualityService,
        IOptions<TranslationOptions> options,
        ILogger<TranslationService> logger)
    {
        _translatorClient = translatorClient;
        _terminologyService = terminologyService;
        _qualityService = qualityService;
        _options = options.Value;
        _logger = logger;

        _retryPolicy = Policy
            .Handle<RequestFailedException>()
            .WaitAndRetryAsync(3, retryAttempt => 
                TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));
    }

    public async Task<TranslationResponse> TranslateAsync(
        TranslationRequest request,
        CancellationToken cancellationToken = default)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        _logger.LogInformation("Translating text from {Source} to {Targets}", 
            request.SourceLanguage, string.Join(",", request.TargetLanguages));

        // Apply terminology replacement before translation
        var textToTranslate = request.Text;
        List<TerminologyMatch> appliedTerminology = new();

        if (request.ApplyTerminology && _options.EnableTerminologyLookup)
        {
            foreach (var targetLang in request.TargetLanguages)
            {
                var matches = await _terminologyService.FindMatchesAsync(
                    textToTranslate, targetLang, cancellationToken);

                foreach (var match in matches)
                {
                    textToTranslate = textToTranslate.Replace(match.Source, $"[[{match.Source}]]");
                    appliedTerminology.Add(match);
                }
            }
        }

        var translations = new List<TranslatedText>();

        foreach (var targetLang in request.TargetLanguages)
        {
            try
            {
                // Translate to target language
                var result = await _translatorClient.TranslateAsync(
                    new[] { targetLang },
                    new[] { textToTranslate });

                var translatedText = result.Value[0].Translations[0].Text;

                // Restore terminology placeholders
                foreach (var term in appliedTerminology.Where(t =>
                    t.Target != null && targetLang == t.Target.Substring(t.Target.LastIndexOf('/') + 1)))
                {
                    translatedText = translatedText.Replace($"[[{term.Source}]]", term.Target);
                }

                translations.Add(new TranslatedText
                {
                    Text = translatedText,
                    Language = targetLang,
                    AppliedTerminology = appliedTerminology.Where(t =>
                        targetLang.Contains(t.Target.Substring(t.Target.LastIndexOf('/') + 1))).ToList()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Translation failed for language {Language}", targetLang);
                translations.Add(new TranslatedText
                {
                    Text = $"[Translation error: {ex.Message}]",
                    Language = targetLang
                });
            }
        }

        // Quality check
        double? qualityScore = null;
        if (request.QualityCheck && _options.EnableQualityCheck && translations.Count > 0)
        {
            var firstTranslation = translations.First();
            var qualityResult = await _qualityService.CheckQualityAsync(
                request.Text, firstTranslation.Text, 
                request.SourceLanguage, firstTranslation.Language,
                cancellationToken);
            qualityScore = qualityResult.OverallScore;
        }

        stopwatch.Stop();

        return new TranslationResponse
        {
            SourceText = request.Text,
            SourceLanguage = request.SourceLanguage,
            Translations = translations,
            QualityScore = qualityScore,
            ProcessingTime = stopwatch.Elapsed
        };
    }

    public async Task<BatchTranslationResponse> TranslateBatchAsync(
        BatchTranslationRequest request,
        CancellationToken cancellationToken = default)
    {
        var jobId = Guid.NewGuid().ToString("N")[..8];
        _logger.LogInformation("Starting batch translation job {JobId} with {Count} items", 
            jobId, request.Requests.Count);

        var results = new List<TranslationResponse>();
        var processedCount = 0;
        var failedCount = 0;

        // Process in batches
        var batchSize = Math.Min(request.Requests.Count, _options.MaxBatchSize);
        var batches = request.Requests.Chunk(batchSize);

        foreach (var batch in batches)
        {
            foreach (var req in batch)
            {
                try
                {
                    req.Category = request.Category;
                    var result = await TranslateAsync(req, cancellationToken);
                    results.Add(result);
                    processedCount++;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Batch item translation failed");
                    failedCount++;
                    results.Add(new TranslationResponse
                    {
                        SourceText = req.Text,
                        SourceLanguage = req.SourceLanguage,
                        Translations = new List<TranslatedText>
                        {
                            new() { Text = $"[Error: {ex.Message}]", Language = req.TargetLanguages.FirstOrDefault() ?? "unknown" }
                        }
                    });
                }
            }
        }

        return new BatchTranslationResponse
        {
            JobId = jobId,
            Status = failedCount == 0 ? "Completed" : "CompletedWithErrors",
            TotalItems = request.Requests.Count,
            ProcessedItems = processedCount,
            FailedItems = failedCount,
            Results = results
        };
    }

    public async Task<ProductTranslationResponse> TranslateProductAsync(
        ProductTranslationRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Translating product {ProductId} to {Languages}",
            request.ProductId, string.Join(",", request.TargetLanguages));

        var response = new ProductTranslationResponse
        {
            ProductId = request.ProductId
        };

        // Translate product name
        var nameRequest = new TranslationRequest
        {
            Text = request.Name,
            SourceLanguage = request.SourceLanguage,
            TargetLanguages = request.TargetLanguages,
            Category = "marketing",
            ApplyTerminology = false, // Don't apply terminology to brand names
            QualityCheck = false
        };
        var nameResult = await TranslateAsync(nameRequest, cancellationToken);
        response.Name.Original = request.Name;
        foreach (var t in nameResult.Translations)
        {
            response.Name.Translations[t.Language] = t.Text;
        }

        // Translate description
        if (!string.IsNullOrEmpty(request.Description))
        {
            response.Description = new TranslatedProduct { Original = request.Description };
            var descRequest = new TranslationRequest
            {
                Text = request.Description,
                SourceLanguage = request.SourceLanguage,
                TargetLanguages = request.TargetLanguages,
                Category = "marketing",
                ApplyTerminology = request.ApplyTerminology,
                QualityCheck = request.QualityCheck
            };
            var descResult = await TranslateAsync(descRequest, cancellationToken);
            foreach (var t in descResult.Translations)
            {
                response.Description.Translations[t.Language] = t.Text;
            }
        }

        // Translate ingredients
        if (request.Ingredients != null)
        {
            foreach (var ingredient in request.Ingredients)
            {
                var ingResponse = new TranslatedIngredient
                {
                    InciName = ingredient
                };

                // Look up ingredient in terminology
                foreach (var targetLang in request.TargetLanguages)
                {
                    var matches = await _terminologyService.FindMatchesAsync(
                        ingredient, targetLang, cancellationToken);

                    if (matches.Any())
                    {
                        ingResponse.LocalizedNames[targetLang] = matches.First().Target;
                    }
                    else
                    {
                        // Fallback to direct translation
                        ingResponse.LocalizedNames[targetLang] = ingredient;
                    }
                }

                response.Ingredients.Add(ingResponse);
            }
        }

        // Translate usage instructions
        if (request.UsageInstructions != null)
        {
            var usageRequest = new TranslationRequest
            {
                Text = string.Join("\n", request.UsageInstructions),
                SourceLanguage = request.SourceLanguage,
                TargetLanguages = request.TargetLanguages,
                Category = "instructions",
                ApplyTerminology = request.ApplyTerminology,
                QualityCheck = request.QualityCheck
            };
            var usageResult = await TranslateAsync(usageRequest, cancellationToken);
            response.UsageInstructions = usageResult.Translations;
        }

        return response;
    }
}
