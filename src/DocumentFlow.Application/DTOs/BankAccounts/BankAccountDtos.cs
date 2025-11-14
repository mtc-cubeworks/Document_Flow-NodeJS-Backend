namespace DocumentFlow.Application.DTOs.BankAccounts;

public class BankAccountDto
{
    public Guid Id { get; set; }
    public string AccountNumber { get; set; } = string.Empty;
    public string BankName { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public string Branch { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class CreateBankAccountRequest
{
    public string AccountNumber { get; set; } = string.Empty;
    public string BankName { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public string? Branch { get; set; }
}

public class UpdateBankAccountRequest
{
    public string? AccountNumber { get; set; }
    public string? BankName { get; set; }
    public string? AccountName { get; set; }
    public string? Branch { get; set; }
    public bool? IsActive { get; set; }
}
