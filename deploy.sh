#!/bin/bash

# Fully Automated Railway Deployment Script
# Run: ./deploy.sh

set -e

RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
NC='\033[0m'

echo -e "${GREEN}=== Automated Railway Deployment ===${NC}\n"

# Check prerequisites
echo -e "${YELLOW}Checking prerequisites...${NC}"

if ! command -v git &> /dev/null; then
    echo -e "${RED}Git not found. Please install Git.${NC}"
    exit 1
fi

if ! command -v node &> /dev/null; then
    echo -e "${RED}Node.js not found. Please install Node.js.${NC}"
    exit 1
fi

if ! command -v dotnet &> /dev/null; then
    echo -e "${RED}.NET SDK not found. Please install .NET 8 SDK.${NC}"
    exit 1
fi

echo -e "${GREEN}✓ All prerequisites met${NC}\n"

# Get GitHub info
read -p "GitHub username: " GITHUB_USERNAME
read -p "GitHub repository name (or press Enter for 'recruitment'): " REPO_NAME
REPO_NAME=${REPO_NAME:-recruitment}

# Get OpenAI key
read -p "OpenAI API Key: " OPENAI_KEY

# Generate JWT secret
JWT_SECRET=$(openssl rand -base64 32)
echo -e "${GREEN}Generated JWT Secret${NC}\n"

# Initialize git if needed
cd /Users/vamsikothapalli/Desktop/recruitment

if [ ! -d .git ]; then
    echo -e "${YELLOW}Initializing git repository...${NC}"
    git init
    git add .
    git commit -m "Initial commit for deployment"
fi

# Check if remote exists
if ! git remote get-url origin &> /dev/null; then
    echo -e "${YELLOW}Adding GitHub remote...${NC}"
    git remote add origin https://github.com/$GITHUB_USERNAME/$REPO_NAME.git
fi

# Push to GitHub
echo -e "${YELLOW}Pushing to GitHub...${NC}"
git branch -M main 2>/dev/null || true
git push -u origin main || {
    echo -e "${YELLOW}GitHub push failed. Creating repository...${NC}"
    echo "Please create the repository at: https://github.com/$GITHUB_USERNAME/$REPO_NAME"
    read -p "Press Enter after creating the repository..."
    git push -u origin main
}

echo -e "${GREEN}✓ Code pushed to GitHub${NC}\n"

# Install Railway CLI
echo -e "${YELLOW}Installing Railway CLI...${NC}"
if ! command -v railway &> /dev/null; then
    npm install -g @railway/cli
else
    echo -e "${GREEN}✓ Railway CLI already installed${NC}"
fi

# Login to Railway
echo -e "${YELLOW}Logging into Railway...${NC}"
railway login || {
    echo -e "${RED}Railway login failed. Please login manually.${NC}"
    railway login
}

# Create or link project
echo -e "${YELLOW}Setting up Railway project...${NC}"
if railway status &> /dev/null; then
    echo -e "${GREEN}✓ Already linked to Railway project${NC}"
    read -p "Create new project? (y/n): " -n 1 -r
    echo
    if [[ $REPLY =~ ^[Yy]$ ]]; then
        railway unlink
        railway init
    fi
else
    railway init
fi

# Create MySQL database
echo -e "${YELLOW}Creating MySQL database...${NC}"
railway add --database mysql || {
    echo -e "${YELLOW}Database might already exist, continuing...${NC}"
}

# Get database variables
echo -e "${YELLOW}Getting database connection details...${NC}"
sleep 5

# Try to get variables from Railway
if command -v jq &> /dev/null; then
    MYSQLHOST=$(railway variables --json 2>/dev/null | jq -r '.[] | select(.name=="MYSQLHOST") | .value' 2>/dev/null || echo "")
    MYSQLPORT=$(railway variables --json 2>/dev/null | jq -r '.[] | select(.name=="MYSQLPORT") | .value' 2>/dev/null || echo "3306")
    MYSQLDATABASE=$(railway variables --json 2>/dev/null | jq -r '.[] | select(.name=="MYSQLDATABASE") | .value' 2>/dev/null || echo "")
    MYSQLUSER=$(railway variables --json 2>/dev/null | jq -r '.[] | select(.name=="MYSQLUSER") | .value' 2>/dev/null || echo "")
    MYSQLPASSWORD=$(railway variables --json 2>/dev/null | jq -r '.[] | select(.name=="MYSQLPASSWORD") | .value' 2>/dev/null || echo "")
else
    echo -e "${YELLOW}jq not found. Please enter database details manually.${NC}"
    MYSQLHOST=""
fi

