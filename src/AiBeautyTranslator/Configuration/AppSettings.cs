namespace AiBeautyTranslator.Configuration;

public class AzureTranslatorOptions
{
    public const string SectionName = "AzureTranslator";

    public string Endpoint { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
    public string Region { get; set; } = "eastus";
}

public class AzureOpenAIOptions
{
    public const string SectionName = "AzureOpenAI";

    public string Endpoint { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
    public string DeploymentName { get; set; } = "gpt-4";
    public string ApiVersion { get; set; } = "2024-02-15-preview";
}

public class AzureStorageOptions
{
    public const string SectionName = "AzureStorage";

    public string ConnectionString { get; set; } = string.Empty;
    public string InputContainer { get; set; } = "input-documents";
    public string OutputContainer { get; set; } = "translated-documents";
}

public class TranslationOptions
{
    public const string SectionName = "Translation";

    public string DefaultSourceLanguage { get; set; } = "en";
    public bool EnableTerminologyLookup { get; set; } = true;
    public bool EnableQualityCheck { get; set; } = true;
    public int MaxBatchSize { get; set; } = 100;
    public int TimeoutSeconds { get; set; } = 60;
}
