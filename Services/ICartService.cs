using GabsRedisCloudDistributedCacheNet.Models;

namespace GabsRedisCloudDistributedCacheNet.Services;

public interface ICartService
{
    Task<ShoppingCart> GetCartAsync(string sessionId);
    Task AddItemAsync(string sessionId, CartItem item);
    Task RemoveItemAsync(string sessionId, string productId);
    Task ClearCartAsync(string sessionId);
}

