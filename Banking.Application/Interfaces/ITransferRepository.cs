using Banking.Domain.Entities;
using Banking.Domain.Enums;

namespace Banking.Application.Interfaces;

public interface ITransferRepository
{
    Task<Transfer?> GetByIdAsync(string id, string customerId);
    Task<Transfer?> GetByClientRequestIdAsync(string customerId, string clientRequestId);
    Task<IEnumerable<Transfer>> GetByCustomerIdAsync(string customerId, DateTime? fromDate, DateTime? toDate, string? status, int page, int pageSize);
    Task<Transfer> CreateAsync(Transfer transfer);
    Task<decimal> GetDailyTotalByAccountAsync(string fromAccountId, Currency currency, DateTime date);
    Task<int> CountByCustomerIdAsync(string customerId, DateTime? fromDate, DateTime? toDate, string? status);
}
