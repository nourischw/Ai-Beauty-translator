using AiBeautyTranslator.Models;
using AiBeautyTranslator.Services;
using Microsoft.AspNetCore.Mvc;

namespace AiBeautyTranslator.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
[Produces("application/json")]
public class LanguagesController : ControllerBase
{
    private static readonly List<LanguageInfo> _supportedLanguages = new()
    {
        new LanguageInfo { Code = "zh-Hans", Name = "Chinese (Simplified)", NativeName = "简体中文", IsSupported = true, Direction = "ltr" },
        new LanguageInfo { Code = "zh-Hant", Name = "Chinese (Traditional)", NativeName = "繁體中文", IsSupported = true, Direction = "ltr" },
        new LanguageInfo { Code = "ja", Name = "Japanese", NativeName = "日本語", IsSupported = true, Direction = "ltr" },
        new LanguageInfo { Code = "ko", Name = "Korean", NativeName = "한국어", IsSupported = true, Direction = "ltr" },
        new LanguageInfo { Code = "th", Name = "Thai", NativeName = "ไทย", IsSupported = true, Direction = "ltr" },
        new LanguageInfo { Code = "es", Name = "Spanish", NativeName = "Español", IsSupported = true, Direction = "ltr" },
        new LanguageInfo { Code = "fr", Name = "French", NativeName = "Français", IsSupported = true, Direction = "ltr" },
        new LanguageInfo { Code = "de", Name = "German", NativeName = "Deutsch", IsSupported = true, Direction = "ltr" },
        new LanguageInfo { Code = "it", Name = "Italian", NativeName = "Italiano", IsSupported = true, Direction = "ltr" },
        new LanguageInfo { Code = "pt", Name = "Portuguese", NativeName = "Português", IsSupported = true, Direction = "ltr" },
        new LanguageInfo { Code = "ru", Name = "Russian", NativeName = "Русский", IsSupported = true, Direction = "ltr" },
        new LanguageInfo { Code = "ar", Name = "Arabic", NativeName = "العربية", IsSupported = true, Direction = "rtl" },
        new LanguageInfo { Code = "hi", Name = "Hindi", NativeName = "हिन्दी", IsSupported = true, Direction = "ltr" },
        new LanguageInfo { Code = "id", Name = "Indonesian", NativeName = "Indonesia", IsSupported = true, Direction = "ltr" },
        new LanguageInfo { Code = "vi", Name = "Vietnamese", NativeName = "Tiếng Việt", IsSupported = true, Direction = "ltr" },
        new LanguageInfo { Code = "nl", Name = "Dutch", NativeName = "Nederlands", IsSupported = true, Direction = "ltr" },
        new LanguageInfo { Code = "pl", Name = "Polish", NativeName = "Polski", IsSupported = true, Direction = "ltr" },
        new LanguageInfo { Code = "tr", Name = "Turkish", NativeName = "Türkçe", IsSupported = true, Direction = "ltr" },
        new LanguageInfo { Code = "sv", Name = "Swedish", NativeName = "Svenska", IsSupported = true, Direction = "ltr" },
        new LanguageInfo { Code = "da", Name = "Danish", NativeName = "Dansk", IsSupported = true, Direction = "ltr" },
        new LanguageInfo { Code = "fi", Name = "Finnish", NativeName = "Suomi", IsSupported = true, Direction = "ltr" },
        new LanguageInfo { Code = "no", Name = "Norwegian", NativeName = "Norsk", IsSupported = true, Direction = "ltr" },
        new LanguageInfo { Code = "cs", Name = "Czech", NativeName = "Čeština", IsSupported = true, Direction = "ltr" },
        new LanguageInfo { Code = "el", Name = "Greek", NativeName = "Ελληνικά", IsSupported = true, Direction = "ltr" },
        new LanguageInfo { Code = "he", Name = "Hebrew", NativeName = "עברית", IsSupported = true, Direction = "rtl" },
        new LanguageInfo { Code = "ms", Name = "Malay", NativeName = "Melayu", IsSupported = true, Direction = "ltr" },
        new LanguageInfo { Code = "ro", Name = "Romanian", NativeName = "Română", IsSupported = true, Direction = "ltr" },
        new LanguageInfo { Code = "uk", Name = "Ukrainian", NativeName = "Українська", IsSupported = true, Direction = "ltr" },
        new LanguageInfo { Code = "hu", Name = "Hungarian", NativeName = "Magyar", IsSupported = true, Direction = "ltr" },
        new LanguageInfo { Code = "sk", Name = "Slovak", NativeName = "Slovenčina", IsSupported = true, Direction = "ltr" },
        new LanguageInfo { Code = "bg", Name = "Bulgarian", NativeName = "Български", IsSupported = true, Direction = "ltr" },
    };

    /// <summary>
    /// List all supported languages.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<LanguageInfo>), StatusCodes.Status200OK)]
    public ActionResult<List<LanguageInfo>> GetSupportedLanguages()
    {
        return Ok(_supportedLanguages);
    }

    /// <summary>
    /// Get language details by code.
    /// </summary>
    [HttpGet("{code}")]
    [ProducesResponseType(typeof(LanguageInfo), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<LanguageInfo> GetLanguage(string code)
    {
        var language = _supportedLanguages.FirstOrDefault(l => l.Code.Equals(code, StringComparison.OrdinalIgnoreCase));
        if (language == null)
        {
            return NotFound();
        }
        return Ok(language);
    }
}
