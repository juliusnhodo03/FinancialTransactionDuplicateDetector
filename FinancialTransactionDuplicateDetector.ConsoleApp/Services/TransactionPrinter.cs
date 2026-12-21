
namespace FinancialTransactionDuplicateDetector.ConsoleApp.Services;

public sealed class TransactionPrinter
{
    private const int TableWidth = 90;

    public void PrintDuplicateTransactions(IEnumerable<DuplicateTransactionGroup> duplicateGroups)
    {
        ArgumentNullException.ThrowIfNull(duplicateGroups);

        var groups = duplicateGroups.ToList();

        Console.ForegroundColor = ConsoleColor.DarkGreen;
        Console.WriteLine("\nDUPLICATE FINANCIAL TRANSACTIONS");
        Console.WriteLine(new string('=', TableWidth));

        if (groups.Count == 0)
        {
            Console.WriteLine("No duplicate transactions were found.");
            Console.WriteLine(new string('=', TableWidth));
            return;
        }

        foreach (var group in groups)
        {
            Console.WriteLine("\nORIGINAL TRANSACTION");
            PrintHeader();
            PrintTransaction(group.Original);

            Console.WriteLine("\nDUPLICATE TRANSACTIONS");
            PrintHeader();

            foreach (var duplicate in group.Duplicates)
            {
                PrintTransaction(duplicate);
            }
        }

        Console.WriteLine("\n" + new string('=', TableWidth));
        Console.WriteLine($"Total duplicate groups found: {groups.Count}");
        Console.WriteLine(
            $"Total duplicate transactions found: {groups.Sum(group => group.Duplicates.Count)}");
        Console.ResetColor();
    }

    private static void PrintHeader()
    {
        Console.WriteLine(new string('-', TableWidth));

        Console.WriteLine(
            $"{"Transaction ID",-25}" +
            $"{"Account Number",-20}" +
            $"{"Amount",-20}" +
            $"{"Transaction Date",-25}");

        Console.WriteLine(new string('-', TableWidth));
    }

    private static void PrintTransaction(Transaction transaction)
    {
        Console.WriteLine(
            $"{transaction.TransactionId,-25}" +
            $"{transaction.AccountNumber,-20}" +
            $"{transaction.Amount,-20:C}" +
            $"{transaction.TransactionDate,-25:yyyy-MM-dd HH:mm:ss}");
    }
}