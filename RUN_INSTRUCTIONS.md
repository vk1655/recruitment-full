# How to Run the Recruitment Interview Platform

## Prerequisites

1. **MySQL Database** - Make sure MySQL is installed and running
2. **.NET 8 SDK** - Already installed (verified)
3. **Node.js 18+** - For running the frontend
4. **OpenAI API Key** - Get one from https://platform.openai.com/

## Step-by-Step Setup

### Step 1: Create MySQL Database

1. Open MySQL command line or MySQL Workbench
2. Run the following command:
```sql
CREATE DATABASE RecruitmentDB;
```

### Step 2: Configure Backend

1. Open `backend/Recruitment.API/appsettings.json`
2. Update the connection string with your MySQL credentials:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=RecruitmentDB;User=root;Password=YOUR_PASSWORD;Port=3306;"
  }
}
```

3. Add your OpenAI API key:
```json
{
  "OpenAI": {
    "ApiKey": "sk-your-openai-api-key-here"
  }
}
```

### Step 3: Run Database Migrations

Open a terminal and run:

```bash
cd /Users/vamsikothapalli/recruitment/backend/Recruitment.Infrastructure

# Make sure dotnet-ef is in PATH
export PATH="$PATH:/Users/vamsikothapalli/.dotnet/tools"

# Run the migration
dotnet ef database update --startup-project ../Recruitment.API/Recruitment.API.csproj
```

This will create all the necessary tables in your MySQL database.

### Step 4: Run the Backend API

Open a terminal and run:

```bash
cd /Users/vamsikothapalli/recruitment/backend/Recruitment.API
dotnet run
```

The API will start and you should see output like:
```
Now listening on: https://localhost:7001
Now listening on: http://localhost:5208
```

**Note the HTTPS port** (7001 in this case) - you'll need this for the frontend.

### Step 5: Run the Recruiter Dashboard

Open a **new terminal** and run:

```bash
cd /Users/vamsikothapalli/recruitment/frontend/recruiter-dashboard

# Create .env file (optional - defaults to localhost:7001)
echo "VITE_API_URL=https://localhost:7001/api" > .env

# Start the development server
npm run dev
```

The dashboard will be available at `http://localhost:5173` (or the port shown in the terminal).

### Step 6: Run the Candidate Interview Interface

Open **another new terminal** and run:

```bash
cd /Users/vamsikothapalli/recruitment/frontend/candidate-interview

# Create .env file (optional)
echo "VITE_API_URL=https://localhost:7001/api" > .env

# Start the development server
npm run dev
```

The candidate interface will be available at `http://localhost:5174` (or another port).

## Quick Start (All Commands)

If you want to run everything at once, here are the commands:

**Terminal 1 - Backend:**
```bash
cd /Users/vamsikothapalli/recruitment/backend/Recruitment.API
dotnet run
```

**Terminal 2 - Recruiter Dashboard:**
```bash
cd /Users/vamsikothapalli/recruitment/frontend/recruiter-dashboard
npm run dev
```

**Terminal 3 - Candidate Interface:**
```bash
cd /Users/vamsikothapalli/recruitment/frontend/candidate-interview
npm run dev
```

## First Time Usage

### For Recruiters:

1. Open the recruiter dashboard (usually `http://localhost:5173`)
2. Click "Register" and create an account
3. Login with your credentials
4. Click "Create Job" and enter:
   - Job Title (e.g., ".NET Developer")
   - Job Specification (paste the job description)
5. Click on the created job
6. Click "Generate Credential" to create candidate login credentials
7. Copy the username and password to share with candidates

### For Candidates:

1. Open the candidate interview interface (usually `http://localhost:5174`)
2. Enter the username and password provided by the recruiter
3. Optionally enter your name and email
4. Click "Start Interview"
5. Allow camera/microphone access when prompted
6. Chat with the AI interviewer
7. Click "End Interview" when finished

### Viewing Results:

1. Go back to the recruiter dashboard
2. Click on a job
3. Click on a candidate to view:
   - Interview session details
   - Conversation transcript
   - AI-generated metrics (Interest, Talent, Job Fit, HR Fit, etc.)
   - Video recording (if available)

## Troubleshooting

### Backend Issues

**Problem: Database connection error**
- Solution: Check MySQL is running and connection string is correct
- Test connection: `mysql -u root -p` then `USE RecruitmentDB;`

**Problem: Migration fails**
- Solution: Make sure the database exists and user has permissions
- Try: `dotnet ef database drop --startup-project ../Recruitment.API/Recruitment.API.csproj` then recreate

**Problem: Port already in use**
- Solution: Change the port in `launchSettings.json` or kill the process using that port

**Problem: OpenAI API errors**
- Solution: Verify API key is correct and has credits
- Check API key format: should start with `sk-`

### Frontend Issues

**Problem: CORS errors**
- Solution: Backend CORS is already configured, but if issues persist, check the API URL in `.env` files

**Problem: API calls failing**
- Solution: 
  1. Check backend is running
  2. Verify the API URL in `.env` matches the backend port
  3. Check browser console for specific errors

**Problem: Video recording not working**
- Solution: 
  1. Make sure you're using HTTPS or localhost (required for camera access)
  2. Check browser permissions for camera/microphone
  3. Try a different browser (Chrome/Firefox recommended)

### Database Issues

**Problem: Tables not created**
- Solution: Run migrations again:
```bash
cd backend/Recruitment.Infrastructure
export PATH="$PATH:/Users/vamsikothapalli/.dotnet/tools"
dotnet ef database update --startup-project ../Recruitment.API/Recruitment.API.csproj
```

## Development URLs

- **Backend API**: `https://localhost:7001` (or port shown in console)
- **Swagger UI**: `https://localhost:7001/swagger` (for API testing)
- **Recruiter Dashboard**: `http://localhost:5173` (or port shown)
- **Candidate Interface**: `http://localhost:5174` (or port shown)

## Production Deployment Notes

For production:
1. Change JWT secret to a strong random key
2. Use environment variables for sensitive data
3. Configure proper CORS origins
4. Use a production database
5. Set up proper video storage (cloud storage recommended)
6. Enable HTTPS for both frontend and backend
7. Configure proper logging and monitoring

