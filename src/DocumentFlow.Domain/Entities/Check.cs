using DocumentFlow.Domain.Common;
using DocumentFlow.Domain.Enums;

namespace DocumentFlow.Domain.Entities;

public class Check : BaseEntity
{
    public string CheckNumber { get; set; } = string.Empty;
    public Guid CheckVoucherId { get; set; }
    public string Payee { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime IssueDate { get; set; }
    public Guid BankAccountId { get; set; }
    public CheckStatus Status { get; set; }
    public DateTime? ClearedDate { get; set; }
    public Guid? DisbursedById { get; set; }
    public string? ReceivedBy { get; set; }
    public DateTime? ReceivedDate { get; set; }

    // Navigation properties
    public CheckVoucher CheckVoucher { get; set; } = null!;
    public BankAccount BankAccount { get; set; } = null!;
    public User? DisbursedBy { get; set; }
}
