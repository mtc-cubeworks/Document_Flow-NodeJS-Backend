using DocumentFlow.Application.DTOs.Auth;

namespace DocumentFlow.Application.DTOs.Adjustments;

public class AdjustmentRequestDto
{
    public Guid Id { get; set; }
    public string RfaNumber { get; set; } = string.Empty;
    public Guid RequestedById { get; set; }
    public DateTime DateRequested { get; set; }
    public string PurposeOfAdjustment { get; set; } = string.Empty;
    public string DetailsOfAdjustment { get; set; } = string.Empty;
    public decimal AmountAdjusted { get; set; }
    public Guid BusinessManagerId { get; set; }
    public Guid? ApprovedById { get; set; }
    public DateTime? ApprovedDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? RejectionReason { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    // Navigation
    public UserDto? RequestedBy { get; set; }
    public UserDto? BusinessManager { get; set; }
    public UserDto? ApprovedBy { get; set; }
}
