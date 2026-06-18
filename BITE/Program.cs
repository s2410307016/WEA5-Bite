using BITE.Api.BackgroundServices;
using BITE.Api.Dtos;
using BITE.Api.Filters;
using BITE.Application.Interfaces;
using BITE.Application.Services;
using BITE.Core.Interfaces;
using BITE.Infrastructure;
using BITE.Infrastructure.Dal.Ado;
using BITE.Infrastructure.Dal.Common;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data.Common;
using System.Security.Cryptography;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IConnectionFactory>(_ =>
    DefaultConnectionFactory.FromConfiguration(
        builder.Configuration,
        "BiteDb",
        "ProviderName"
    )
);

builder.Services.AddScoped<IApiKeyService,      ApiKeyService>();
builder.Services.AddScoped<RequireRestaurantApiKeyFilter>();

// TODO
//builder.Services.AddScoped<IOrderStatusTokenService, OrderStatusTokenService>();

builder.Services.AddScoped<IAddressDaoAsync,            AdoAddressDao>();
builder.Services.AddScoped<ICategoryDaoAsync,           AdoCategoryDao>();
builder.Services.AddScoped<IRestaurantDaoAsync,         AdoRestaurantDao>();
builder.Services.AddScoped<IOpeningTimeDaoAsync,        AdoOpeningTimeDao>();
builder.Services.AddScoped<IDeliveryTermsDaoAsync,      AdoDeliveryTermsDao>();
builder.Services.AddScoped<IIngredientDaoAsync,         AdoIngredientDao>();
builder.Services.AddScoped<IOrderItemDaoAsync,          AdoOrderItemDao>();
builder.Services.AddScoped<IMenuItemDaoAsync,           AdoMenuItemDao>();
builder.Services.AddScoped<IOrderDaoAsync,              AdoOrderDao>();
builder.Services.AddScoped<IMenuDaoAsync,               AdoMenuDao>();
builder.Services.AddScoped<IWebhookDeliveryDaoAsync,    AdoWebhookDeliveryDao>();

builder.Services.AddScoped<IRestaurantLogic,    RestaurantLogic>();
builder.Services.AddScoped<IOpeningTimesLogic,  OpeningTimesLogic>();
builder.Services.AddScoped<IDeliveryTermsLogic, DeliveryTermsLogic>();
builder.Services.AddScoped<IIngredientLogic,    IngredientLogic>();
builder.Services.AddScoped<IOrderLogic,         OrderLogic>();
builder.Services.AddScoped<IMenuLogic,          MenuLogic>();
builder.Services.AddScoped<ICategoryLogic,      CategoryLogic>();
builder.Services.AddScoped<IMenuItemsLogic,     MenuItemsLogic>();

builder.Services.AddHttpClient();

builder.Services.AddScoped<WebhookDeliveryProcessor>();

builder.Services.AddHostedService<WebhookDeliveryBackgroundService>();

// Add services to the container.

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter());
    });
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
