using JobTrackerApi.Models;

namespace JobTrackerApi
{
    public enum JobApplicationError
    {
        Validation,
        DuplicateId,
        MismatchId,
        NotFound
    }

    public sealed record JobApplicationResult(
        bool Success,
        JobApplicationDto? Value,
        JobApplicationError? Error,
        string? Message
    )
    {
        public static JobApplicationResult Ok(JobApplicationDto dto)
            => new(true, dto, null, null);
        public static JobApplicationResult Ok()           
            => new(true, null, null, null);
        public static JobApplicationResult Fail(JobApplicationError error, string message)
            => new(false, null, error, message);
    }
}
