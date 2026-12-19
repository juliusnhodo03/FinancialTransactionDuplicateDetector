
namespace FinancialTransactionDuplicateDetector.ConsoleApp.Services;

public sealed class DuplicateTransactionDetector
{
    public IReadOnlyList<DuplicateTransactionGroup> FindDuplicates(
        IEnumerable<Transaction> transactions)
    {
        ArgumentNullException.ThrowIfNull(transactions);

        return transactions
            .GroupBy(transaction => new
            {
                transaction.AccountNumber,
                transaction.Amount,
                TransactionDate = transaction.TransactionDate.Date
            })
            .Select(group => group.ToList())
            .Where(group => group.Count > 1)
            .Select(group => new DuplicateTransactionGroup(
                Original: group[0],
                Duplicates: group.Skip(1).ToList()))
            .ToList();
    }
}