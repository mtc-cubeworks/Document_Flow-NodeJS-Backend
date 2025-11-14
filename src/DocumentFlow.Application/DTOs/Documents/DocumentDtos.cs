using DocumentFlow.Domain.Enums;

namespace DocumentFlow.Application.DTOs.Documents;

public class DocumentDto
{
    public Guid Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FileType { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public Guid UploadedById { get; set; }
    public DateTime UploadedAt { get; set; }
    public DocumentType DocumentType { get; set; }
    public string Url { get; set; } = string.Empty;
    public Guid? RfpId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class UploadDocumentRequest
{
    public DocumentType DocumentType { get; set; }
    public Guid? RfpId { get; set; }
}
