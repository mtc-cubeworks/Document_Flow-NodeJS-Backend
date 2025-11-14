using DocumentFlow.Application.DTOs.Documents;

namespace DocumentFlow.Application.Interfaces;

public interface IDocumentService
{
    Task<DocumentDto> UploadDocumentAsync(Stream fileStream, string fileName, string contentType, UploadDocumentRequest request, Guid uploadedById);
    Task<(Stream FileStream, string FileName, string ContentType)> DownloadDocumentAsync(Guid documentId);
    Task<IEnumerable<DocumentDto>> GetDocumentsByEntityAsync(string entityType, Guid entityId);
    Task<DocumentDto?> GetDocumentByIdAsync(Guid documentId);
    Task<bool> DeleteDocumentAsync(Guid documentId, Guid userId);
}
