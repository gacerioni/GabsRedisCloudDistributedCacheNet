using System.Diagnostics;
using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using GabsRedisCloudDistributedCacheNet.Models;

namespace GabsRedisCloudDistributedCacheNet.Services;

public class QuoteService : IQuoteService
{
    private readonly IDistributedCache _cache;
    private readonly ILogger<QuoteService> _logger;
    private static readonly Dictionary<string, (decimal basePrice, string name)> MockData = new()
    {
        { "USD", (5.25m, "US Dollar") },
        { "EUR", (5.65m, "Euro") },
        { "BTC", (95000m, "Bitcoin") },
        { "PETR4", (28.45m, "Petrobras PN") },
        { "VALE3", (65.80m, "Vale ON") }
    };

    public QuoteService(IDistributedCache cache, ILogger<QuoteService> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    public async Task<(Quote quote, bool fromCache, long latencyMs)> GetQuoteAsync(string symbol)
    {
        var stopwatch = Stopwatch.StartNew();
        var cacheKey = $"quote:{symbol.ToUpper()}";
        
        // Try to get from cache
        var cachedData = await _cache.GetStringAsync(cacheKey);
        
        if (cachedData != null)
        {
            stopwatch.Stop();
            var quote = JsonSerializer.Deserialize<Quote>(cachedData)!;
            _logger.LogInformation("[CACHE HIT] Retrieved {Symbol} from cache ({Latency}ms)", 
                symbol, stopwatch.ElapsedMilliseconds);
            return (quote, true, stopwatch.ElapsedMilliseconds);
        }

        // Cache MISS - fetch from "external API" (simulated)
        _logger.LogInformation("[CACHE MISS] Fetching {Symbol} from external API...", symbol);
        
        // Simulate slow external API call
        await Task.Delay(2000);
        
        var newQuote = GenerateMockQuote(symbol);
        
        // Store in cache with 60 second TTL
        var options = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(60)
        };
        
        var serialized = JsonSerializer.Serialize(newQuote);
        await _cache.SetStringAsync(cacheKey, serialized, options);
        
        stopwatch.Stop();
        _logger.LogInformation("[CACHE MISS] Stored {Symbol} in cache (Total: {Latency}ms)", 
            symbol, stopwatch.ElapsedMilliseconds);
        
        return (newQuote, false, stopwatch.ElapsedMilliseconds);
    }

    private Quote GenerateMockQuote(string symbol)
    {
        var upperSymbol = symbol.ToUpper();
        
        if (!MockData.TryGetValue(upperSymbol, out var data))
        {
            throw new ArgumentException($"Symbol {symbol} not supported. Try: USD, EUR, BTC, PETR4, VALE3");
        }

        var random = new Random();
        var changePercent = (decimal)(random.NextDouble() * 4 - 2); // -2% to +2%
        var change = data.basePrice * (changePercent / 100);
        var currentPrice = data.basePrice + change;

        return new Quote
        {
            Symbol = upperSymbol,
            Price = Math.Round(currentPrice, 2),
            Change = Math.Round(change, 2),
            ChangePercent = Math.Round(changePercent, 2),
            Timestamp = DateTime.UtcNow,
            Source = "External API (Simulated)"
        };
    }
}

