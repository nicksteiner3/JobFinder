namespace JobFinder.Models
{
    public class Recruiter
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string LinkedIn { get; set; }
        public string Company { get; set; }
        public string Title { get; set; }

        public override string ToString()
        {
            return $"{Name} ({Title}) - {Email} | {LinkedIn}";
        }
    }
}
