using Backend.Models;
using Backend.Services;

namespace Backend.Tests;

public class InMemoryTransactionStoreTests
{
    private static Transaction CreateTransaction(TransactionStatus status = TransactionStatus.Completed) =>
        new(Guid.NewGuid(), 100m, "USD", status, DateTimeOffset.UtcNow);

    [Fact]
    public void Add_ThenTryGet_ReturnsSameTransaction()
    {
        var store = new InMemoryTransactionStore();
        var transaction = CreateTransaction();

        store.Add(transaction);

        Assert.True(store.TryGet(transaction.TransactionId, out var retrieved));
        Assert.Equal(transaction, retrieved);
    }

    [Fact]
    public void TryGet_UnknownId_ReturnsFalse()
    {
        var store = new InMemoryTransactionStore();

        var found = store.TryGet(Guid.NewGuid(), out var retrieved);

        Assert.False(found);
        Assert.Null(retrieved);
    }

    [Fact]
    public void GetAll_ReturnsNewestFirst()
    {
        var store = new InMemoryTransactionStore();
        var first = CreateTransaction();
        var second = CreateTransaction();

        store.Add(first);
        store.Add(second);

        Assert.Equal(new[] { second, first }, store.GetAll());
    }

    [Fact]
    public void Add_BeyondCapacity_EvictsOldest()
    {
        var store = new InMemoryTransactionStore(capacity: 3);
        var transactions = Enumerable.Range(0, 5).Select(_ => CreateTransaction()).ToArray();

        foreach (var t in transactions)
        {
            store.Add(t);
        }

        var all = store.GetAll();
        Assert.Equal(3, all.Count);
        Assert.Equal(new[] { transactions[4], transactions[3], transactions[2] }, all);
    }

    [Fact]
    public void GetAll_ReturnsSnapshot_UnaffectedByLaterWrites()
    {
        var store = new InMemoryTransactionStore();
        store.Add(CreateTransaction());

        var snapshot = store.GetAll();
        store.Add(CreateTransaction());

        Assert.Single(snapshot);
    }

    [Fact]
    public async Task Add_ConcurrentWrites_AllTransactionsStoredWithoutLossOrCorruption()
    {
        var store = new InMemoryTransactionStore(capacity: 1000);
        var transactions = Enumerable.Range(0, 500).Select(_ => CreateTransaction()).ToArray();

        await Task.WhenAll(transactions.Select(t => Task.Run(() => store.Add(t))));

        var all = store.GetAll();
        Assert.Equal(500, all.Count);
        Assert.Equal(500, all.Select(t => t.TransactionId).Distinct().Count());
    }

    [Fact]
    public async Task ConcurrentReadsAndWrites_DoNotThrowOrCorruptState()
    {
        var store = new InMemoryTransactionStore(capacity: 200);
        var writes = Enumerable.Range(0, 300)
            .Select(_ => Task.Run(() => store.Add(CreateTransaction())));
        var reads = Enumerable.Range(0, 300)
            .Select(_ => Task.Run(() => store.GetAll()));

        await Task.WhenAll(writes.Concat(reads));

        Assert.Equal(200, store.GetAll().Count);
    }
}
