using AiBeautyTranslator.Configuration;
using AiBeautyTranslator.Services;
using Azure;
using Azure.AI.Translation.Text;
using Azure.AI.OpenAI;
using Azure.Storage.Blobs;
using Microsoft.Extensions.Options;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/translator-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// Configure options
builder.Services.Configure<AzureTranslatorOptions>(
    builder.Configuration.GetSection(AzureTranslatorOptions.SectionName));
builder.Services.Configure<AzureOpenAIOptions>(
    builder.Configuration.GetSection(AzureOpenAIOptions.SectionName));
builder.Services.Configure<TranslationOptions>(
    builder.Configuration.GetSection(TranslationOptions.SectionName));

// Register Azure clients
builder.Services.AddSingleton(sp =>
{
    var translatorOptions = sp.GetRequiredService<IOptions<AzureTranslatorOptions>>().Value;
    var credential = new AzureKeyCredential(translatorOptions.ApiKey);
    return new TextTranslationClient(credential, translatorOptions.Region);
});

builder.Services.AddSingleton(sp =>
{
    var storageOptions = sp.GetRequiredService<IOptions<AzureStorageOptions>>().Value;
    return new BlobServiceClient(storageOptions.ConnectionString);
});

// Register application services
builder.Services.AddScoped<ITranslationService, TranslationService>();
builder.Services.AddScoped<ITerminologyService, TerminologyService>();
builder.Services.AddScoped<IDocumentTranslationService, DocumentTranslationService>();
builder.Services.AddScoped<ITranslationQualityService, TranslationQualityService>();

// Add in-memory terminology cache
builder.Services.AddMemoryCache();

// Add controllers
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "AI Beauty Translator API",
        Version = "v1",
        Description = "AI-powered translation for beauty and cosmetics content"
    });
});

// Add API versioning
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new Microsoft.AspNetCore.Mvc.ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
});

var app = builder.Build();

// Configure pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSerilogRequestLogging();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Health check endpoint
app.MapGet("/health", () => Results.Ok(new { status = "healthy", version = "1.0.0" }));

try
{
    Log.Information("Starting AI Beauty Translator API");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
