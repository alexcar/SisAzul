using Microsoft.AspNetCore.Http.Json;
using SisAzul.Application.Interfaces;
using SisAzul.Application.Services;
using SisAzul.Infrastructure.IoC;
using SisAzul.Infrastructure.Singletons;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.Configure<JsonOptions>(o
    => o.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// Adiciona a integração com CRM
builder.Services.AddCrmIntegration(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

LoggerSingleton.Instance.LogInfo("Aplicação iniciada");

app.Run();
