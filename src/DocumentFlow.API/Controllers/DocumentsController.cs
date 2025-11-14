using DocumentFlow.Application.DTOs.Documents;
using DocumentFlow.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DocumentFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DocumentsController : ControllerBase
{
    private readonly IDocumentService _documentService;

    public DocumentsController(IDocumentService documentService)
    {
        _documentService = documentService;
    }

    [HttpPost("upload")]
    public async Task<ActionResult<DocumentDto>> UploadDocument([FromForm] IFormFile file, [FromForm] UploadDocumentRequest request)
    {
        try
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? throw new UnauthorizedAccessException());
            
            using var stream = file.OpenReadStream();
            var document = await _documentService.UploadDocumentAsync(stream, file.FileName, file.ContentType, request, userId);
            
            return Ok(document);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> DownloadDocument(Guid id)
    {
        try
        {
            var (fileStream, fileName, contentType) = await _documentService.DownloadDocumentAsync(id);
            return File(fileStream, contentType, fileName);
        }
        catch (FileNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("{entityType}/{entityId}")]
    public async Task<ActionResult<IEnumerable<DocumentDto>>> GetDocumentsByEntity(string entityType, Guid entityId)
    {
        var documents = await _documentService.GetDocumentsByEntityAsync(entityType, entityId);
        return Ok(documents);
    }

    [HttpGet("details/{id}")]
    public async Task<ActionResult<DocumentDto>> GetDocumentById(Guid id)
    {
        var document = await _documentService.GetDocumentByIdAsync(id);
        if (document == null)
        {
            return NotFound(new { message = "Document not found" });
        }
        return Ok(document);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteDocument(Guid id)
    {
        try
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? throw new UnauthorizedAccessException());
            var deleted = await _documentService.DeleteDocumentAsync(id, userId);
            
            if (!deleted)
            {
                return NotFound(new { message = "Document not found" });
            }
            
            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
