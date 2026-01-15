namespace GabsRedisCloudDistributedCacheNet.Models;

public class Quote
{
    public string Symbol { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal Change { get; set; }
    public decimal ChangePercent { get; set; }
    public DateTime Timestamp { get; set; }
    public string Source { get; set; } = "External API";
}

