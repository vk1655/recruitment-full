# Quick Deployment Checklist

Use this checklist to ensure a smooth deployment process.

## Pre-Deployment

- [ ] Remove any API keys/secrets from `appsettings.json` (use environment variables instead)
- [ ] Ensure all code is committed to Git
- [ ] Test locally that everything works
- [ ] Have your OpenAI API key ready
- [ ] Have a MySQL database ready (or plan to use managed service)

## Backend Deployment

- [ ] Choose hosting platform (Railway/Render/Azure/Docker)
- [ ] Create database (MySQL)
- [ ] Set environment variables:
  - [ ] `ConnectionStrings__DefaultConnection`
  - [ ] `Jwt__Secret` (generate a strong secret)
  - [ ] `Jwt__Issuer`
  - [ ] `Jwt__Audience`
  - [ ] `OpenAI__ApiKey`
  - [ ] `ASPNETCORE_ENVIRONMENT=Production`
- [ ] Deploy backend
- [ ] Run database migrations
- [ ] Test backend API endpoint (should return 200 OK)
- [ ] Note the backend URL (e.g., `https://api.example.com`)

## Frontend Deployments

### Recruiter Dashboard
- [ ] Deploy to Vercel
- [ ] Set environment variable: `VITE_API_URL=https://your-backend-url.com/api`
- [ ] Test deployment URL
- [ ] Note the deployment URL

### Candidate Interview
- [ ] Deploy to Vercel
- [ ] Set environment variable: `VITE_API_URL=https://your-backend-url.com/api`
- [ ] Test deployment URL
- [ ] Note the deployment URL

## Post-Deployment

- [ ] Update backend CORS with frontend URLs
- [ ] Test recruiter registration/login
- [ ] Test job creation
- [ ] Test credential generation
- [ ] Test candidate login
- [ ] Test interview flow
- [ ] Test video recording
- [ ] Verify all API calls work from deployed frontends

## Security Checklist

- [ ] All secrets are in environment variables (not in code)
- [ ] HTTPS is enabled for all services
- [ ] CORS is properly configured (not allowing all origins in production)
- [ ] JWT secret is strong (32+ characters)
- [ ] Database credentials are secure
- [ ] API keys are not exposed in frontend code

## Monitoring

- [ ] Set up error logging (optional: Sentry, Application Insights)
- [ ] Monitor API response times
- [ ] Set up database backups
- [ ] Configure alerts for downtime

## Custom Domains (Optional)

- [ ] Configure custom domain for backend
- [ ] Configure custom domain for recruiter dashboard
- [ ] Configure custom domain for candidate interview
- [ ] Update CORS with custom domains
- [ ] Update environment variables with custom domains

