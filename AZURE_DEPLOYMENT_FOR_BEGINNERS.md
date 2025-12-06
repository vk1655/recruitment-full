# Azure Deployment Guide - Complete Beginner's Tutorial

This guide assumes you know nothing about deployment. We'll go step by step.

## What We're Doing

We're going to put your backend API on the internet so your frontend apps can use it. Think of it like:
- **Your computer** = Your house (local development)
- **Azure** = A public building on the internet (where everyone can access it)

---

## Step 1: Create an Azure Account

1. Go to [https://azure.microsoft.com/free/](https://azure.microsoft.com/free/)
2. Click "Start free"
3. Sign in with your Microsoft account (or create one)
4. You'll need a credit card, but Azure gives you $200 free credit for 30 days
5. Complete the signup process

**Wait for account verification** (usually takes a few minutes)

---

## Step 2: Install Azure CLI (Command Line Tool)

Azure CLI is a tool that lets you control Azure from your terminal.

### On Mac:

1. Open Terminal (search "Terminal" in Spotlight)
2. Copy and paste this command:
   ```bash
   brew install azure-cli
   ```
3. If you get "command not found: brew", install Homebrew first:
   ```bash
   /bin/bash -c "$(curl -fsSL https://raw.githubusercontent.com/Homebrew/install/HEAD/install.sh)"
   ```
4. Wait for installation to finish (takes a few minutes)

### On Windows:

1. Download from: [https://aka.ms/installazurecliwindows](https://aka.ms/installazurecliwindows)
2. Run the installer
3. Follow the installation wizard

### On Linux:

```bash
curl -sL https://aka.ms/InstallAzureCLIDeb | sudo bash
```

### Verify Installation:

Open Terminal and type:
```bash
az --version
```

You should see version information. If you see an error, the installation didn't work.

---

## Step 3: Login to Azure

1. Open Terminal
2. Type this command:
   ```bash
   az login
   ```
3. A browser window will open
4. Sign in with your Azure account
5. Close the browser and go back to Terminal
6. You should see a message like "You have logged in"

**Verify you're logged in:**
```bash
az account show
```

You should see your account information.

---

## Step 4: Choose Your App Name

Your app needs a unique name that no one else has used. Think of something like:
- `recruitment-api-johnsmith`
- `recruitment-api-2024`
- `my-recruitment-api`

**Write down your chosen name here:** _________________________

We'll call it `YOUR_APP_NAME` in the commands below. Replace it with your actual name.

---

## Step 5: Create Everything on Azure (Copy-Paste These Commands)

Open Terminal and run these commands **one at a time**. Wait for each to finish before running the next.

### 5.1: Create a Resource Group (Like a Folder)

```bash
az group create --name recruitment-rg --location eastus
```

**What this does:** Creates a "folder" in Azure to organize your resources.

**Expected output:** You'll see JSON with `"provisioningState": "Succeeded"`

---

### 5.2: Create App Service Plan (Like a Server)

**Important:** New Azure accounts often have quota limits. We'll use the Free tier (F1) which doesn't require quota approval.

```bash
az appservice plan create --name recruitment-plan --resource-group recruitment-rg --location eastus --sku FREE --is-linux
```

**What this does:** Creates a "server" to run your app. FREE tier is free but has some limitations (app may sleep after inactivity).

**If you get a quota error:** See the troubleshooting section below for how to request quota increase, or continue with FREE tier.

**Expected output:** JSON with provisioning state "Succeeded"

**Note:** This takes 1-2 minutes. Be patient!

**Want to upgrade later?** After your account is approved, you can change the plan to B1 for better performance.

---

### 5.3: Create the Web App

Replace `YOUR_APP_NAME` with the name you chose in Step 4:

```bash
az webapp create --name YOUR_APP_NAME --resource-group recruitment-rg --plan recruitment-plan --runtime "DOTNET|8.0"
```

**What this does:** Creates the actual web application.

**Expected output:** JSON with your app URL

**If you get an error:** The name is taken. Try a different name.

---

### 5.4: Create MySQL Database Server

```bash
az mysql flexible-server create --resource-group recruitment-rg --name recruitment-mysql --location eastus --admin-user adminuser --admin-password "MySecurePass123!" --sku-name Standard_B1ms --tier Burstable --version 8.0.21 --storage-size 32 --public-access 0.0.0.0
```

**What this does:** Creates a database server to store your data.

**Important:** 
- Replace `MySecurePass123!` with a strong password (at least 8 characters, mix of letters, numbers, symbols)
- **Write down this password!** You'll need it later.

**Expected output:** Takes 3-5 minutes. You'll see JSON when done.

---

### 5.5: Create the Database

```bash
az mysql flexible-server db create --resource-group recruitment-rg --server-name recruitment-mysql --database-name RecruitmentDB
```

**What this does:** Creates the actual database inside the server.

**Expected output:** JSON with database info

---

### 5.6: Allow Azure Services to Access Database

```bash
az mysql flexible-server firewall-rule create --resource-group recruitment-rg --name recruitment-mysql --rule-name AllowAzureServices --start-ip-address 0.0.0.0 --end-ip-address 0.0.0.0
```

**What this does:** Allows your app to connect to the database.

---

## Step 6: Get Your Database Connection Info

Run this command:

```bash
az mysql flexible-server show --resource-group recruitment-rg --name recruitment-mysql --query "{Server:fullyQualifiedDomainName, AdminUser:administratorLogin}" --output table
```

**Write down:**
- **Server:** _________________________
- **Admin User:** adminuser
- **Password:** (the one you set in step 5.4)

---

## Step 7: Generate a JWT Secret

This is a password for your authentication system.

### On Mac/Linux:

```bash
openssl rand -base64 32
```

Copy the output (it's a long random string).

### On Windows (PowerShell):

```powershell
-join ((48..57) + (65..90) + (97..122) | Get-Random -Count 32 | % {[char]$_})
```

Or use an online generator: [https://www.lastpass.com/features/password-generator](https://www.lastpass.com/features/password-generator) (set length to 32)

**Write down your JWT Secret:** _________________________

---

## Step 8: Get Your OpenAI API Key

1. Go to [https://platform.openai.com/api-keys](https://platform.openai.com/api-keys)
2. Sign in or create an account
3. Click "Create new secret key"
4. Copy the key (starts with `sk-`)
5. **Write it down immediately** - you can't see it again!

**Write down your OpenAI Key:** _________________________

---

## Step 9: Configure Your App Settings

Now we'll tell your app where the database is and give it the keys it needs.

**Replace these values in the command below:**
- `YOUR_APP_NAME` - Your app name from Step 4
- `YOUR_MYSQL_SERVER` - The server name from Step 6 (ends with `.mysql.database.azure.com`)
- `YOUR_MYSQL_PASSWORD` - The password from Step 5.4
- `YOUR_JWT_SECRET` - The secret from Step 7
- `YOUR_OPENAI_KEY` - The key from Step 8

Then copy and paste this ENTIRE command (it's one long command):

```bash
az webapp config appsettings set --name YOUR_APP_NAME --resource-group recruitment-rg --settings ConnectionStrings__DefaultConnection="Server=YOUR_MYSQL_SERVER;Database=RecruitmentDB;User=adminuser;Password=YOUR_MYSQL_PASSWORD;Port=3306;SslMode=Required;" Jwt__Secret="YOUR_JWT_SECRET" Jwt__Issuer="RecruitmentAPI" Jwt__Audience="RecruitmentClient" OpenAI__ApiKey="YOUR_OPENAI_KEY" ASPNETCORE_ENVIRONMENT="Production" VideoStorage__Path="/home/site/wwwroot/wwwroot/videos"
```

**Example** (don't copy this, use your own values):
```bash
az webapp config appsettings set --name recruitment-api-john --resource-group recruitment-rg --settings ConnectionStrings__DefaultConnection="Server=recruitment-mysql.mysql.database.azure.com;Database=RecruitmentDB;User=adminuser;Password=MySecurePass123!;Port=3306;SslMode=Required;" Jwt__Secret="abc123xyz456..." Jwt__Issuer="RecruitmentAPI" Jwt__Audience="RecruitmentClient" OpenAI__ApiKey="sk-proj-..." ASPNETCORE_ENVIRONMENT="Production" VideoStorage__Path="/home/site/wwwroot/wwwroot/videos"
```

**Expected output:** JSON with all your settings

---

## Step 10: Enable HTTPS and Always On

```bash
az webapp config set --name YOUR_APP_NAME --resource-group recruitment-rg --always-on true --https-only true
```

**What this does:** 
- Makes your app always available (doesn't sleep)
- Forces secure HTTPS connections

---

## Step 11: Build Your App for Deployment

1. Open Terminal
2. Navigate to your project:
   ```bash
   cd /Users/vamsikothapalli/Desktop/recruitment/backend/Recruitment.API
   ```
3. Build and publish your app:
   ```bash
   dotnet publish -c Release -o ./publish
   ```
4. Wait for it to finish (takes 1-2 minutes)
5. Create a zip file:
   ```bash
   cd publish
   zip -r ../publish.zip .
   cd ..
   ```

**On Windows**, use this instead of the zip command:
```powershell
Compress-Archive -Path .\publish\* -DestinationPath .\publish.zip
```

---

## Step 12: Deploy Your App to Azure

Replace `YOUR_APP_NAME` with your app name:

```bash
az webapp deployment source config-zip --resource-group recruitment-rg --name YOUR_APP_NAME --src ./publish.zip
```

**What this does:** Uploads your app to Azure.

**Expected output:** JSON with deployment info

**This takes 2-3 minutes.** Be patient!

---

## Step 13: Get Your App URL

```bash
az webapp show --name YOUR_APP_NAME --resource-group recruitment-rg --query defaultHostName --output tsv
```

**Write down your app URL:** https://_________________________

This is your backend API URL!

---

## Step 14: Test Your App

1. Copy your app URL from Step 13
2. Open a browser
3. Go to: `https://YOUR_APP_URL` (replace with your URL)
4. You should see something (even if it's an error page, that means it's working!)

Or test in Terminal:
```bash
curl https://YOUR_APP_URL
```

---

## Step 15: Run Database Migrations

Your database needs tables. Let's create them.

### Option A: Using Your Local Computer (Easier)

1. In Terminal, go to your project:
   ```bash
   cd /Users/vamsikothapalli/Desktop/recruitment/backend/Recruitment.Infrastructure
   ```

2. Set your connection string (replace with YOUR values):
   ```bash
   export ConnectionStrings__DefaultConnection="Server=YOUR_MYSQL_SERVER;Database=RecruitmentDB;User=adminuser;Password=YOUR_MYSQL_PASSWORD;Port=3306;SslMode=Required;"
   ```

3. Run migrations:
   ```bash
   dotnet ef database update --startup-project ../Recruitment.API/Recruitment.API.csproj
   ```

**Expected output:** "Done." or similar success message

### Option B: Using Azure Cloud Shell (If Option A doesn't work)

1. Go to [https://portal.azure.com](https://portal.azure.com)
2. Click the `>_` icon in the top bar (Cloud Shell)
3. Choose "Bash"
4. Install .NET:
   ```bash
   curl -sSL https://dot.net/v1/dotnet-install.sh | bash /dev/stdin --channel 8.0
   export PATH="$PATH:$HOME/.dotnet"
   ```
5. Clone your repo (or upload files):
   ```bash
   git clone YOUR_GITHUB_REPO_URL
   cd YOUR_REPO_NAME/backend/Recruitment.Infrastructure
   ```
6. Run migrations with connection string:
   ```bash
   dotnet ef database update --startup-project ../Recruitment.API/Recruitment.API.csproj --connection "Server=YOUR_MYSQL_SERVER;Database=RecruitmentDB;User=adminuser;Password=YOUR_MYSQL_PASSWORD;Port=3306;SslMode=Required;"
   ```

---

## Step 16: Verify Everything Works

1. **Test your API:**
   ```bash
   curl https://YOUR_APP_URL/api/jobs
   ```
   You should get a response (might be an error about authentication, which is fine - it means the API is working!)

2. **Check logs** (to see if there are any errors):
   ```bash
   az webapp log tail --name YOUR_APP_NAME --resource-group recruitment-rg
   ```
   Press `Ctrl+C` to stop viewing logs

---

## Step 17: Update Your Frontend Apps

Now you need to tell your frontend apps where your backend is.

### For Recruiter Dashboard:

1. When you deploy to Vercel, set this environment variable:
   - **Name:** `VITE_API_URL`
   - **Value:** `https://YOUR_APP_URL/api`

### For Candidate Interview:

1. Same as above - set `VITE_API_URL` to `https://YOUR_APP_URL/api`

---

## Step 18: Update CORS (After Frontend Deployment)

Once your frontends are deployed, you'll get URLs like:
- `https://recruiter-dashboard.vercel.app`
- `https://candidate-interview.vercel.app`

Then run this command (replace with your actual frontend URLs):

```bash
az webapp config appsettings set --name YOUR_APP_NAME --resource-group recruitment-rg --settings Cors__AllowedOrigins__0="https://your-recruiter-dashboard.vercel.app" Cors__AllowedOrigins__1="https://your-candidate-interview.vercel.app"
```

---

## Common Problems & Solutions

### Problem: "Operation cannot be completed without additional quota" (QUOTA ERROR)
**This is the most common issue for new Azure accounts!**

**Quick Solution (Recommended):** Use FREE tier instead:
```bash
az appservice plan create --name recruitment-plan --resource-group recruitment-rg --location eastus --sku FREE --is-linux
```

**Or Request Quota Increase:**
1. Go to [Azure Portal](https://portal.azure.com)
2. Search for "Subscriptions" in the top search bar
3. Click on your subscription
4. Click "Usage + quotas" in the left menu
5. Search for "App Service plans" or "Basic"
6. Click on it and then click "Request increase"
7. Fill out the form (request 1-2 for Basic tier)
8. Wait for approval (usually takes a few hours to 1 day)
9. Then retry the B1 command

**Note:** FREE tier works fine for testing! The app might sleep after 20 minutes of inactivity, but it wakes up when someone visits it.

### Problem: "Name already taken" error
**Solution:** Choose a different app name. Try adding numbers or your name.

### Problem: "Resource group already exists"
**Solution:** That's fine! It means you already created it. Continue to next step.

### Problem: Database connection fails
**Solution:** 
1. Check your password is correct
2. Make sure you ran the firewall rule command (Step 5.6)
3. Verify the server name is correct

### Problem: App shows error page
**Solution:**
1. Check logs: `az webapp log tail --name YOUR_APP_NAME --resource-group recruitment-rg`
2. Make sure all environment variables are set correctly
3. Verify migrations ran successfully

### Problem: "Command not found: az"
**Solution:** Azure CLI isn't installed. Go back to Step 2.

### Problem: "Command not found: dotnet"
**Solution:** .NET SDK isn't installed. Download from [https://dotnet.microsoft.com/download](https://dotnet.microsoft.com/download)

---

## What You've Created

✅ A web app running on Azure  
✅ A MySQL database  
✅ Your API deployed and accessible on the internet  
✅ All configuration set up  

## Next Steps

1. Deploy your frontend apps to Vercel (see DEPLOYMENT.md)
2. Update CORS with frontend URLs
3. Test the complete flow end-to-end

## Cost

- **App Service (B1):** ~$13/month
- **MySQL Database:** ~$12/month
- **Total:** ~$25/month

You can stop/delete everything when you're done testing to avoid charges.

## Delete Everything (When Done Testing)

**Warning:** This deletes everything and stops all charges.

```bash
az group delete --name recruitment-rg --yes
```

---

## Quick Reference

**Your App URL:**
```bash
az webapp show --name YOUR_APP_NAME --resource-group recruitment-rg --query defaultHostName -o tsv
```

**View Logs:**
```bash
az webapp log tail --name YOUR_APP_NAME --resource-group recruitment-rg
```

**Restart App:**
```bash
az webapp restart --name YOUR_APP_NAME --resource-group recruitment-rg
```

**Stop App (to save money):**
```bash
az webapp stop --name YOUR_APP_NAME --resource-group recruitment-rg
```

**Start App:**
```bash
az webapp start --name YOUR_APP_NAME --resource-group recruitment-rg
```

---

## Need Help?

- Azure Portal: [https://portal.azure.com](https://portal.azure.com) - Visual interface to see everything
- Check your resources: Go to portal → Resource Groups → recruitment-rg

Good luck! 🚀

