using Backend.Models;

namespace Backend.Services;

public class InMemoryTransactionStore(int capacity = 1000) : ITransactionStore
{
    private readonly List<Transaction> _transactions = [];
    private readonly object _gate = new();
    private readonly int _capacity = capacity > 0
        ? capacity
        : throw new ArgumentOutOfRangeException(nameof(capacity), capacity, "Capacity must be positive.");

    public void Add(Transaction transaction)
    {
        lock (_gate)
        {
            _transactions.Insert(0, transaction);
            if (_transactions.Count > _capacity)
            {
                _transactions.RemoveAt(_transactions.Count - 1);
            }
        }
    }

    public IReadOnlyList<Transaction> GetAll()
    {
        lock (_gate)
        {
            return [.. _transactions];
        }
    }

    public bool TryGet(Guid transactionId, out Transaction? transaction)
    {
        lock (_gate)
        {
            transaction = _transactions.FirstOrDefault(t => t.TransactionId == transactionId);
            return transaction is not null;
        }
    }
}
