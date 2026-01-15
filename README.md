# 🚀 Gabs Redis Cloud Distributed Cache .NET

Demo simples mostrando como usar `IDistributedCache` com Redis Cloud em .NET 8.

## 💡 Casos de Uso

### 1️⃣ **API de Cotações** - Cache Simples de API Externa
- Simula chamada lenta para API externa (~2 segundos)
- Cache com TTL de 60 segundos
- Mostra diferença de performance: MISS vs HIT

### 2️⃣ **Session Storage (Carrinho de Compras)** - Cache Distribuído
- Carrinho de compras persistido em cache
- Sliding expiration de 30 minutos
- Demonstra serialização de objetos complexos

---

## 🏗️ Arquitetura

```
Controllers/
├── QuotesController.cs   - API de cotações (USD, EUR, BTC, PETR4, VALE3)
└── CartController.cs     - Carrinho de compras (session storage)

Services/
├── QuoteService.cs       - Lógica de cache de cotações
└── CartService.cs        - Lógica de cache de carrinho

Models/
├── Quote.cs              - Modelo de cotação
├── CartItem.cs           - Modelo de item/carrinho
└── CacheStats.cs         - Estatísticas de cache
```

---

## 🚀 Quick Start

### **Opção 1: In-Memory Cache (Desenvolvimento)**

```bash
# Rodar sem Redis (usa in-memory cache)
cd PycharmProjects/GabsRedisCloudDistributedCacheNet
dotnet run
```

### **Opção 2: Redis Cloud (Produção)**

#### **Method 1: Environment Variable (Recommended)**
```bash
# Set environment variable
export REDIS_CONNECTION_STRING="your-host:port,password=xxx,ssl=False,abortConnect=False"

# Run
dotnet run
```

#### **Method 2: appsettings.json (Local only - don't commit!)**
```bash
# 1. Configurar Redis Cloud no appsettings.json
# Edite: appsettings.json
{
  "ConnectionStrings": {
    "Redis": "your-redis-cloud-connection-string"
  }
}

# 2. Rodar com Redis Cloud
dotnet run
```

### **Abrir Swagger UI**
```
http://localhost:5000
```

---

## 📋 Endpoints

### **API de Cotações**

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| GET | `/api/quotes/{symbol}` | Busca cotação (USD, EUR, BTC, PETR4, VALE3) |
| GET | `/api/quotes` | Lista símbolos suportados |

**Exemplo:**
```bash
# Primeira chamada (MISS - ~2 segundos)
curl http://localhost:5000/api/quotes/USD

# Segunda chamada (HIT - <50ms)
curl http://localhost:5000/api/quotes/USD
```

### **Carrinho de Compras**

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| GET | `/api/cart` | Busca carrinho da sessão |
| POST | `/api/cart/items` | Adiciona item ao carrinho |
| DELETE | `/api/cart/items/{productId}` | Remove item do carrinho |
| DELETE | `/api/cart` | Limpa carrinho |

**Exemplo:**
```bash
# Adicionar item
curl -X POST http://localhost:5000/api/cart/items \
  -H "Content-Type: application/json" \
  -H "X-Session-Id: test123" \
  -d '{
    "productId": "PROD001",
    "productName": "Notebook",
    "price": 3500.00,
    "quantity": 1
  }'

# Buscar carrinho
curl http://localhost:5000/api/cart \
  -H "X-Session-Id: test123"
```

---

## 🎯 Demo Flow

### **Parte 1: Cache de API (Quotes)**

1. **MISS (primeira chamada)**
   ```bash
   time curl http://localhost:5000/api/quotes/BTC
   # Resposta: ~2 segundos
   # Headers: X-Cache-Status: MISS
   ```

2. **HIT (segunda chamada)**
   ```bash
   time curl http://localhost:5000/api/quotes/BTC
   # Resposta: <50ms ⚡
   # Headers: X-Cache-Status: HIT
   ```

3. **Aguardar 60 segundos → Cache expira → MISS novamente**

### **Parte 2: Session Storage (Cart)**

1. **Criar carrinho**
   ```bash
   curl -X POST http://localhost:5000/api/cart/items \
     -H "X-Session-Id: demo123" \
     -H "Content-Type: application/json" \
     -d '{"productId":"P1","productName":"Mouse","price":50,"quantity":2}'
   ```

2. **Buscar carrinho (mesmo após reiniciar API!)**
   ```bash
   curl http://localhost:5000/api/cart -H "X-Session-Id: demo123"
   # Carrinho persiste no Redis Cloud!
   ```

3. **Adicionar mais itens**
   ```bash
   curl -X POST http://localhost:5000/api/cart/items \
     -H "X-Session-Id: demo123" \
     -H "Content-Type: application/json" \
     -d '{"productId":"P2","productName":"Teclado","price":150,"quantity":1}'
   ```

4. **Ver carrinho atualizado**
   ```bash
   curl http://localhost:5000/api/cart -H "X-Session-Id: demo123"
   ```

---

## 🔧 Configuração Redis Cloud

### **Formato da Connection String**

```
your-redis-instance.redis-cloud.com:12345,password=your-password,ssl=True,abortConnect=False
```

### **Exemplo no appsettings.json**

```json
{
  "ConnectionStrings": {
    "Redis": "redis-12345.c123.us-east-1-1.ec2.redns.redis-cloud.com:12345,password=mypassword123,ssl=True,abortConnect=False"
  }
}
```

---

## 📊 Response Headers

Todos os endpoints retornam headers úteis:

- `X-Cache-Status`: HIT ou MISS
- `X-Response-Time`: Latência em ms
- `X-Cache-Key`: Chave usada no cache
- `X-Session-Id`: ID da sessão (cart endpoints)

---

## 🎨 Logs Coloridos

```
✅ Using Redis Cloud for distributed cache
🚀 Redis Cloud Cache Demo API is running!
📖 Swagger UI: http://localhost:5000

[CACHE MISS] Fetching USD from external API...
[CACHE MISS] Stored USD in cache (Total: 2034ms)
[CACHE HIT] Retrieved USD from cache (12ms)
[SESSION] Added PROD001 to cart in session demo123
```

---

## 🔑 Pontos-Chave da Demo

### **1. Abstração do IDistributedCache**
```csharp
// Código NÃO muda se trocar de Redis para in-memory!
public class QuoteService
{
    private readonly IDistributedCache _cache;
    // ...
}
```

### **2. Configuração Simples**
```csharp
// In-Memory (dev)
builder.Services.AddDistributedMemoryCache();

// Redis Cloud (prod)
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = redisConnection;
});
```

### **3. TTL Configurável**
```csharp
// Absolute expiration (60 segundos)
new DistributedCacheEntryOptions
{
    AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(60)
}

// Sliding expiration (30 minutos de inatividade)
new DistributedCacheEntryOptions
{
    SlidingExpiration = TimeSpan.FromMinutes(30)
}
```

---

## 📦 Dependências

- .NET 8.0
- Microsoft.Extensions.Caching.StackExchangeRedis 10.0.2
- Swashbuckle.AspNetCore (Swagger)

---

## 🎯 Próximos Passos

1. ✅ Abrir projeto no Rider
2. ✅ Testar com in-memory cache
3. ✅ Configurar Redis Cloud connection string
4. ✅ Testar com Redis Cloud
5. ✅ Mostrar para clientes!

---

**Pronto para demo!** 🚀

