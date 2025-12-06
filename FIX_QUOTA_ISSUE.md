# How to Fix Azure Quota Issue

Your Azure account needs quota approval even for FREE tier. Here's how to fix it.

## Solution 1: Request Quota Increase (Recommended)

### Step 1: Go to Azure Portal
1. Open [https://portal.azure.com](https://portal.azure.com)
2. Sign in with your Azure account

### Step 2: Navigate to Quotas
1. In the top search bar, type: **"Subscriptions"**
2. Click on **"Subscriptions"** from the results
3. Click on your subscription (you should see it listed)
4. In the left menu, click **"Usage + quotas"**

### Step 3: Find App Service Quota
1. In the search box at the top, type: **"App Service plans"**
2. Or scroll down and look for **"App Service plans"** or **"Free App Service plans"**
3. Click on it

### Step 4: Request Increase
1. You'll see your current limit (probably 0)
2. Click the **"Request increase"** button (usually at the top)
3. Fill out the form:
   - **Limit type:** Select "Free App Service plans" or "App Service plans"
   - **New limit:** Enter **2** (to have some buffer)
   - **Reason:** Type something like "Need quota for development and testing of recruitment application"
4. Click **"Submit"** or **"Save"**

### Step 5: Wait for Approval
- Usually takes **1-24 hours**
- You'll get an email when approved
- Check the portal to see status

### Step 6: Try Again
Once approved, run the command again:
```bash
az appservice plan create --name recruitment-plan --resource-group recruitment-rg --location eastus --sku FREE --is-linux
```

---

## Solution 2: Try Different Region

Sometimes different regions have quota available. Try these regions one by one:

```bash
# Try West US 2
az appservice plan create --name recruitment-plan --resource-group recruitment-rg --location westus2 --sku FREE --is-linux

# If that fails, try West Europe
az group create --name recruitment-rg --location westeurope
az appservice plan create --name recruitment-plan --resource-group recruitment-rg --location westeurope --sku FREE --is-linux

# If that fails, try Southeast Asia
az group create --name recruitment-rg --location southeastasia
az appservice plan create --name recruitment-plan --resource-group recruitment-rg --location southeastasia --sku FREE --is-linux
```

**Note:** If you change regions, you'll need to recreate the resource group in that region first.

---

## Solution 3: Use Azure Container Apps (Alternative)

If App Service quota is taking too long, you can use Azure Container Apps instead (different quota):

```bash
# Install Container Apps extension
az extension add --name containerapp

# Create Container Apps environment
az containerapp env create \
  --name recruitment-env \
  --resource-group recruitment-rg \
  --location eastus

# Create the app (we'll need to build a container first)
```

This is more complex but might have quota available.

---

## Solution 4: Use Different Azure Service

### Option A: Azure Static Web Apps (for frontend) + Azure Functions (for backend)
- Different quota limits
- Might be available immediately

### Option B: Use Railway or Render Instead
If Azure quota is taking too long, consider:
- **Railway**: [railway.app](https://railway.app) - Easy deployment, $5 free credit
- **Render**: [render.com](https://render.com) - Free tier available

See `DEPLOYMENT.md` for instructions on these platforms.

---

## What to Do Right Now

1. **Request quota increase** (Solution 1) - Do this first!
2. **While waiting**, try different regions (Solution 2)
3. **If urgent**, consider Railway/Render (Solution 4, Option B)

---

## Check Quota Status

After requesting, check status:
```bash
az vm list-usage --location eastus --output table
```

Or in portal: Subscriptions → Usage + quotas → App Service plans

---

## Why This Happens

New Azure accounts (especially free tier) have strict quotas to prevent abuse. Once you verify your account and request increases, you'll get approved. It's a one-time process.

---

## Quick Status Check

Run this to see what quotas you have:
```bash
az account show --query "{Subscription:name, ID:id}" -o table
```

Then check quotas:
```bash
az vm list-usage --location eastus -o table | grep -i "app\|service"
```

