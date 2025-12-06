using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Recruitment.Application.DTOs.Job;
using Recruitment.Infrastructure.Services;

namespace Recruitment.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class JobsController : ControllerBase
{
    private readonly IJobService _jobService;

    public JobsController(IJobService jobService)
    {
        _jobService = jobService;
    }

    private int GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.Parse(userIdClaim ?? "0");
    }

    [HttpPost]
    public async Task<IActionResult> CreateJob([FromBody] CreateJobRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.JobSpec))
        {
            return BadRequest(new { message = "Title and JobSpec are required" });
        }

        var userId = GetUserId();
        var job = await _jobService.CreateJobAsync(userId, request.Title, request.JobSpec);

        return Ok(new JobResponse
        {
            Id = job.Id,
            Title = job.Title,
            JobSpec = job.JobSpec,
            UserId = job.UserId,
            CreatedAt = job.CreatedAt
        });
    }

    [HttpGet]
    public async Task<IActionResult> GetJobs()
    {
        var userId = GetUserId();
        var jobs = await _jobService.GetJobsByUserIdAsync(userId);

        var response = jobs.Select(j => new JobResponse
        {
            Id = j.Id,
            Title = j.Title,
            JobSpec = j.JobSpec,
            UserId = j.UserId,
            CreatedAt = j.CreatedAt
        }).ToList();

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetJob(int id)
    {
        var userId = GetUserId();
        var job = await _jobService.GetJobByIdAsync(id, userId);

        if (job == null)
        {
            return NotFound(new { message = "Job not found" });
        }

        return Ok(new JobResponse
        {
            Id = job.Id,
            Title = job.Title,
            JobSpec = job.JobSpec,
            UserId = job.UserId,
            CreatedAt = job.CreatedAt
        });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteJob(int id)
    {
        var userId = GetUserId();
        var deleted = await _jobService.DeleteJobAsync(id, userId);

        if (!deleted)
        {
            return NotFound(new { message = "Job not found" });
        }

        return NoContent();
    }

    [HttpPost("{jobId}/credentials")]
    public async Task<IActionResult> GenerateCredential(int jobId)
    {
        try
        {
            var userId = GetUserId();
            var credential = await _jobService.GenerateCredentialAsync(jobId, userId);

            return Ok(new CredentialResponse
            {
                Id = credential.Id,
                JobId = credential.JobId,
                Username = credential.Username,
                Password = credential.Password,
                IsUsed = credential.IsUsed,
                CreatedAt = credential.CreatedAt
            });
        }
        catch (UnauthorizedAccessException)
        {
            return NotFound(new { message = "Job not found" });
        }
    }

    [HttpGet("{jobId}/credentials")]
    public async Task<IActionResult> GetCredentials(int jobId)
    {
        try
        {
            var userId = GetUserId();
            var credentials = await _jobService.GetCredentialsByJobIdAsync(jobId, userId);

            var response = credentials.Select(c => new CredentialResponse
            {
                Id = c.Id,
                JobId = c.JobId,
                Username = c.Username,
                Password = c.Password,
                IsUsed = c.IsUsed,
                CreatedAt = c.CreatedAt
            }).ToList();

            return Ok(response);
        }
        catch (UnauthorizedAccessException)
        {
            return NotFound(new { message = "Job not found" });
        }
    }
}

