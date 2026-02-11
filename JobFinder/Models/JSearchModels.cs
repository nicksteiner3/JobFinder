using Newtonsoft.Json;
using System.Collections.Generic;

namespace JobFinder.Models
{
    // JSearch API Response Models
    public class JSearchResponse
    {
        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("request_id")]
        public string RequestId { get; set; }

        [JsonProperty("data")]
        public List<JSearchJob> Data { get; set; }
    }

    public class JSearchJob
    {
        [JsonProperty("job_id")]
        public string JobId { get; set; }

        [JsonProperty("employer_name")]
        public string EmployerName { get; set; }

        [JsonProperty("job_title")]
        public string JobTitle { get; set; }

        [JsonProperty("job_description")]
        public string JobDescription { get; set; }

        [JsonProperty("job_city")]
        public string JobCity { get; set; }

        [JsonProperty("job_state")]
        public string JobState { get; set; }

        [JsonProperty("job_country")]
        public string JobCountry { get; set; }

        [JsonProperty("job_is_remote")]
        public bool JobIsRemote { get; set; }

        [JsonProperty("job_posted_at_datetime_utc")]
        public string JobPostedAtDatetimeUtc { get; set; }

        [JsonProperty("job_employment_type")]
        public string JobEmploymentType { get; set; }

        [JsonProperty("job_min_salary")]
        public decimal? JobMinSalary { get; set; }

        [JsonProperty("job_max_salary")]
        public decimal? JobMaxSalary { get; set; }

        [JsonProperty("job_salary_currency")]
        public string JobSalaryCurrency { get; set; }

        [JsonProperty("job_apply_link")]
        public string JobApplyLink { get; set; }

        [JsonProperty("job_required_skills")]
        public List<string> JobRequiredSkills { get; set; }

        [JsonProperty("job_required_experience")]
        public Dictionary<string, object> JobRequiredExperience { get; set; }
    }
}
