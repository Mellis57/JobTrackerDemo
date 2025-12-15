using JobTrackerApi.Data;
using JobTrackerApi.Entities;
using JobTrackerApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Data;
using System.Net.NetworkInformation;
using static Azure.Core.HttpHeader;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace JobTrackerApi.Services
{
    public interface IJobApplicationService
    {
        Task<IEnumerable<IJobApplication>> GetAllJobApplications(CancellationToken ct);
        Task<IJobApplication?> GetJobApplicationById(Guid id, CancellationToken ct);
        Task<JobApplicationResult> Create(IJobApplication jobApplication, CancellationToken ct);
        Task<JobApplicationResult> Update(Guid id, IJobApplication jobApplication, CancellationToken ct);
        Task<JobApplicationResult> Delete(Guid id, CancellationToken ct);


    }
    public class JobApplicationService : IJobApplicationService
    {
        private JobTrackerDbContext _jobTrackerDbContext;
        public JobApplicationService(JobTrackerDbContext dbContext) 
        {
            _jobTrackerDbContext = dbContext;
        }

        public async Task<IEnumerable<IJobApplication>> GetAllJobApplications(CancellationToken ct = default)
        {
            return await _jobTrackerDbContext.JobApplications
                .AsNoTracking()
                .OrderByDescending(a => a.AppliedDate)
                .Select(a => new JobApplicationDto
                {
                    Id = a.Id,
                    Company = a.Company,
                    Role = a.Role,
                    Status = a.Status,
                    AppliedDate = a.AppliedDate,
                    Notes = a.Notes,
                    Url = a.Url
                })
                .ToListAsync(ct);

        }

        public async Task<JobApplicationResult> Create(IJobApplication newJobApplication, CancellationToken ct)
        {
            var validationError = Validate(newJobApplication);
            if (validationError is not null)
            {
                return JobApplicationResult.Fail(JobApplicationError.Validation, validationError);
            }

            var id = newJobApplication.Id == Guid.Empty ? Guid.NewGuid() : newJobApplication.Id;
            var toCreate = new JobApplication
            {
                Id = id,
                Company = newJobApplication.Company.Trim(),
                Role = newJobApplication.Role.Trim(),
                Status = newJobApplication.Status.Trim(),
                AppliedDate = newJobApplication.AppliedDate,
                Notes = newJobApplication.Notes,
                Url = newJobApplication.Url
            };

            var alreadyExists = await _jobTrackerDbContext.JobApplications.AnyAsync(a => a.Id == toCreate.Id, ct);
            if (alreadyExists)
            {
                // If the client supplied an existing Id, we reject it to avoid accidental overwrite.
                return JobApplicationResult.Fail(
                    JobApplicationError.DuplicateId,
                    "A job application with this id already exists.");
            }

            _jobTrackerDbContext.JobApplications.Add(toCreate);
            await _jobTrackerDbContext.SaveChangesAsync(ct);

            return JobApplicationResult.Ok(
                new JobApplicationDto
                {
                    Id = toCreate.Id,
                    Company = toCreate.Company,
                    Role = toCreate.Role,
                    Status = toCreate.Status,
                    AppliedDate = toCreate.AppliedDate,
                    Notes = toCreate.Notes,
                    Url = toCreate.Url

                });
        }

        public async Task<IJobApplication?> GetJobApplicationById(Guid id, CancellationToken ct = default)
        {
            return await _jobTrackerDbContext.JobApplications
                .AsNoTracking()
                .Where(a => a.Id == id)
                .Select(a => new JobApplicationDto
                {
                    Id = a.Id,
                    Company = a.Company,
                    Role = a.Role,
                    Status = a.Status,
                    AppliedDate = a.AppliedDate,
                    Notes = a.Notes,
                    Url = a.Url
                })
                .SingleOrDefaultAsync(ct);
        }

        private static string? Validate(IJobApplication input)
        {
            if (input is null) return "Request body is required.";
            if (string.IsNullOrWhiteSpace(input.Company)) return "Company is required.";
            if (string.IsNullOrWhiteSpace(input.Role)) return "Role is required.";
            if (string.IsNullOrWhiteSpace(input.Status)) return "Status is required.";
            if (input.AppliedDate == default) return "AppliedDate is required.";
            return null;
        }

        public async Task<JobApplicationResult> Update(Guid id, IJobApplication jobApplication, CancellationToken ct)
        {
            var validationError = Validate(jobApplication);
            if (validationError is not null)
            {
                return JobApplicationResult.Fail(JobApplicationError.Validation, validationError);
            }

            if (jobApplication.Id != Guid.Empty && jobApplication.Id != id)
            {
                return JobApplicationResult.Fail(
                    JobApplicationError.MismatchId, 
                    "Body id must match route id (or be empty).");
            }

            var existing = await _jobTrackerDbContext.JobApplications.SingleOrDefaultAsync(a => a.Id == id, ct);
            if (existing is null)
            {
                return JobApplicationResult.Fail(
                    JobApplicationError.NotFound,
                    "JobApplication Id does not exist.");
            }

            existing.Company = jobApplication.Company.Trim();
            existing.Role = jobApplication.Role.Trim();
            existing.Status = jobApplication.Status.Trim();
            existing.AppliedDate = jobApplication.AppliedDate;
            existing.Notes = jobApplication.Notes;
            existing.Url = jobApplication.Url;

            await _jobTrackerDbContext.SaveChangesAsync(ct);

            return JobApplicationResult.Ok(
                new JobApplicationDto
                {
                    Id = existing.Id,
                    Company = existing.Company,
                    Role = existing.Role,
                    Status = existing.Status,
                    AppliedDate = existing.AppliedDate,
                    Notes = existing.Notes,
                    Url = existing.Url

                });
        }

        public async Task<JobApplicationResult> Delete(Guid id, CancellationToken ct)
        {
            var existing = await _jobTrackerDbContext.JobApplications.SingleOrDefaultAsync(a => a.Id == id, ct);
            if (existing is null)
            {
                return JobApplicationResult.Fail(
                    JobApplicationError.NotFound,
                    "JobApplication Id does not exist.");
            }

            _jobTrackerDbContext.JobApplications.Remove(existing);
            await _jobTrackerDbContext.SaveChangesAsync(ct);

            return JobApplicationResult.Ok();
        }
    }
}
