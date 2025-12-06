# Recruitment Interview Platform

A full-stack interview platform built with .NET 8 backend and React frontend, featuring AI-powered interviews with video recording and candidate evaluation metrics.

## Features

- **Recruiter Dashboard**: Create jobs, generate candidate credentials, view interview results
- **Candidate Interview Interface**: Login with credentials, conduct AI-powered interviews with video recording
- **AI Integration**: GPT-4 powered interview conversations based on job specifications
- **Metrics Evaluation**: Automated assessment of Interest, Talent, Previous History, Job Fit, and HR Fit
- **Video Recording**: Automatic video recording during interviews
- **MySQL Database**: Persistent storage for all data

## Tech Stack

### Backend
- .NET 8 (ASP.NET Core Web API)
- Entity Framework Core with MySQL (Pomelo)
- JWT Authentication
- OpenAI GPT-4 API
- BCrypt for password hashing

### Frontend
- React 18 with TypeScript
- Vite
- React Router
- Axios for API calls

## Prerequisites

- .NET 8 SDK
- Node.js 18+ and npm
- MySQL 8.0+
- OpenAI API Key

## Setup Instructions

### 1. Database Setup

1. Create a MySQL database:
```sql
CREATE DATABASE RecruitmentDB;
```

2. Update the connection string in `backend/Recruitment.API/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=RecruitmentDB;User=root;Password=yourpassword;Port=3306;"
  }
}
```

### 2. Backend Setup

1. Navigate to the backend directory:
```bash
cd backend
```

2. Restore packages:
```bash
dotnet restore
```

3. Apply database migrations:
```bash
cd Recruitment.Infrastructure
export PATH="$PATH:/Users/vamsikothapalli/.dotnet/tools"
dotnet ef database update --startup-project ../Recruitment.API/Recruitment.API.csproj
```

4. Configure OpenAI API key in `Recruitment.API/appsettings.json`:
```json
{
  "OpenAI": {
    "ApiKey": "your-openai-api-key-here"
  }
}
```

5. Run the backend:
```bash
cd Recruitment.API
dotnet run
```

The API will be available at `https://localhost:7000` (or the port shown in the console).

### 3. Frontend Setup

#### Recruiter Dashboard

1. Navigate to the recruiter dashboard:
```bash
cd frontend/recruiter-dashboard
```

2. Install dependencies:
```bash
npm install
```

3. Create a `.env` file (optional, defaults to localhost:7000):
```env
VITE_API_URL=https://localhost:7000/api
```

4. Run the development server:
```bash
npm run dev
```

#### Candidate Interview Interface

1. Navigate to the candidate interview app:
```bash
cd frontend/candidate-interview
```

2. Install dependencies:
```bash
npm install
```

3. Create a `.env` file (optional):
```env
VITE_API_URL=https://localhost:7000/api
```

4. Run the development server:
```bash
npm run dev
```

## Usage

### For Recruiters

1. **Register/Login**: Access the recruiter dashboard and create an account or login
2. **Create Job**: Click "Create Job" and enter job title and specification
3. **Generate Credentials**: Click on a job, then "Generate Credential" to create candidate login credentials
4. **Share Credentials**: Share the username and password with candidates
5. **View Results**: Click on candidates to view interview sessions, metrics, and video recordings

### For Candidates

1. **Login**: Use the credentials provided by the recruiter
2. **Start Interview**: Enter optional name and email, then start the interview
3. **Conduct Interview**: Chat with the AI interviewer while being recorded
4. **End Interview**: Click "End Interview" when finished

## API Endpoints

### Authentication
- `POST /api/auth/register` - Register recruiter
- `POST /api/auth/login` - Login recruiter
- `POST /api/auth/candidate` - Validate candidate credentials

### Jobs
- `GET /api/jobs` - List all jobs (requires auth)
- `GET /api/jobs/{id}` - Get job details (requires auth)
- `POST /api/jobs` - Create job (requires auth)
- `DELETE /api/jobs/{id}` - Delete job (requires auth)
- `POST /api/jobs/{jobId}/credentials` - Generate credentials (requires auth)
- `GET /api/jobs/{jobId}/credentials` - List credentials (requires auth)

### Interviews
- `POST /api/interviews/start` - Start interview session
- `GET /api/interviews/{sessionId}` - Get session details
- `POST /api/interviews/{sessionId}/conversation` - Send message
- `POST /api/interviews/{sessionId}/end` - End interview
- `POST /api/interviews/{sessionId}/video/upload` - Upload video
- `GET /api/interviews/{sessionId}/video` - Get video

### Candidates
- `GET /api/candidates/{candidateId}` - Get candidate details (requires auth)
- `GET /api/candidates/job/{jobId}` - Get candidates by job (requires auth)

## Project Structure

```
recruitment/
├── backend/
│   ├── Recruitment.API/          # Main API project
│   ├── Recruitment.Core/        # Domain models
│   ├── Recruitment.Infrastructure/ # EF Core, services
│   └── Recruitment.Application/  # DTOs
├── frontend/
│   ├── recruiter-dashboard/      # React app for recruiters
│   └── candidate-interview/     # React app for candidates
└── README.md
```

## Environment Variables

### Backend (appsettings.json)
- `ConnectionStrings:DefaultConnection` - MySQL connection string
- `Jwt:Secret` - JWT secret key
- `Jwt:Issuer` - JWT issuer
- `Jwt:Audience` - JWT audience
- `OpenAI:ApiKey` - OpenAI API key
- `VideoStorage:Path` - Path for video storage

### Frontend (.env)
- `VITE_API_URL` - Backend API URL

## Notes

- Video recordings are stored in `wwwroot/videos` by default
- Metrics are generated automatically after an interview ends
- Credentials can only be used once
- The platform uses GPT-4 for AI conversations and metrics generation

## Troubleshooting

1. **Database connection errors**: Verify MySQL is running and connection string is correct
2. **OpenAI API errors**: Check API key is valid and has sufficient credits
3. **CORS errors**: Ensure CORS is configured in `Program.cs` (already configured for development)
4. **Video upload fails**: Check file permissions for the video storage directory

## License

This project is for demonstration purposes.

