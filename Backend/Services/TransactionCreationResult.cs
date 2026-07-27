using Backend.Models;

namespace Backend.Services;

public record TransactionCreationResult(Transaction? Transaction, IReadOnlyList<string> Errors)
{
    public bool IsSuccess => Transaction is not null && Errors.Count == 0;
}
