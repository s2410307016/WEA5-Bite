using BITE.Application.Interfaces;
using BITE.Application.Services;
using BITE.Core.Interfaces;
using BITE.Infrastructure;
using BITE.Infrastructure.Dal.Ado;
using BITE.Infrastructure.Dal.Common;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data.Common;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IConnectionFactory>(_ =>
    DefaultConnectionFactory.FromConfiguration(
        builder.Configuration,
        "BiteDb",
        "ProviderName"
    )
);

builder.Services.AddScoped<IApiKeyService, ApiKeyService>();
builder.Services.AddScoped<IRestaurantDaoAsync, AdoRestaurantDao>();
builder.Services.AddScoped<IRestaurantLogic, RestaurantLogic>();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
