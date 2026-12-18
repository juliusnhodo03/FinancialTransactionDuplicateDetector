public record DuplicateTransactionGroup(
    Transaction Original,
    IReadOnlyList<Transaction> Duplicates);