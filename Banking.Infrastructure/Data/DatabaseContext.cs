using System.Data;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace Banking.Infrastructure.Data;

public interface IDatabaseContext
{
    IDbConnection CreateConnection();
    Task<IDbConnection> CreateConnectionAsync();
}

public class DatabaseContext : IDatabaseContext
{
    private readonly IConfiguration _configuration;
    
    public DatabaseContext(IConfiguration configuration)
    {
        _configuration = configuration;
    }
    
    private string GetConnectionString()
    {
        var connectionString = _configuration.GetConnectionString("DefaultConnection");
        
        if (!string.IsNullOrEmpty(connectionString))
        {
            return connectionString;
        }

        connectionString = _configuration["DatabaseSettings:ConnectionString"];
        if (!string.IsNullOrEmpty(connectionString))
        {
            return connectionString;
        }
        
        return "Host=localhost;Port=5432;Database=banking_demo";
    }
    
    public IDbConnection CreateConnection()
    {
        var connectionString = GetConnectionString();
        return new NpgsqlConnection(connectionString);
    }
    
    public async Task<IDbConnection> CreateConnectionAsync()
    {
        var connectionString = GetConnectionString();
        var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();
        return connection;
    }
}
