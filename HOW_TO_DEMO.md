# 🎬 Como Demonstrar Este Projeto

## 🎯 **3 Formas de Fazer a Demo**

---

## ⭐ **OPÇÃO 1: Swagger UI (MAIS VISUAL)** - RECOMENDADO!

### **Por que usar:**
- ✅ Interface bonita e profissional
- ✅ Cliente vê tudo acontecendo
- ✅ Não precisa decorar comandos
- ✅ Mostra schema dos dados
- ✅ **Melhor para demos ao vivo!**

### **Como fazer:**

#### **1. Iniciar a API**
```bash
cd ~/PycharmProjects/GabsRedisCloudDistributedCacheNet
dotnet run
```

#### **2. Abrir Swagger UI**
```
http://localhost:5000
```

#### **3. Demo Quote API (Cache de API Externa)**

**a) Primeira chamada (MISS):**
1. Clique em `GET /api/quotes/{symbol}`
2. Clique em **"Try it out"**
3. Digite `USD` no campo `symbol`
4. Clique em **"Execute"**
5. **MOSTRE:** 
   - Response demorou ~2 segundos
   - `"status": "MISS"`
   - `"latencyMs": 2012`
   - `"message": "Fetched from external API..."`

**b) Segunda chamada (HIT):**
1. Clique em **"Execute"** novamente (mesmo endpoint)
2. **MOSTRE:**
   - Response instantânea!
   - `"status": "HIT"`
   - `"latencyMs": 0`
   - `"message": "Retrieved from cache in 0ms ⚡"`

**c) Mostrar Headers:**
1. Scroll até "Response headers"
2. **APONTE PARA:**
   - `x-cache-status: HIT`
   - `x-response-time: 0ms`
   - `x-cache-key: quote:USD`

#### **4. Demo Cart API (Session Storage)**

**a) Adicionar item:**
1. Clique em `POST /api/cart/items`
2. Clique em **"Try it out"**
3. Em **Parameters**, adicione header:
   - Name: `X-Session-Id`
   - Value: `demo123`
4. Use o JSON de exemplo (ou edite):
   ```json
   {
     "productId": "PROD001",
     "productName": "Mouse Gamer",
     "price": 150.00,
     "quantity": 2
   }
   ```
5. Clique em **"Execute"**
6. **MOSTRE:** `"message": "Added Mouse Gamer to cart"`

**b) Buscar carrinho:**
1. Clique em `GET /api/cart`
2. Clique em **"Try it out"**
3. Adicione header `X-Session-Id: demo123`
4. Clique em **"Execute"**
5. **MOSTRE:**
   - Carrinho com o item
   - `"total": 300.0`
   - Timestamps de criação/atualização

**c) 🎯 MOMENTO MÁGICO - Restart da API:**
1. **PARE a API** (Ctrl+C no terminal)
2. **DIGA:** "Agora vou reiniciar a aplicação..."
3. **INICIE novamente:** `dotnet run`
4. **Volte ao Swagger** e faça `GET /api/cart` com mesmo `X-Session-Id: demo123`
5. **MOSTRE:** "O carrinho ainda está lá! Isso é cache distribuído!"

---

## ⭐ **OPÇÃO 2: HTTP Client do Rider** - PROFISSIONAL

### **Por que usar:**
- ✅ Mostra que você usa ferramentas profissionais
- ✅ Requests prontos (arquivo `demo-requests.http`)
- ✅ Bom para audiência técnica

### **Como fazer:**

#### **1. Abrir arquivo no Rider**
```
demo-requests.http
```

#### **2. Executar requests clicando em ▶️**

**Ordem sugerida:**
1. Health Check
2. GET /api/quotes/USD (MISS)
3. GET /api/quotes/USD (HIT)
4. POST /api/cart/items (adicionar Mouse)
5. POST /api/cart/items (adicionar Teclado)
6. GET /api/cart (ver carrinho)
7. DELETE /api/cart/items/PROD001 (remover item)
8. GET /api/cart (ver carrinho atualizado)

#### **3. Mostrar response no painel lateral**
- Aponte para `latencyMs`
- Aponte para `status: HIT/MISS`
- Aponte para headers

---

## ⭐ **OPÇÃO 3: Terminal com Script Automático** - TÉCNICO

### **Por que usar:**
- ✅ Mostra domínio de linha de comando
- ✅ Bom para audiência muito técnica
- ✅ Automatizado (não erra)

### **Como fazer:**

#### **1. Rodar script automático**
```bash
cd ~/PycharmProjects/GabsRedisCloudDistributedCacheNet
./demo-script.sh
```

