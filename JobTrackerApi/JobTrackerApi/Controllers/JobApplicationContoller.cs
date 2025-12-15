using JobTrackerApi;
using JobTrackerApi.Data;
using JobTrackerApi.Entities;
using JobTrackerApi.Models;
using JobTrackerApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobTrackerApi.Controllers
{
    [ApiController]
    [Route("api/job-applications")]
    public class JobApplicationContoller : ControllerBase
    {
        private readonly IJobApplicationService _jobApplicationService;

        public JobApplicationContoller(IJobApplicationService service)
        {
            _jobApplicationService = service;
        }

        /// <summary>
        /// Get all job applications.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<JobApplicationDto>>> GetAll(CancellationToken ct)
        {
            try
            {
                return Ok(await _jobApplicationService.GetAllJobApplications(ct));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while processing your request.", detail = ex.Message });
            }
        }

        /// <summary>
        /// Get a single job application by id.
        /// </summary>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<JobApplicationDto>> GetById(Guid id, CancellationToken ct)
        {
            try
            {
                var existing = await _jobApplicationService.GetJobApplicationById(id, ct);

                if (existing is null)
                {
                    return NotFound();
                }

                return Ok(existing);

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while processing your request.", detail = ex.Message });
            }
        }

        /// <summary>
        /// Create a new job application.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<JobApplicationDto>> Create([FromBody] JobApplicationDto input, CancellationToken ct)
        {
            try
            {
                var result = await _jobApplicationService.Create(input, ct);

                if (!result.Success)
                {
                    return BadRequest(new { message = result.Message });
                }

                return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
            }
            catch (Exception ex) 
            {
                return StatusCode(500, new { message = "An error occurred while processing your request.", detail = ex.Message });
            }

        }

        /// <summary>
        /// Update an existing job application (full update).
        /// </summary>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<JobApplicationDto>> Update(Guid id, [FromBody] JobApplicationDto input, CancellationToken ct)
        {
            try
            {
                var result = await _jobApplicationService.Update(id, input, ct);

                if (result.Success)
                    return Ok(result.Value);

                if (result.Error == JobApplicationError.NotFound)
                    return NotFound(new { message = result.Message });

                return BadRequest(new { message = result.Message });

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while processing your request.", detail = ex.Message });
            }
        }

        /// <summary>
        /// Delete a job application by id.
        /// </summary>
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        {
            try
            {
                var result = await _jobApplicationService.Delete(id, ct);

                if (result.Success)
                    return NoContent();

                if (result.Error == JobApplicationError.NotFound)
                    return NotFound(new { message = result.Message });

                return BadRequest(new { message = result.Message });

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while processing your request.", detail = ex.Message });
            }
        }

    }
}
