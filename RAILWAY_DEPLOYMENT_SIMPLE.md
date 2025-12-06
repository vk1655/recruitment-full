# Deploy to Railway (Easiest - No Quota Issues!)

Railway is simpler than Azure and works immediately. No quota approvals needed!

## Step 1: Create Railway Account

1. Go to [https://railway.app](https://railway.app)
2. Click "Start a New Project"
3. Sign up with GitHub (easiest way)
4. Authorize Railway to access your GitHub

## Step 2: Create Project

1. Click **"New Project"**
2. Select **"Deploy from GitHub repo"**
3. If prompted, connect your GitHub account
4. Find and select your **recruitment** repository
5. Click on it

## Step 3: Add Backend Service

1. Railway will ask what to deploy
2. Click **"Add Service"** → **"GitHub Repo"**
3. Select your repository again
4. Railway will detect it's a .NET project
5. **Important:** Set the **Root Directory** to: `backend`
6. Click **"Deploy"**

## Step 4: Add MySQL Database

1. In your Railway project, click **"New"** → **"Database"** → **"Add MySQL"**
2. Railway will create a MySQL database automatically
3. Wait for it to provision (takes 1-2 minutes)

## Step 5: Get Database Connection String

1. Click on the **MySQL** service in your project
2. Go to the **"Variables"** tab
3. You'll see connection details like:
   - `MYSQLHOST`
   - `MYSQLPORT`
   - `MYSQLDATABASE`
   - `MYSQLUSER`
   - `MYSQLPASSWORD`

4. Build your connection string:
   ```
   Server=MYSQLHOST;Database=MYSQLDATABASE;User=MYSQLUSER;Password=MYSQLPASSWORD;Port=MYSQLPORT;
   ```

   **Example:**
   ```
   Server=containers-us-west-123.railway.app;Database=railway;User=root;Password=abc123;Port=3306;
   ```

## Step 6: Configure Environment Variables

1. Click on your **API service** (the one you deployed)
2. Go to the **"Variables"** tab
3. Click **"New Variable"** and add these one by one:

   ```
   ConnectionStrings__DefaultConnection=Server=YOUR_MYSQLHOST;Database=YOUR_MYSQLDATABASE;User=YOUR_MYSQLUSER;Password=YOUR_MYSQLPASSWORD;Port=YOUR_MYSQLPORT;
   ```

   Replace the values with your actual MySQL connection details from Step 5.

   ```
   Jwt__Secret=YourSuperSecretKeyThatShouldBeAtLeast32CharactersLongForSecurity!
   ```

   (Generate one: `openssl rand -base64 32`)

   ```
   Jwt__Issuer=RecruitmentAPI
   Jwt__Audience=RecruitmentClient
   OpenAI__ApiKey=sk-your-openai-api-key-here
   ASPNETCORE_ENVIRONMENT=Production
   VideoStorage__Path=/app/wwwroot/videos
   ```

4. After adding each variable, Railway will automatically redeploy

## Step 7: Get Your API URL

1. Click on your **API service**
2. Go to the **"Settings"** tab
3. Scroll down to **"Domains"**
4. You'll see a Railway domain like: `your-api.up.railway.app`
5. **Copy this URL** - this is your backend API!

## Step 8: Run Database Migrations

1. Click on your **API service**
2. Go to the **"Deployments"** tab
3. Click on the latest deployment
4. Click **"View Logs"** or **"Shell"** (if available)

   OR use Railway CLI:

   ```bash
   # Install Railway CLI
   npm install -g @railway/cli

   # Login
   railway login

   # Link to your project
   railway link

   # Run migrations
   railway run --service your-api-service-name dotnet ef database update --project Recruitment.Infrastructure --startup-project Recruitment.API
   ```

   OR manually in Railway:

   1. In Railway dashboard, click your API service
   2. Go to **"Settings"** → **"Shell"**
   3. Run:
      ```bash
      cd Recruitment.Infrastructure
      dotnet ef database update --startup-project ../Recruitment.API/Recruitment.API.csproj
      ```

## Step 9: Test Your API

Your API should be available at: `https://your-api.up.railway.app`

Test it:
```bash
curl https://your-api.up.railway.app
```

## Step 10: Update Frontend Deployments

When you deploy your frontends to Vercel, set:
- `VITE_API_URL=https://your-api.up.railway.app/api`

## Step 11: Update CORS (After Frontend Deployment)

Once your frontends are deployed, update CORS in your backend:

1. In Railway, go to your API service → Variables
2. Add:
   ```
   Cors__AllowedOrigins__0=https://your-recruiter-dashboard.vercel.app
   Cors__AllowedOrigins__1=https://your-candidate-interview.vercel.app
   ```

## Troubleshooting

### App won't start
- Check the **Logs** tab in Railway
- Make sure all environment variables are set correctly
- Verify connection string format

### Database connection fails
- Check MySQL service is running (green status)
- Verify connection string uses correct values from MySQL service variables
- Make sure you're using the Railway-provided MySQL, not external

### Can't find Root Directory setting
- After adding the service, click on it
- Go to **Settings** → **Source**
- Set **Root Directory** to `backend`

## Cost

- **Railway**: $5/month free credit (usually enough for small projects)
- After that: Pay-as-you-go, very affordable

## Advantages Over Azure

✅ No quota approval needed  
✅ Simpler setup  
✅ Automatic deployments from GitHub  
✅ Built-in MySQL database  
✅ Easy environment variable management  
✅ Free tier available  

## Next Steps

1. Deploy frontends to Vercel (see DEPLOYMENT.md)
2. Set `VITE_API_URL` to your Railway URL
3. Update CORS
4. Test everything!

Good luck! 🚀