O script vai:
- Fazer chamadas MISS e HIT
- Mostrar diferença de tempo
- Adicionar itens ao carrinho
- Buscar carrinho
- Testar múltiplos símbolos

#### **2. Ou comandos manuais:**

**Quote API:**
```bash
# MISS (primeira vez)
time curl -s http://localhost:5000/api/quotes/USD | jq '.'

# HIT (segunda vez)
time curl -s http://localhost:5000/api/quotes/USD | jq '.'

# Ver headers
curl -I http://localhost:5000/api/quotes/USD | grep X-Cache
```

**Cart API:**
```bash
# Adicionar item
curl -X POST http://localhost:5000/api/cart/items \
  -H "Content-Type: application/json" \
  -H "X-Session-Id: demo123" \
  -d '{
    "productId": "PROD001",
    "productName": "Mouse Gamer",
    "price": 150.00,
    "quantity": 2
  }' | jq '.'

# Ver carrinho
curl http://localhost:5000/api/cart \
  -H "X-Session-Id: demo123" | jq '.'
```

---

## 🎬 **Script de Apresentação (5 minutos)**

### **Introdução (30 segundos)**
```
"Vou mostrar como usar IDistributedCache com Redis Cloud em .NET.
Dois casos de uso: cache de API externa e session storage."
```

### **Parte 1: Quote API (2 minutos)**
```
1. [Abrir Swagger] "Aqui está nossa API documentada"
2. [GET /api/quotes/USD] "Vou buscar cotação do dólar..."
3. [Execute] "Primeira chamada... 2 segundos. Buscou da API externa."
4. [Execute novamente] "Segunda chamada... instantâneo! Veio do Redis!"
5. [Mostrar headers] "Vejam: X-Cache-Status: HIT, X-Response-Time: 0ms"
6. "Isso é 40x mais rápido! E reduz carga na API externa."
```

### **Parte 2: Cart API (2 minutos)**
```
1. [POST /api/cart/items] "Agora vou adicionar um item ao carrinho..."
2. [Execute] "Item adicionado! Session ID: demo123"
3. [GET /api/cart] "Vou buscar o carrinho..."
4. [Execute] "Aqui está! Total: R$ 300"
5. [PARAR API] "Agora vou reiniciar a aplicação..."
6. [INICIAR API]
7. [GET /api/cart novamente] "Vejam... o carrinho ainda está lá!"
8. "Isso é cache distribuído! Sobrevive a restarts!"
```

### **Conclusão (30 segundos)**
```
"O código usa IDistributedCache - abstração do .NET.
Trocar de in-memory para Redis é 1 linha de configuração.
Código não muda! Isso é o poder da abstração."
```

---

## 📊 **Pontos-Chave para Enfatizar**

### **Para Desenvolvedores:**
- ✅ "IDistributedCache abstrai a complexidade"
- ✅ "Código não muda ao trocar de provider"
- ✅ "Fácil de testar localmente (in-memory) e produção (Redis)"

### **Para Arquitetos:**
- ✅ "Cache distribuído permite escalar horizontalmente"
- ✅ "Múltiplas instâncias compartilham o mesmo cache"
- ✅ "Redis Cloud gerencia infraestrutura (HA, backups)"

### **Para Gestores:**
- ✅ "Reduz latência de 2000ms para <50ms (40x mais rápido)"
- ✅ "Reduz carga em APIs externas (economia de custos)"
- ✅ "Melhora experiência do usuário"

---

## 🎯 **Minha Recomendação**

### **Para Demo ao Vivo:**
**Use Swagger UI (Opção 1)** 🏆

**Por quê?**
- Mais visual
- Menos chance de erro
- Cliente vê tudo acontecendo
- Não precisa decorar comandos

### **Para Demo Gravada:**
**Use HTTP Client do Rider (Opção 2)**

**Por quê?**
- Mais profissional
- Mostra ferramentas de dev
- Fácil de editar e repetir

### **Para Audiência Muito Técnica:**
**Use Terminal (Opção 3)**

**Por quê?**
- Mostra domínio técnico
- Pode mostrar headers, timing, etc.
- Mais "hacker" 😎

---

## ✅ **Checklist Pré-Demo**

- [ ] API rodando (`dotnet run`)
- [ ] Swagger UI abrindo (http://localhost:5000)
- [ ] Redis Cloud configurado (ou in-memory funcionando)
- [ ] Browser aberto no Swagger
- [ ] Terminal visível (para mostrar logs)
- [ ] Decidir qual opção usar (1, 2 ou 3)
- [ ] Testar uma vez antes da demo

---

**Boa demo!** 🚀

