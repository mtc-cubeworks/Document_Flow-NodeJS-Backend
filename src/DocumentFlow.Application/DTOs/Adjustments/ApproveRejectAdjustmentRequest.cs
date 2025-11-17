namespace DocumentFlow.Application.DTOs.Adjustments;

public class ApproveAdjustmentRequest
{
    public string? Comments { get; set; }
}

public class RejectAdjustmentRequest
{
    public string RejectionReason { get; set; } = string.Empty;
}
