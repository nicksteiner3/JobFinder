# JobFinder - Intelligent Job Matching Application

A C# application that helps you find the best job matches based on your experience, skills, and preferences using real job data from JSearch API.

## Features

### 1. **Real Job Search Integration**
- Searches real jobs from Indeed, LinkedIn, Glassdoor via JSearch API
- Multiple profile support (Nick & Rowan)
- Freelance and Full-Time job searching
- Customizable work mode search (Remote, Hybrid, On-Site)

### 2. **Personalized Job Matching**
- Analyzes your profile (skills, experience, location, salary requirements)
- Matches job postings using a weighted scoring algorithm:
  - **Skills matching (40%)** - Prioritizes required skills and must-haves
  - **Experience matching (20%)** - Considers years of experience
  - **Location matching (15%)** - Matches preferred locations
  - **Salary matching (15%)** - Ensures salary requirements are met
  - **Industry matching (5%)** - Considers preferred industries
  - **Work mode matching (5%)** - Remote, Hybrid, or On-Site preferences

### 3. **Easy-to-Read Categorized Results**
Jobs are automatically sorted into categories based on match score:
- 🌟 **Excellent Matches (80%+)** - Green
- ✅ **Good Matches (60-79%)** - Cyan
- ⚠️ **Fair Matches (40-59%)** - Yellow
- ❌ **Poor Matches (<40%)** - Red

### 4. **CSV Export**
Export all job results to a spreadsheet with:
- Match scores
- Job details (title, company, location)
- Salary information
- Skills required
- Recruiter contacts

### 5. **Recruiter Contact Information**
Each job posting displays:
- Recruiter names and titles
- Email addresses
- LinkedIn profiles
- Apply links

## Setup

### Prerequisites
- .NET 5.0 or later
- RapidAPI account (free tier available)

### 1. Get Your API Key
1. Go to [JSearch API on RapidAPI](https://rapidapi.com/letscrape-6bRBa3QguO5/api/jsearch)
2. Sign up for a free account
3. Subscribe to the free tier (250 requests/month)
4. Copy your API key from the dashboard

### 2. Set Environment Variable

**Windows PowerShell:**
```powershell
$env:JSEARCH_API_KEY='your-api-key-here'
```

**Windows CMD:**
```cmd
set JSEARCH_API_KEY=your-api-key-here
```

**Linux/Mac:**
```bash
export JSEARCH_API_KEY='your-api-key-here'
```

**Permanent Setup (Windows):**
1. Search for "Environment Variables" in Windows
2. Click "Edit the system environment variables"
3. Click "Environment Variables" button
4. Under "User variables", click "New"
5. Variable name: `JSEARCH_API_KEY`
6. Variable value: Your API key
7. Click OK

### 3. Run the Application

```bash
dotnet restore
dotnet build
dotnet run
```

## GitHub Actions / CI/CD Setup

If deploying with GitHub Actions, add your API key as a repository secret:

1. Go to your GitHub repository
2. Settings → Secrets and variables → Actions
3. Click "New repository secret"
4. Name: `JSEARCH_API_KEY`
5. Value: Your API key
6. Click "Add secret"

In your workflow file, use:
```yaml
env:
  JSEARCH_API_KEY: ${{ secrets.JSEARCH_API_KEY }}
```

## Project Structure

```
JobFinder/
├── Models/
│   ├── UserProfile.cs      # Your experience and preferences
│   ├── JobPosting.cs        # Job details and match scores
│   └── Recruiter.cs         # Recruiter contact information
├── Services/
│   ├── JobMatcher.cs        # Intelligent matching algorithm
│   └── JobPresenter.cs      # Color-coded display system
└── Program.cs               # Main application logic
```

## Customization

### Update Your Profile
Edit the `CreateUserProfile()` method in [Program.cs](Program.cs) to update your:
- Skills
- Experience level
- Salary requirements
- Location preferences
- Work mode preferences

### Add Real Job Data
Replace `GetSampleJobPostings()` with calls to job APIs like:
- LinkedIn Jobs API
- Indeed API
- Glassdoor API
- Other job board APIs

## Future Enhancements

- [ ] Load job data from external APIs
- [ ] Save/load user profiles from file/database
- [ ] Export results to PDF or CSV
- [ ] Email job matches automatically
- [ ] Track applications and responses
- [ ] Add more filtering options (company size, benefits, etc.)
- [ ] Web interface

## Technologies Used

- **C# / .NET 5.0**
- **LINQ** - For data filtering and querying
- **Console UI** - Color-coded terminal output

---

**Built for Nick Steiner** - Senior Software Engineer
