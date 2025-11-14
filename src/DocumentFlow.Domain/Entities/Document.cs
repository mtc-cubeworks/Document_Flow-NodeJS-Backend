using DocumentFlow.Domain.Common;
using DocumentFlow.Domain.Enums;

namespace DocumentFlow.Domain.Entities;

public class Document : BaseEntity
{
    public string FileName { get; set; } = string.Empty;
    public string FileType { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public Guid UploadedById { get; set; }
    public DateTime UploadedAt { get; set; }
    public DocumentType DocumentType { get; set; }
    public string Url { get; set; } = string.Empty;
    public Guid? RfpId { get; set; }

    // Navigation properties
    public User UploadedBy { get; set; } = null!;
    public RequisitionForPayment? Rfp { get; set; }
}
