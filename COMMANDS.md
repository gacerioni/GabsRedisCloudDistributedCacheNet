# 🛠️ Comandos Úteis

## 🚀 Rodar a API

### **Desenvolvimento (In-Memory Cache)**
```bash
cd ~/PycharmProjects/GabsRedisCloudDistributedCacheNet
dotnet run
```

### **Produção (Redis Cloud)**
```bash
# 1. Configure appsettings.json com Redis connection string
# 2. Rode:
dotnet run
```

### **Com Hot Reload**
```bash
dotnet watch run
```

---

## 🧪 Testar Endpoints

### **Health Check**
```bash
curl http://localhost:5000/health
```

### **Quotes API**
```bash
# Lista símbolos suportados
curl http://localhost:5000/api/quotes

# Busca cotação (MISS na primeira vez)
curl http://localhost:5000/api/quotes/USD

# Busca novamente (HIT)
curl http://localhost:5000/api/quotes/USD

# Outros símbolos
curl http://localhost:5000/api/quotes/BTC
curl http://localhost:5000/api/quotes/EUR
curl http://localhost:5000/api/quotes/PETR4
curl http://localhost:5000/api/quotes/VALE3
```

### **Cart API**
```bash
# Buscar carrinho
curl http://localhost:5000/api/cart \
  -H "X-Session-Id: test123"

# Adicionar item
curl -X POST http://localhost:5000/api/cart/items \
  -H "Content-Type: application/json" \
  -H "X-Session-Id: test123" \
  -d '{
    "productId": "PROD001",
    "productName": "Mouse Gamer",
    "price": 150.00,
    "quantity": 2
  }'

# Adicionar outro item
curl -X POST http://localhost:5000/api/cart/items \
  -H "Content-Type: application/json" \
  -H "X-Session-Id: test123" \
  -d '{
    "productId": "PROD002",
    "productName": "Teclado Mecânico",
    "price": 450.00,
    "quantity": 1
  }'

# Buscar carrinho atualizado
curl http://localhost:5000/api/cart \
  -H "X-Session-Id: test123"

# Remover item
curl -X DELETE http://localhost:5000/api/cart/items/PROD001 \
  -H "X-Session-Id: test123"

# Limpar carrinho
curl -X DELETE http://localhost:5000/api/cart \
  -H "X-Session-Id: test123"
```

---

## 🔧 Build & Clean

### **Build**
```bash
dotnet build
```

### **Clean**
```bash
dotnet clean
```

### **Restore packages**
```bash
dotnet restore
```

---

## 📦 Publicar

### **Publish para produção**
```bash
dotnet publish -c Release -o ./publish
```

### **Rodar versão publicada**
```bash
cd publish
./GabsRedisCloudDistributedCacheNet
```

---

## 🐳 Docker (Opcional)

### **Criar Dockerfile**
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "GabsRedisCloudDistributedCacheNet.dll"]
```

### **Build & Run**
```bash
docker build -t redis-cache-demo .
docker run -p 5000:80 \
  -e ConnectionStrings__Redis="your-redis-connection" \
  redis-cache-demo
```

---

## 🧹 Limpar Cache Local

### **Limpar bin/obj**
```bash
find . -name "bin" -o -name "obj" | xargs rm -rf
```

---

## 📊 Monitorar Logs

### **Logs detalhados**
```bash
dotnet run --verbosity detailed
```

### **Apenas logs da aplicação**
```bash
dotnet run | grep -E "CACHE|SESSION"
```

---

## 🔍 Inspecionar Redis (se tiver redis-cli)

### **Conectar ao Redis Cloud**
```bash
redis-cli -h your-host -p your-port -a your-password --tls
```

### **Ver todas as chaves**
```bash
KEYS RedisCloudDemo:*
```

### **Ver valor de uma chave**
```bash
GET RedisCloudDemo:quote:USD
```

### **Ver TTL de uma chave**
```bash
TTL RedisCloudDemo:quote:USD
```

### **Limpar todas as chaves da demo**
```bash
KEYS RedisCloudDemo:* | xargs redis-cli DEL
```

---

## 🎯 Atalhos Rider

- **Run:** `Ctrl + R`
- **Debug:** `Ctrl + D`
- **Stop:** `Ctrl + F2`
- **Build:** `Ctrl + Shift + B`
- **Test HTTP requests:** Abrir `demo-requests.http` e clicar em ▶️

---

## 📝 Variáveis de Ambiente

### **Configurar Redis via env var**
```bash
export ConnectionStrings__Redis="your-redis-connection"
dotnet run
```

### **Configurar porta**
```bash
export ASPNETCORE_URLS="http://localhost:8080"
dotnet run
```

---

## ✅ Checklist Pré-Demo

```bash
# 1. Build
dotnet build

# 2. Testar health
curl http://localhost:5000/health

# 3. Testar quote (MISS)
curl http://localhost:5000/api/quotes/USD

# 4. Testar quote (HIT)
curl http://localhost:5000/api/quotes/USD

# 5. Testar cart
curl -X POST http://localhost:5000/api/cart/items \
  -H "Content-Type: application/json" \
  -H "X-Session-Id: test" \
  -d '{"productId":"P1","productName":"Test","price":10,"quantity":1}'

# 6. Verificar cart
curl http://localhost:5000/api/cart -H "X-Session-Id: test"
```

---

**Tudo pronto!** 🚀

