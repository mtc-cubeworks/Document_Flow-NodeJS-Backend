using DocumentFlow.Application.DTOs.BankAccounts;
using DocumentFlow.Application.Interfaces;
using DocumentFlow.Domain.Entities;
using DocumentFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocumentFlow.Infrastructure.Services;

public class BankAccountService : IBankAccountService
{
    private readonly DocumentFlowDbContext _context;

    public BankAccountService(DocumentFlowDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<BankAccountDto>> GetAllBankAccountsAsync()
    {
        var accounts = await _context.BankAccounts
            .OrderBy(a => a.BankName)
            .ToListAsync();

        return accounts.Select(MapToDto);
    }

    public async Task<IEnumerable<BankAccountDto>> GetActiveBankAccountsAsync()
    {
        var accounts = await _context.BankAccounts
            .Where(a => a.IsActive)
            .OrderBy(a => a.BankName)
            .ToListAsync();

        return accounts.Select(MapToDto);
    }

    public async Task<BankAccountDto?> GetBankAccountByIdAsync(Guid id)
    {
        var account = await _context.BankAccounts.FindAsync(id);
        return account != null ? MapToDto(account) : null;
    }

    public async Task<BankAccountDto> CreateBankAccountAsync(CreateBankAccountRequest request)
    {
        var account = new BankAccount
        {
            AccountNumber = request.AccountNumber,
            BankName = request.BankName,
            AccountName = request.AccountName,
            Branch = request.Branch ?? string.Empty,
            IsActive = true
        };

        _context.BankAccounts.Add(account);
        await _context.SaveChangesAsync();

        return MapToDto(account);
    }

    public async Task<BankAccountDto> UpdateBankAccountAsync(Guid id, UpdateBankAccountRequest request)
    {
        var account = await _context.BankAccounts.FindAsync(id);
        if (account == null)
        {
            throw new KeyNotFoundException("Bank account not found");
        }

        if (!string.IsNullOrEmpty(request.AccountNumber))
            account.AccountNumber = request.AccountNumber;
        
        if (!string.IsNullOrEmpty(request.BankName))
            account.BankName = request.BankName;
        
        if (!string.IsNullOrEmpty(request.AccountName))
            account.AccountName = request.AccountName;
        
        if (request.Branch != null)
            account.Branch = request.Branch;
        
        if (request.IsActive.HasValue)
            account.IsActive = request.IsActive.Value;

        await _context.SaveChangesAsync();

        return MapToDto(account);
    }

    public async Task<bool> DeactivateBankAccountAsync(Guid id)
    {
        var account = await _context.BankAccounts.FindAsync(id);
        if (account == null)
        {
            return false;
        }

        account.IsActive = false;
        await _context.SaveChangesAsync();

        return true;
    }

    private BankAccountDto MapToDto(BankAccount account)
    {
        return new BankAccountDto
        {
            Id = account.Id,
            AccountNumber = account.AccountNumber,
            BankName = account.BankName,
            AccountName = account.AccountName,
            Branch = account.Branch,
            IsActive = account.IsActive,
            CreatedAt = account.CreatedAt,
            UpdatedAt = account.UpdatedAt
        };
    }
}
