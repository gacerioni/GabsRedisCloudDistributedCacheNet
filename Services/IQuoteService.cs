using GabsRedisCloudDistributedCacheNet.Models;

namespace GabsRedisCloudDistributedCacheNet.Services;

public interface IQuoteService
{
    Task<(Quote quote, bool fromCache, long latencyMs)> GetQuoteAsync(string symbol);
}

