namespace AiBeautyTranslator.Models;

public class TranslationRequest
{
    public string Text { get; set; } = string.Empty;
    public string SourceLanguage { get; set; } = "en";
    public List<string> TargetLanguages { get; set; } = new();
    public string? Category { get; set; } // e.g., "ingredients", "marketing", "legal"
    public bool ApplyTerminology { get; set; } = true;
    public bool QualityCheck { get; set; } = true;
}

public class TranslationResponse
{
    public string SourceText { get; set; } = string.Empty;
    public string SourceLanguage { get; set; } = string.Empty;
    public List<TranslatedText> Translations { get; set; } = new();
    public double? QualityScore { get; set; }
    public TimeSpan ProcessingTime { get; set; }
}

public class TranslatedText
{
    public string Text { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public double? Confidence { get; set; }
    public List<TerminologyMatch>? AppliedTerminology { get; set; }
}

public class TerminologyMatch
{
    public string Source { get; set; } = string.Empty;
    public string Target { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
}

public class ProductTranslationRequest
{
    public string ProductId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public List<string>? Ingredients { get; set; }
    public List<string>? UsageInstructions { get; set; }
    public string SourceLanguage { get; set; } = "en";
    public List<string> TargetLanguages { get; set; } = new();
    public bool PreserveBrandNames { get; set; } = true;
    public bool ApplyTerminology { get; set; } = true;
    public bool QualityCheck { get; set; } = true;
}

public class ProductTranslationResponse
{
    public string ProductId { get; set; } = string.Empty;
    public TranslatedProduct Name { get; set; } = new();
    public TranslatedProduct? Description { get; set; }
    public List<TranslatedIngredient> Ingredients { get; set; } = new();
    public List<TranslatedText>? UsageInstructions { get; set; }
}

public class TranslatedProduct
{
    public string Original { get; set; } = string.Empty;
    public Dictionary<string, string> Translations { get; set; } = new();
}

public class TranslatedIngredient
{
    public string InciName { get; set; } = string.Empty;
    public Dictionary<string, string> LocalizedNames { get; set; } = new();
}

public class BatchTranslationRequest
{
    public List<TranslationRequest> Requests { get; set; } = new();
    public string? Category { get; set; }
}

public class BatchTranslationResponse
{
    public string JobId { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int TotalItems { get; set; }
    public int ProcessedItems { get; set; }
    public int FailedItems { get; set; }
    public List<TranslationResponse>? Results { get; set; }
}

public class LanguageInfo
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string NativeName { get; set; } = string.Empty;
    public bool IsSupported { get; set; }
    public string? Direction { get; set; } // "ltr" or "rtl"
}

public class TerminologyEntry
{
    public string Id { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string SourceTerm { get; set; } = string.Empty;
    public string SourceLanguage { get; set; } = string.Empty;
    public Dictionary<string, string> Translations { get; set; } = new();
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class QualityCheckResult
{
    public double OverallScore { get; set; }
    public double Accuracy { get; set; }
    public double Fluency { get; set; }
    public double TerminologyConsistency { get; set; }
    public List<string> Issues { get; set; } = new();
    public List<string> Suggestions { get; set; } = new();
}
