using AiBeautyTranslator.Models;

namespace AiBeautyTranslator.Services;

public interface ITranslationService
{
    Task<TranslationResponse> TranslateAsync(TranslationRequest request, CancellationToken cancellationToken = default);
    Task<BatchTranslationResponse> TranslateBatchAsync(BatchTranslationRequest request, CancellationToken cancellationToken = default);
    Task<ProductTranslationResponse> TranslateProductAsync(ProductTranslationRequest request, CancellationToken cancellationToken = default);
}

public interface ITerminologyService
{
    Task<TerminologyEntry> AddEntryAsync(TerminologyEntry entry, CancellationToken cancellationToken = default);
    Task<TerminologyEntry?> GetEntryAsync(string id, CancellationToken cancellationToken = default);
    Task<List<TerminologyEntry>> GetAllEntriesAsync(CancellationToken cancellationToken = default);
    Task<bool> DeleteEntryAsync(string id, CancellationToken cancellationToken = default);
    Task<List<TerminologyMatch>> FindMatchesAsync(string text, string targetLanguage, CancellationToken cancellationToken = default);
    Task InitializeAsync(CancellationToken cancellationToken = default);
}

public interface IDocumentTranslationService
{
    Task<string> TranslateDocumentAsync(
        Stream documentStream,
        string fileName,
        string sourceLanguage,
        string targetLanguage,
        CancellationToken cancellationToken = default);
}

public interface ITranslationQualityService
{
    Task<QualityCheckResult> CheckQualityAsync(
        string sourceText,
        string translatedText,
        string sourceLanguage,
        string targetLanguage,
        CancellationToken cancellationToken = default);
}
