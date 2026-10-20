using Banking.Domain.Enums;

namespace Banking.Domain.Entities;

public class Account
{
    public string Id { get; set; } = string.Empty;
    public string CustomerId { get; set; } = string.Empty;
    public Currency Currency { get; set; }
    public decimal AvailableBalance { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
