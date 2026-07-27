using Backend.Models;

namespace Backend.Services;

public interface ITransactionService
{
    Task<TransactionCreationResult> CreateAsync(CreateTransactionRequest request);
}
