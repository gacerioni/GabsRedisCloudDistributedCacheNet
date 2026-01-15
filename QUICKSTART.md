# ⚡ Quick Start

## 🚀 Rodar em 30 Segundos

### **1. Abrir no Rider**
```bash
cd ~/PycharmProjects/GabsRedisCloudDistributedCacheNet
open GabsRedisCloudDistributedCacheNet.sln
```

### **2. Rodar (F5 ou Ctrl+R)**
```bash
# Ou via terminal:
dotnet run
```

### **3. Abrir Swagger**
```
http://localhost:5000
```

---

## 🎯 Testar Rapidamente

### **Quotes API (Cache de API)**
```bash
# MISS (primeira vez - ~2 segundos)
curl http://localhost:5000/api/quotes/USD

# HIT (segunda vez - <50ms)
curl http://localhost:5000/api/quotes/USD
```

### **Cart API (Session Storage)**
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

## 🔧 Configurar Redis Cloud

### **1. Editar appsettings.json**
```json
{
  "ConnectionStrings": {
    "Redis": "your-redis-cloud-host:port,password=your-password,ssl=True,abortConnect=False"
  }
}
```

### **2. Rodar novamente**
```bash
dotnet run
# Deve mostrar: ✅ Using Redis Cloud for distributed cache
```

---

## 📚 Documentação Completa

- **README.md** - Visão geral e arquitetura
- **DEMO_GUIDE.md** - Passo a passo para demo
- **COMMANDS.md** - Comandos úteis
- **demo-requests.http** - Requests prontos (Rider/VS Code)

---

**Pronto!** 🎉

