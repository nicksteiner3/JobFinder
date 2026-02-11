using System;
using System.Collections.Generic;
using System.Linq;
using JobFinder.Models;

namespace JobFinder.Services
{
    public class JobMatcher
    {
        public List<JobPosting> FindBestMatches(UserProfile user, List<JobPosting> allJobs)
        {
            foreach (var job in allJobs)
            {
                job.MatchScore = CalculateMatchScore(user, job);
            }

            // Return jobs sorted by match score (highest first)
            return allJobs.OrderByDescending(j => j.MatchScore).ToList();
        }

        private double CalculateMatchScore(UserProfile user, JobPosting job)
        {
            double score = 0;
            double maxScore = 0;

            // Skills matching (40% weight)
            double skillScore = CalculateSkillMatch(user, job);
            score += skillScore * 40;
            maxScore += 40;

            // Experience matching (20% weight)
            double expScore = CalculateExperienceMatch(user, job);
            score += expScore * 20;
            maxScore += 20;

            // Location matching (15% weight)
            double locScore = CalculateLocationMatch(user, job);
            score += locScore * 15;
            maxScore += 15;

            // Salary matching (15% weight)
            double salScore = CalculateSalaryMatch(user, job);
            score += salScore * 15;
            maxScore += 15;

            // Industry matching (5% weight)
            double indScore = CalculateIndustryMatch(user, job);
            score += indScore * 5;
            maxScore += 5;

            // Work mode matching (5% weight)
            double workScore = CalculateWorkModeMatch(user, job);
            score += workScore * 5;
            maxScore += 5;

            return (score / maxScore) * 100; // Return as percentage
        }

        private double CalculateSkillMatch(UserProfile user, JobPosting job)
        {
            var allUserSkills = user.Skills.Select(s => s.ToLower()).ToList();
            var requiredSkills = job.RequiredSkills.Select(s => s.ToLower()).ToList();
            var preferredSkills = job.PreferredSkills.Select(s => s.ToLower()).ToList();

            // Check must-have skills
            var mustHaveSkills = user.MustHaveSkills.Select(s => s.ToLower()).ToList();
            var mustHaveInJob = mustHaveSkills.Intersect(requiredSkills.Concat(preferredSkills)).Count();
            
            if (mustHaveSkills.Any() && mustHaveInJob == 0)
                return 0; // No match if must-have skills are missing

            // Calculate required skills match
            var requiredMatch = requiredSkills.Any() 
                ? (double)allUserSkills.Intersect(requiredSkills).Count() / requiredSkills.Count()
                : 1.0;

            // Calculate preferred skills match
            var preferredMatch = preferredSkills.Any()
                ? (double)allUserSkills.Intersect(preferredSkills).Count() / preferredSkills.Count()
                : 1.0;

            // Weight required skills more heavily (70% required, 30% preferred)
            return (requiredMatch * 0.7) + (preferredMatch * 0.3);
        }

        private double CalculateExperienceMatch(UserProfile user, JobPosting job)
        {
            if (user.YearsOfExperience >= job.MinYearsExperience && 
                user.YearsOfExperience <= job.MaxYearsExperience)
            {
                return 1.0;
            }
            
            if (user.YearsOfExperience < job.MinYearsExperience)
            {
                // Penalize if under-experienced
                var deficit = job.MinYearsExperience - user.YearsOfExperience;
                return Math.Max(0, 1.0 - (deficit * 0.2)); // 20% penalty per year short
            }
            
            if (user.YearsOfExperience > job.MaxYearsExperience)
            {
                // Slight penalty for being over-qualified
                var excess = user.YearsOfExperience - job.MaxYearsExperience;
                return Math.Max(0.5, 1.0 - (excess * 0.1)); // 10% penalty per year over, min 50%
            }

            return 0.5;
        }

        private double CalculateLocationMatch(UserProfile user, JobPosting job)
        {
            if (!user.PreferredLocations.Any())
                return 1.0; // No preference means all locations are fine

            var jobLocation = job.Location.ToLower();
            foreach (var prefLocation in user.PreferredLocations)
            {
                if (jobLocation.Contains(prefLocation.ToLower()))
                    return 1.0;
            }

            return 0.0;
        }

        private double CalculateSalaryMatch(UserProfile user, JobPosting job)
        {
            if (job.SalaryMax >= user.MinimumSalary)
                return 1.0;

            // Partial match if salary is close
            var deficit = user.MinimumSalary - job.SalaryMax;
            var percentageDeficit = (double)(deficit / user.MinimumSalary);
            
            if (percentageDeficit <= 0.1) // Within 10%
                return 0.8;
            if (percentageDeficit <= 0.2) // Within 20%
                return 0.5;

            return 0.0;
        }

        private double CalculateIndustryMatch(UserProfile user, JobPosting job)
        {
            if (!user.PreferredIndustries.Any())
                return 1.0;

            var jobIndustry = job.Industry?.ToLower() ?? "";
            foreach (var prefIndustry in user.PreferredIndustries)
            {
                if (jobIndustry.Contains(prefIndustry.ToLower()))
                    return 1.0;
            }

            return 0.3; // Partial score even if not preferred industry
        }

        private double CalculateWorkModeMatch(UserProfile user, JobPosting job)
        {
            if (string.IsNullOrEmpty(user.PreferredWorkMode))
                return 1.0;

            if (user.PreferredWorkMode.Equals(job.WorkMode, StringComparison.OrdinalIgnoreCase))
                return 1.0;

            // Partial matches
            if (user.PreferredWorkMode.Equals("Hybrid", StringComparison.OrdinalIgnoreCase))
                return 0.7; // Hybrid is somewhat flexible

            if (job.WorkMode.Equals("Hybrid", StringComparison.OrdinalIgnoreCase))
                return 0.7; // Job offers hybrid which is somewhat flexible

            return 0.3;
        }
    }
}
