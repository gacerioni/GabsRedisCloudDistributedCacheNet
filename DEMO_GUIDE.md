# 🎬 Demo Guide - Redis Cloud + .NET IDistributedCache

Guia passo a passo para demonstrar cache distribuído com Redis Cloud em .NET.

---

## 🎯 Objetivo da Demo

Mostrar como `IDistributedCache` abstrai o cache distribuído e como é **trivial** trocar de in-memory para Redis Cloud sem mudar código da aplicação.

---

## 📋 Preparação (Antes da Demo)

### 1. **Configurar Redis Cloud**
```json
// appsettings.json
{
  "ConnectionStrings": {
    "Redis": "your-redis-cloud-connection-string"
  }
}
```

### 2. **Testar que está funcionando**
```bash
dotnet run
# Deve mostrar: ✅ Using Redis Cloud for distributed cache
```

### 3. **Abrir Swagger UI**
```
http://localhost:5000
```

---

## 🎬 Parte 1: Cache de API Externa (5 minutos)

### **Cenário**
"Imagine que você tem uma API que busca cotações de moedas/ações de um provedor externo. Essa chamada é **lenta** (~2 segundos). Vamos usar cache para acelerar!"

### **Demo Steps**

#### **1.1 - Primeira Chamada (MISS)**
```bash
# No Swagger ou curl
GET /api/quotes/USD

# Observar:
# - Demora ~2 segundos
# - Response header: X-Cache-Status: MISS
# - Logs: [CACHE MISS] Fetching USD from external API...
```

**Explicar:**
- "Primeira chamada sempre é MISS"
- "Simulamos 2 segundos de delay (API externa lenta)"
- "Dados são armazenados no Redis Cloud com TTL de 60 segundos"

#### **1.2 - Segunda Chamada (HIT)**
```bash
# Mesma chamada
GET /api/quotes/USD

# Observar:
# - Resposta instantânea (<50ms)
# - Response header: X-Cache-Status: HIT
# - Logs: [CACHE HIT] Retrieved USD from cache (12ms)
```

**Explicar:**
- "Agora é HIT! Dados vieram do Redis Cloud"
- "Latência caiu de 2000ms para ~12ms"
- "Isso é **166x mais rápido**!"

#### **1.3 - Diferentes Símbolos**
```bash
# Testar outros símbolos
GET /api/quotes/BTC   # MISS (primeira vez)
GET /api/quotes/BTC   # HIT (segunda vez)
GET /api/quotes/EUR   # MISS (primeira vez)
GET /api/quotes/EUR   # HIT (segunda vez)
```

**Explicar:**
- "Cada símbolo tem sua própria entrada no cache"
- "Cache key: `quote:USD`, `quote:BTC`, etc."

---

## 🎬 Parte 2: Session Storage (5 minutos)

### **Cenário**
"Agora vamos ver cache distribuído para **sessões de usuário**. Imagine um carrinho de compras que precisa persistir entre requests e até mesmo entre **restarts da aplicação**!"

### **Demo Steps**

#### **2.1 - Criar Carrinho**
```bash
POST /api/cart/items
Headers: X-Session-Id: demo123
Body:
{
  "productId": "PROD001",
  "productName": "Mouse Gamer",
  "price": 150.00,
  "quantity": 2
}

# Observar logs:
# [SESSION] Added PROD001 to cart in session demo123
```

**Explicar:**
- "Carrinho é armazenado no Redis Cloud"
- "Sliding expiration de 30 minutos"
- "Session ID vem do header (em produção seria cookie/JWT)"

#### **2.2 - Adicionar Mais Itens**
```bash
POST /api/cart/items
Headers: X-Session-Id: demo123
Body:
{
  "productId": "PROD002",
  "productName": "Teclado Mecânico",
  "price": 450.00,
  "quantity": 1
}
```

#### **2.3 - Buscar Carrinho**
```bash
GET /api/cart
Headers: X-Session-Id: demo123

# Response mostra:
# - 2 itens
# - Total: R$ 750,00
# - Timestamps de criação/atualização
```

