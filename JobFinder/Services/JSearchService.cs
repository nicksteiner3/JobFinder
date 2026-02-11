using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using JobFinder.Models;
using Newtonsoft.Json;

namespace JobFinder.Services
{
    public class JSearchService
    {
        private readonly string _apiKey;
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://jsearch.p.rapidapi.com/search";

        public JSearchService(string apiKey)
        {
            _apiKey = apiKey;
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Add("X-RapidAPI-Key", _apiKey);
            _httpClient.DefaultRequestHeaders.Add("X-RapidAPI-Host", "jsearch.p.rapidapi.com");
        }

        public async Task<List<JobPosting>> SearchJobsAsync(UserProfile profile, int numPages = 1, List<string> workModesToSearch = null, List<string> jobTypes = null)
        {
            var allJobs = new List<JobPosting>();

            // Default to searching all work modes if not specified
            if (workModesToSearch == null || !workModesToSearch.Any())
            {
                workModesToSearch = new List<string> { "Remote", "Hybrid", "On-Site" };
            }

            // Default to full-time jobs if not specified
            if (jobTypes == null || !jobTypes.Any())
            {
                jobTypes = new List<string> { "Full-Time" };
            }

            foreach (var jobType in jobTypes)
            {
                foreach (var workMode in workModesToSearch)
                {
                    // Build search query from profile with specific work mode and job type
                    var query = BuildSearchQuery(profile, workMode, jobType);
                    
                    Console.WriteLine($"\nSearching for {jobType} {workMode} jobs: {query}");
                    Console.WriteLine("Fetching jobs from JSearch API...\n");

                    for (int page = 1; page <= numPages; page++)
                    {
                        try
                        {
                            var url = $"{BaseUrl}?query={Uri.EscapeDataString(query)}&page={page}&num_pages=1";
                            
                            // Add remote_jobs_only parameter for remote searches
                            if (workMode.Equals("Remote", StringComparison.OrdinalIgnoreCase))
                            {
                                url += "&remote_jobs_only=true";
                            }
                            
                            // Add employment type filter for freelance
                            if (jobType.Equals("Freelance", StringComparison.OrdinalIgnoreCase))
                            {
                                url += "&employment_types=CONTRACTOR,PARTTIME"; // Freelance often posted as contractor or part-time
                            }
                            else if (jobType.Equals("Part-Time", StringComparison.OrdinalIgnoreCase))
                            {
                                url += "&employment_types=PARTTIME";
                            }
                            
                            var response = await _httpClient.GetAsync(url);
                            
                            // Display rate limit information from RapidAPI headers
                            if (response.Headers.Contains("X-RateLimit-Requests-Remaining"))
                            {
                                var remaining = response.Headers.GetValues("X-RateLimit-Requests-Remaining").FirstOrDefault();
                                var limit = response.Headers.Contains("X-RateLimit-Requests-Limit") 
                                    ? response.Headers.GetValues("X-RateLimit-Requests-Limit").FirstOrDefault() 
                                    : "250";
                                Console.WriteLine($"[API Usage: {remaining} requests remaining out of {limit} this month]");
                            }
                            
                            if (!response.IsSuccessStatusCode)
                            {
                                Console.WriteLine($"API Error: {response.StatusCode}");
                                continue;
                            }

                            var content = await response.Content.ReadAsStringAsync();
                            var searchResponse = JsonConvert.DeserializeObject<JSearchResponse>(content);

                            if (searchResponse?.Data != null)
                            {
                                var jobs = ConvertToJobPostings(searchResponse.Data, profile, jobType);
                                allJobs.AddRange(jobs);
                                Console.WriteLine($"Found {jobs.Count} {jobType} {workMode} jobs on page {page}");
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error fetching jobs: {ex.Message}");
                        }
                    }
                }
            }

            Console.WriteLine($"\nTotal jobs found: {allJobs.Count}\n");
            return allJobs;
        }

        private string BuildSearchQuery(UserProfile profile, string workMode = "Remote", string jobType = "Full-Time")
        {
            // Combine preferred job titles with location
            var title = profile.PreferredJobTitles.FirstOrDefault() ?? "Software Engineer";
            
            // Add freelance keyword to title if searching for freelance work
            if (jobType.Equals("Freelance", StringComparison.OrdinalIgnoreCase))
            {
                title += " Freelance";
            }
            
            // Build location based on work mode
            string location;
            if (workMode.Equals("Remote", StringComparison.OrdinalIgnoreCase))
            {
                location = "Remote";
            }
            else if (workMode.Equals("Hybrid", StringComparison.OrdinalIgnoreCase))
            {
                // For hybrid, include specific location or general area
                location = profile.PreferredLocations.FirstOrDefault(l => !l.Equals("Remote", StringComparison.OrdinalIgnoreCase)) ?? "Utah";
                title += " Hybrid";
            }
            else // On-Site
            {
                location = profile.PreferredLocations.FirstOrDefault(l => !l.Equals("Remote", StringComparison.OrdinalIgnoreCase)) ?? "Utah";
            }

            return $"{title} in {location}";
        }

        private List<JobPosting> ConvertToJobPostings(List<JSearchJob> jSearchJobs, UserProfile profile, string jobType = "Full-Time")
        {
            var jobPostings = new List<JobPosting>();

            foreach (var job in jSearchJobs)
            {
                try
                {
                    var posting = new JobPosting
                    {
                        Id = job.JobId ?? Guid.NewGuid().ToString(),
                        Title = job.JobTitle ?? "Unknown Title",
                        Company = job.EmployerName ?? "Unknown Company",
                        Location = BuildLocation(job),
                        WorkMode = DetermineWorkMode(job),
                        JobType = jobType,
                        Description = job.JobDescription ?? "",
                        SalaryMin = job.JobMinSalary ?? EstimateSalary(job.JobTitle, profile, true, jobType),
                        SalaryMax = job.JobMaxSalary ?? EstimateSalary(job.JobTitle, profile, false, jobType),
                        HourlyRate = ExtractHourlyRate(job.JobDescription, jobType),
                        ContractDuration = ExtractContractDuration(job.JobDescription, jobType),
                        PostedDate = ParseDate(job.JobPostedAtDatetimeUtc),
                        Industry = "Technology", // JSearch doesn't provide this
                        RequiredSkills = ExtractSkills(job.JobDescription, job.JobRequiredSkills),
                        PreferredSkills = new List<string>(),
                        MinYearsExperience = ExtractMinExperience(job.JobTitle, job.JobDescription),
                        MaxYearsExperience = ExtractMaxExperience(job.JobTitle, job.JobDescription),
                        Recruiters = CreateRecruiterFromJob(job)
                    };

                    jobPostings.Add(posting);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error processing job: {ex.Message}");
                }
            }

            return jobPostings;
        }

        private string BuildLocation(JSearchJob job)
        {
            if (job.JobIsRemote)
                return "Remote";

            var parts = new List<string>();
            if (!string.IsNullOrEmpty(job.JobCity)) parts.Add(job.JobCity);
            if (!string.IsNullOrEmpty(job.JobState)) parts.Add(job.JobState);
            
            return parts.Any() ? string.Join(", ", parts) : "Location Not Specified";
        }

        private string DetermineWorkMode(JSearchJob job)
        {
            if (job.JobIsRemote)
                return "Remote";
            
            var description = job.JobDescription?.ToLower() ?? "";
            if (description.Contains("hybrid") || description.Contains("flexible"))
                return "Hybrid";
            
            return "OnSite";
        }

        private decimal EstimateSalary(string title, UserProfile profile, bool isMin, string jobType = "Full-Time")
        {
            // Freelance rates are typically higher hourly but lower annual
            bool isFreelance = jobType.Equals("Freelance", StringComparison.OrdinalIgnoreCase);
            
            // Basic salary estimation based on title
            if (title?.ToLower().Contains("senior") == true)
                return isFreelance ? (isMin ? 100000 : 140000) : (isMin ? 120000 : 160000);
            if (title?.ToLower().Contains("lead") == true || title?.ToLower().Contains("principal") == true)
                return isFreelance ? (isMin ? 120000 : 160000) : (isMin ? 140000 : 180000);
            
            return isFreelance ? (isMin ? 75000 : 110000) : (isMin ? 90000 : 130000);
        }

        private DateTime ParseDate(string dateString)
        {
            if (DateTime.TryParse(dateString, out var date))
                return date;
            
            return DateTime.Now.AddDays(-7); // Default to 1 week ago
        }

        private List<string> ExtractSkills(string description, List<string> apiSkills)
        {
            var skills = new HashSet<string>();

            // Add API-provided skills
            if (apiSkills != null)
            {
                foreach (var skill in apiSkills)
                {
                    skills.Add(skill);
                }
            }

            // Extract common tech skills from description
            var commonSkills = new[] 
            { 
                "C#", ".NET", "ASP.NET", "SQL", "Azure", "AWS", "Kubernetes", 
                "Docker", "Microservices", "React", "Angular", "JavaScript", 
                "Python", "Java", "REST", "API", "gRPC", "Kafka"
            };

            var lowerDesc = description?.ToLower() ?? "";
            foreach (var skill in commonSkills)
            {
                if (lowerDesc.Contains(skill.ToLower()))
                {
                    skills.Add(skill);
                }
            }

            return skills.ToList();
        }

        private int ExtractMinExperience(string title, string description)
        {
            var lowerTitle = title?.ToLower() ?? "";
            var lowerDesc = description?.ToLower() ?? "";

            if (lowerTitle.Contains("senior") || lowerTitle.Contains("sr."))
                return 5;
            if (lowerTitle.Contains("lead") || lowerTitle.Contains("principal"))
                return 7;
            if (lowerTitle.Contains("junior") || lowerTitle.Contains("jr."))
                return 0;
            
            // Try to extract from description
            if (lowerDesc.Contains("5+ years"))
                return 5;
            if (lowerDesc.Contains("3+ years"))
                return 3;
            
            return 2; // Default
        }

        private int ExtractMaxExperience(string title, string description)
        {
            return ExtractMinExperience(title, description) + 5; // Add 5 years range
        }

        private decimal? ExtractHourlyRate(string description, string jobType)
        {
            // Only extract hourly rate for freelance work
            if (!jobType.Equals("Freelance", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            var lowerDesc = description?.ToLower() ?? "";
            
            // Look for patterns like "$50-75/hr", "$60/hour", "75-100 per hour"
            var hourlyPatterns = new[]
            {
                @"\$(\d+)[\s-]*(?:to|-)?\s*\$?(\d+)?[\s/]*(?:hr|hour)",
                @"(\d+)[\s-]*(?:to|-)?\s*(\d+)?\s*(?:per|/)\s*hour"
            };

            foreach (var pattern in hourlyPatterns)
            {
                var match = System.Text.RegularExpressions.Regex.Match(lowerDesc, pattern);
                if (match.Success)
                {
                    if (decimal.TryParse(match.Groups[1].Value, out var rate))
                    {
                        return rate;
                    }
                }
            }

            return null;
        }

        private string ExtractContractDuration(string description, string jobType)
        {
            // Only extract duration for freelance work
            if (!jobType.Equals("Freelance", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            var lowerDesc = description?.ToLower() ?? "";
            
            // Look for common duration patterns
            if (lowerDesc.Contains("3 month") || lowerDesc.Contains("3-month"))
                return "3 months";
            if (lowerDesc.Contains("6 month") || lowerDesc.Contains("6-month"))
                return "6 months";
            if (lowerDesc.Contains("12 month") || lowerDesc.Contains("12-month") || lowerDesc.Contains("1 year"))
                return "12 months";
            if (lowerDesc.Contains("6-12 month"))
                return "6-12 months";
            if (lowerDesc.Contains("ongoing") || lowerDesc.Contains("long term") || lowerDesc.Contains("long-term"))
                return "Ongoing";
            if (lowerDesc.Contains("short term") || lowerDesc.Contains("short-term"))
                return "Short-term";

            return "Not specified";
        }

        private List<Recruiter> CreateRecruiterFromJob(JSearchJob job)
        {
            // JSearch doesn't always provide recruiter info
            // Create a generic recruiter contact
            return new List<Recruiter>
            {
                new Recruiter
                {
                    Name = "Hiring Team",
                    Company = job.EmployerName ?? "Unknown",
                    Title = "Recruiter",
                    Email = "Apply via job link",
                    LinkedIn = job.JobApplyLink ?? "Not provided",
                    Phone = "See job posting"
                }
            };
        }
    }
}
