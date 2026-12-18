using System.Text.Json;

namespace FinancialTransactionDuplicateDetector.ConsoleApp.Services;

public sealed class FileReader
{
    private static readonly string _filePath = Path.Combine(
        AppDomain.CurrentDomain.BaseDirectory,
        "Files", 
        "transactions.json");

    private static readonly JsonSerializerOptions _jsonSerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static async Task<IEnumerable<Transaction>> ReadTransactionsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await using var stream = File.OpenRead(_filePath);

            var transactions = await JsonSerializer.DeserializeAsync<IEnumerable<Transaction>>(
                stream,
                _jsonSerializerOptions,
                cancellationToken);

            return transactions ?? Array.Empty<Transaction>()!;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            return Array.Empty<Transaction>()!;
        }
    }
}
