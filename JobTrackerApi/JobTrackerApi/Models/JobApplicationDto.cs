using System;

namespace JobTrackerApi.Models
{
    public interface IJobApplication
    {
        Guid Id { get; set; }
        string Company { get; set; }
        string Role { get; set; }
        string Status { get; set; }
        DateTime AppliedDate { get; set; }
        string? Notes { get; set; }
        string? Url { get; set; }
    }
    public class JobApplicationDto : IJobApplication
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