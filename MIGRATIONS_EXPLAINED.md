# What Are Migrations?

## Simple Explanation

**Your database is like an empty warehouse.**  
**Migrations are like building shelves and organizing sections.**

When Railway created your MySQL database, it's completely empty - no tables, no structure, nothing.

Migrations are scripts that create all the tables your app needs:
- `Users` table (for recruiter accounts)
- `Jobs` table (for job postings)
- `Candidates` table (for candidate info)
- `InterviewSessions` table (for interviews)
- `Conversations` table (for chat messages)
- `Metrics` table (for evaluation scores)
- `VideoRecordings` table (for video files)
- `JobCredentials` table (for login credentials)

## Why You Need to Run Them

Without migrations:
- ❌ Your app can't save users
- ❌ Can't create jobs
- ❌ Can't store interview data
- ❌ Everything will crash with "table doesn't exist" errors

After migrations:
- ✅ All tables created
- ✅ App can save and retrieve data
- ✅ Everything works

## How to Run Migrations in Railway

### Method 1: Railway CLI (Easiest)

1. Install Railway CLI:
   ```bash
   npm install -g @railway/cli
   ```

2. Login:
   ```bash
   railway login
   ```
   (Opens browser to authorize)

3. Link to your project:
   ```bash
   railway link
   ```
   (Select your project from the list)

4. Run migrations:
   ```bash
   railway run dotnet ef database update --project Recruitment.Infrastructure --startup-project Recruitment.API
   ```

   This runs the migration command inside your Railway container.

### Method 2: Railway Web Interface

1. Go to Railway dashboard
2. Click your API service
3. Go to "Deployments" tab
4. Click on the latest deployment
5. Look for "Shell" or "Connect" button
6. If available, click it to open a terminal
7. Run:
   ```bash
   cd Recruitment.Infrastructure
   dotnet ef database update --startup-project ../Recruitment.API/Recruitment.API.csproj
   ```

### Method 3: From Your Local Machine

If Railway CLI doesn't work, you can run migrations from your computer:

1. Get your MySQL connection details from Railway (MySQL service → Variables)

2. Set the connection string:
   ```bash
   export ConnectionStrings__DefaultConnection="Server=YOUR_MYSQLHOST;Database=YOUR_MYSQLDATABASE;User=YOUR_MYSQLUSER;Password=YOUR_MYSQLPASSWORD;Port=YOUR_MYSQLPORT;"
   ```

3. Run migrations:
   ```bash
   cd /Users/vamsikothapalli/Desktop/recruitment/backend/Recruitment.Infrastructure
   dotnet ef database update --startup-project ../Recruitment.API/Recruitment.API.csproj
   ```

## How to Verify It Worked

After running migrations, you should see output like:
```
Applying migration '20251206115721_InitialCreate'.
Done.
```

Or check in Railway:
1. MySQL service → Data tab
2. You should see tables listed: Users, Jobs, Candidates, etc.

## What If It Fails?

**Error: "Could not connect to server"**
- Check your connection string is correct
- Make sure MySQL service is running (green status in Railway)

**Error: "Command not found: dotnet"**
- Use Method 3 (run from local machine) instead

**Error: "Migration already applied"**
- That's fine! It means migrations already ran
- Your database is ready

## One-Time Operation

You only need to run migrations **once** when you first set up the database. After that, your database has all the tables and you're good to go!

