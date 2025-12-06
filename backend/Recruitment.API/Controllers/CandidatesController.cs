using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Recruitment.Application.DTOs.Candidate;
using Recruitment.Infrastructure.Data;

namespace Recruitment.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CandidatesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public CandidatesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("{candidateId}")]
    public async Task<IActionResult> GetCandidate(int candidateId)
    {
        var candidate = await _context.Candidates
            .Include(c => c.JobCredential)
                .ThenInclude(jc => jc.Job)
            .Include(c => c.InterviewSessions)
                .ThenInclude(s => s.Job)
            .Include(c => c.InterviewSessions)
                .ThenInclude(s => s.Metric)
            .Include(c => c.InterviewSessions)
                .ThenInclude(s => s.VideoRecording)
            .Include(c => c.InterviewSessions)
                .ThenInclude(s => s.Conversations.OrderBy(conv => conv.Timestamp))
            .FirstOrDefaultAsync(c => c.Id == candidateId);

        if (candidate == null)
        {
            return NotFound(new { message = "Candidate not found" });
        }

        var response = new CandidateResponse
        {
            Id = candidate.Id,
            JobCredentialId = candidate.JobCredentialId,
            Name = candidate.Name,
            Email = candidate.Email,
            StartedAt = candidate.StartedAt,
            CompletedAt = candidate.CompletedAt,
            InterviewSessions = candidate.InterviewSessions.Select(s => new InterviewSessionInfo
            {
                Id = s.Id,
                JobId = s.JobId,
                JobTitle = s.Job.Title,
                Status = s.Status.ToString(),
                StartedAt = s.StartedAt,
                EndedAt = s.EndedAt,
                Metrics = s.Metric != null ? new MetricInfo
                {
                    Interest = s.Metric.Interest,
                    Talent = s.Metric.Talent,
                    PreviousHistory = s.Metric.PreviousHistory,
                    JobFit = s.Metric.JobFit,
                    HRFit = s.Metric.HRFit,
                    Notes = s.Metric.Notes
                } : null,
                HasVideo = s.VideoRecording != null,
                Conversations = s.Conversations.Select(c => new ConversationItem
                {
                    Role = c.Role.ToString(),
                    Content = c.Content,
                    Timestamp = c.Timestamp
                }).OrderBy(c => c.Timestamp).ToList()
            }).ToList()
        };

        return Ok(response);
    }

    [HttpGet("job/{jobId}")]
    public async Task<IActionResult> GetCandidatesByJob(int jobId)
    {
        var candidates = await _context.Candidates
            .Include(c => c.JobCredential)
                .ThenInclude(jc => jc.Job)
            .Include(c => c.InterviewSessions)
                .ThenInclude(s => s.Metric)
            .Where(c => c.JobCredential.JobId == jobId)
            .ToListAsync();

        var response = candidates.Select(c => new
        {
            c.Id,
            c.Name,
            c.Email,
            c.StartedAt,
            c.CompletedAt,
            InterviewSessions = c.InterviewSessions.Select(s => new
            {
                s.Id,
                s.Status,
                s.StartedAt,
                s.EndedAt,
                Metrics = s.Metric != null ? new
                {
                    s.Metric.Interest,
                    s.Metric.Talent,
                    s.Metric.PreviousHistory,
                    s.Metric.JobFit,
                    s.Metric.HRFit,
                    s.Metric.Notes
                } : null
            }).ToList()
        }).ToList();

        return Ok(response);
    }
}

