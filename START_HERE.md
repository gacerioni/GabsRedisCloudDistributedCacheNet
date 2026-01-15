# 👋 START HERE - Redis Cloud Cache Demo

## 🎯 O Que É Este Projeto?

Demo **completo e funcional** mostrando como usar `IDistributedCache` com Redis Cloud em .NET 8.

**Dois casos de uso:**
1. **API de Cotações** - Cache simples de API externa (2000ms → <50ms)
2. **Carrinho de Compras** - Session storage distribuído

---

## ⚡ Quick Start (30 segundos)

### **Opção 1: Rider/Visual Studio**
```bash
# 1. Abrir solution
cd ~/PycharmProjects/GabsRedisCloudDistributedCacheNet
open GabsRedisCloudDistributedCacheNet.sln

# 2. Pressionar F5 ou Ctrl+R
```

### **Opção 2: Terminal**
```bash
# 1. Navegar para o projeto
cd ~/PycharmProjects/GabsRedisCloudDistributedCacheNet

# 2. Rodar
dotnet run

# 3. Abrir Swagger
open http://localhost:5000
```

---

## 🧪 Testar Rapidamente

### **1. Quote API (Cache de API)**
```bash
# MISS (primeira vez - ~2 segundos)
curl http://localhost:5000/api/quotes/USD

# HIT (segunda vez - instantâneo)
curl http://localhost:5000/api/quotes/USD
```

### **2. Cart API (Session Storage)**
```bash
# Adicionar item
curl -X POST http://localhost:5000/api/cart/items \
  -H "Content-Type: application/json" \
  -H "X-Session-Id: test123" \
  -d '{"productId":"P1","productName":"Mouse","price":50,"quantity":1}'

# Ver carrinho
curl http://localhost:5000/api/cart -H "X-Session-Id: test123"
```

---

## 🔧 Configurar Redis Cloud (Opcional)

Por padrão, usa **in-memory cache** (funciona sem Redis).

Para usar **Redis Cloud**:

```json
// Editar: appsettings.json
{
  "ConnectionStrings": {
    "Redis": "your-redis-host:port,password=your-password,ssl=True,abortConnect=False"
  }
}
```

Depois rodar novamente:
```bash
dotnet run
# Deve mostrar: ✅ Using Redis Cloud for distributed cache
```

---

## 📚 Documentação

| Arquivo | Descrição |
|---------|-----------|
| **QUICKSTART.md** | Início rápido (este arquivo expandido) |
| **README.md** | Documentação completa do projeto |
| **DEMO_GUIDE.md** | Passo a passo para fazer demo para clientes |
| **COMMANDS.md** | Comandos úteis (curl, dotnet, etc.) |
| **PROJECT_SUMMARY.md** | Resumo executivo do projeto |
| **demo-requests.http** | Requests prontos (Rider/VS Code) |

---

## 🎬 Para Fazer Demo

1. **Ler:** `DEMO_GUIDE.md` (guia completo passo a passo)
2. **Configurar:** Redis Cloud no `appsettings.json`
3. **Rodar:** `dotnet run`
4. **Abrir:** Swagger UI em http://localhost:5000
5. **Seguir:** Os passos do DEMO_GUIDE.md

---

## 📁 Estrutura do Projeto

```
GabsRedisCloudDistributedCacheNet/
├── Controllers/          - API endpoints
│   ├── QuotesController.cs
│   └── CartController.cs
├── Services/             - Business logic
│   ├── QuoteService.cs
│   └── CartService.cs
├── Models/               - Data models
│   ├── Quote.cs
│   ├── CartItem.cs
│   └── CacheStats.cs
├── Program.cs            - App configuration
├── appsettings.json      - Configuration (Redis here!)
└── *.md                  - Documentation
```

---

## 🎯 Endpoints Disponíveis

### **Swagger UI (Recomendado)**
```
http://localhost:5000
```

### **Quotes API**
- `GET /api/quotes` - Lista símbolos
- `GET /api/quotes/{symbol}` - Busca cotação (USD, EUR, BTC, PETR4, VALE3)

### **Cart API**
- `GET /api/cart` - Busca carrinho
- `POST /api/cart/items` - Adiciona item
- `DELETE /api/cart/items/{id}` - Remove item
- `DELETE /api/cart` - Limpa carrinho

### **Health**
- `GET /health` - Health check

---

## ✅ Status

**🎉 PROJETO COMPLETO E TESTADO!**

- ✅ Build sem erros
- ✅ Todos os endpoints funcionando
- ✅ Cache MISS/HIT funcionando
- ✅ Session storage funcionando
- ✅ Documentação completa
- ✅ **Pronto para demo!**

---

## 🆘 Precisa de Ajuda?

1. **Não compila?** → `dotnet clean && dotnet build`
2. **Porta ocupada?** → Mude em `Properties/launchSettings.json`
3. **Redis não conecta?** → Verifique connection string no `appsettings.json`
4. **Dúvidas sobre demo?** → Leia `DEMO_GUIDE.md`

---

## 🚀 Próximos Passos

1. ✅ Rodar o projeto (`dotnet run`)
2. ✅ Testar no Swagger (http://localhost:5000)
3. ✅ Ler `DEMO_GUIDE.md` para preparar demo
4. ✅ Configurar Redis Cloud (opcional)
5. ✅ Fazer demo para clientes! 🎉

---

**Divirta-se!** 🚀

*Criado em: 2026-01-15*  
*Localização: `~/PycharmProjects/GabsRedisCloudDistributedCacheNet`*

