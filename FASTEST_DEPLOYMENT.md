# Fully Automated Deployment

## One Command Deployment

### Backend Only:
```bash
./deploy.sh
```

### Frontends Only (after backend):
```bash
./deploy-frontends.sh
```

### Everything:
```bash
./deploy-all.sh
```

---

## What the Scripts Do

### `deploy.sh` (Backend)
- Checks prerequisites (git, node, dotnet)
- Pushes code to GitHub
- Installs Railway CLI
- Logs into Railway
- Creates MySQL database
- Sets all environment variables
- Deploys the app
- Runs database migrations
- Tests the API
- Shows you the URL

### `deploy-frontends.sh` (Frontends)
- Installs Vercel CLI
- Deploys recruiter dashboard
- Deploys candidate interview
- Sets VITE_API_URL automatically
- Shows frontend URLs

### `deploy-all.sh` (Complete)
- Runs backend deployment
- Runs frontend deployments
- Complete setup in one go

---

## Manual Steps (If Scripts Don't Work)

### Backend

```bash
# Install Railway CLI
npm install -g @railway/cli

# Login
railway login

# Initialize project
railway init

# Add database
railway add --database mysql

# Set variables (get DB vars first: railway variables)
railway variables set ConnectionStrings__DefaultConnection="Server=HOST;Database=DB;User=USER;Password=PASS;Port=3306;"
railway variables set Jwt__Secret="RecruitmentSuperSecretKey2024ThatIsAtLeast32CharactersLong!"
railway variables set Jwt__Issuer="RecruitmentAPI"
railway variables set Jwt__Audience="RecruitmentClient"
railway variables set OpenAI__ApiKey="sk-your-key"
railway variables set ASPNETCORE_ENVIRONMENT="Production"
railway variables set VideoStorage__Path="/app/wwwroot/videos"

# Deploy
railway up

# Migrations
railway run dotnet ef database update --project Recruitment.Infrastructure --startup-project Recruitment.API

# Get URL
railway domain
```

### Frontends

```bash
# Install Vercel CLI
npm install -g vercel

# Login
vercel login

# Deploy recruiter dashboard
cd frontend/recruiter-dashboard
vercel --prod -e VITE_API_URL="https://your-api.up.railway.app/api"

# Deploy candidate interview
cd ../candidate-interview
vercel --prod -e VITE_API_URL="https://your-api.up.railway.app/api"
```

### CORS

```bash
railway variables set Cors__AllowedOrigins__0="https://recruiter-dashboard.vercel.app"
railway variables set Cors__AllowedOrigins__1="https://candidate-interview.vercel.app"
```

---

## Quick Start

1. Make scripts executable (already done):
   ```bash
   chmod +x deploy.sh deploy-frontends.sh deploy-all.sh
   ```

2. Run:
   ```bash
   ./deploy.sh
   ```

3. Enter:
   - GitHub username
   - Repository name (or press Enter for 'recruitment')
   - OpenAI API key

4. Wait for deployment (~5-10 minutes)

5. Done! Script shows you the URL.