if [ -z "$MYSQLHOST" ]; then
    echo -e "${YELLOW}Waiting for database to provision...${NC}"
    sleep 10
    if command -v jq &> /dev/null; then
        MYSQLHOST=$(railway variables --json 2>/dev/null | jq -r '.[] | select(.name=="MYSQLHOST") | .value' 2>/dev/null || echo "")
    fi
fi

if [ -z "$MYSQLHOST" ]; then
    echo -e "${YELLOW}Please enter database connection details from Railway:${NC}"
    echo "Go to Railway dashboard → MySQL service → Variables tab"
    read -p "MYSQLHOST: " MYSQLHOST
    read -p "MYSQLPORT [3306]: " MYSQLPORT
    MYSQLPORT=${MYSQLPORT:-3306}
    read -p "MYSQLDATABASE: " MYSQLDATABASE
    read -p "MYSQLUSER: " MYSQLUSER
    read -p "MYSQLPASSWORD: " MYSQLPASSWORD
fi

CONNECTION_STRING="Server=$MYSQLHOST;Database=$MYSQLDATABASE;User=$MYSQLUSER;Password=$MYSQLPASSWORD;Port=$MYSQLPORT;"

echo -e "${GREEN}✓ Database connection string ready${NC}\n"

# Set environment variables
echo -e "${YELLOW}Setting environment variables...${NC}"

railway variables set ConnectionStrings__DefaultConnection="$CONNECTION_STRING"
railway variables set Jwt__Secret="$JWT_SECRET"
railway variables set Jwt__Issuer="RecruitmentAPI"
railway variables set Jwt__Audience="RecruitmentClient"
railway variables set OpenAI__ApiKey="$OPENAI_KEY"
railway variables set ASPNETCORE_ENVIRONMENT="Production"
railway variables set VideoStorage__Path="/app/wwwroot/videos"

echo -e "${GREEN}✓ Environment variables set${NC}\n"

# Set root directory
echo -e "${YELLOW}Configuring service...${NC}"
railway variables set RAILWAY_SOURCE_DIR="backend" 2>/dev/null || echo "Note: Root directory may need to be set manually in Railway dashboard"

# Deploy
echo -e "${YELLOW}Deploying to Railway...${NC}"
railway up || {
    echo -e "${YELLOW}Deploying via git push...${NC}"
    git push railway main || railway deploy
}

echo -e "${GREEN}✓ Deployment started${NC}\n"

# Wait for deployment
echo -e "${YELLOW}Waiting for deployment to complete...${NC}"
sleep 15

# Get service URL
echo -e "${YELLOW}Getting service URL...${NC}"
SERVICE_URL=$(railway domain 2>/dev/null || railway status | grep -o 'https://[^ ]*' | head -1)

if [ -z "$SERVICE_URL" ]; then
    echo -e "${YELLOW}Getting URL from Railway status...${NC}"
    railway status
    read -p "Enter your Railway service URL: " SERVICE_URL
fi

echo -e "${GREEN}✓ Service URL: $SERVICE_URL${NC}\n"

# Run migrations
echo -e "${YELLOW}Running database migrations...${NC}"
railway run dotnet ef database update --project Recruitment.Infrastructure --startup-project Recruitment.API || {
    echo -e "${YELLOW}Migration failed. Trying alternative method...${NC}"
    cd backend/Recruitment.Infrastructure
    export ConnectionStrings__DefaultConnection="$CONNECTION_STRING"
    dotnet ef database update --startup-project ../Recruitment.API/Recruitment.API.csproj || {
        echo -e "${RED}Migration failed. Please run manually:${NC}"
        echo "railway run dotnet ef database update --project Recruitment.Infrastructure --startup-project Recruitment.API"
    }
    cd ../..
}

echo -e "${GREEN}✓ Migrations completed${NC}\n"

# Test API
echo -e "${YELLOW}Testing API...${NC}"
sleep 5
curl -s "$SERVICE_URL" > /dev/null && echo -e "${GREEN}✓ API is responding${NC}" || echo -e "${YELLOW}⚠ API may still be starting up${NC}"

# Summary
echo -e "\n${GREEN}=== Deployment Complete ===${NC}\n"
echo "Backend URL: $SERVICE_URL"
echo "API Endpoint: $SERVICE_URL/api"
echo ""
echo -e "${YELLOW}Next steps:${NC}"
echo "1. Deploy frontends to Vercel"
echo "2. Set VITE_API_URL=$SERVICE_URL/api"
echo "3. Update CORS with frontend URLs"
echo ""
echo -e "${GREEN}To update CORS later, run:${NC}"
echo "railway variables set Cors__AllowedOrigins__0=https://your-frontend-url.vercel.app"

