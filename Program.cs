using GabsRedisCloudDistributedCacheNet.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "Redis Cloud Cache Demo API",
        Version = "v1",
        Description = "Demo showing IDistributedCache with Redis Cloud - Quote API & Session Storage"
    });
});

// Configure Distributed Cache
// Priority: Environment variable > appsettings.json > In-Memory fallback
var redisUrl = Environment.GetEnvironmentVariable("REDIS_URL");
var redisConnection = Environment.GetEnvironmentVariable("REDIS_CONNECTION_STRING")
                      ?? builder.Configuration.GetConnectionString("Redis");

// Convert REDIS_URL format (redis://user:pass@host:port) to StackExchange.Redis format
if (!string.IsNullOrEmpty(redisUrl))
{
    var uri = new Uri(redisUrl);
    var password = uri.UserInfo.Split(':').Length > 1 ? uri.UserInfo.Split(':')[1] : uri.UserInfo;
    redisConnection = $"{uri.Host}:{uri.Port},password={password},ssl=False,abortConnect=False";
    Console.WriteLine($"🔄 Converted REDIS_URL to connection string");
}

if (!string.IsNullOrEmpty(redisConnection))
{
    builder.Services.AddStackExchangeRedisCache(options =>
    {
        options.Configuration = redisConnection;
        options.InstanceName = "GabsRedisNet:";
    });
    Console.WriteLine("✅ Using Redis Cloud for distributed cache");
    Console.WriteLine($"📍 Redis: {redisConnection.Split(',')[0]}");
}
else
{
    builder.Services.AddDistributedMemoryCache();
    Console.WriteLine("⚠️  Using in-memory cache (Redis connection string not found)");
}

// Register application services
builder.Services.AddScoped<IQuoteService, QuoteService>();
builder.Services.AddScoped<ICartService, CartService>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Redis Cloud Cache Demo API v1");
        c.RoutePrefix = string.Empty; // Swagger at root
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Health check endpoint
app.MapGet("/health", () => new
{
    status = "healthy",
    timestamp = DateTime.UtcNow,
    cache = !string.IsNullOrEmpty(redisConnection) ? "Redis Cloud" : "In-Memory"
})
.WithName("HealthCheck")
.WithOpenApi();

Console.WriteLine("🚀 Redis Cloud Cache Demo API is running!");
Console.WriteLine("📖 Open in browser: http://localhost:5000");
Console.WriteLine("📖 Swagger UI is at the root (/)");
Console.WriteLine("");
Console.WriteLine("📋 Available endpoints:");
Console.WriteLine("  GET  /api/quotes/{symbol}  - Get quote (USD, EUR, BTC, PETR4, VALE3)");
Console.WriteLine("  GET  /api/cart             - Get shopping cart");
Console.WriteLine("  POST /api/cart/items       - Add item to cart");
Console.WriteLine("");

app.Run();
