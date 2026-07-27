using Backend.Hubs;
using Backend.Models;
using Backend.Services;
using Microsoft.AspNetCore.SignalR;
using Moq;

namespace Backend.Tests;

public class TransactionServiceTests
{
    private readonly Mock<ITransactionStore> _store = new();
    private readonly Mock<IHubContext<TransactionHub>> _hubContext = new();
    private readonly Mock<IHubClients> _clients = new();
    private readonly Mock<IClientProxy> _clientProxy = new();
    private readonly TransactionService _sut;

    public TransactionServiceTests()
    {
        _clients.Setup(c => c.All).Returns(_clientProxy.Object);
        _hubContext.Setup(h => h.Clients).Returns(_clients.Object);
        _sut = new TransactionService(_store.Object, _hubContext.Object);
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_StoresAndBroadcasts()
    {
        var request = new CreateTransactionRequest(null, 100m, "usd", "Completed", null);

        var result = await _sut.CreateAsync(request);

        Assert.True(result.IsSuccess);
        Assert.Equal("USD", result.Transaction!.Currency);
        _store.Verify(s => s.Add(It.Is<Transaction>(t =>
            t.Currency == "USD" && t.Status == TransactionStatus.Completed)), Times.Once);
        _clientProxy.Verify(c => c.SendCoreAsync("transactionReceived", It.IsAny<object?[]>(), default), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_MissingIdAndTimestamp_GeneratesThem()
    {
        var request = new CreateTransactionRequest(null, 50m, "EUR", "Pending", null);

        var result = await _sut.CreateAsync(request);

        Assert.True(result.IsSuccess);
        Assert.NotEqual(Guid.Empty, result.Transaction!.TransactionId);
        Assert.True(DateTimeOffset.UtcNow - result.Transaction.Timestamp < TimeSpan.FromSeconds(5));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public async Task CreateAsync_InvalidAmount_ReturnsErrorWithoutStoringOrBroadcasting(decimal amount)
    {
        var request = new CreateTransactionRequest(null, amount, "USD", "Completed", null);

        var result = await _sut.CreateAsync(request);

        Assert.False(result.IsSuccess);
        Assert.NotEmpty(result.Errors);
        _store.Verify(s => s.Add(It.IsAny<Transaction>()), Times.Never);
        _clientProxy.Verify(c => c.SendCoreAsync(It.IsAny<string>(), It.IsAny<object?[]>(), default), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_InvalidStatus_ReturnsError()
    {
        var request = new CreateTransactionRequest(null, 10m, "USD", "NotAStatus", null);

        var result = await _sut.CreateAsync(request);

        Assert.False(result.IsSuccess);
        Assert.Contains(result.Errors, e => e.Contains("Status"));
    }

    [Fact]
    public async Task CreateAsync_InvalidCurrency_ReturnsError()
    {
        var request = new CreateTransactionRequest(null, 10m, "US", "Completed", null);

        var result = await _sut.CreateAsync(request);

        Assert.False(result.IsSuccess);
        Assert.Contains(result.Errors, e => e.Contains("Currency"));
    }
}
