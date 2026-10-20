using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Banking Transfer API", Version = "v1" });
    c.UseAllOfToExtendReferenceSchemas();
});

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(LogLevel.Debug);

builder.Services.AddScoped<Banking.Infrastructure.Data.IDatabaseContext, Banking.Infrastructure.Data.DatabaseContext>();
builder.Services.AddScoped<Banking.Application.Interfaces.IAccountRepository, Banking.Infrastructure.Repositories.AccountRepository>();
builder.Services.AddScoped<Banking.Application.Interfaces.IBeneficiaryRepository, Banking.Infrastructure.Repositories.BeneficiaryRepository>();
builder.Services.AddScoped<Banking.Application.Interfaces.ITransferRepository, Banking.Infrastructure.Repositories.TransferRepository>();
builder.Services.AddScoped<Banking.Application.Features.Beneficiaries.IBeneficiaryService, Banking.Application.Features.Beneficiaries.BeneficiaryService>();
builder.Services.AddScoped<Banking.Application.Features.Transfers.ITransferService, Banking.Application.Features.Transfers.TransferService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
