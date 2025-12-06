# Quick Start Guide

## Prerequisites Check
- ✅ MySQL running
- ✅ .NET 8 SDK installed
- ✅ Node.js installed

## 1. Database Setup (One-time)

```bash
# Create database in MySQL
mysql -u root -p
CREATE DATABASE RecruitmentDB;
exit;
```

## 2. Configure Backend

Edit `backend/Recruitment.API/appsettings.json`:
- Update MySQL connection string (password)
- Add OpenAI API key

## 3. Run Database Migration (One-time)

```bash
cd backend/Recruitment.Infrastructure
export PATH="$PATH:/Users/vamsikothapalli/.dotnet/tools"
dotnet ef database update --startup-project ../Recruitment.API/Recruitment.API.csproj
```

## 4. Start Everything

### Terminal 1 - Backend:
```bash
cd backend/Recruitment.API
dotnet run
```
Wait for: `Now listening on: https://localhost:7001`

### Terminal 2 - Recruiter Dashboard:
```bash
cd frontend/recruiter-dashboard
npm run dev
```
Opens at: `http://localhost:5173`

### Terminal 3 - Candidate Interface:
```bash
cd frontend/candidate-interview
npm run dev
```
Opens at: `http://localhost:5174`

## First Steps

1. **Recruiter Dashboard** → Register → Create Job → Generate Credentials
2. **Candidate Interface** → Login with credentials → Start Interview
3. **Recruiter Dashboard** → View candidate → See metrics & video

## Troubleshooting

- **Backend won't start**: Check MySQL is running and connection string is correct
- **Frontend can't connect**: Check backend is running and update `.env` with correct port
- **Database errors**: Run migrations again
- **OpenAI errors**: Verify API key is correct

See `RUN_INSTRUCTIONS.md` for detailed troubleshooting.

