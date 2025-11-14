using DocumentFlow.Domain.Common;

namespace DocumentFlow.Domain.Entities;

public class BankAccount : BaseEntity
{
    public string AccountNumber { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public string BankName { get; set; } = string.Empty;
    public string Branch { get; set; } = string.Empty;
    public bool IsActive { get; set; }

    // Navigation properties
    public ICollection<Check> Checks { get; set; } = new List<Check>();
}
