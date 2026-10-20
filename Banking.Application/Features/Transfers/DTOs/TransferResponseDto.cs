using Banking.Domain.Enums;

namespace Banking.Application.Features.Transfers.DTOs;

public class TransferResponseDto
{
    public string Id { get; set; } = string.Empty;
    public string CustomerId { get; set; } = string.Empty;
    public string FromAccountId { get; set; } = string.Empty;
    public string BeneficiaryId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public Currency Currency { get; set; }
    public string? Description { get; set; }
    public TransferStatus Status { get; set; }
    public string ClientRequestId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
