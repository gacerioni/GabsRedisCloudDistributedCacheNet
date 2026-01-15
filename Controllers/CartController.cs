using Microsoft.AspNetCore.Mvc;
using GabsRedisCloudDistributedCacheNet.Models;
using GabsRedisCloudDistributedCacheNet.Services;

namespace GabsRedisCloudDistributedCacheNet.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;
    private readonly ILogger<CartController> _logger;

    public CartController(ICartService cartService, ILogger<CartController> logger)
    {
        _cartService = cartService;
        _logger = logger;
    }

    /// <summary>
    /// Get shopping cart for current session
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetCart([FromHeader(Name = "X-Session-Id")] string? sessionId)
    {
        sessionId ??= GetOrCreateSessionId();
        var cart = await _cartService.GetCartAsync(sessionId);

        Response.Headers.Append("X-Session-Id", sessionId);
        Response.Headers.Append("X-Cache-Key", $"cart:{sessionId}");

        return Ok(new
        {
            cart,
            session = new
            {
                sessionId,
                message = "Cart stored in distributed cache with 30min sliding expiration"
            }
        });
    }

    /// <summary>
    /// Add item to cart
    /// </summary>
    [HttpPost("items")]
    public async Task<IActionResult> AddItem(
        [FromBody] CartItem item,
        [FromHeader(Name = "X-Session-Id")] string? sessionId)
    {
        sessionId ??= GetOrCreateSessionId();
        await _cartService.AddItemAsync(sessionId, item);

        Response.Headers.Append("X-Session-Id", sessionId);

        return Ok(new
        {
            message = $"Added {item.ProductName} to cart",
            sessionId
        });
    }

    /// <summary>
    /// Remove item from cart
    /// </summary>
    [HttpDelete("items/{productId}")]
    public async Task<IActionResult> RemoveItem(
        string productId,
        [FromHeader(Name = "X-Session-Id")] string? sessionId)
    {
        sessionId ??= GetOrCreateSessionId();
        await _cartService.RemoveItemAsync(sessionId, productId);

        Response.Headers.Append("X-Session-Id", sessionId);

        return Ok(new
        {
            message = $"Removed product {productId} from cart",
            sessionId
        });
    }

    /// <summary>
    /// Clear entire cart
    /// </summary>
    [HttpDelete]
    public async Task<IActionResult> ClearCart([FromHeader(Name = "X-Session-Id")] string? sessionId)
    {
        sessionId ??= GetOrCreateSessionId();
        await _cartService.ClearCartAsync(sessionId);

        Response.Headers.Append("X-Session-Id", sessionId);

        return Ok(new
        {
            message = "Cart cleared",
            sessionId
        });
    }

    private string GetOrCreateSessionId()
    {
        // In a real app, this would come from cookies or JWT
        return Guid.NewGuid().ToString("N")[..16];
    }
}

