namespace GabsRedisCloudDistributedCacheNet.Models;

public class CacheStats
{
    public int TotalRequests { get; set; }
    public int CacheHits { get; set; }
    public int CacheMisses { get; set; }
    public double HitRate => TotalRequests > 0 ? (double)CacheHits / TotalRequests * 100 : 0;
    public List<string> RecentOperations { get; set; } = new();
}

