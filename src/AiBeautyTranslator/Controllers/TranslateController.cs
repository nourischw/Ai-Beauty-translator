using AiBeautyTranslator.Models;
using AiBeautyTranslator.Services;
using Microsoft.AspNetCore.Mvc;

namespace AiBeautyTranslator.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
[Produces("application/json")]
public class TranslateController : ControllerBase
{
    private readonly ITranslationService _translationService;
    private readonly ITerminologyService _terminologyService;
    private readonly ILogger<TranslateController> _logger;

    public TranslateController(
        ITranslationService translationService,
        ITerminologyService terminologyService,
        ILogger<TranslateController> logger)
    {
        _translationService = translationService;
        _terminologyService = terminologyService;
        _logger = logger;
    }

    /// <summary>
    /// Translate text to one or more target languages.
    /// </summary>
    [HttpPost("text")]
    [ProducesResponseType(typeof(TranslationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TranslationResponse>> TranslateText(
        [FromBody] TranslationRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(request.Text))
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid request",
                Detail = "Text is required"
            });
        }

        if (request.TargetLanguages == null || request.TargetLanguages.Count == 0)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid request",
                Detail = "At least one target language is required"
            });
        }

        var result = await _translationService.TranslateAsync(request, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Batch translate multiple texts.
    /// </summary>
    [HttpPost("batch")]
    [ProducesResponseType(typeof(BatchTranslationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<BatchTranslationResponse>> TranslateBatch(
        [FromBody] BatchTranslationRequest request,
        CancellationToken cancellationToken)
    {
        if (request.Requests == null || request.Requests.Count == 0)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid request",
                Detail = "At least one translation request is required"
            });
        }

        var result = await _translationService.TranslateBatchAsync(request, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Translate product data including name, description, and ingredients.
    /// </summary>
    [HttpPost("product")]
    [ProducesResponseType(typeof(ProductTranslationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ProductTranslationResponse>> TranslateProduct(
        [FromBody] ProductTranslationRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(request.Name))
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid request",
                Detail = "Product name is required"
            });
        }

        if (request.TargetLanguages == null || request.TargetLanguages.Count == 0)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid request",
                Detail = "At least one target language is required"
            });
        }

        var result = await _translationService.TranslateProductAsync(request, cancellationToken);
        return Ok(result);
    }
}
