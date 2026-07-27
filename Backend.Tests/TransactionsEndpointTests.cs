using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Backend.Tests;

public class TransactionsEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public TransactionsEndpointTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task PostTransaction_ValidPayload_Returns201WithStoredTransaction()
    {
        var payload = new { amount = 250.75, currency = "usd", status = "Completed" };

        var response = await _client.PostAsJsonAsync("/api/transactions", payload);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.NotEqual(Guid.Empty, body.GetProperty("transactionId").GetGuid());
        Assert.Equal("USD", body.GetProperty("currency").GetString());
        Assert.Equal("Completed", body.GetProperty("status").GetString());
    }

    [Fact]
    public async Task PostTransaction_InvalidPayload_Returns400()
    {
        var payload = new { amount = -5, currency = "US", status = "Unknown" };

        var response = await _client.PostAsJsonAsync("/api/transactions", payload);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetTransactions_ReturnsPreviouslyPostedTransaction()
    {
        var payload = new { amount = 10, currency = "EUR", status = "Pending" };
        await _client.PostAsJsonAsync("/api/transactions", payload);

        var response = await _client.GetAsync("/api/transactions");
        response.EnsureSuccessStatusCode();
        var transactions = await response.Content.ReadFromJsonAsync<List<JsonElement>>();

        Assert.Contains(transactions!, t => t.GetProperty("currency").GetString() == "EUR");
    }

    [Fact]
    public async Task Health_ReturnsOk()
    {
        var response = await _client.GetAsync("/health");

        response.EnsureSuccessStatusCode();
    }
}
