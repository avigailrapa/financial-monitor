namespace Backend.Models;

public record CreateTransactionRequest(
    Guid? TransactionId,
    decimal Amount,
    string Currency,
    TransactionStatus Status,
    DateTimeOffset? Timestamp);
