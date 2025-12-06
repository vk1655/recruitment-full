# Quick Deployment Checklist

Print this out or keep it open while deploying!

## Before You Start

- [ ] Azure account created
- [ ] Azure CLI installed (`az --version` works)
- [ ] Logged into Azure (`az login` worked)
- [ ] Chosen a unique app name: _________________________
- [ ] Have OpenAI API key ready
- [ ] Have a strong MySQL password ready

## Step-by-Step Checklist

### Setup
- [ ] Step 1: Resource group created
- [ ] Step 2: App Service plan created
- [ ] Step 3: Web app created
- [ ] Step 4: MySQL server created
- [ ] Step 5: Database created
- [ ] Step 6: Firewall rule added

### Configuration
- [ ] Step 7: Got database connection info
- [ ] Step 8: Generated JWT secret
- [ ] Step 9: Got OpenAI API key
- [ ] Step 10: App settings configured
- [ ] Step 11: HTTPS enabled

### Deployment
- [ ] Step 12: App built (`dotnet publish`)
- [ ] Step 13: App deployed to Azure
- [ ] Step 14: Got app URL
- [ ] Step 15: Tested app (curl worked)
- [ ] Step 16: Database migrations run
- [ ] Step 17: Verified everything works

## Important Information (Write Down!)

**App Name:** _________________________  
**App URL:** https://_________________________  
**MySQL Server:** _________________________  
**MySQL Password:** _________________________  
**JWT Secret:** _________________________  
**OpenAI Key:** _________________________  

## Frontend Deployment (After Backend)

- [ ] Recruiter dashboard deployed to Vercel
- [ ] Candidate interview deployed to Vercel
- [ ] Both have `VITE_API_URL` set to: `https://YOUR_APP_URL/api`
- [ ] CORS updated with frontend URLs

## Final Testing

- [ ] Can access backend API
- [ ] Can register/login as recruiter
- [ ] Can create a job
- [ ] Can generate credentials
- [ ] Candidate can login
- [ ] Interview flow works
- [ ] Video recording works

## Done! 🎉

