using FinancialTransactionDuplicateDetector.ConsoleApp.Services;
using System.Text.Json;

var cancellationTokenSource = new CancellationTokenSource();

Console.CancelKeyPress += (_, eventArgs) =>
{
    eventArgs.Cancel = true;
    cancellationTokenSource.Cancel();
};

try
{
    var filePath = Path.Combine(
        AppDomain.CurrentDomain.BaseDirectory,
        "Files",
        "transactions.json");

    var fileReader = new FileReader(filePath);
    var detector = new DuplicateTransactionDetector();
    var printer = new TransactionPrinter();

    var transactions = await fileReader.ReadTransactionsAsync(
        cancellationTokenSource.Token);

    var duplicates = detector.FindDuplicates(transactions);

    printer.PrintDuplicateTransactions(duplicates);
}
catch (OperationCanceledException)
{
    Console.WriteLine("\nOperation cancelled.");
}
catch (FileNotFoundException ex)
{
    Console.Error.WriteLine($"Transaction file not found: {ex.Message}");
}
catch (JsonException ex)
{
    Console.Error.WriteLine($"Invalid transaction JSON: {ex.Message}");
}
catch (IOException ex)
{
    Console.Error.WriteLine($"File access error: {ex.Message}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Unexpected error: {ex.Message}");
}