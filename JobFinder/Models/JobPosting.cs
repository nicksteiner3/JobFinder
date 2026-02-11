using System;
using System.Collections.Generic;

namespace JobFinder.Models
{
    public class JobPosting
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Company { get; set; }
        public string Location { get; set; }
        public string Description { get; set; }
        public List<string> RequiredSkills { get; set; }
        public List<string> PreferredSkills { get; set; }
        public int MinYearsExperience { get; set; }
        public int MaxYearsExperience { get; set; }
        public decimal SalaryMin { get; set; }
        public decimal SalaryMax { get; set; }
        public string Industry { get; set; }
        public string WorkMode { get; set; } // Remote, Hybrid, OnSite
        public string JobType { get; set; } // Full-Time, Contract, Freelance, Part-Time
        public decimal? HourlyRate { get; set; } // For freelance/contract work
        public string ContractDuration { get; set; } // e.g., "3 months", "6-12 months", "Ongoing"
        public DateTime PostedDate { get; set; }
        public List<Recruiter> Recruiters { get; set; }
        public double MatchScore { get; set; } // Calculated match percentage

        public JobPosting()
        {
            RequiredSkills = new List<string>();
            PreferredSkills = new List<string>();
            Recruiters = new List<Recruiter>();
        }
    }
}
