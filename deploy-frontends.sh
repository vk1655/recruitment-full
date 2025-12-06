#!/bin/bash

# Automated Vercel Frontend Deployment
# Run: ./deploy-frontends.sh

set -e

RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
NC='\033[0m'

echo -e "${GREEN}=== Automated Vercel Frontend Deployment ===${NC}\n"

# Check prerequisites
if ! command -v vercel &> /dev/null; then
    echo -e "${YELLOW}Installing Vercel CLI...${NC}"
    npm install -g vercel
fi

# Get API URL
read -p "Backend API URL (e.g., https://recruitment-api.up.railway.app): " API_URL
API_URL=${API_URL%/}
API_URL="$API_URL/api"

echo -e "\n${YELLOW}Deploying Recruiter Dashboard...${NC}"
cd /Users/vamsikothapalli/Desktop/recruitment/frontend/recruiter-dashboard

# Login to Vercel
vercel login || echo "Already logged in"

# Deploy
vercel --prod --yes -e VITE_API_URL="$API_URL" || {
    echo -e "${YELLOW}Deploying with interactive setup...${NC}"
    vercel --prod -e VITE_API_URL="$API_URL"
}

RECRUITER_URL=$(vercel ls --prod | grep recruiter-dashboard | awk '{print $2}' | head -1 || echo "")

echo -e "${GREEN}✓ Recruiter Dashboard deployed${NC}\n"

echo -e "${YELLOW}Deploying Candidate Interview...${NC}"
cd ../candidate-interview

# Deploy
vercel --prod --yes -e VITE_API_URL="$API_URL" || {
    echo -e "${YELLOW}Deploying with interactive setup...${NC}"
    vercel --prod -e VITE_API_URL="$API_URL"
}

CANDIDATE_URL=$(vercel ls --prod | grep candidate-interview | awk '{print $2}' | head -1 || echo "")

echo -e "${GREEN}✓ Candidate Interview deployed${NC}\n"

# Summary
echo -e "\n${GREEN}=== Frontend Deployment Complete ===${NC}\n"
echo "Recruiter Dashboard: $RECRUITER_URL"
echo "Candidate Interview: $CANDIDATE_URL"
echo ""
echo -e "${YELLOW}Update CORS in Railway:${NC}"
echo "railway variables set Cors__AllowedOrigins__0=$RECRUITER_URL"
echo "railway variables set Cors__AllowedOrigins__1=$CANDIDATE_URL"

