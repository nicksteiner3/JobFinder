using System.Collections.Generic;

namespace JobFinder.Models
{
    public class UserProfile
    {
        public string Name { get; set; }
        public List<string> Skills { get; set; }
        public int YearsOfExperience { get; set; }
        public List<string> PreferredJobTitles { get; set; }
        public List<string> PreferredLocations { get; set; }
        public decimal MinimumSalary { get; set; }
        public List<string> PreferredIndustries { get; set; }
        public string PreferredWorkMode { get; set; } // Remote, Hybrid, OnSite
        public List<string> AcceptableWorkModes { get; set; } // All acceptable work modes
        public List<string> MustHaveSkills { get; set; }
        public List<string> NiceToHaveSkills { get; set; }

        public UserProfile()
        {
            Skills = new List<string>();
            PreferredJobTitles = new List<string>();
            PreferredLocations = new List<string>();
            PreferredIndustries = new List<string>();
            MustHaveSkills = new List<string>();
            NiceToHaveSkills = new List<string>();
            AcceptableWorkModes = new List<string>();
        }
    }
}
