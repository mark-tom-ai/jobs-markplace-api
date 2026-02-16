using FluentValidation;
using jobs_marketplace_api.Application.Abstractions;
using jobs_marketplace_api.Application.Services;
using jobs_marketplace_api.Application.Validation;
using jobs_marketplace_api.Contracts.Jobs;
using jobs_marketplace_api.Contracts.Offers;
using jobs_marketplace_api.Infrastructure.Http;
using jobs_marketplace_api.Infrastructure.Persistence.InMemory;
using jobs_marketplace_api.Middleware;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpContextAccessor();
builder.Services.AddMemoryCache(options => { options.SizeLimit = 10_000; });

builder.Services.AddSingleton<InMemoryMarketplaceStore>();
builder.Services.AddSingleton<InMemoryOperationCoordinator>();

builder.Services.AddSingleton<ICustomerRepository, InMemoryCustomerRepository>();
builder.Services.AddSingleton<IContractorRepository, InMemoryContractorRepository>();
builder.Services.AddSingleton<IJobRepository, InMemoryJobRepository>();
builder.Services.AddSingleton<IJobOfferRepository, InMemoryJobOfferRepository>();

builder.Services.AddScoped<IActorContextAccessor, HeaderActorContextAccessor>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IContractorService, ContractorService>();
builder.Services.AddScoped<IJobService, JobService>();
builder.Services.AddScoped<IJobOfferService, JobOfferService>();

builder.Services.AddScoped<IValidator<CreateJobRequest>, CreateJobRequestValidator>();
builder.Services.AddScoped<IValidator<UpdateJobRequest>, UpdateJobRequestValidator>();
builder.Services.AddScoped<IValidator<CreateJobOfferRequest>, CreateJobOfferRequestValidator>();
builder.Services.AddScoped<IValidator<UpdateJobOfferRequest>, UpdateJobOfferRequestValidator>();

var app = builder.Build();

app.UseMiddleware<ApiExceptionMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

await app.Services.SeedAsync();

app.Run();

public partial class Program;
