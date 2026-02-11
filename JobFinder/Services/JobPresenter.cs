using System;
using System.Collections.Generic;
using System.Linq;
using JobFinder.Models;

namespace JobFinder.Services
{
    public class JobPresenter
    {
        public void DisplayJobsByCategory(List<JobPosting> jobs)
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                          JOB FINDER RESULTS                                ║");
            Console.WriteLine("╔════════════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine();

            // Categorize jobs
            var excellentMatches = jobs.Where(j => j.MatchScore >= 80).ToList();
            var goodMatches = jobs.Where(j => j.MatchScore >= 60 && j.MatchScore < 80).ToList();
            var fairMatches = jobs.Where(j => j.MatchScore >= 40 && j.MatchScore < 60).ToList();
            var poorMatches = jobs.Where(j => j.MatchScore < 40).ToList();

            DisplayCategory("🌟 EXCELLENT MATCHES (80%+)", excellentMatches, ConsoleColor.Green);
            DisplayCategory("✅ GOOD MATCHES (60-79%)", goodMatches, ConsoleColor.Cyan);
            DisplayCategory("⚠️  FAIR MATCHES (40-59%)", fairMatches, ConsoleColor.Yellow);
            DisplayCategory("❌ POOR MATCHES (<40%)", poorMatches, ConsoleColor.Red);

            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

        private void DisplayCategory(string categoryName, List<JobPosting> jobs, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine($"\n{categoryName} - {jobs.Count} job(s)");
            Console.WriteLine(new string('═', 80));
            Console.ResetColor();

            if (!jobs.Any())
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("  No jobs in this category.");
                Console.ResetColor();
                return;
            }

            foreach (var job in jobs)
            {
                DisplayJob(job, color);
            }
        }

        private void DisplayJob(JobPosting job, ConsoleColor categoryColor)
        {
            Console.WriteLine();
            Console.ForegroundColor = categoryColor;
            Console.WriteLine($"┌─ Match: {job.MatchScore:F1}% ─────────────────────────────────────────");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"│ {job.Title}");
            Console.ResetColor();
            
            Console.WriteLine($"│ Company: {job.Company}");
            Console.WriteLine($"│ Location: {job.Location} | {job.WorkMode}");
            
            // Display job type and appropriate compensation
            if (!string.IsNullOrEmpty(job.JobType))
            {
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.Write($"│ Job Type: {job.JobType}");
                Console.ResetColor();
                
                if (job.JobType.Equals("Freelance", StringComparison.OrdinalIgnoreCase) || 
                    job.JobType.Equals("Contract", StringComparison.OrdinalIgnoreCase))
                {
                    if (job.HourlyRate.HasValue)
                    {
                        Console.WriteLine($" | Hourly Rate: ${job.HourlyRate:N0}/hr");
                    }
                    else
                    {
                        Console.WriteLine();
                    }
                    
                    if (!string.IsNullOrEmpty(job.ContractDuration))
                    {
                        Console.WriteLine($"│ Duration: {job.ContractDuration}");
                    }
                    
                    // Show estimated annual equivalent
                    Console.WriteLine($"│ Est. Annual: ${job.SalaryMin:N0} - ${job.SalaryMax:N0}");
                }
                else
                {
                    Console.WriteLine();
                    Console.WriteLine($"│ Salary: ${job.SalaryMin:N0} - ${job.SalaryMax:N0}");
                }
            }
            else
            {
                Console.WriteLine($"│ Salary: ${job.SalaryMin:N0} - ${job.SalaryMax:N0}");
            }
            
            Console.WriteLine($"│ Experience: {job.MinYearsExperience}-{job.MaxYearsExperience} years");
            Console.WriteLine($"│ Industry: {job.Industry}");
            Console.WriteLine($"│ Posted: {job.PostedDate:MMM dd, yyyy}");
            
            if (job.RequiredSkills.Any())
            {
                Console.Write($"│ Required Skills: ");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(string.Join(", ", job.RequiredSkills));
                Console.ResetColor();
            }

            if (job.PreferredSkills.Any())
            {
                Console.Write($"│ Preferred Skills: ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine(string.Join(", ", job.PreferredSkills));
                Console.ResetColor();
            }

            Console.WriteLine($"│");
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"│ 👤 Recruiters ({job.Recruiters.Count}):");
            Console.ResetColor();
            
            foreach (var recruiter in job.Recruiters)
            {
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.WriteLine($"│    • {recruiter.Name} ({recruiter.Title})");
                Console.WriteLine($"│      📧 {recruiter.Email}");
                if (!string.IsNullOrEmpty(recruiter.LinkedIn))
                {
                    Console.WriteLine($"│      🔗 {recruiter.LinkedIn}");
                }
                if (!string.IsNullOrEmpty(recruiter.Phone))
                {
                    Console.WriteLine($"│      📞 {recruiter.Phone}");
                }
                Console.ResetColor();
            }

            Console.ForegroundColor = categoryColor;
            Console.WriteLine($"└────────────────────────────────────────────────────────────────────────");
            Console.ResetColor();
        }

        public void DisplayUserProfile(UserProfile user)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔════════════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                          YOUR JOB PROFILE                                  ║");
            Console.WriteLine("╔════════════════════════════════════════════════════════════════════════════╗");
            Console.ResetColor();
            Console.WriteLine();

            Console.WriteLine($"Name: {user.Name}");
            Console.WriteLine($"Years of Experience: {user.YearsOfExperience}");
            Console.WriteLine($"Minimum Salary: ${user.MinimumSalary:N0}");
            Console.WriteLine($"Preferred Work Mode: {user.PreferredWorkMode}");
            Console.WriteLine();

            if (user.Skills.Any())
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"Skills: {string.Join(", ", user.Skills)}");
                Console.ResetColor();
            }

            if (user.MustHaveSkills.Any())
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Must-Have Skills: {string.Join(", ", user.MustHaveSkills)}");
                Console.ResetColor();
            }

            if (user.PreferredJobTitles.Any())
            {
                Console.WriteLine($"Preferred Job Titles: {string.Join(", ", user.PreferredJobTitles)}");
            }

            if (user.PreferredLocations.Any())
            {
                Console.WriteLine($"Preferred Locations: {string.Join(", ", user.PreferredLocations)}");
            }

            if (user.PreferredIndustries.Any())
            {
                Console.WriteLine($"Preferred Industries: {string.Join(", ", user.PreferredIndustries)}");
            }
        }
    }
}
