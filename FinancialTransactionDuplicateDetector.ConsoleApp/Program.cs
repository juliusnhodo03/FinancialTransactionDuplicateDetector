
using FinancialTransactionDuplicateDetector.ConsoleApp.Services;

var transactions = await FileReader.ReadTransactionsAsync();
var duplicates = FindDuplicates(transactions);
PrintDuplicateTransactions(duplicates);


static IReadOnlyList<DuplicateTransactionGroup> FindDuplicates(IEnumerable<Transaction> transactions)
{
    var duplicates = transactions
        .GroupBy(grp => new { grp.AccountNumber, grp.Amount, grp.TransactionDate.Date })
        .Where(grp => grp.Count() > 1)
        .Select(grp => new DuplicateTransactionGroup(
            grp.First(),
            grp.Skip(1).ToList()
        ))
        .ToList();

    return duplicates;
}


static void PrintDuplicateTransactions(
    IEnumerable<DuplicateTransactionGroup> duplicates)
{
    Console.WriteLine("\nDUPLICATE FINANCIAL TRANSACTIONS");
    Console.WriteLine(new string('=', 85));

    foreach (var group in duplicates)
    {
        Console.WriteLine("\nORIGINAL TRANSACTION");
        Console.WriteLine(new string('-', 85));

        Console.WriteLine(            
            $"{"Transaction ID",-25}" +
            $"{"Account Number",-20}" +
            $"{"Amount",-20}" +
            $"{"Transaction Date",-25}");

        Console.WriteLine(new string('-', 85));

        PrintTransaction(group.Original);

        Console.WriteLine("\nDUPLICATE TRANSACTIONS");
        Console.WriteLine(new string('-', 22));

        foreach (var duplicate in group.Duplicates)
        {
            PrintTransaction(duplicate);
        }
    }

    Console.WriteLine("\n" + new string('=', 85));
}

static void PrintTransaction(Transaction transaction)
{
    Console.WriteLine(
        $"{transaction.TransactionId,-25}" +
        $"{transaction.AccountNumber,-20}" +
        $"{transaction.Amount,-20:C}" +
        $"{transaction.TransactionDate,-25:yyyy-MM-dd HH:mm:ss}");
}
