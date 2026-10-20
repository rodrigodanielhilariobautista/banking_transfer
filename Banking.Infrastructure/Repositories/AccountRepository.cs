using System.Data;
using Banking.Application.Interfaces;
using Banking.Domain.Entities;
using Banking.Infrastructure.Data;
using Dapper;

namespace Banking.Infrastructure.Repositories;

public class AccountRepository : BaseRepository, IAccountRepository
{
    public AccountRepository(IDatabaseContext dbContext) : base(dbContext)
    {
    }
    
    public async Task<Account?> GetByIdAsync(string id, string customerId)
    {
        using var connection = await GetConnectionAsync();
        
        const string sql = @"
            SELECT id, customer_id AS CustomerId, currency, available_balance AS AvailableBalance, 
                   created_at AS CreatedAt, updated_at AS UpdatedAt
            FROM accounts 
            WHERE id = @Id AND customer_id = @CustomerId";
            
        return await connection.QueryFirstOrDefaultAsync<Account>(sql, new { Id = id, CustomerId = customerId });
    }
    
    public async Task<bool> ExistsAsync(string id, string customerId)
    {
        using var connection = await GetConnectionAsync();
        
        const string sql = @"
            SELECT COUNT(1) 
            FROM accounts 
            WHERE id = @Id AND customer_id = @CustomerId";
            
        var count = await connection.ExecuteScalarAsync<int>(sql, new { Id = id, CustomerId = customerId });
        return count > 0;
    }
}
