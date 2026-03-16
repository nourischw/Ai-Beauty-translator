using AiBeautyTranslator.Configuration;
using AiBeautyTranslator.Models;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.Extensions.Options;

namespace AiBeautyTranslator.Services;

public class DocumentTranslationService : IDocumentTranslationService
{
    private readonly BlobServiceClient _blobServiceClient;
    private readonly AzureStorageOptions _storageOptions;
    private readonly ITranslationService _translationService;
    private readonly ILogger<DocumentTranslationService> _logger;

    public DocumentTranslationService(
        BlobServiceClient blobServiceClient,
        IOptions<AzureStorageOptions> storageOptions,
        ITranslationService translationService,
        ILogger<DocumentTranslationService> logger)
    {
        _blobServiceClient = blobServiceClient;
        _storageOptions = storageOptions.Value;
        _translationService = translationService;
        _logger = logger;
    }

    public async Task<string> TranslateDocumentAsync(
        Stream documentStream,
        string fileName,
        string sourceLanguage,
        string targetLanguage,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Translating document {FileName} from {Source} to {Target}",
            fileName, sourceLanguage, targetLanguage);

        // Upload source document
        var sourceBlobName = $"input/{Guid.NewGuid():N}_{fileName}";
        var sourceUrl = await UploadBlobAsync(documentStream, _storageOptions.InputContainer, sourceBlobName, cancellationToken);

        // For actual document translation, use Azure Document Translation service
        // This is a simplified implementation that extracts text and translates it

        var extractedText = await ExtractTextFromDocumentAsync(documentStream, fileName, cancellationToken);

        // Translate the extracted text
        var translationRequest = new TranslationRequest
        {
            Text = extractedText,
            SourceLanguage = sourceLanguage,
            TargetLanguages = new List<string> { targetLanguage },
            ApplyTerminology = true,
            QualityCheck = true
        };

        var translationResult = await _translationService.TranslateAsync(translationRequest, cancellationToken);
        var translatedText = translationResult.Translations.FirstOrDefault()?.Text ?? extractedText;

        // For now, return translated text as a text file
        // In production, you'd reconstruct the document format
        using var translatedStream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(translatedText));
        var outputBlobName = $"output/{Guid.NewGuid():N}_{Path.GetFileNameWithoutExtension(fileName)}_{targetLanguage}.txt";
        var outputUrl = await UploadBlobAsync(translatedStream, _storageOptions.OutputContainer, outputBlobName, cancellationToken);

        _logger.LogInformation("Document translation completed. Output: {OutputUrl}", outputUrl);

        return outputUrl;
    }

    private async Task<string> UploadBlobAsync(Stream stream, string containerName, string blobName, CancellationToken cancellationToken)
    {
        var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
        await containerClient.CreateIfNotExistsAsync(PublicAccessType.None, null, cancellationToken);

        stream.Position = 0;
        var blobClient = containerClient.GetBlobClient(blobName);
        await blobClient.UploadAsync(stream, new BlobUploadOptions
        {
            HttpHeaders = new BlobHttpHeaders
            {
                ContentType = "text/plain; charset=utf-8"
            }
        }, cancellationToken);

        return blobClient.Uri.ToString();
    }

    private static async Task<string> ExtractTextFromDocumentAsync(Stream documentStream, string fileName, CancellationToken cancellationToken)
    {
        // Simplified text extraction
        // In production, use Azure Form Recognizer or similar service

        using var reader = new StreamReader(documentStream, leaveOpen: true);
        documentStream.Position = 0;

        var extension = Path.GetExtension(fileName).ToLowerInvariant();

        return extension switch
        {
            ".txt" => await reader.ReadToEndAsync(cancellationToken),
            ".md" => await reader.ReadToEndAsync(cancellationToken),
            ".json" => await reader.ReadToEndAsync(cancellationToken),
            _ => await reader.ReadToEndAsync(cancellationToken) // Fallback
        };
    }
}
