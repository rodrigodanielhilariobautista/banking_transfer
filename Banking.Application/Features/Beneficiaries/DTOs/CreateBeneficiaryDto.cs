using Banking.Domain.Enums;

namespace Banking.Application.Features.Beneficiaries.DTOs;

public class CreateBeneficiaryDto
{
    public required string CustomerId { get; set; }
    public required string Alias { get; set; }
    public required string BankCode { get; set; }
    public required string AccountNumber { get; set; }
    public required Currency Currency { get; set; }
}
