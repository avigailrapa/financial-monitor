using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Backend.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.DependencyInjection;

namespace Backend.Tests;

public class TransactionHubBroadcastTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public TransactionHubBroadcastTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private async Task<HubConnection> ConnectAsync(HttpClient client)
    {
        var connection = new HubConnectionBuilder()
            .WithUrl(new Uri(client.BaseAddress!, "/hubs/transactions"), options =>
            {
                options.HttpMessageHandlerFactory = _ => _factory.Server.CreateHandler();
            })
            .AddJsonProtocol(options =>
            {
                options.PayloadSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                options.PayloadSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            })
            .Build();
        await connection.StartAsync();
        return connection;
    }

    [Fact]
    public async Task PostTransaction_BroadcastsToConnectedHubClient()
    {
        var client = _factory.CreateClient();
        var connection = await ConnectAsync(client);
        var tcs = new TaskCompletionSource<Transaction>(TaskCreationOptions.RunContinuationsAsynchronously);
        connection.On<Transaction>("transactionReceived", t => tcs.TrySetResult(t));

        try
        {
            var payload = new { amount = 42m, currency = "gbp", status = "Failed" };
            var response = await client.PostAsJsonAsync("/api/transactions", payload);
            response.EnsureSuccessStatusCode();

            var received = await tcs.Task.WaitAsync(TimeSpan.FromSeconds(5));

            Assert.Equal("GBP", received.Currency);
            Assert.Equal(TransactionStatus.Failed, received.Status);
        }
        finally
        {
            await connection.DisposeAsync();
        }
    }

    [Fact]
    public async Task PostTransaction_BroadcastsToMultipleConcurrentClients()
    {
        var client = _factory.CreateClient();
        var connectionA = await ConnectAsync(client);
        var connectionB = await ConnectAsync(client);

        var tcsA = new TaskCompletionSource<Transaction>(TaskCreationOptions.RunContinuationsAsynchronously);
        var tcsB = new TaskCompletionSource<Transaction>(TaskCreationOptions.RunContinuationsAsynchronously);
        connectionA.On<Transaction>("transactionReceived", t => tcsA.TrySetResult(t));
        connectionB.On<Transaction>("transactionReceived", t => tcsB.TrySetResult(t));

        try
        {
            var payload = new { amount = 5m, currency = "usd", status = "Pending" };
            var response = await client.PostAsJsonAsync("/api/transactions", payload);
            response.EnsureSuccessStatusCode();

            var receivedA = await tcsA.Task.WaitAsync(TimeSpan.FromSeconds(5));
            var receivedB = await tcsB.Task.WaitAsync(TimeSpan.FromSeconds(5));

            Assert.Equal(receivedA.TransactionId, receivedB.TransactionId);
        }
        finally
        {
            await connectionA.DisposeAsync();
            await connectionB.DisposeAsync();
        }
    }
}
