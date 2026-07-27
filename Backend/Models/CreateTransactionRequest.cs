namespace Backend.Models;

public record CreateTransactionRequest(
    Guid? TransactionId,
    decimal Amount,
    string Currency,
    string Status,
    DateTimeOffset? Timestamp);
