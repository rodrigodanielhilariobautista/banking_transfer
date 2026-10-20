using System.Data;
using Banking.Application.Interfaces;
using Banking.Domain.Entities;
using Banking.Domain.Enums;
using Banking.Infrastructure.Data;
using Dapper;

namespace Banking.Infrastructure.Repositories;

public class TransferRepository : BaseRepository, ITransferRepository
{
    public TransferRepository(IDatabaseContext dbContext) : base(dbContext)
    {
    }
    
    public async Task<Transfer?> GetByIdAsync(string id, string customerId)
    {
        using var connection = await GetConnectionAsync();
        
        const string sql = @"
            SELECT id, customer_id AS CustomerId, from_account_id AS FromAccountId, 
                   beneficiary_id AS BeneficiaryId, amount, currency, description,
                   status, client_request_id AS ClientRequestId, created_at AS CreatedAt
            FROM transfers 
            WHERE id = @Id AND customer_id = @CustomerId";
            
        return await connection.QueryFirstOrDefaultAsync<Transfer>(sql, new { Id = id, CustomerId = customerId });
    }
    
    public async Task<Transfer?> GetByClientRequestIdAsync(string customerId, string clientRequestId)
    {
        using var connection = await GetConnectionAsync();
        
        const string sql = @"
            SELECT id, customer_id AS CustomerId, from_account_id AS FromAccountId, 
                   beneficiary_id AS BeneficiaryId, amount, currency, description,
                   status, client_request_id AS ClientRequestId, created_at AS CreatedAt
            FROM transfers 
            WHERE customer_id = @CustomerId AND client_request_id = @ClientRequestId";
            
        return await connection.QueryFirstOrDefaultAsync<Transfer>(sql, new { CustomerId = customerId, ClientRequestId = clientRequestId });
    }
    
    public async Task<IEnumerable<Transfer>> GetByCustomerIdAsync(string customerId, DateTime? fromDate, DateTime? toDate, string? status, int page, int pageSize)
    {
        using var connection = await GetConnectionAsync();
        
        var sql = @"
            SELECT id, customer_id AS CustomerId, from_account_id AS FromAccountId, 
                   beneficiary_id AS BeneficiaryId, amount, currency, description,
                   status, client_request_id AS ClientRequestId, created_at AS CreatedAt
            FROM transfers 
            WHERE customer_id = @CustomerId";
        
        var parameters = new DynamicParameters();
        parameters.Add("CustomerId", customerId);
        
        if (fromDate.HasValue)
        {
            sql += " AND created_at >= @FromDate";
            parameters.Add("FromDate", fromDate.Value);
        }
        
        if (toDate.HasValue)
        {
            sql += " AND created_at <= @ToDate";
            parameters.Add("ToDate", toDate.Value.AddDays(1).AddTicks(-1));
        }
        
        if (!string.IsNullOrEmpty(status))
        {
            sql += " AND status = @Status";
            parameters.Add("Status", status);
        }
        
        sql += " ORDER BY created_at DESC OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";
        parameters.Add("Offset", (page - 1) * pageSize);
        parameters.Add("PageSize", pageSize);
        
        return await connection.QueryAsync<Transfer>(sql, parameters);
    }
    
    public async Task<Transfer> CreateAsync(Transfer transfer)
    {
        using var connection = await GetConnectionAsync();
        
        const string sql = @"
            INSERT INTO transfers (id, customer_id, from_account_id, beneficiary_id, amount, 
                                  currency, description, status, client_request_id, created_at)
            VALUES (@Id, @CustomerId, @FromAccountId, @BeneficiaryId, @Amount, @Currency, 
                   @Description, @Status, @ClientRequestId, @CreatedAt)
            RETURNING id";
            
        var parameters = new
        {
            transfer.Id,
            transfer.CustomerId,
            transfer.FromAccountId,
            transfer.BeneficiaryId,
            transfer.Amount,
            Currency = transfer.Currency.ToString(),
            transfer.Description,
            Status = transfer.Status.ToString(),
            transfer.ClientRequestId,
            transfer.CreatedAt
        };
        
        var id = await connection.ExecuteScalarAsync<string>(sql, parameters);
        
        if (string.IsNullOrEmpty(id))
        {
            throw new InvalidOperationException("No se pudo crear la transferencia (ID nulo)");
        }
        
        transfer.Id = id;
        return transfer;
    }
    
    public async Task<decimal> GetDailyTotalByAccountAsync(string accountId, Currency currency, DateTime date)
    {
        using var connection = await GetConnectionAsync();

        const string sql = @"
            SELECT COALESCE(SUM(amount), 0)
            FROM transfers 
            WHERE from_account_id = @AccountId
            AND currency = @Currency
            AND status = 'Completed'
            AND created_at >= @StartDate 
            AND created_at < @EndDate";
        
        var parameters = new 
        { 
            AccountId = accountId,
            Currency = currency.ToString(),
            StartDate = date.Date,
            EndDate = date.Date.AddDays(1)
        };
        
        return await connection.ExecuteScalarAsync<decimal>(sql, parameters);
    }
    
    public async Task<int> CountByCustomerIdAsync(string customerId, DateTime? fromDate, DateTime? toDate, string? status)
    {
        using var connection = await GetConnectionAsync();
        
        var sql = "SELECT COUNT(*) FROM transfers WHERE customer_id = @CustomerId";
        var parameters = new DynamicParameters();
        parameters.Add("CustomerId", customerId);
        
        if (fromDate.HasValue)
        {
            sql += " AND created_at >= @FromDate";
            parameters.Add("FromDate", fromDate.Value);
        }
        
        if (toDate.HasValue)
        {
            sql += " AND created_at <= @ToDate";
            parameters.Add("ToDate", toDate.Value);
        }
        
        if (!string.IsNullOrEmpty(status))
        {
            sql += " AND status = @Status";
            parameters.Add("Status", status);
        }
        
        return await connection.ExecuteScalarAsync<int>(sql, parameters);
    }
}
