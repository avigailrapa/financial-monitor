using Backend.Models;

namespace Backend.Services;
public class InMemoryTransactionStore : ITransactionStore
{
    private readonly List<Transaction> _transactions = new();
    private readonly ReaderWriterLockSlim _lock = new(LockRecursionPolicy.NoRecursion);
    private readonly int _capacity;

    public InMemoryTransactionStore(int capacity = 1000)
    {
        if (capacity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), capacity, "Capacity must be positive.");
        }

        _capacity = capacity;
    }

    public void Add(Transaction transaction)
    {
        _lock.EnterWriteLock();
        try
        {
            _transactions.Insert(0, transaction);
            if (_transactions.Count > _capacity)
            {
                _transactions.RemoveAt(_transactions.Count - 1);
            }
        }
        finally
        {
            _lock.ExitWriteLock();
        }
    }

    public IReadOnlyList<Transaction> GetAll()
    {
        _lock.EnterReadLock();
        try
        {
            return _transactions.ToArray();
        }
        finally
        {
            _lock.ExitReadLock();
        }
    }

    public bool TryGet(Guid transactionId, out Transaction? transaction)
    {
        _lock.EnterReadLock();
        try
        {
            transaction = _transactions.FirstOrDefault(t => t.TransactionId == transactionId);
            return transaction is not null;
        }
        finally
        {
            _lock.ExitReadLock();
        }
    }
}
