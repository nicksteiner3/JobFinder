using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JobFinder.Models;
using JobFinder.Services;

namespace JobFinder
{
    class Program
    {
        static async Task Main(string[] args)
        {
            // Select profile
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔════════════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                          JOBFINDER - PROFILE SELECTION                     ║");
            Console.WriteLine("╔════════════════════════════════════════════════════════════════════════════╗");
            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine("Select a profile:");
            Console.WriteLine();
            Console.WriteLine("1. Nick Steiner - Senior Software Engineer (.NET, AWS, Microservices)");
            Console.WriteLine("2. Rowan Steiner - Digital Marketer (Social Media, SEO, Content Creation)");
            Console.WriteLine();
            Console.Write("Enter your choice (1-2): ");
            
            var profileChoice = Console.ReadLine();
            var userProfile = profileChoice == "2" ? CreateRowanProfile() : CreateNickProfile();

            // Create services
            var jobMatcher = new JobMatcher();
            var jobPresenter = new JobPresenter();

            // Display user profile
            jobPresenter.DisplayUserProfile(userProfile);

            // Use JSearch API for real job searches
            // Get API key from environment variable
            var apiKey = Environment.GetEnvironmentVariable("JSEARCH_API_KEY");
            
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n⚠️  ERROR: JSEARCH_API_KEY environment variable not set.");
                Console.ResetColor();
                Console.WriteLine("\nPlease set the environment variable with your RapidAPI key:");
                Console.WriteLine("  Windows PowerShell: $env:JSEARCH_API_KEY='your-api-key-here'");
                Console.WriteLine("  Windows CMD: set JSEARCH_API_KEY=your-api-key-here");
                Console.WriteLine("  Linux/Mac: export JSEARCH_API_KEY='your-api-key-here'");
                Console.WriteLine("\nGet your free API key at: https://rapidapi.com/letscrape-6bRBa3QguO5/api/jsearch");
                return;
            }
            
            var jSearchService = new JSearchService(apiKey);

            int numPages = 3;
            
            // Ask what type of work to search for
            Console.WriteLine("\nWhat type of work are you looking for?");
            Console.WriteLine("1. Full-Time/Part-Time Jobs");
            Console.WriteLine("2. Freelance Work");
            Console.WriteLine("3. Both (All Job Types)");
            Console.Write("\nEnter your choice (1-3): ");
            
            var jobTypeChoice = Console.ReadLine();
            var jobTypes = GetJobTypesToSearch(jobTypeChoice);
            
            List<string> workModesToSearch;
            
            // If searching for freelance only, automatically use Remote only
            if (jobTypeChoice == "2")
            {
                Console.WriteLine("\nFreelance work will be searched as Remote only.");
                workModesToSearch = new List<string> { "Remote" };
            }
            else
            {
                // Ask which work modes to search for
                Console.WriteLine("\nWhich work modes do you want to search for?");
                Console.WriteLine("1. All (Remote + Hybrid + On-Site)");
                Console.WriteLine("2. Remote Only");
                Console.WriteLine("3. Hybrid Only");
                Console.WriteLine("4. On-Site Only");
                Console.WriteLine("5. Remote + Hybrid");
                Console.WriteLine("6. Hybrid + On-Site");
                Console.Write("\nEnter your choice (1-6): ");
                
                var workModeChoice = Console.ReadLine();
                workModesToSearch = GetWorkModesToSearch(workModeChoice);
            }
            
            var jobPostings = await jSearchService.SearchJobsAsync(userProfile, numPages, workModesToSearch, jobTypes);

            // Find and rank best matches
            var rankedJobs = jobMatcher.FindBestMatches(userProfile, jobPostings);

            // Display results by category
            jobPresenter.DisplayJobsByCategory(rankedJobs);

            // Offer to export results
            Console.WriteLine("\n\nWould you like to export these results to a spreadsheet?");
            Console.Write("Enter Y to export to CSV (opens in Excel): ");
            var exportChoice = Console.ReadLine();

            if (exportChoice?.Trim().ToUpper() == "Y")
            {
                var exporter = new JobExporter();
                var filePath = exporter.ExportToCSV(rankedJobs);
                exporter.DisplayExportSummary(filePath, rankedJobs.Count);
            }
        }

