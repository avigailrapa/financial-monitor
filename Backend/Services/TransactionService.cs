using Backend.Hubs;
using Backend.Models;
using Microsoft.AspNetCore.SignalR;

namespace Backend.Services;

public class TransactionService(ITransactionStore store, IHubContext<TransactionHub> hub) : ITransactionService
{
    public async Task<TransactionCreationResult> CreateAsync(CreateTransactionRequest request)
    {
        var errors = new List<string>();

        if (request.Amount <= 0)
        {
            errors.Add("Amount must be greater than zero.");
        }

        var currency = request.Currency?.Trim().ToUpperInvariant() ?? string.Empty;
        if (currency.Length != 3 || !currency.All(char.IsLetter))
        {
            errors.Add("Currency must be a 3-letter currency code.");
        }

        if (!Enum.TryParse<TransactionStatus>(request.Status, ignoreCase: true, out var status))
        {
            errors.Add("Status must be one of: Pending, Completed, Failed.");
        }

        if (errors.Count > 0)
        {
            return new TransactionCreationResult(null, errors);
        }

        var transaction = new Transaction(
            request.TransactionId ?? Guid.NewGuid(),
            request.Amount,
            currency,
            status,
            request.Timestamp ?? DateTimeOffset.UtcNow);

        store.Add(transaction);
        await hub.Clients.All.SendAsync("transactionReceived", transaction);

        return new TransactionCreationResult(transaction, []);
    }
}
