using System.Text.Json.Serialization;
using Backend.Hubs;
using Backend.Models;
using Backend.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var signalRBuilder = builder.Services.AddSignalR().AddJsonProtocol(options =>
{
    options.PayloadSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    options.PayloadSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

var redisConnectionString = builder.Configuration.GetConnectionString("Redis");
if (!string.IsNullOrWhiteSpace(redisConnectionString))
{
    signalRBuilder.AddStackExchangeRedis(redisConnectionString);
}

builder.Services.AddSingleton<ITransactionStore, InMemoryTransactionStore>();
builder.Services.AddScoped<ITransactionService, TransactionService>();

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

var allowedOrigins = builder.Configuration["Cors:AllowedOrigins"]?
    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
    ?? [];

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy => policy
        .WithOrigins(allowedOrigins)
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseHttpsRedirection();

}

app.UseCors("Frontend");

app.MapPost("/api/transactions", async (CreateTransactionRequest request, ITransactionService service) =>
{
    var result = await service.CreateAsync(request);
    return result.IsSuccess
        ? Results.Created($"/api/transactions/{result.Transaction!.TransactionId}", result.Transaction)
        : Results.ValidationProblem(new Dictionary<string, string[]> { ["request"] = result.Errors.ToArray() });
});

app.MapGet("/api/transactions", (ITransactionStore store) => Results.Ok(store.GetAll()));

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.MapHub<TransactionHub>("/hubs/transactions");

app.Run();

public partial class Program { }
