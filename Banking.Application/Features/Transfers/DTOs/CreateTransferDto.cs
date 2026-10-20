using Banking.Domain.Enums;

namespace Banking.Application.Features.Transfers.DTOs;

public class CreateTransferDto
{
    public required string CustomerId { get; set; }
    public required string ClientRequestId { get; set; }
    public required string FromAccountId { get; set; }
    public required string BeneficiaryId { get; set; }
    public decimal Amount { get; set; }
    public required Currency Currency { get; set; }
    public string? Description { get; set; }
}
