using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using JobFinder.Models;

namespace JobFinder.Services
{
    public class JobExporter
    {
        public string ExportToCSV(List<JobPosting> jobs, string filePath = null)
        {
            if (filePath == null)
            {
                var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), 
                    $"JobFinder_Results_{timestamp}.csv");
            }

            var csv = new StringBuilder();
            
            // Header row
            csv.AppendLine("Match Score,Job Title,Company,Location,Work Mode,Salary Min,Salary Max," +
                          "Experience Min,Experience Max,Industry,Posted Date,Required Skills,Preferred Skills," +
                          "Description,Recruiter Name,Recruiter Title,Recruiter Email,Recruiter Phone,Recruiter LinkedIn,Job ID");

            // Data rows
            foreach (var job in jobs)
            {
                var requiredSkills = string.Join("; ", job.RequiredSkills ?? new List<string>());
                var preferredSkills = string.Join("; ", job.PreferredSkills ?? new List<string>());
                var description = CleanForCSV(job.Description ?? "");
                
                // Get first recruiter info (or empty if none)
                var recruiter = job.Recruiters?.FirstOrDefault();
                var recruiterName = recruiter?.Name ?? "";
                var recruiterTitle = recruiter?.Title ?? "";
                var recruiterEmail = recruiter?.Email ?? "";
                var recruiterPhone = recruiter?.Phone ?? "";
                var recruiterLinkedIn = recruiter?.LinkedIn ?? "";

                csv.AppendLine($"{job.MatchScore:F1}," +
                              $"\"{CleanForCSV(job.Title)}\"," +
                              $"\"{CleanForCSV(job.Company)}\"," +
                              $"\"{CleanForCSV(job.Location)}\"," +
                              $"\"{job.WorkMode}\"," +
                              $"{job.SalaryMin}," +
                              $"{job.SalaryMax}," +
                              $"{job.MinYearsExperience}," +
                              $"{job.MaxYearsExperience}," +
                              $"\"{CleanForCSV(job.Industry)}\"," +
                              $"{job.PostedDate:yyyy-MM-dd}," +
                              $"\"{requiredSkills}\"," +
                              $"\"{preferredSkills}\"," +
                              $"\"{description}\"," +
                              $"\"{CleanForCSV(recruiterName)}\"," +
                              $"\"{CleanForCSV(recruiterTitle)}\"," +
                              $"\"{CleanForCSV(recruiterEmail)}\"," +
                              $"\"{CleanForCSV(recruiterPhone)}\"," +
                              $"\"{CleanForCSV(recruiterLinkedIn)}\"," +
                              $"\"{job.Id}\"");
            }

            File.WriteAllText(filePath, csv.ToString(), Encoding.UTF8);
            return filePath;
        }

        private string CleanForCSV(string text)
        {
            if (string.IsNullOrEmpty(text))
                return "";

            // Remove or replace problematic characters
            return text.Replace("\"", "\"\"")  // Escape quotes
                       .Replace("\n", " ")      // Remove newlines
                       .Replace("\r", " ")      // Remove carriage returns
                       .Replace("\t", " ")      // Remove tabs
                       .Trim();
        }

        public void DisplayExportSummary(string filePath, int jobCount)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("═══════════════════════════════════════════════════════════════");
            Console.WriteLine("                    EXPORT SUCCESSFUL!                         ");
            Console.WriteLine("═══════════════════════════════════════════════════════════════");
            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine($"📊 Jobs Exported: {jobCount}");
            Console.WriteLine($"📁 File Location: {filePath}");
            Console.WriteLine();
            Console.WriteLine("The file includes:");
            Console.WriteLine("  • Match scores");
            Console.WriteLine("  • Job titles and companies");
            Console.WriteLine("  • Salary ranges");
            Console.WriteLine("  • Required & preferred skills");
            Console.WriteLine("  • Full job descriptions");
            Console.WriteLine("  • Recruiter contact information");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("💡 Tip: Open with Excel or Google Sheets for best viewing!");
            Console.ResetColor();
            Console.WriteLine();
        }
    }
}
