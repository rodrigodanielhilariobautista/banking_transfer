using Banking.Domain.Entities;

namespace Banking.Application.Interfaces;

public interface IAccountRepository
{
    Task<Account?> GetByIdAsync(string id, string customerId);
    Task<bool> ExistsAsync(string id, string customerId);
}
