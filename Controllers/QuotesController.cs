using Microsoft.AspNetCore.Mvc;
using GabsRedisCloudDistributedCacheNet.Services;

namespace GabsRedisCloudDistributedCacheNet.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QuotesController : ControllerBase
{
    private readonly IQuoteService _quoteService;
    private readonly ILogger<QuotesController> _logger;

    public QuotesController(IQuoteService quoteService, ILogger<QuotesController> logger)
    {
        _quoteService = quoteService;
        _logger = logger;
    }

    /// <summary>
    /// Get quote for a symbol (USD, EUR, BTC, PETR4, VALE3)
    /// </summary>
    [HttpGet("{symbol}")]
    public async Task<IActionResult> GetQuote(string symbol)
    {
        try
        {
            var (quote, fromCache, latencyMs) = await _quoteService.GetQuoteAsync(symbol);

            Response.Headers.Append("X-Cache-Status", fromCache ? "HIT" : "MISS");
            Response.Headers.Append("X-Response-Time", $"{latencyMs}ms");
            Response.Headers.Append("X-Cache-Key", $"quote:{symbol.ToUpper()}");

            return Ok(new
            {
                quote,
                cache = new
                {
                    status = fromCache ? "HIT" : "MISS",
                    latencyMs,
                    message = fromCache 
                        ? $"Retrieved from cache in {latencyMs}ms ⚡" 
                        : $"Fetched from external API in {latencyMs}ms (cached for 60s)"
                }
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Get list of supported symbols
    /// </summary>
    [HttpGet]
    public IActionResult GetSupportedSymbols()
    {
        return Ok(new
        {
            symbols = new[]
            {
                new { symbol = "USD", name = "US Dollar", type = "Currency" },
                new { symbol = "EUR", name = "Euro", type = "Currency" },
                new { symbol = "BTC", name = "Bitcoin", type = "Cryptocurrency" },
                new { symbol = "PETR4", name = "Petrobras PN", type = "Stock" },
                new { symbol = "VALE3", name = "Vale ON", type = "Stock" }
            },
            cacheTtl = "60 seconds",
            usage = "GET /api/quotes/{symbol}"
        });
    }
}

