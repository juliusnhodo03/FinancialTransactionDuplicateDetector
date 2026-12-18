
using FinancialTransactionDuplicateDetector.ConsoleApp.Services;

var transactions = await FileReader.ReadTransactionsAsync();
var duplicates = GetDuplicateTransactions(transactions);
PrintDuplicateTransactions(duplicates);


static IEnumerable<Transaction> GetDuplicateTransactions(IEnumerable<Transaction> transactions)
{
    var duplicates = transactions
        .GroupBy(grp => new { grp.AccountNumber, grp.Amount, grp.TransactionDate.Date })
        .SelectMany(grp => grp.Count() > 1 ? grp : Enumerable.Empty<Transaction>())
        .OrderBy(grp => grp.TransactionDate);

    return duplicates;
}


static void PrintDuplicateTransactions(IEnumerable<Transaction> duplicates)
{
    Console.WriteLine("Duplicate Transactions:");
    foreach (var transaction in duplicates)
    {
        Console.WriteLine($"TransactionId: {transaction.TransactionId}, AccountNumber: {transaction.AccountNumber}, Amount: {transaction.Amount}, TransactionDate: {transaction.TransactionDate}");
    }
}