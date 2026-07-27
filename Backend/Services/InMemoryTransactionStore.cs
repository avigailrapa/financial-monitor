using Backend.Models;

namespace Backend.Services;
public class InMemoryTransactionStore(int capacity = 1000) : ITransactionStore
{
    private readonly List<Transaction> _transactions = [];
    private readonly ReaderWriterLockSlim _lock = new(LockRecursionPolicy.NoRecursion);
    private readonly int _capacity = capacity > 0
        ? capacity
        : throw new ArgumentOutOfRangeException(nameof(capacity), capacity, "Capacity must be positive.");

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
            return [.. _transactions];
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
