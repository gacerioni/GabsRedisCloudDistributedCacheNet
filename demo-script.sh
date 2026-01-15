#!/bin/bash

# Demo Script - Redis Cloud Cache Demo
# Execute este script para demonstrar a API

BASE_URL="http://localhost:5000"

echo "🎬 Gabs Redis Cloud Distributed Cache .NET - IDistributedCache Demo"
echo "=================================================="
echo ""

# Parte 1: Quote API
echo "📊 PARTE 1: Cache de API Externa (Quotes)"
echo "=================================================="
echo ""

echo "1️⃣  Primeira chamada - CACHE MISS (vai demorar ~2 segundos)"
echo "   curl -w '\n⏱️  Time: %{time_total}s\n' '$BASE_URL/api/quotes/USD'"
echo ""
curl -s -w '\n⏱️  Time: %{time_total}s\n' "$BASE_URL/api/quotes/USD" | jq '.'
echo ""
echo "Pressione ENTER para continuar..."
read

echo ""
echo "2️⃣  Segunda chamada - CACHE HIT (instantâneo!)"
echo "   curl -w '\n⏱️  Time: %{time_total}s\n' '$BASE_URL/api/quotes/USD'"
echo ""
curl -s -w '\n⏱️  Time: %{time_total}s\n' "$BASE_URL/api/quotes/USD" | jq '.'
echo ""
echo "Pressione ENTER para continuar..."
read

echo ""
echo "3️⃣  Vamos ver os HEADERS (X-Cache-Status)"
echo "   curl -I '$BASE_URL/api/quotes/USD'"
echo ""
curl -I "$BASE_URL/api/quotes/USD" 2>/dev/null | grep -E "X-Cache|X-Response"
echo ""
echo "Pressione ENTER para continuar..."
read

# Parte 2: Cart API
echo ""
echo "🛒 PARTE 2: Session Storage (Carrinho de Compras)"
echo "=================================================="
echo ""

SESSION_ID="demo-$(date +%s)"

echo "4️⃣  Adicionar item ao carrinho (Session ID: $SESSION_ID)"
echo "   curl -X POST '$BASE_URL/api/cart/items' -H 'X-Session-Id: $SESSION_ID'"
echo ""
curl -s -X POST "$BASE_URL/api/cart/items" \
  -H "Content-Type: application/json" \
  -H "X-Session-Id: $SESSION_ID" \
  -d '{
    "productId": "PROD001",
    "productName": "Mouse Gamer RGB",
    "price": 150.00,
    "quantity": 2
  }' | jq '.'
echo ""
echo "Pressione ENTER para continuar..."
read

echo ""
echo "5️⃣  Adicionar outro item"
echo ""
curl -s -X POST "$BASE_URL/api/cart/items" \
  -H "Content-Type: application/json" \
  -H "X-Session-Id: $SESSION_ID" \
  -d '{
    "productId": "PROD002",
    "productName": "Teclado Mecânico",
    "price": 450.00,
    "quantity": 1
  }' | jq '.'
echo ""
echo "Pressione ENTER para continuar..."
read

echo ""
echo "6️⃣  Buscar carrinho completo"
echo "   curl '$BASE_URL/api/cart' -H 'X-Session-Id: $SESSION_ID'"
echo ""
curl -s "$BASE_URL/api/cart" \
  -H "X-Session-Id: $SESSION_ID" | jq '.'
echo ""
echo "Pressione ENTER para continuar..."
read

# Parte 3: Diferentes símbolos
echo ""
echo "💱 PARTE 3: Testando Diferentes Símbolos"
echo "=================================================="
echo ""

for symbol in BTC EUR PETR4 VALE3; do
  echo "7️⃣  Buscando $symbol (primeira vez - MISS)"
  curl -s "$BASE_URL/api/quotes/$symbol" | jq '.cache'
  echo ""
  sleep 1
done

echo ""
echo "Pressione ENTER para continuar..."
read

echo ""
echo "8️⃣  Agora todas as chamadas serão HIT (cache):"
echo ""
for symbol in USD BTC EUR PETR4 VALE3; do
  echo "   $symbol:"
  curl -s "$BASE_URL/api/quotes/$symbol" | jq '.cache'
  echo ""
done

echo ""
echo "✅ Demo completa!"
echo ""
echo "📋 Resumo:"
echo "  - Quote API: 2000ms → <50ms (40x mais rápido)"
echo "  - Cart API: Persistido no Redis Cloud"
echo "  - Session ID usado: $SESSION_ID"
echo ""
echo "🎯 Próximo passo: Reinicie a API e busque o carrinho novamente!"
echo "   curl '$BASE_URL/api/cart' -H 'X-Session-Id: $SESSION_ID'"
echo ""

