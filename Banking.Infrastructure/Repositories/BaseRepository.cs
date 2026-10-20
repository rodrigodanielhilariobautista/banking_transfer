using System.Data;
using Banking.Infrastructure.Data;

namespace Banking.Infrastructure.Repositories;

public abstract class BaseRepository
{
    protected readonly IDatabaseContext _dbContext;
    
    protected BaseRepository(IDatabaseContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    protected async Task<IDbConnection> GetConnectionAsync()
    {
        return await _dbContext.CreateConnectionAsync();
    }
}
