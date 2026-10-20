using Banking.Domain.Enums;

namespace Banking.Application.Features.Beneficiaries.DTOs;

public class UpdateBeneficiaryDto
{
    public required string Alias { get; set; }
    public required string BankCode { get; set; }
    public required string AccountNumber { get; set; }
    public required Currency Currency { get; set; }
    public DateTime UpdatedAt { get; set; }
}
