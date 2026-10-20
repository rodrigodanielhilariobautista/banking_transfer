using Banking.Domain.Entities;

namespace Banking.Application.Interfaces;

public interface IBeneficiaryRepository
{
    Task<Beneficiary?> GetByIdAsync(string id, string customerId);
    Task<IEnumerable<Beneficiary>> GetByCustomerIdAsync(string customerId);
    Task<Beneficiary> CreateAsync(Beneficiary beneficiary);
    Task<bool> UpdateAsync(Beneficiary beneficiary);
    Task<bool> SoftDeleteAsync(string id, string customerId);
    Task<bool> ExistsAsync(string id, string customerId);
}
