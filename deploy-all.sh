#!/bin/bash

# Complete Automated Deployment - Backend + Frontends
# Run: ./deploy-all.sh

set -e

echo "=== Complete Automated Deployment ==="
echo ""

# Deploy backend
echo "Step 1: Deploying Backend..."
./deploy.sh

# Get backend URL
read -p "Enter your Railway backend URL (from above): " BACKEND_URL

# Deploy frontends
echo ""
echo "Step 2: Deploying Frontends..."
./deploy-frontends.sh "$BACKEND_URL"

echo ""
echo "=== All Deployments Complete! ==="

