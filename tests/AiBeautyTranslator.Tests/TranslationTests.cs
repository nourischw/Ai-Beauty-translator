using AiBeautyTranslator.Models;
using AiBeautyTranslator.Services;
using FluentAssertions;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace AiBeautyTranslator.Tests;

public class TerminologyServiceTests
{
    private readonly TerminologyService _service;

    public TerminologyServiceTests()
    {
        var cache = new MemoryCache(new MemoryCacheOptions());
        var loggerMock = new Mock<ILogger<TerminologyService>>();
        _service = new TerminologyService(cache, loggerMock.Object);
    }

    [Fact]
    public async Task InitializeAsync_LoadsDefaultTerms()
    {
        // Act
        await _service.InitializeAsync();

        // Assert
        var entries = await _service.GetAllEntriesAsync();
        entries.Count.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task AddEntryAsync_AddsNewEntry()
    {
        // Arrange
        var entry = new TerminologyEntry
        {
            Category = "ingredients",
            SourceTerm = "Test Ingredient",
            SourceLanguage = "en",
            Translations = new Dictionary<string, string>
            {
                { "zh-Hans", "测试成分" }
            }
        };

        // Act
        var result = await _service.AddEntryAsync(entry);

        // Assert
        result.Id.Should().NotBeNullOrEmpty();
        result.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task FindMatchesAsync_FindsMatchingTerms()
    {
        // Arrange
        await _service.InitializeAsync();
        var text = "This product contains Retinol and Niacinamide for anti-aging benefits.";

        // Act
        var matches = await _service.FindMatchesAsync(text, "zh-Hans");

        // Assert
        matches.Should().NotBeEmpty();
        matches.Should().Contain(m => m.Source == "Retinol");
        matches.Should().Contain(m => m.Source == "Niacinamide");
    }

    [Fact]
    public async Task DeleteEntryAsync_RemovesEntry()
    {
        // Arrange
        var entry = new TerminologyEntry
        {
            Id = "test-delete",
            Category = "test",
            SourceTerm = "Delete Me",
            SourceLanguage = "en",
            Translations = new Dictionary<string, string>()
        };
        await _service.AddEntryAsync(entry);

        // Act
        var deleted = await _service.DeleteEntryAsync("test-delete");

        // Assert
        deleted.Should().BeTrue();
        var retrieved = await _service.GetEntryAsync("test-delete");
        retrieved.Should().BeNull();
    }
}

public class TranslationServiceTests
{
    private readonly Mock<ITerminologyService> _terminologyMock;
    private readonly Mock<ITranslationQualityService> _qualityMock;
    private readonly Mock<Azure.AI.Translation.Text.TextTranslationClient> _translatorMock;

    public TranslationServiceTests()
    {
        _terminologyMock = new Mock<ITerminologyService>();
        _qualityMock = new Mock<ITranslationQualityService>();
        _translatorMock = new Mock<Azure.AI.Translation.Text.TextTranslationClient>();
    }

    [Fact]
    public void TranslationRequest_WithValidData_IsValid()
    {
        // Arrange
        var request = new TranslationRequest
        {
            Text = "Hello World",
            SourceLanguage = "en",
            TargetLanguages = new List<string> { "zh-Hans", "ja" },
            ApplyTerminology = true,
            QualityCheck = true
        };

        // Assert
        request.Text.Should().NotBeNullOrEmpty();
        request.TargetLanguages.Count.Should().Be(2);
        request.ApplyTerminology.Should().BeTrue();
    }

    [Fact]
    public void ProductTranslationRequest_WithValidData_IsValid()
    {
        // Arrange
        var request = new ProductTranslationRequest
        {
            ProductId = "PROD-001",
            Name = "Test Product",
            Description = "A test product description",
            SourceLanguage = "en",
            TargetLanguages = new List<string> { "zh-Hans" },
            PreserveBrandNames = true
        };

        // Assert
        request.ProductId.Should().NotBeNullOrEmpty();
        request.Name.Should().NotBeNullOrEmpty();
        request.PreserveBrandNames.Should().BeTrue();
    }
}