        static UserProfile CreateNickProfile()
        {
            // Profile based on Nick Steiner's resume
            return new UserProfile
            {
                Name = "Nick Steiner",
                YearsOfExperience = 6, // 2015-2026: ~9 years total experience
                MinimumSalary = 120000,
                PreferredWorkMode = "Remote", // Preferred but not exclusive
                AcceptableWorkModes = new List<string> { "Remote", "Hybrid", "OnSite" }, // Open to all
                Skills = new List<string> 
                { 
                    "C#", ".NET Framework", ".NET Core", "ASP.NET Core",
                    "Microsoft SQL Server", "AWS", "Azure",
                    "Microservices", "Kubernetes", "Helm Charts",
                    "gRPC", "Kafka", "REST APIs",
                    "GitHub Actions", "Terraform",
                    "React", "JavaScript", "jQuery",
                    "Unit Testing", "Automation Testing",
                    "Agile", "Scrum", "Code Reviews", "Mentoring",
                    "TFS", "Jira", "Visual Studio",
                    "Grafana", "Veracode"
                },
                MustHaveSkills = new List<string> { "C#", ".NET" },
                NiceToHaveSkills = new List<string> 
                { 
                    "AWS", "Azure", "Kubernetes", "Microservices", 
                    "gRPC", "Kafka", "React" 
                },
                PreferredJobTitles = new List<string> 
                { 
                    "Senior Software Engineer", "Software Engineer",
                    "Full Stack Developer", ".NET Developer",
                    "Backend Engineer", "Cloud Engineer"
                },
                PreferredLocations = new List<string> 
                { 
                    "Remote", "Utah", "Sandy", "Salt Lake City", 
                    "Murray", "American Fork", "Lehi", "Riverton", "Draper"
                },
                PreferredIndustries = new List<string> 
                { 
                    "Technology", "Software", "Cloud Services",
                    "SaaS", "Insurance", "Healthcare"
                }
            };
        }

        static UserProfile CreateRowanProfile()
        {
            // Profile based on Rowan Steiner's resume
            return new UserProfile
            {
                Name = "Rowan Steiner",
                YearsOfExperience = 8, // 2016-2026: 8+ years in digital marketing
                MinimumSalary = 60000,
                PreferredWorkMode = "Hybrid", // Flexible but prefers some in-person
                AcceptableWorkModes = new List<string> { "Remote", "Hybrid", "OnSite" },
                Skills = new List<string>
                {
                    "Social Media Marketing", "Instagram", "Facebook", "Pinterest",
                    "Google Ads", "Google Analytics", "SEO",
                    "Content Marketing", "Copywriting", "Content Creation",
                    "Email Marketing", "Mailchimp", "Klaviyo",
                    "Adobe Photoshop", "Adobe Lightroom", "Adobe Premiere Pro",
                    "CRM", "Customer Service", "Client Management",
                    "WordPress", "Website Management",
                    "Photography", "Videography", "Photo Editing", "Video Editing",
                    "Brand Development", "Marketing Strategy",
                    "Microsoft Office", "Google Workspace",
                    "Analytics", "Data Analysis", "Campaign Management"
                },
                MustHaveSkills = new List<string> { "Digital Marketing", "Social Media Marketing" },
                NiceToHaveSkills = new List<string>
                {
                    "Adobe Creative Suite", "SEO", "Google Analytics",
                    "Email Marketing", "Photography", "Video Editing"
                },
                PreferredJobTitles = new List<string>
                {
                    "social media", "marketer", "digital marketer", "marketing coordinator", "marketing assistant", "content specialist", "content creator"
                },
                PreferredLocations = new List<string>
                {
                    "Remote", "Utah", "West Jordan", "Salt Lake City",
                    "South Jordan", "Sandy", "Draper", "Riverton", "Herriman"
                },
                PreferredIndustries = new List<string>
                {
                    "Marketing", "Advertising", "E-commerce",
                    "Healthcare", "Technology", "Retail",
                    "Creative Services", "Media", "Photography"
                }
            };
        }

        static List<JobPosting> FilterJobsByWorkMode(List<JobPosting> jobs, string choice)
        {
            switch (choice)
            {
                case "2":
                    return jobs.Where(j => j.WorkMode.Equals("Remote", StringComparison.OrdinalIgnoreCase)).ToList();
                case "3":
                    return jobs.Where(j => j.WorkMode.Equals("Hybrid", StringComparison.OrdinalIgnoreCase)).ToList();
                case "4":
                    return jobs.Where(j => j.WorkMode.Equals("OnSite", StringComparison.OrdinalIgnoreCase)).ToList();
                case "1":
                default:
                    return jobs; // Show all
            }
        }

        static List<string> GetWorkModesToSearch(string choice)
        {
            switch (choice)
            {
                case "2":
                    return new List<string> { "Remote" };
                case "3":
                    return new List<string> { "Hybrid" };
                case "4":
                    return new List<string> { "On-Site" };
                case "5":
                    return new List<string> { "Remote", "Hybrid" };
                case "6":
                    return new List<string> { "Hybrid", "On-Site" };
                case "1":
                default:
                    return new List<string> { "Remote", "Hybrid", "On-Site" }; // Search all
            }
        }

        static List<string> GetJobTypesToSearch(string choice)
        {
            switch (choice)
            {
                case "1":
                    return new List<string> { "Full-Time", "Part-Time" };
                case "2":
                    return new List<string> { "Freelance" };
                case "3":
                default:
                    return new List<string> { "Full-Time", "Part-Time", "Freelance" }; // Search all
            }
        }
    }
}
