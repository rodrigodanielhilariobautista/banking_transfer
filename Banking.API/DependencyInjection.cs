using Banking.Application.Features.Beneficiaries;
using Banking.Application.Features.Transfers;
using Banking.Application.Interfaces;
using Banking.Infrastructure.Data;
using Banking.Infrastructure.Repositories;

namespace Banking.API;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<DatabaseSettings>(configuration.GetSection("DatabaseSettings"));
        services.AddScoped<IDatabaseContext, DatabaseContext>();
        
        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<IBeneficiaryRepository, BeneficiaryRepository>();
        services.AddScoped<ITransferRepository, TransferRepository>();
        
        services.AddScoped<IBeneficiaryService, BeneficiaryService>();
        services.AddScoped<ITransferService, TransferService>();
        
        return services;
    }
}
