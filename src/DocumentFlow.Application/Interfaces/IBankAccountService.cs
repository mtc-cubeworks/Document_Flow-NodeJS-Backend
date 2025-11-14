using DocumentFlow.Application.DTOs.BankAccounts;

namespace DocumentFlow.Application.Interfaces;

public interface IBankAccountService
{
    Task<IEnumerable<BankAccountDto>> GetAllBankAccountsAsync();
    Task<IEnumerable<BankAccountDto>> GetActiveBankAccountsAsync();
    Task<BankAccountDto?> GetBankAccountByIdAsync(Guid id);
    Task<BankAccountDto> CreateBankAccountAsync(CreateBankAccountRequest request);
    Task<BankAccountDto> UpdateBankAccountAsync(Guid id, UpdateBankAccountRequest request);
    Task<bool> DeactivateBankAccountAsync(Guid id);
}
