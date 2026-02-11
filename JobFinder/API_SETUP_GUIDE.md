# Getting Your JSearch API Key

## Quick Setup (5 minutes)

### Step 1: Create a RapidAPI Account
1. Go to https://rapidapi.com/
2. Click "Sign Up" (top right)
3. Sign up with Google, GitHub, or email
4. Verify your email if needed

### Step 2: Subscribe to JSearch
1. Go to https://rapidapi.com/letscrape-6bRBa3QguO5/api/jsearch
2. Click "Subscribe to Test" button
3. Select the **FREE plan** (Basic):
   - ✅ 250 requests/month
   - ✅ No credit card required
   - ✅ $0.00/month
4. Click "Subscribe"

### Step 3: Get Your API Key
1. After subscribing, you'll see the API dashboard
2. Look for **"X-RapidAPI-Key"** in the code snippets
3. Copy the long string (your API key)
4. It looks like: `1234567890abcdefghijklmnopqrstuv`

### Step 4: Run the Application
```bash
dotnet run
```

When prompted:
1. Choose option **1** (Search Real Jobs)
2. Paste your API key
3. Enter how many pages (1-3 recommended)
4. Watch it find real jobs!

## Free Tier Limits
- **250 requests/month** = enough for ~8 job searches per month (if you search 3 pages each time)
- Each page returns about 10 jobs
- Resets every month

## Search Tips
The app automatically searches for:
- Your preferred job title (e.g., "Senior Software Engineer")
- Your must-have skills (e.g., "C# .NET")
- Remote positions (your preferred work mode)

## Troubleshooting

### "No jobs found"
- The app will automatically fall back to sample jobs
- Try running again (sometimes API has hiccups)

### "API Error: 429"
- You've hit your monthly limit (250 requests)
- Wait until next month, or use sample jobs (option 2)

### "API Error: 403"
- Your API key is invalid
- Copy the key again from RapidAPI dashboard
- Make sure you subscribed to JSearch

## Example Search
When you run with API key, the app will:
1. Search for: "Senior Software Engineer C# .NET in Remote"
2. Fetch 10-30 jobs (depending on pages)
3. Score each job against your profile
4. Show color-coded matches with recruiters

## Privacy Note
- Your API key is only stored in memory while the app runs
- It's never saved to disk
- Each run asks for it again (for security)

---

**Ready to find your next Senior .NET role!** 🚀
