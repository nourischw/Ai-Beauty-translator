using AiBeautyTranslator.Models;
using Microsoft.Extensions.Caching.Memory;
using System.Collections.Concurrent;

namespace AiBeautyTranslator.Services;

public class TerminologyService : ITerminologyService
{
    private readonly IMemoryCache _cache;
    private readonly ILogger<TerminologyService> _logger;
    private readonly ConcurrentDictionary<string, TerminologyEntry> _entries;

    public TerminologyService(IMemoryCache cache, ILogger<TerminologyService> logger)
    {
        _cache = cache;
        _logger = logger;
        _entries = new ConcurrentDictionary<string, TerminologyEntry>();
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Initializing terminology database with beauty industry terms");

        // Pre-populate with common beauty terminology
        var beautyTerms = GetDefaultBeautyTerms();

        foreach (var term in beautyTerms)
        {
            _entries.TryAdd(term.Id, term);
        }

        _logger.LogInformation("Loaded {Count} default terminology entries", _entries.Count);
        await Task.CompletedTask;
    }

    public async Task<TerminologyEntry> AddEntryAsync(TerminologyEntry entry, CancellationToken cancellationToken = default)
    {
        entry.Id = string.IsNullOrEmpty(entry.Id) ? Guid.NewGuid().ToString("N") : entry.Id;
        entry.CreatedAt = DateTime.UtcNow;

        _entries[entry.Id] = entry;

        // Clear cache
        _cache.Remove("terminology_all");

        _logger.LogInformation("Added terminology entry: {SourceTerm} ({Category})", 
            entry.SourceTerm, entry.Category);

        await Task.CompletedTask;
        return entry;
    }

    public async Task<TerminologyEntry?> GetEntryAsync(string id, CancellationToken cancellationToken = default)
    {
        await Task.CompletedTask;
        return _entries.TryGetValue(id, out var entry) ? entry : null;
    }

