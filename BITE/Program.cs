using BITE.Core.Interfaces;
using BITE.Infrastructure;
using Microsoft.Data.SqlClient;
using System.Data.Common;

var builder = WebApplication.CreateBuilder(args);

//DbProviderFactories.RegisterFactory("Microsoft.Data.SqlClient", SqlClientFactory.Instance);

//var section = builder.Configuration
//    .GetSection("ConnectionStrings:RestaurantDb");

//var connectionString = section["ConnectionString"];
//var providerName = section["ProviderName"];

//builder.Services.AddScoped<IDbConnectionFactory>(_ =>
//    new DbConnectionFactory(connectionString!, providerName!));

//builder.Services.AddScoped<IRestaurantRepository, RestaurantRepository>();

//// Add services to the container.

builder.Services.AddControllers();
//// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();

var app = builder.Build();

//// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.MapOpenApi();
//}

//app.UseHttpsRedirection();

//app.UseAuthorization();

app.MapControllers();

app.Run();
