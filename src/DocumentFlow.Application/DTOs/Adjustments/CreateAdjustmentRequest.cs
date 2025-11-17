namespace DocumentFlow.Application.DTOs.Adjustments;

public class CreateAdjustmentRequest
{
    public string PurposeOfAdjustment { get; set; } = string.Empty;
    public string DetailsOfAdjustment { get; set; } = string.Empty;
    public decimal AmountAdjusted { get; set; }
    public Guid BusinessManagerId { get; set; }
}
