using DocumentFlow.Application.DTOs.Documents;
using DocumentFlow.Application.Interfaces;
using DocumentFlow.Domain.Entities;
using DocumentFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace DocumentFlow.Infrastructure.Services;

public class DocumentService : IDocumentService
{
    private readonly DocumentFlowDbContext _context;
    private readonly string _uploadPath;

    public DocumentService(DocumentFlowDbContext context, IConfiguration configuration)
    {
        _context = context;
        _uploadPath = configuration["FileUpload:Path"] ?? Path.Combine(Directory.GetCurrentDirectory(), "uploads");
        
        // Ensure upload directory exists
        if (!Directory.Exists(_uploadPath))
        {
            Directory.CreateDirectory(_uploadPath);
        }
    }

    public async Task<DocumentDto> UploadDocumentAsync(Stream fileStream, string fileName, string contentType, UploadDocumentRequest request, Guid uploadedById)
    {
        if (fileStream == null || fileStream.Length == 0)
        {
            throw new ArgumentException("File is empty");
        }

        // Generate unique filename
        var fileExtension = Path.GetExtension(fileName);
        var uniqueFileName = $"{Guid.NewGuid()}{fileExtension}";
        var filePath = Path.Combine(_uploadPath, uniqueFileName);

        // Save file to disk
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await fileStream.CopyToAsync(stream);
        }

        // Create document record
        var document = new Document
        {
            FileName = fileName,
            FileType = contentType,
            FileSize = fileStream.Length,
            UploadedById = uploadedById,
            UploadedAt = DateTime.UtcNow,
            DocumentType = request.DocumentType,
            Url = uniqueFileName, // Store relative path
            RfpId = request.RfpId
        };

        _context.Documents.Add(document);
        await _context.SaveChangesAsync();

        return MapToDto(document);
    }

    public async Task<(Stream FileStream, string FileName, string ContentType)> DownloadDocumentAsync(Guid documentId)
    {
        var document = await _context.Documents.FindAsync(documentId);
        if (document == null)
        {
            throw new FileNotFoundException("Document not found");
        }

        var filePath = Path.Combine(_uploadPath, document.Url);
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("File not found on disk");
        }

        var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
        return (fileStream, document.FileName, document.FileType);
    }

    public async Task<IEnumerable<DocumentDto>> GetDocumentsByEntityAsync(string entityType, Guid entityId)
    {
        IQueryable<Document> query = _context.Documents;

        if (entityType.Equals("rfp", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(d => d.RfpId == entityId);
        }

        var documents = await query.OrderByDescending(d => d.UploadedAt).ToListAsync();
        return documents.Select(MapToDto);
    }

    public async Task<DocumentDto?> GetDocumentByIdAsync(Guid documentId)
    {
        var document = await _context.Documents.FindAsync(documentId);
        return document != null ? MapToDto(document) : null;
    }

    public async Task<bool> DeleteDocumentAsync(Guid documentId, Guid userId)
    {
        var document = await _context.Documents.FindAsync(documentId);
        if (document == null)
        {
            return false;
        }

        // Delete file from disk
        var filePath = Path.Combine(_uploadPath, document.Url);
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }

        // Delete database record
        _context.Documents.Remove(document);
        await _context.SaveChangesAsync();

        return true;
    }

    private DocumentDto MapToDto(Document document)
    {
        return new DocumentDto
        {
            Id = document.Id,
            FileName = document.FileName,
            FileType = document.FileType,
            FileSize = document.FileSize,
            UploadedById = document.UploadedById,
            UploadedAt = document.UploadedAt,
            DocumentType = document.DocumentType,
            Url = document.Url,
            RfpId = document.RfpId,
            CreatedAt = document.CreatedAt,
            UpdatedAt = document.UpdatedAt
        };
    }
}
