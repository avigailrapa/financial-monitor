using Backend.Models;

namespace Backend.Services;

public interface ITransactionStore
{
    void Add(Transaction transaction);

    IReadOnlyList<Transaction> GetAll();

    bool TryGet(Guid transactionId, out Transaction? transaction);
}
