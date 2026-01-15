# 🔧 Setup Guide - Redis Cloud Configuration

## 🎯 **Goal**
Configure Redis Cloud connection **without committing credentials** to GitHub.

---

## ✅ **Option 1: Environment Variable (Recommended)**

### **macOS/Linux:**
```bash
export REDIS_CONNECTION_STRING="your-host:port,password=xxx,ssl=False,abortConnect=False"
dotnet run
```

### **Windows (PowerShell):**
```powershell
$env:REDIS_CONNECTION_STRING="your-host:port,password=xxx,ssl=False,abortConnect=False"
dotnet run
```

### **Rider/Visual Studio:**
1. Right-click project → **Properties** → **Debug**
2. Add environment variable:
   - Name: `REDIS_CONNECTION_STRING`
   - Value: `your-host:port,password=xxx,ssl=False,abortConnect=False`

---

## ✅ **Option 2: Interactive Setup Script**

```bash
./setup-redis.sh
```

This will:
1. Ask for your Redis Cloud details
2. Create a `.env` file (gitignored)
3. Ready to run!

---

## ✅ **Option 3: Manual .env File**

1. **Copy the example:**
   ```bash
   cp .env.example .env
   ```

2. **Edit `.env`:**
   ```bash
   REDIS_CONNECTION_STRING=redis-12345.c123.us-east-1-3.ec2.cloud.redislabs.com:12345,password=yourpassword,ssl=False,abortConnect=False
   ```

3. **Load and run:**
   ```bash
   export $(cat .env | xargs)
   dotnet run
   ```

---

## 🔍 **How It Works**

### **Priority Order:**
1. ✅ **Environment variable** `REDIS_CONNECTION_STRING`
2. ✅ **appsettings.json** `ConnectionStrings:Redis`
3. ✅ **Fallback:** In-memory cache

### **Code (`Program.cs`):**
```csharp
var redisConnection = Environment.GetEnvironmentVariable("REDIS_CONNECTION_STRING") 
                      ?? builder.Configuration.GetConnectionString("Redis");
```

---

## 🛡️ **Security**

### **✅ Safe to Commit:**
- `appsettings.json` (empty connection string)
- `.env.example` (template only)
- `.gitignore` (blocks .env)

### **❌ NEVER Commit:**
- `.env` (contains real credentials)
- `appsettings.Development.json` (if you put credentials there)
- Connection strings with passwords

---

## 🧪 **Verify Connection**

```bash
# Run the app
dotnet run

# Should see:
# ✅ Using Redis Cloud for distributed cache

# Test health endpoint
curl http://localhost:5000/health

# Should return:
# {"status":"healthy","cache":"Redis Cloud"}
```

---

## 🚀 **For GitHub Users**

When someone clones your repo:

1. **Clone:**
   ```bash
   git clone https://github.com/yourusername/GabsRedisCloudDistributedCacheNet.git
   cd GabsRedisCloudDistributedCacheNet
   ```

2. **Setup Redis:**
   ```bash
   ./setup-redis.sh
   # OR
   export REDIS_CONNECTION_STRING="..."
   ```

3. **Run:**
   ```bash
   dotnet run
   ```

---

## 📋 **Connection String Format**

```
host:port,password=xxx,ssl=True/False,abortConnect=False
```

### **Example (Non-SSL):**
```
redis-11057.c270.us-east-1-3.ec2.cloud.redislabs.com:11057,password=abc123,ssl=False,abortConnect=False
```

### **Example (SSL):**
```
redis-12345.c123.us-east-1-3.ec2.cloud.redislabs.com:12345,password=abc123,ssl=True,abortConnect=False
```

---

## 💡 **Development Without Redis**

Just run without setting the environment variable:

```bash
dotnet run
```

You'll see:
```
⚠️  Using in-memory cache (Redis connection string not found)
```

Perfect for local development! 🎉

---

## 🎯 **Summary**

| Method | Use Case | Pros | Cons |
|--------|----------|------|------|
| **Env Var** | Production, CI/CD | ✅ Secure, standard | Manual setup |
| **setup-redis.sh** | Quick local setup | ✅ Interactive, easy | macOS/Linux only |
| **.env file** | Local development | ✅ Persistent | Need to load manually |
| **appsettings.json** | ❌ Don't use | - | ❌ Easy to commit by mistake |

**Recommended:** Environment variable for production, setup script for local! 🚀

