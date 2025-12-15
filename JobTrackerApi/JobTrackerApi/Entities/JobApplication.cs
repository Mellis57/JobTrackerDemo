namespace JobTrackerApi.Entities
{
    public class JobApplication
    {
        public Guid Id { get; set; }
        public string Company { get; set; } = "";
        public string Role { get; set; } = "";
        public string Status { get; set; } = "";
        public DateTime AppliedDate { get; set; }
        public string? Notes { get; set; }
        public string? Url { get; set; }
    }
}


