using Banking.Application.Features.Beneficiaries.DTOs;
using Banking.Application.Interfaces;
using Banking.Domain.Entities;
using Banking.Domain.Enums;

namespace Banking.Application.Features.Beneficiaries;

public interface IBeneficiaryService
{
    Task<BeneficiaryResponseDto> GetByIdAsync(string id, string customerId);
    Task<IEnumerable<BeneficiaryResponseDto>> GetByCustomerIdAsync(string customerId);
    Task<BeneficiaryResponseDto> CreateAsync(CreateBeneficiaryDto dto);
    Task<BeneficiaryResponseDto> UpdateAsync(string id, string customerId, UpdateBeneficiaryDto dto);
    Task<bool> DeleteAsync(string id, string customerId);
}

public class BeneficiaryService : IBeneficiaryService
{
    private readonly IBeneficiaryRepository _beneficiaryRepository;
    
    public BeneficiaryService(IBeneficiaryRepository beneficiaryRepository)
    {
        _beneficiaryRepository = beneficiaryRepository;
    }
    
    public async Task<BeneficiaryResponseDto> GetByIdAsync(string id, string customerId)
    {
        var beneficiary = await _beneficiaryRepository.GetByIdAsync(id, customerId);
        if (beneficiary == null)
            throw new KeyNotFoundException($"Beneficiario con ID {id} no encontrado");
            
        return MapToDto(beneficiary);
    }
    
    public async Task<IEnumerable<BeneficiaryResponseDto>> GetByCustomerIdAsync(string customerId)
    {
        var beneficiaries = await _beneficiaryRepository.GetByCustomerIdAsync(customerId);
        return beneficiaries.Select(MapToDto);
    }
    
    public async Task<BeneficiaryResponseDto> CreateAsync(CreateBeneficiaryDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Alias) || dto.Alias.Length > 30)
            throw new ArgumentException("El alias es requerido y debe tener máximo 30 caracteres");
            
        if (string.IsNullOrWhiteSpace(dto.BankCode) || dto.BankCode.Length > 10)
            throw new ArgumentException("El código de banco es requerido y debe tener máximo 10 caracteres");
            
        if (string.IsNullOrWhiteSpace(dto.AccountNumber) || dto.AccountNumber.Length > 20)
            throw new ArgumentException("El número de cuenta es requerido y debe tener máximo 20 caracteres");
        
        var beneficiary = new Beneficiary
        {
            Id = Guid.NewGuid().ToString(),
            CustomerId = dto.CustomerId,
            Alias = dto.Alias,
            BankCode = dto.BankCode,
            AccountNumber = dto.AccountNumber,
            Currency = dto.Currency,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        
        var created = await _beneficiaryRepository.CreateAsync(beneficiary);
        return MapToDto(created);
    }
    
    public async Task<BeneficiaryResponseDto> UpdateAsync(string id, string customerId, UpdateBeneficiaryDto dto)
    {
        var existing = await _beneficiaryRepository.GetByIdAsync(id, customerId);
        if (existing == null)
            throw new KeyNotFoundException($"Beneficiario con ID {id} no encontrado");
            
        if (existing.UpdatedAt != dto.UpdatedAt)
            throw new InvalidOperationException("El beneficiario fue modificado por otro usuario");
        
        existing.Alias = dto.Alias;
        existing.BankCode = dto.BankCode;
        existing.AccountNumber = dto.AccountNumber;
        existing.Currency = dto.Currency;
        existing.UpdatedAt = DateTime.UtcNow;
        
        var updated = await _beneficiaryRepository.UpdateAsync(existing);
        if (!updated)
            throw new InvalidOperationException("No se pudo actualizar el beneficiario");
            
        return MapToDto(existing);
    }
    
    public async Task<bool> DeleteAsync(string id, string customerId)
    {
        var existing = await _beneficiaryRepository.GetByIdAsync(id, customerId);
        if (existing == null)
            throw new KeyNotFoundException($"Beneficiario con ID {id} no encontrado");
            
        return await _beneficiaryRepository.SoftDeleteAsync(id, customerId);
    }
    
    private static BeneficiaryResponseDto MapToDto(Beneficiary beneficiary)
    {
        return new BeneficiaryResponseDto
        {
            Id = beneficiary.Id,
            CustomerId = beneficiary.CustomerId,
            Alias = beneficiary.Alias,
            BankCode = beneficiary.BankCode,
            AccountNumber = beneficiary.AccountNumber,
            Currency = beneficiary.Currency,
            IsActive = beneficiary.IsActive,
            CreatedAt = beneficiary.CreatedAt,
            UpdatedAt = beneficiary.UpdatedAt
        };
    }
}
