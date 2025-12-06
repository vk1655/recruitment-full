# Deployment Guide

This guide covers deploying the Recruitment Interview Platform with separate deployments for:
1. **Backend API** (.NET 8)
2. **Recruiter Dashboard** (React/Vite)
3. **Candidate Interview Interface** (React/Vite)

## Prerequisites

- GitHub account (for Vercel deployments)
- Vercel account (free tier works)
- Backend hosting (Azure, AWS, Railway, Render, or any Docker-compatible platform)
- MySQL database (managed service or self-hosted)

## Deployment Options

### Option 1: Vercel (Frontends) + Railway/Render (Backend) - Recommended

This is the easiest and most cost-effective option for getting started.

### Option 2: All on Vercel (Frontends) + Azure App Service (Backend)

Good for enterprise deployments with better scalability.

### Option 3: Docker Compose (All-in-one)

For self-hosted deployments on a VPS or dedicated server.

---

## Step 1: Deploy Backend API

### Option A: Railway (Easiest)

1. **Create Railway Account**
   - Go to [railway.app](https://railway.app)
   - Sign up with GitHub

2. **Create New Project**
   - Click "New Project"
   - Select "Deploy from GitHub repo"
   - Connect your repository
   - Select the `backend` folder

3. **Configure Environment Variables**
   - Go to your service → Variables
   - Add these variables:
     ```
     ConnectionStrings__DefaultConnection=Server=containers-us-west-xxx.railway.app;Database=railway;User=root;Password=xxx;Port=3306;
     Jwt__Secret=YourSuperSecretKeyThatShouldBeAtLeast32CharactersLongForSecurity!
     Jwt__Issuer=RecruitmentAPI
     Jwt__Audience=RecruitmentClient
     OpenAI__ApiKey=sk-your-openai-api-key
     ASPNETCORE_ENVIRONMENT=Production
     ```

4. **Add MySQL Service**
   - Click "New" → "Database" → "MySQL"
   - Railway will automatically create the database
   - Update the connection string in your API service variables

5. **Deploy**
   - Railway will automatically detect the Dockerfile and deploy
   - Note the deployment URL (e.g., `https://your-api.railway.app`)

6. **Run Migrations**
   - In Railway, open the service shell
   - Run:
     ```bash
     cd Recruitment.Infrastructure
     dotnet ef database update --startup-project ../Recruitment.API/Recruitment.API.csproj
     ```

### Option B: Render

1. **Create Render Account**
   - Go to [render.com](https://render.com)
   - Sign up with GitHub

2. **Create Web Service**
   - Click "New" → "Web Service"
   - Connect your GitHub repository
   - Set:
     - **Name**: recruitment-api
     - **Root Directory**: `backend`
     - **Environment**: Docker
     - **Dockerfile Path**: `backend/Dockerfile`

3. **Configure Environment Variables**
   - Add the same variables as Railway (see above)
   - For database, use Render's MySQL addon or external database

4. **Deploy**
   - Render will build and deploy automatically
   - Note the URL (e.g., `https://recruitment-api.onrender.com`)

### Option C: Azure App Service

1. **Create Azure Resources**
   ```bash
   # Install Azure CLI if needed
   az login
   
   # Create resource group
   az group create --name recruitment-rg --location eastus
   
   # Create App Service plan
   az appservice plan create --name recruitment-plan --resource-group recruitment-rg --sku B1 --is-linux
   
   # Create Web App
   az webapp create --name recruitment-api --resource-group recruitment-rg --plan recruitment-plan --runtime "DOTNET|8.0"
   ```

2. **Configure Environment Variables**
   ```bash
   az webapp config appsettings set --name recruitment-api --resource-group recruitment-rg --settings \
     ConnectionStrings__DefaultConnection="your-connection-string" \
     Jwt__Secret="your-secret" \
     OpenAI__ApiKey="your-key"
   ```

3. **Deploy**
   ```bash
   cd backend
   az webapp up --name recruitment-api --resource-group recruitment-rg
   ```

### Option D: Docker Compose (Self-hosted)

1. **Create `.env` file** in `backend/`:
   ```env
   DB_CONNECTION_STRING=Server=db;Database=RecruitmentDB;User=root;Password=yourpassword;Port=3306;
   JWT_SECRET=YourSuperSecretKeyThatShouldBeAtLeast32CharactersLongForSecurity!
   JWT_ISSUER=RecruitmentAPI
   JWT_AUDIENCE=RecruitmentClient
   OPENAI_API_KEY=sk-your-openai-api-key
   MYSQL_ROOT_PASSWORD=yourpassword
   ```

2. **Deploy**:
   ```bash
   cd backend
   docker-compose up -d
   ```

3. **Run Migrations**:
   ```bash
   docker-compose exec api dotnet ef database update --project Recruitment.Infrastructure --startup-project Recruitment.API
   ```

---

## Step 2: Deploy Recruiter Dashboard

### Using Vercel

1. **Install Vercel CLI** (optional, can use web interface):
   ```bash
   npm i -g vercel
   ```

2. **Deploy via CLI**:
   ```bash
   cd frontend/recruiter-dashboard
   vercel
   ```
   - Follow prompts
   - When asked for environment variables, add:
     - `VITE_API_URL`: Your backend API URL (e.g., `https://your-api.railway.app/api`)

3. **Or Deploy via Web Interface**:
   - Go to [vercel.com](https://vercel.com)
   - Click "Add New Project"
   - Import your GitHub repository
   - Set:
     - **Root Directory**: `frontend/recruiter-dashboard`
     - **Framework Preset**: Vite
     - **Build Command**: `npm run build`
     - **Output Directory**: `dist`
   - Add Environment Variable:
     - `VITE_API_URL`: Your backend API URL

4. **Configure Custom Domain** (optional):
   - In Vercel dashboard → Settings → Domains
   - Add your domain (e.g., `dashboard.yourdomain.com`)

---

## Step 3: Deploy Candidate Interview Interface

### Using Vercel

1. **Deploy via CLI**:
   ```bash
   cd frontend/candidate-interview
   vercel
   ```
   - Add environment variable:
     - `VITE_API_URL`: Your backend API URL (same as recruiter dashboard)

2. **Or Deploy via Web Interface**:
   - Go to Vercel dashboard
   - Click "Add New Project"
   - Import the same repository
   - Set:
     - **Root Directory**: `frontend/candidate-interview`
     - **Framework Preset**: Vite
     - **Build Command**: `npm run build`
     - **Output Directory**: `dist`
   - Add Environment Variable:
     - `VITE_API_URL`: Your backend API URL

3. **Configure Custom Domain** (optional):
   - Add domain (e.g., `interview.yourdomain.com`)

---

## Step 4: Configure CORS

The backend CORS is now configured to use environment variables. After deploying your frontends, add the CORS configuration:

### For Railway/Render/Azure:

Add environment variable:
```
Cors__AllowedOrigins__0=https://your-recruiter-dashboard.vercel.app
Cors__AllowedOrigins__1=https://your-candidate-interview.vercel.app
```

Or if using a single string (comma-separated):
```
Cors__AllowedOrigins=https://dashboard.vercel.app,https://interview.vercel.app
```

**Note**: The CORS configuration in `Program.cs` automatically uses these environment variables. If no origins are specified, it defaults to allowing all origins (development mode).

---

## Step 5: Environment Variables Summary

### Backend Environment Variables

```
ConnectionStrings__DefaultConnection=Server=...;Database=...;User=...;Password=...;Port=3306;
Jwt__Secret=YourSuperSecretKeyThatShouldBeAtLeast32CharactersLongForSecurity!
Jwt__Issuer=RecruitmentAPI
Jwt__Audience=RecruitmentClient
OpenAI__ApiKey=sk-your-openai-api-key
ASPNETCORE_ENVIRONMENT=Production
```

### Frontend Environment Variables (Both Apps)

```
VITE_API_URL=https://your-backend-api-url.com/api
```

---

## Step 6: Post-Deployment Checklist

- [ ] Backend API is accessible and returns 200 OK
- [ ] Database migrations have been run
- [ ] Recruiter dashboard loads and can connect to API
- [ ] Candidate interview interface loads and can connect to API
- [ ] CORS is configured correctly
- [ ] Environment variables are set correctly
- [ ] SSL certificates are active (HTTPS)
- [ ] Video storage directory has write permissions

---

## Troubleshooting

### Frontend can't connect to backend
- Check CORS configuration
- Verify `VITE_API_URL` is set correctly
- Check backend logs for errors
- Ensure backend URL includes `/api` suffix

### Database connection errors
- Verify connection string format
- Check database is accessible from hosting platform
- Ensure firewall rules allow connections

### Video upload fails
- Check `wwwroot/videos` directory exists
- Verify write permissions
- For Docker, ensure volume is mounted correctly

### Build failures
- Check Node.js version (should be 18+)
- Verify all dependencies are installed
- Check for TypeScript errors

---

## Cost Estimates

### Free Tier Options:
- **Vercel**: Free for personal projects (unlimited deployments)
- **Railway**: $5/month free credit
- **Render**: Free tier available (with limitations)

### Paid Options:
- **Azure App Service**: ~$13/month (B1 tier)
- **AWS Elastic Beanstalk**: Pay-as-you-go
- **Managed MySQL**: $5-20/month depending on provider

---

## Security Notes

⚠️ **Important**: 
- Never commit API keys or secrets to Git
- Use environment variables for all sensitive data
- Use strong JWT secrets (at least 32 characters)
- Enable HTTPS for all deployments
- Regularly rotate API keys and secrets
- Use managed database services with automatic backups

---

## Next Steps

After deployment:
1. Test the full flow: Register → Create Job → Generate Credentials → Conduct Interview
2. Set up monitoring (e.g., Sentry for error tracking)
3. Configure backups for database
4. Set up CI/CD for automatic deployments
5. Add custom domains if needed

