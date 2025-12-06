#!/bin/bash

# Azure Deployment Script for Recruitment API
# Usage: ./deploy-azure.sh

set -e

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

echo -e "${GREEN}Azure Deployment Script for Recruitment API${NC}\n"

# Check if Azure CLI is installed
if ! command -v az &> /dev/null; then
    echo -e "${RED}Azure CLI is not installed. Please install it first.${NC}"
    echo "Visit: https://learn.microsoft.com/en-us/cli/azure/install-azure-cli"
    exit 1
fi

# Check if logged in
echo -e "${YELLOW}Checking Azure login status...${NC}"
if ! az account show &> /dev/null; then
    echo -e "${YELLOW}Not logged in. Please login...${NC}"
    az login
fi

# Configuration
RESOURCE_GROUP="recruitment-rg"
LOCATION="eastus"
APP_SERVICE_PLAN="recruitment-plan"
WEB_APP_NAME="recruitment-api"
MYSQL_SERVER_NAME="recruitment-mysql"
DATABASE_NAME="RecruitmentDB"
ADMIN_USER="adminuser"

# Prompt for values
read -p "Enter MySQL admin password (min 8 chars, mix of upper, lower, numbers, special): " MYSQL_PASSWORD
read -p "Enter JWT Secret (or press Enter to generate): " JWT_SECRET
read -p "Enter OpenAI API Key: " OPENAI_KEY

# Generate JWT secret if not provided
if [ -z "$JWT_SECRET" ]; then
    if command -v openssl &> /dev/null; then
        JWT_SECRET=$(openssl rand -base64 32)
        echo -e "${GREEN}Generated JWT Secret${NC}"
    else
        echo -e "${RED}OpenSSL not found. Please provide JWT Secret manually.${NC}"
        exit 1
    fi
fi

echo -e "\n${YELLOW}Configuration:${NC}"
echo "Resource Group: $RESOURCE_GROUP"
echo "Location: $LOCATION"
echo "Web App Name: $WEB_APP_NAME"
echo "MySQL Server: $MYSQL_SERVER_NAME"
echo ""

read -p "Continue with deployment? (y/n): " -n 1 -r
echo
if [[ ! $REPLY =~ ^[Yy]$ ]]; then
    exit 1
fi

# Step 1: Create Resource Group
echo -e "\n${GREEN}Step 1: Creating resource group...${NC}"
az group create --name $RESOURCE_GROUP --location $LOCATION || echo "Resource group already exists"

# Step 2: Create App Service Plan
echo -e "\n${GREEN}Step 2: Creating App Service plan...${NC}"
az appservice plan create \
    --name $APP_SERVICE_PLAN \
    --resource-group $RESOURCE_GROUP \
    --location $LOCATION \
    --sku B1 \
    --is-linux || echo "App Service plan already exists"

# Step 3: Create Web App
echo -e "\n${GREEN}Step 3: Creating Web App...${NC}"
az webapp create \
    --name $WEB_APP_NAME \
    --resource-group $RESOURCE_GROUP \
    --plan $APP_SERVICE_PLAN \
    --runtime "DOTNET|8.0" || echo "Web App already exists"

# Step 4: Create MySQL Server
echo -e "\n${GREEN}Step 4: Creating MySQL server...${NC}"
az mysql flexible-server create \
    --resource-group $RESOURCE_GROUP \
    --name $MYSQL_SERVER_NAME \
    --location $LOCATION \
    --admin-user $ADMIN_USER \
    --admin-password "$MYSQL_PASSWORD" \
    --sku-name Standard_B1ms \
    --tier Burstable \
    --version 8.0.21 \
    --storage-size 32 \
    --public-access 0.0.0.0 || echo "MySQL server already exists"

# Step 5: Create Database
echo -e "\n${GREEN}Step 5: Creating database...${NC}"
az mysql flexible-server db create \
    --resource-group $RESOURCE_GROUP \
    --server-name $MYSQL_SERVER_NAME \
    --database-name $DATABASE_NAME || echo "Database already exists"

# Step 6: Get MySQL FQDN
echo -e "\n${GREEN}Step 6: Getting MySQL connection details...${NC}"
MYSQL_FQDN=$(az mysql flexible-server show \
    --resource-group $RESOURCE_GROUP \
    --name $MYSQL_SERVER_NAME \
    --query fullyQualifiedDomainName -o tsv)

CONNECTION_STRING="Server=$MYSQL_FQDN;Database=$DATABASE_NAME;User=$ADMIN_USER;Password=$MYSQL_PASSWORD;Port=3306;SslMode=Required;"

echo "MySQL FQDN: $MYSQL_FQDN"

# Step 7: Configure Firewall (Allow Azure Services)
echo -e "\n${GREEN}Step 7: Configuring MySQL firewall...${NC}"
az mysql flexible-server firewall-rule create \
    --resource-group $RESOURCE_GROUP \
    --name $MYSQL_SERVER_NAME \
    --rule-name AllowAzureServices \
    --start-ip-address 0.0.0.0 \
    --end-ip-address 0.0.0.0 || echo "Firewall rule already exists"

# Step 8: Configure App Settings
echo -e "\n${GREEN}Step 8: Configuring app settings...${NC}"
az webapp config appsettings set \
    --name $WEB_APP_NAME \
    --resource-group $RESOURCE_GROUP \
    --settings \
    ConnectionStrings__DefaultConnection="$CONNECTION_STRING" \
    Jwt__Secret="$JWT_SECRET" \
    Jwt__Issuer="RecruitmentAPI" \
    Jwt__Audience="RecruitmentClient" \
    OpenAI__ApiKey="$OPENAI_KEY" \
    ASPNETCORE_ENVIRONMENT="Production" \
    VideoStorage__Path="/home/site/wwwroot/wwwroot/videos"

# Step 9: Configure App Service
echo -e "\n${GREEN}Step 9: Configuring App Service...${NC}"
az webapp config set \
    --name $WEB_APP_NAME \
    --resource-group $RESOURCE_GROUP \
    --always-on true \
    --https-only true

# Step 10: Get App URL
echo -e "\n${GREEN}Step 10: Getting deployment URL...${NC}"
APP_URL=$(az webapp show \
    --name $WEB_APP_NAME \
    --resource-group $RESOURCE_GROUP \
    --query defaultHostName -o tsv)

echo -e "\n${GREEN}Deployment Configuration Complete!${NC}\n"
echo -e "${YELLOW}Next Steps:${NC}"
echo "1. Deploy your code:"
echo "   cd Recruitment.API"
echo "   dotnet publish -c Release -o ./publish"
echo "   cd publish && zip -r ../publish.zip . && cd .."
echo "   az webapp deployment source config-zip \\"
echo "     --resource-group $RESOURCE_GROUP \\"
echo "     --name $WEB_APP_NAME \\"
echo "     --src ./publish.zip"
echo ""
echo "2. Run database migrations (see DEPLOY_AZURE.md Step 10)"
echo ""
echo "3. Your API will be available at:"
echo -e "   ${GREEN}https://$APP_URL${NC}"
echo ""
echo -e "${YELLOW}Important Information:${NC}"
echo "MySQL Server: $MYSQL_FQDN"
echo "Database: $DATABASE_NAME"
echo "Admin User: $ADMIN_USER"
echo "JWT Secret: $JWT_SECRET"
echo ""
echo -e "${RED}Save these credentials securely!${NC}"