    public async Task<List<TerminologyEntry>> GetAllEntriesAsync(CancellationToken cancellationToken = default)
    {
        return _cache.GetOrCreate("terminology_all", entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
            return _entries.Values.ToList();
        }) ?? new List<TerminologyEntry>();
    }

    public async Task<bool> DeleteEntryAsync(string id, CancellationToken cancellationToken = default)
    {
        if (_entries.TryRemove(id, out _))
        {
            _cache.Remove("terminology_all");
            _logger.LogInformation("Deleted terminology entry: {Id}", id);
            await Task.CompletedTask;
            return true;
        }

        await Task.CompletedTask;
        return false;
    }

    public async Task<List<TerminologyMatch>> FindMatchesAsync(string text, string targetLanguage, CancellationToken cancellationToken = default)
    {
        await Task.CompletedTask;

        var matches = new List<TerminologyMatch>();
        var lowerText = text.ToLowerInvariant();

        foreach (var entry in _entries.Values)
        {
            if (entry.Translations.TryGetValue(targetLanguage, out var translation))
            {
                if (lowerText.Contains(entry.SourceTerm.ToLowerInvariant()))
                {
                    matches.Add(new TerminologyMatch
                    {
                        Source = entry.SourceTerm,
                        Target = translation,
                        Category = entry.Category
                    });
                }
            }
        }

        // Sort by term length (longer matches first)
        return matches.OrderByDescending(m => m.Source.Length).ToList();
    }

    private static List<TerminologyEntry> GetDefaultBeautyTerms()
    {
        return new List<TerminologyEntry>
        {
            new()
            {
                Id = "retinol",
                Category = "ingredients",
                SourceTerm = "Retinol",
                SourceLanguage = "en",
                Translations = new Dictionary<string, string>
                {
                    { "zh-Hans", "视黄醇" },
                    { "zh-Hant", "視黃醇" },
                    { "ja", "レチノール" },
                    { "ko", "레티놀" },
                    { "th", "เรตินอล" },
                    { "es", "Retinol" },
                    { "fr", "Rétinol" },
                    { "de", "Retinol" }
                },
                Notes = "Vitamin A derivative, anti-aging ingredient"
            },
            new()
            {
                Id = "niacinamide",
                Category = "ingredients",
                SourceTerm = "Niacinamide",
                SourceLanguage = "en",
                Translations = new Dictionary<string, string>
                {
                    { "zh-Hans", "烟酰胺" },
                    { "zh-Hant", "菸鹼醯胺" },
                    { "ja", "ナイアシンアミド" },
                    { "ko", "나이아신아마이드" },
                    { "th", "ไนอะซินาไมด์" },
                    { "es", "Niacinamida" },
                    { "fr", "Niacinamide" },
                    { "de", "Niacinamid" }
                },
                Notes = "Vitamin B3, brightening and pore-refining"
            },
            new()
            {
                Id = "hyaluronic_acid",
                Category = "ingredients",
                SourceTerm = "Hyaluronic Acid",
                SourceLanguage = "en",
                Translations = new Dictionary<string, string>
                {
                    { "zh-Hans", "透明质酸" },
                    { "zh-Hant", "透明質酸" },
                    { "ja", "ヒアルロン酸" },
                    { "ko", "히알루론산" },
                    { "th", "ไฮยาลูรอนิก" },
                    { "es", "Ácido Hialurónico" },
                    { "fr", "Acide Hyaluronique" },
                    { "de", "Hyaluronsäure" }
                },
                Notes = "Humectant, hydration ingredient"
            },
            new()
            {
                Id = "barrier_repair",
                Category = "claims",
                SourceTerm = "Barrier Repair",
                SourceLanguage = "en",
                Translations = new Dictionary<string, string>
                {
                    { "zh-Hans", "屏障修护" },
                    { "zh-Hant", "屏障修復" },
                    { "ja", "バリア修復" },
                    { "ko", "장벽 수리" },
                    { "th", "ซ่อมแซมเกราะป้องกันผิว" },
                    { "es", "Reparación de Barrera" },
                    { "fr", "Réparation de la Barrière" },
                    { "de", "Barrierereparatur" }
                },
                Notes = "Skin barrier repair claim"
            },
            new()
            {
                Id = "vitamin_c",
                Category = "ingredients",
                SourceTerm = "Vitamin C",
                SourceLanguage = "en",
                Translations = new Dictionary<string, string>
                {
                    { "zh-Hans", "维生素 C" },
                    { "zh-Hant", "維生素 C" },
                    { "ja", "ビタミン C" },
                    { "ko", "비타민 C" },
                    { "th", "วิตามินซี" },
                    { "es", "Vitamina C" },
                    { "fr", "Vitamine C" },
                    { "de", "Vitamin C" }
                },
                Notes = "Antioxidant, brightening ingredient"
            },
            new()
            {
                Id = "spf",
                Category = "claims",
                SourceTerm = "SPF",
                SourceLanguage = "en",
                Translations = new Dictionary<string, string>
                {
                    { "zh-Hans", "防晒系数" },
                    { "zh-Hant", "防曬係數" },
                    { "ja", "SPF" },
                    { "ko", "SPF" },
                    { "th", "SPF" },
                    { "es", "FPS" },
                    { "fr", "FPS" },
                    { "de", "LSF" }
                },
                Notes = "Sun Protection Factor"
            },
            new()
            {
                Id = "moisturizing",
                Category = "claims",
                SourceTerm = "Moisturizing",
                SourceLanguage = "en",
                Translations = new Dictionary<string, string>
                {
                    { "zh-Hans", "保湿" },
                    { "zh-Hant", "保濕" },
                    { "ja", "保湿" },
                    { "ko", "보습" },
                    { "th", "เพิ่มความชุ่มชื้น" },
                    { "es", "Hidratante" },
                    { "fr", "Hydratant" },
                    { "de", "Feuchtigkeitsspendend" }
                },
                Notes = "Hydration claim"
            },
            new()
            {
                Id = "anti_aging",
                Category = "claims",
                SourceTerm = "Anti-Aging",
                SourceLanguage = "en",
                Translations = new Dictionary<string, string>
                {
                    { "zh-Hans", "抗衰老" },
                    { "zh-Hant", "抗衰老" },
                    { "ja", "アンチエイジング" },
                    { "ko", "안티에이징" },
                    { "th", "ต้านริ้วรอย" },
                    { "es", "Antienvejecimiento" },
                    { "fr", "Anti-âge" },
                    { "de", "Anti-Aging" }
                },
                Notes = "Anti-aging claim - note: restricted in some markets"
            }
        };
    }
}
