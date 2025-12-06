# Azure Deployment Guide - Backend API

This guide walks you through deploying the Recruitment API backend to Azure App Service.

## Prerequisites

- Azure account ([azure.com](https://azure.com) - free tier available)
- Azure CLI installed ([install guide](https://learn.microsoft.com/en-us/cli/azure/install-azure-cli))
- .NET 8 SDK installed
- Git installed

## Step 1: Install Azure CLI (if not already installed)

### macOS:
```bash
brew install azure-cli
```

### Windows:
Download from [Microsoft](https://aka.ms/installazurecliwindows)

### Linux:
```bash
curl -sL https://aka.ms/InstallAzureCLIDeb | sudo bash
```

## Step 2: Login to Azure

```bash
az login
```

This will open a browser window for authentication.

## Step 3: Create Resource Group

```bash
az group create --name recruitment-rg --location eastus
```

**Note**: You can change `eastus` to any Azure region:
- `westus2` (US West)
- `westeurope` (Europe)
- `southeastasia` (Asia)
- etc.

## Step 4: Create MySQL Database

### Option A: Azure Database for MySQL (Flexible Server) - Recommended

```bash
# Create MySQL server
az mysql flexible-server create \
  --resource-group recruitment-rg \
  --name recruitment-mysql \
  --location eastus \
  --admin-user adminuser \
  --admin-password YourSecurePassword123! \
  --sku-name Standard_B1ms \
  --tier Burstable \
  --version 8.0.21 \
  --storage-size 32 \
  --public-access 0.0.0.0

# Create database
az mysql flexible-server db create \
  --resource-group recruitment-rg \
  --server-name recruitment-mysql \
  --database-name RecruitmentDB
```

**Note**: Replace `YourSecurePassword123!` with a strong password. Save this password!

### Option B: Azure Database for MySQL (Single Server) - Legacy

```bash
az mysql server create \
  --resource-group recruitment-rg \
  --name recruitment-mysql \
  --location eastus \
  --admin-user adminuser \
  --admin-password YourSecurePassword123! \
  --sku-name B_Gen5_1 \
  --version 8.0

az mysql db create \
  --resource-group recruitment-rg \
  --server-name recruitment-mysql \
  --name RecruitmentDB
```

### Get Connection String

After creating the database, get the connection details:

```bash
# For Flexible Server
az mysql flexible-server show \
  --resource-group recruitment-rg \
  --name recruitment-mysql \
  --query "{FQDN:fullyQualifiedDomainName, AdminUser:administratorLogin}" \
  --output table

# Connection string format:
# Server=recruitment-mysql.mysql.database.azure.com;Database=RecruitmentDB;User=adminuser;Password=YourSecurePassword123!;Port=3306;SslMode=Required;
```

## Step 5: Create App Service Plan

```bash
az appservice plan create \
  --name recruitment-plan \
  --resource-group recruitment-rg \
  --location eastus \
  --sku B1 \
  --is-linux
```

**SKU Options**:
- `F1` - Free tier (limited, for testing)
- `B1` - Basic tier (~$13/month)
- `S1` - Standard tier (~$70/month, better performance)

## Step 6: Create Web App

```bash
az webapp create \
  --name recruitment-api \
  --resource-group recruitment-rg \
  --plan recruitment-plan \
  --runtime "DOTNET|8.0"
```

**Note**: The app name must be globally unique. If `recruitment-api` is taken, try:
- `recruitment-api-[yourname]`
- `recruitment-api-[random-number]`

## Step 7: Configure Environment Variables

### Generate JWT Secret

```bash
# Generate a random secret (32+ characters)
openssl rand -base64 32
```

### Set All Environment Variables

```bash
# Replace the connection string with your actual MySQL connection string
az webapp config appsettings set \
  --name recruitment-api \
  --resource-group recruitment-rg \
  --settings \
    ConnectionStrings__DefaultConnection="Server=recruitment-mysql.mysql.database.azure.com;Database=RecruitmentDB;User=adminuser;Password=YourSecurePassword123!;Port=3306;SslMode=Required;" \
    Jwt__Secret="YOUR_GENERATED_JWT_SECRET_HERE" \
    Jwt__Issuer="RecruitmentAPI" \
    Jwt__Audience="RecruitmentClient" \
    OpenAI__ApiKey="sk-your-openai-api-key-here" \
    ASPNETCORE_ENVIRONMENT="Production" \
    VideoStorage__Path="/home/site/wwwroot/wwwroot/videos"
```

**Important**: 
- Replace `YOUR_GENERATED_JWT_SECRET_HERE` with the secret from Step 7
- Replace `sk-your-openai-api-key-here` with your actual OpenAI API key
- Update the connection string with your actual MySQL server details

### Configure CORS (after frontend deployment)

Once you have your frontend URLs, add them:

```bash
az webapp config appsettings set \
  --name recruitment-api \
  --resource-group recruitment-rg \
  --settings \
    Cors__AllowedOrigins__0="https://your-recruiter-dashboard.vercel.app" \
    Cors__AllowedOrigins__1="https://your-candidate-interview.vercel.app"
```

## Step 8: Configure App Settings

### Enable Always On (recommended)

```bash
az webapp config set \
  --name recruitment-api \
  --resource-group recruitment-rg \
  --always-on true
```

### Configure HTTPS Only

```bash
az webapp update \
  --name recruitment-api \
  --resource-group recruitment-rg \
  --https-only true
```

### Set .NET Version

```bash
az webapp config set \
  --name recruitment-api \
  --resource-group recruitment-rg \
  --net-framework-version "v8.0"
```

## Step 9: Deploy the Application

### Option A: Deploy from Local Machine (Quick)

```bash
cd backend/Recruitment.API

# Build and publish
dotnet publish -c Release -o ./publish

# Deploy using Azure CLI
az webapp deployment source config-zip \
  --resource-group recruitment-rg \
  --name recruitment-api \
  --src ./publish.zip

# Or use the publish folder directly
cd publish
zip -r ../publish.zip .
cd ..
az webapp deployment source config-zip \
  --resource-group recruitment-rg \
  --name recruitment-api \
  --src ./publish.zip
```

### Option B: Deploy from GitHub (Recommended for CI/CD)

1. **Push code to GitHub** (if not already done)

2. **Configure deployment from GitHub**:
```bash
az webapp deployment source config \
  --name recruitment-api \
  --resource-group recruitment-rg \
  --repo-url https://github.com/yourusername/your-repo \
  --branch main \
  --manual-integration
```

3. **Set the project path**:
```bash
az webapp config appsettings set \
  --name recruitment-api \
  --resource-group recruitment-rg \
  --settings \
    SCM_DO_BUILD_DURING_DEPLOYMENT=true \
    PROJECT="backend/Recruitment.API/Recruitment.API.csproj"
```

### Option C: Deploy using Visual Studio

1. Right-click on `Recruitment.API` project
2. Select "Publish"
3. Choose "Azure" → "Azure App Service (Linux)"
4. Select your app service
5. Click "Publish"

## Step 10: Run Database Migrations

### Option A: Using Azure Cloud Shell

1. Go to [Azure Portal](https://portal.azure.com)
2. Open Cloud Shell (top bar)
3. Run:

```bash
# Install .NET SDK in Cloud Shell
curl -sSL https://dot.net/v1/dotnet-install.sh | bash /dev/stdin --channel 8.0

# Clone your repo (or upload migration files)
git clone https://github.com/yourusername/your-repo.git
cd your-repo

# Run migrations
cd backend/Recruitment.Infrastructure
export PATH="$PATH:$HOME/.dotnet"
dotnet ef database update --startup-project ../Recruitment.API/Recruitment.API.csproj \
  --connection "Server=recruitment-mysql.mysql.database.azure.com;Database=RecruitmentDB;User=adminuser;Password=YourSecurePassword123!;Port=3306;SslMode=Required;"
```

### Option B: Using Local Machine

```bash
# Set connection string temporarily
export ConnectionStrings__DefaultConnection="Server=recruitment-mysql.mysql.database.azure.com;Database=RecruitmentDB;User=adminuser;Password=YourSecurePassword123!;Port=3306;SslMode=Required;"

# Run migrations
cd backend/Recruitment.Infrastructure
dotnet ef database update --startup-project ../Recruitment.API/Recruitment.API.csproj
```

### Option C: Using Azure App Service SSH

```bash
# Enable SSH
az webapp ssh \
  --name recruitment-api \
  --resource-group recruitment-rg

# Then in the SSH session, you can run commands
```

## Step 11: Verify Deployment

### Check App Status

```bash
az webapp show \
  --name recruitment-api \
  --resource-group recruitment-rg \
  --query state
```

### Get App URL

```bash
az webapp show \
  --name recruitment-api \
  --resource-group recruitment-rg \
  --query defaultHostName \
  --output tsv
```

### Test the API

```bash
# Get the URL
APP_URL=$(az webapp show --name recruitment-api --resource-group recruitment-rg --query defaultHostName --output tsv)

# Test health endpoint (if you have one) or root
curl https://$APP_URL

# Test API endpoint
curl https://$APP_URL/api/jobs
```

## Step 12: Configure Logging (Optional)

### Enable Application Logging

```bash
az webapp log config \
  --name recruitment-api \
  --resource-group recruitment-rg \
  --application-logging filesystem \
  --level information
```

### View Logs

```bash
az webapp log tail \
  --name recruitment-api \
  --resource-group recruitment-rg
```

## Step 13: Set Up Custom Domain (Optional)

```bash
# Add custom domain
az webapp config hostname add \
  --webapp-name recruitment-api \
  --resource-group recruitment-rg \
  --hostname api.yourdomain.com

# Get verification ID
az webapp config hostname show \
  --webapp-name recruitment-api \
  --resource-group recruitment-rg \
  --hostname api.yourdomain.com
```

Then add the verification record to your DNS provider.

## Step 14: Configure Scaling (Optional)

### Auto-scaling

```bash
az monitor autoscale create \
  --name recruitment-autoscale \
  --resource-group recruitment-rg \
  --resource /subscriptions/{subscription-id}/resourceGroups/recruitment-rg/providers/Microsoft.Web/serverfarms/recruitment-plan \
  --min-count 1 \
  --max-count 3 \
  --count 1
```

## Troubleshooting

### App Not Starting

1. **Check logs**:
```bash
az webapp log tail --name recruitment-api --resource-group recruitment-rg
```

2. **Check application settings**:
```bash
az webapp config appsettings list --name recruitment-api --resource-group recruitment-rg
```

### Database Connection Issues

1. **Check firewall rules**:
```bash
# Allow Azure services
az mysql flexible-server firewall-rule create \
  --resource-group recruitment-rg \
  --name recruitment-mysql \
  --rule-name AllowAzureServices \
  --start-ip-address 0.0.0.0 \
  --end-ip-address 0.0.0.0
```

2. **Verify connection string** format and credentials

### 500 Errors

- Check application logs
- Verify all environment variables are set
- Check database migrations ran successfully
- Verify OpenAI API key is valid

### View Detailed Logs

```bash
# Stream logs
az webapp log tail --name recruitment-api --resource-group recruitment-rg

# Download logs
az webapp log download \
  --name recruitment-api \
  --resource-group recruitment-rg \
  --log-file app-logs.zip
```

## Cost Estimation

### Free Tier (F1)
- **App Service**: Free (with limitations)
- **Database**: Not available on free tier
- **Total**: ~$0 (but very limited)

### Basic Tier (B1)
- **App Service Plan**: ~$13/month
- **MySQL Flexible Server (B1ms)**: ~$12/month
- **Total**: ~$25/month

### Standard Tier (S1)
- **App Service Plan**: ~$70/month
- **MySQL Flexible Server (B2s)**: ~$24/month
- **Total**: ~$94/month

## Quick Reference Commands

```bash
# Get app URL
az webapp show --name recruitment-api --resource-group recruitment-rg --query defaultHostName -o tsv

# Restart app
az webapp restart --name recruitment-api --resource-group recruitment-rg

# Stop app
az webapp stop --name recruitment-api --resource-group recruitment-rg

# Start app
az webapp start --name recruitment-api --resource-group recruitment-rg

# Delete everything (careful!)
az group delete --name recruitment-rg --yes
```

## Next Steps

After backend is deployed:

1. **Note your backend URL**: `https://recruitment-api.azurewebsites.net`
2. **Deploy frontends** to Vercel with `VITE_API_URL=https://recruitment-api.azurewebsites.net/api`
3. **Update CORS** with your frontend URLs
4. **Test the full flow** end-to-end

## Support

- [Azure App Service Documentation](https://learn.microsoft.com/en-us/azure/app-service/)
- [Azure CLI Reference](https://learn.microsoft.com/en-us/cli/azure/)
- [Azure Portal](https://portal.azure.com)

