using AiBeautyTranslator.Models;
using AiBeautyTranslator.Services;
using Microsoft.AspNetCore.Mvc;

namespace AiBeautyTranslator.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
[Produces("application/json")]
public class TerminologyController : ControllerBase
{
    private readonly ITerminologyService _terminologyService;
    private readonly ILogger<TerminologyController> _logger;

    public TerminologyController(
        ITerminologyService terminologyService,
        ILogger<TerminologyController> logger)
    {
        _terminologyService = terminologyService;
        _logger = logger;
    }

    /// <summary>
    /// List all terminology entries.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<TerminologyEntry>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<TerminologyEntry>>> GetTerminology(
        CancellationToken cancellationToken)
    {
        var entries = await _terminologyService.GetAllEntriesAsync(cancellationToken);
        return Ok(entries);
    }

    /// <summary>
    /// Get a specific terminology entry by ID.
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(TerminologyEntry), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TerminologyEntry>> GetTerminologyEntry(
        string id,
        CancellationToken cancellationToken)
    {
        var entry = await _terminologyService.GetEntryAsync(id, cancellationToken);
        if (entry == null)
        {
            return NotFound();
        }
        return Ok(entry);
    }

    /// <summary>
    /// Add a new terminology entry.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(TerminologyEntry), StatusCodes.Status201Created)]
    public async Task<ActionResult<TerminologyEntry>> AddTerminology(
        [FromBody] TerminologyEntry entry,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(entry.SourceTerm))
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid entry",
                Detail = "SourceTerm is required"
            });
        }

        var created = await _terminologyService.AddEntryAsync(entry, cancellationToken);
        return CreatedAtAction(nameof(GetTerminologyEntry), new { id = created.Id }, created);
    }

    /// <summary>
    /// Delete a terminology entry.
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteTerminology(
        string id,
        CancellationToken cancellationToken)
    {
        var deleted = await _terminologyService.DeleteEntryAsync(id, cancellationToken);
        if (!deleted)
        {
            return NotFound();
        }
        return NoContent();
    }
}
