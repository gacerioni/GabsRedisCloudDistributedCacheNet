using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using GabsRedisCloudDistributedCacheNet.Models;

namespace GabsRedisCloudDistributedCacheNet.Services;

public class CartService : ICartService
{
    private readonly IDistributedCache _cache;
    private readonly ILogger<CartService> _logger;

    public CartService(IDistributedCache cache, ILogger<CartService> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    public async Task<ShoppingCart> GetCartAsync(string sessionId)
    {
        var cacheKey = $"cart:{sessionId}";
        var cachedData = await _cache.GetStringAsync(cacheKey);

        if (cachedData != null)
        {
            _logger.LogInformation("[SESSION] Retrieved cart for session {SessionId} from cache", sessionId);
            return JsonSerializer.Deserialize<ShoppingCart>(cachedData)!;
        }

        _logger.LogInformation("[SESSION] Creating new cart for session {SessionId}", sessionId);
        var newCart = new ShoppingCart
        {
            SessionId = sessionId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await SaveCartAsync(newCart);
        return newCart;
    }

    public async Task AddItemAsync(string sessionId, CartItem item)
    {
        var cart = await GetCartAsync(sessionId);
        
        var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == item.ProductId);
        if (existingItem != null)
        {
            existingItem.Quantity += item.Quantity;
            _logger.LogInformation("[SESSION] Updated quantity for {ProductId} in session {SessionId}", 
                item.ProductId, sessionId);
        }
        else
        {
            cart.Items.Add(item);
            _logger.LogInformation("[SESSION] Added {ProductId} to cart in session {SessionId}", 
                item.ProductId, sessionId);
        }

        cart.UpdatedAt = DateTime.UtcNow;
        await SaveCartAsync(cart);
    }

    public async Task RemoveItemAsync(string sessionId, string productId)
    {
        var cart = await GetCartAsync(sessionId);
        cart.Items.RemoveAll(i => i.ProductId == productId);
        cart.UpdatedAt = DateTime.UtcNow;
        
        _logger.LogInformation("[SESSION] Removed {ProductId} from cart in session {SessionId}", 
            productId, sessionId);
        
        await SaveCartAsync(cart);
    }

    public async Task ClearCartAsync(string sessionId)
    {
        var cacheKey = $"cart:{sessionId}";
        await _cache.RemoveAsync(cacheKey);
        
        _logger.LogInformation("[SESSION] Cleared cart for session {SessionId}", sessionId);
    }

    private async Task SaveCartAsync(ShoppingCart cart)
    {
        var cacheKey = $"cart:{cart.SessionId}";
        var options = new DistributedCacheEntryOptions
        {
            // Cart expires after 30 minutes of inactivity
            SlidingExpiration = TimeSpan.FromMinutes(30)
        };

        var serialized = JsonSerializer.Serialize(cart);
        await _cache.SetStringAsync(cacheKey, serialized, options);
    }
}