#### **2.4 - 🎯 MOMENTO MÁGICO: Restart da API**
```bash
# 1. Parar a API (Ctrl+C)
# 2. Iniciar novamente (dotnet run)
# 3. Buscar carrinho novamente

GET /api/cart
Headers: X-Session-Id: demo123

# 🎉 CARRINHO AINDA ESTÁ LÁ!
```

**Explicar:**
- "API foi reiniciada, mas carrinho **persistiu**!"
- "Isso é cache **distribuído**!"
- "Em produção, múltiplas instâncias da API compartilham o mesmo cache"

#### **2.5 - Sessões Diferentes**
```bash
# Sessão 1
GET /api/cart
Headers: X-Session-Id: alice

# Sessão 2
GET /api/cart
Headers: X-Session-Id: bob

# Cada sessão tem seu próprio carrinho!
```

---

## 🎬 Parte 3: Abstração do IDistributedCache (3 minutos)

### **Mostrar o Código**

#### **3.1 - Service Layer**
```csharp
// QuoteService.cs
public class QuoteService
{
    private readonly IDistributedCache _cache;
    
    public async Task<Quote> GetQuoteAsync(string symbol)
    {
        var cacheKey = $"quote:{symbol}";
        
        // Get from cache
        var cached = await _cache.GetStringAsync(cacheKey);
        if (cached != null)
            return JsonSerializer.Deserialize<Quote>(cached);
        
        // Fetch from external API
        var quote = await FetchFromExternalApi(symbol);
        
        // Store in cache
        await _cache.SetStringAsync(cacheKey, 
            JsonSerializer.Serialize(quote),
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(60)
            });
        
        return quote;
    }
}
```

**Explicar:**
- "Código usa `IDistributedCache` - abstração do .NET"
- "Não importa se é Redis, SQL Server, ou in-memory"
- "Código **não muda**!"

#### **3.2 - Configuration**
```csharp
// Program.cs

// In-Memory (dev)
builder.Services.AddDistributedMemoryCache();

// Redis Cloud (prod)
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = redisConnection;
});
```

**Explicar:**
- "Trocar de in-memory para Redis é **1 linha de código**!"
- "Mesma interface, diferentes implementações"
- "Isso é o poder da abstração!"

---

## 🎯 Mensagens-Chave

### **Para Desenvolvedores:**
- ✅ "IDistributedCache abstrai a complexidade"
- ✅ "Código não muda ao trocar de provider"
- ✅ "Fácil de testar localmente (in-memory) e produção (Redis)"

### **Para Arquitetos:**
- ✅ "Cache distribuído permite escalar horizontalmente"
- ✅ "Múltiplas instâncias compartilham o mesmo cache"
- ✅ "Redis Cloud gerencia infraestrutura (HA, backups, etc.)"

### **Para Gestores:**
- ✅ "Reduz latência de 2000ms para <50ms (40x mais rápido)"
- ✅ "Reduz carga em APIs externas (economia de custos)"
- ✅ "Melhora experiência do usuário"

---

## 📊 Métricas para Mostrar

| Métrica | Sem Cache | Com Cache | Melhoria |
|---------|-----------|-----------|----------|
| Latência | ~2000ms | ~12ms | **166x** |
| Throughput | ~0.5 req/s | ~80 req/s | **160x** |
| Custo API Externa | 100% | ~2% | **98% redução** |

---

## 🎤 Perguntas Comuns

### **"E se o Redis cair?"**
- "Redis Cloud tem HA (High Availability) com replicação automática"
- "Configuramos `abortConnect=False` para fallback gracioso"

### **"Como funciona o TTL?"**
- "Absolute expiration: expira após X segundos"
- "Sliding expiration: renova a cada acesso"

### **"Posso usar para outros cenários?"**
- "Sim! Rate limiting, feature flags, configurações, etc."

---

## ✅ Checklist da Demo

- [ ] Redis Cloud configurado
- [ ] API rodando
- [ ] Swagger UI aberto
- [ ] Logs visíveis no terminal
- [ ] demo-requests.http pronto (se usar Rider)
- [ ] Exemplos de curl preparados

---

**Boa demo!** 🚀

