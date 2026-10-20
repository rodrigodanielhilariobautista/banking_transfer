using Banking.Application.Features.Transfers.DTOs;
using Banking.Application.Interfaces;
using Banking.Domain.Entities;
using Banking.Domain.Enums;

namespace Banking.Application.Features.Transfers;

public interface ITransferService
{
    Task<TransferResponseDto> GetByIdAsync(string id, string customerId);
    Task<IEnumerable<TransferResponseDto>> GetByCustomerIdAsync(string customerId, DateTime? fromDate, DateTime? toDate, string? status, int page, int pageSize);
    Task<TransferResponseDto> CreateAsync(CreateTransferDto dto);
}

public class TransferService : ITransferService
{
    private readonly ITransferRepository _transferRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly IBeneficiaryRepository _beneficiaryRepository;
    
    private readonly Dictionary<Currency, decimal> _dailyLimits = new()
    {
        { Currency.BOB, 20000 },
        { Currency.USD, 3000 }
    };
    
    public TransferService(
        ITransferRepository transferRepository,
        IAccountRepository accountRepository,
        IBeneficiaryRepository beneficiaryRepository)
    {
        _transferRepository = transferRepository;
        _accountRepository = accountRepository;
        _beneficiaryRepository = beneficiaryRepository;
    }
    
    public async Task<TransferResponseDto> GetByIdAsync(string id, string customerId)
    {
        var transfer = await _transferRepository.GetByIdAsync(id, customerId);
        if (transfer == null)
            throw new KeyNotFoundException($"Transferencia con ID {id} no encontrada");
            
        return MapToDto(transfer);
    }
    
    public async Task<IEnumerable<TransferResponseDto>> GetByCustomerIdAsync(
        string customerId, DateTime? fromDate, DateTime? toDate, string? status, int page, int pageSize)
    {
        var transfers = await _transferRepository.GetByCustomerIdAsync(customerId, fromDate, toDate, status, page, pageSize);
        return transfers.Select(MapToDto);
    }
    
    public async Task<TransferResponseDto> CreateAsync(CreateTransferDto dto)
    {
        var existingTransfer = await _transferRepository.GetByClientRequestIdAsync(dto.CustomerId, dto.ClientRequestId);
        if (existingTransfer != null)
        {
            return MapToDto(existingTransfer);
        }
        
        var account = await _accountRepository.GetByIdAsync(dto.FromAccountId, dto.CustomerId);
        if (account == null)
            throw new ArgumentException($"La cuenta {dto.FromAccountId} no existe o no pertenece al cliente");
            
        if (account.Currency != dto.Currency)
            throw new ArgumentException($"La moneda de la transferencia ({dto.Currency}) no coincide con la moneda de la cuenta ({account.Currency})");
            
        var beneficiary = await _beneficiaryRepository.GetByIdAsync(dto.BeneficiaryId, dto.CustomerId);
        if (beneficiary == null)
            throw new ArgumentException($"El beneficiario {dto.BeneficiaryId} no existe o no pertenece al cliente");
            
        if (!beneficiary.IsActive)
            throw new ArgumentException($"El beneficiario {dto.BeneficiaryId} está inactivo");
            
        if (beneficiary.Currency != dto.Currency)
            throw new ArgumentException($"La moneda del beneficiario ({beneficiary.Currency}) no coincide con la moneda de la transferencia ({dto.Currency})");
        
        if (dto.Amount <= 0)
            throw new ArgumentException("El monto debe ser mayor a cero");
            
        var serverLocalDate = DateTime.Now.Date;
        var dailyTotal = await _transferRepository.GetDailyTotalByAccountAsync(
        dto.FromAccountId, 
        dto.Currency, 
        serverLocalDate);
    
        var dailyLimit = _dailyLimits[dto.Currency];
        
        if (dailyTotal + dto.Amount > dailyLimit)
        {
            throw new InvalidOperationException(
                $"Límite diario excedido para {dto.Currency}. " +
                $"Límite: {dailyLimit}, Ya transferido hoy: {dailyTotal}, " +
                $"Intento: {dto.Amount}, Disponible: {dailyLimit - dailyTotal}");
        }
        
        if (!string.IsNullOrEmpty(dto.Description) && dto.Description.Length > 140)
            throw new ArgumentException("La descripción no puede exceder 140 caracteres");
        
        var transfer = new Transfer
        {
            Id = Guid.NewGuid().ToString(),
            CustomerId = dto.CustomerId,
            FromAccountId = dto.FromAccountId,
            BeneficiaryId = dto.BeneficiaryId,
            Amount = dto.Amount,
            Currency = dto.Currency,
            Description = dto.Description,
            Status = TransferStatus.Completed,
            ClientRequestId = dto.ClientRequestId,
            CreatedAt = DateTime.UtcNow
        };
        
        var created = await _transferRepository.CreateAsync(transfer);
        return MapToDto(created);
    }
    
    private static TransferResponseDto MapToDto(Transfer transfer)
    {
        return new TransferResponseDto
        {
            Id = transfer.Id,
            CustomerId = transfer.CustomerId,
            FromAccountId = transfer.FromAccountId,
            BeneficiaryId = transfer.BeneficiaryId,
            Amount = transfer.Amount,
            Currency = transfer.Currency,
            Description = transfer.Description,
            Status = transfer.Status,
            ClientRequestId = transfer.ClientRequestId,
            CreatedAt = transfer.CreatedAt
        };
    }
}
