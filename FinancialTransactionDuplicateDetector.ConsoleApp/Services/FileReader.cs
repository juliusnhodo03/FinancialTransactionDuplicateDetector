using System.Text.Json;

namespace FinancialTransactionDuplicateDetector.ConsoleApp.Services;

public sealed class FileReader
{
    private readonly string _filePath;

    private static readonly JsonSerializerOptions JsonSerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public FileReader(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        if(!File.Exists(filePath))        
            throw new FileNotFoundException($"The file '{filePath}' does not exist.", filePath);        

        _filePath = filePath;
    }

    public async Task<IReadOnlyList<Transaction>> ReadTransactionsAsync(
        CancellationToken cancellationToken = default)
    {
        await using var stream = File.OpenRead(_filePath);

        var transactions = await JsonSerializer.DeserializeAsync<IReadOnlyList<Transaction>>(
            stream,
            JsonSerializerOptions,
            cancellationToken);

        return transactions ?? [];
    }
}