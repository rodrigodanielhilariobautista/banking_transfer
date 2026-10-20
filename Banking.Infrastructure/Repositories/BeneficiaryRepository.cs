using System.Data;
using Banking.Application.Interfaces;
using Banking.Domain.Entities;
using Banking.Infrastructure.Data;
using Dapper;

namespace Banking.Infrastructure.Repositories;

public class BeneficiaryRepository : BaseRepository, IBeneficiaryRepository
{
    public BeneficiaryRepository(IDatabaseContext dbContext) : base(dbContext)
    {
    }
    
    public async Task<Beneficiary?> GetByIdAsync(string id, string customerId)
    {
        using var connection = await GetConnectionAsync();
        
        const string sql = @"
            SELECT id, customer_id AS CustomerId, alias, bank_code AS BankCode, 
                   account_number AS AccountNumber, currency, is_active AS IsActive,
                   created_at AS CreatedAt, updated_at AS UpdatedAt
            FROM beneficiaries 
            WHERE id = @Id AND customer_id = @CustomerId";
            
        return await connection.QueryFirstOrDefaultAsync<Beneficiary>(sql, new { Id = id, CustomerId = customerId });
    }
    
    public async Task<IEnumerable<Beneficiary>> GetByCustomerIdAsync(string customerId)
    {
        using var connection = await GetConnectionAsync();
        
        const string sql = @"
            SELECT id, customer_id AS CustomerId, alias, bank_code AS BankCode, 
                   account_number AS AccountNumber, currency, is_active AS IsActive,
                   created_at AS CreatedAt, updated_at AS UpdatedAt
            FROM beneficiaries 
            WHERE customer_id = @CustomerId
            ORDER BY created_at DESC";
            
        return await connection.QueryAsync<Beneficiary>(sql, new { CustomerId = customerId });
    }
    
    public async Task<Beneficiary> CreateAsync(Beneficiary beneficiary)
    {
        using var connection = await GetConnectionAsync();
        
        const string sql = @"
            INSERT INTO beneficiaries (id, customer_id, alias, bank_code, account_number, currency, is_active, created_at, updated_at)
            VALUES (@Id, @CustomerId, @Alias, @BankCode, @AccountNumber, @Currency, @IsActive, @CreatedAt, @UpdatedAt)
            RETURNING id";
            
        var id = await connection.ExecuteScalarAsync<string>(sql, new
        {
            beneficiary.Id,
            beneficiary.CustomerId,
            beneficiary.Alias,
            beneficiary.BankCode,
            beneficiary.AccountNumber,
            Currency = beneficiary.Currency.ToString(),
            beneficiary.IsActive,
            beneficiary.CreatedAt,
            beneficiary.UpdatedAt
        });
        
        if (string.IsNullOrEmpty(id))
        {
            throw new InvalidOperationException("No se pudo crear el beneficiario (ID nulo)");
        }
        
        beneficiary.Id = id;
        return beneficiary;
    }
    
    public async Task<bool> UpdateAsync(Beneficiary beneficiary)
    {
        using var connection = await GetConnectionAsync();
        
        const string sql = @"
            UPDATE beneficiaries 
            SET alias = @Alias, 
                bank_code = @BankCode, 
                account_number = @AccountNumber, 
                currency = @Currency,
                is_active = @IsActive,
                updated_at = @UpdatedAt
            WHERE id = @Id AND customer_id = @CustomerId";
            
        var rowsAffected = await connection.ExecuteAsync(sql, new
        {
            beneficiary.Id,
            beneficiary.CustomerId,
            beneficiary.Alias,
            beneficiary.BankCode,
            beneficiary.AccountNumber,
            Currency = beneficiary.Currency.ToString(),
            beneficiary.IsActive,
            beneficiary.UpdatedAt
        });
        
        return rowsAffected > 0;
    }
    
    public async Task<bool> SoftDeleteAsync(string id, string customerId)
    {
        using var connection = await GetConnectionAsync();
        
        const string sql = @"
            UPDATE beneficiaries 
            SET is_active = false, 
                updated_at = CURRENT_TIMESTAMP
            WHERE id = @Id AND customer_id = @CustomerId";
            
        var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id, CustomerId = customerId });
        return rowsAffected > 0;
    }
    
    public async Task<bool> ExistsAsync(string id, string customerId)
    {
        using var connection = await GetConnectionAsync();
        
        const string sql = @"
            SELECT COUNT(1) 
            FROM beneficiaries 
            WHERE id = @Id AND customer_id = @CustomerId";
            
        var count = await connection.ExecuteScalarAsync<int>(sql, new { Id = id, CustomerId = customerId });
        return count > 0;
    }
}
