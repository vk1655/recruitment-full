using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Recruitment.Application.DTOs.Interview;
using Recruitment.Core.Entities;
using Recruitment.Infrastructure.Services;

namespace Recruitment.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InterviewsController : ControllerBase
{
    private readonly IInterviewService _interviewService;
    private readonly IOpenAIService _openAIService;
    private readonly IServiceScopeFactory _serviceScopeFactory;

    public InterviewsController(
        IInterviewService interviewService, 
        IOpenAIService openAIService,
        IServiceScopeFactory serviceScopeFactory)
    {
        _interviewService = interviewService;
        _openAIService = openAIService;
        _serviceScopeFactory = serviceScopeFactory;
    }

    [HttpPost("start")]
    public async Task<IActionResult> StartInterview([FromBody] StartInterviewRequest request)
    {
        try
        {
            var session = await _interviewService.StartInterviewAsync(
                request.JobCredentialId,
                request.Name,
                request.Email
            );

            var sessionWithJob = await _interviewService.GetSessionByIdAsync(session.Id);
            if (sessionWithJob == null)
            {
                return BadRequest(new { message = "Failed to start interview" });
            }

            return Ok(new StartInterviewResponse
            {
                SessionId = session.Id,
                JobId = session.JobId,
                JobTitle = sessionWithJob.Job.Title
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{sessionId}")]
    public async Task<IActionResult> GetSession(int sessionId)
    {
        var session = await _interviewService.GetSessionByIdAsync(sessionId);
        if (session == null)
        {
            return NotFound(new { message = "Session not found" });
        }

        var conversations = await _interviewService.GetConversationsBySessionIdAsync(sessionId);

        return Ok(new InterviewSessionResponse
        {
            Id = session.Id,
            CandidateId = session.CandidateId,
            JobId = session.JobId,
            Status = session.Status.ToString(),
            StartedAt = session.StartedAt,
            EndedAt = session.EndedAt,
            Conversations = conversations.Select(c => new ConversationItem
            {
                Role = c.Role.ToString(),
                Content = c.Content,
                Timestamp = c.Timestamp
            }).ToList()
        });
    }

    [HttpPost("{sessionId}/conversation")]
    public async Task<IActionResult> SendMessage(int sessionId, [FromBody] ConversationRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
        {
            return BadRequest(new { message = "Message is required" });
        }

        try
        {
            // Add user message
            await _interviewService.AddConversationAsync(sessionId, MessageRole.User, request.Message);

            // Get session with job details
            var session = await _interviewService.GetSessionByIdAsync(sessionId);
            if (session == null)
            {
                return NotFound(new { message = "Session not found" });
            }

            // Get conversation history
            var conversations = await _interviewService.GetConversationsBySessionIdAsync(sessionId);

            // Generate AI response
            var aiResponseResult = await _openAIService.GenerateResponseAsync(
                session.Job.JobSpec,
                conversations
            );

            // Add AI response
            await _interviewService.AddConversationAsync(sessionId, MessageRole.Assistant, aiResponseResult.Message);

            // If interview should end, automatically end it
            if (aiResponseResult.ShouldEndInterview)
            {
                await _interviewService.EndInterviewAsync(sessionId);
                
                // Generate metrics immediately (don't wait for response)
                Console.WriteLine($"[METRICS] Starting background task for session {sessionId} at {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}");
                
                // Capture service scope factory BEFORE the request completes
                var scopeFactory = _serviceScopeFactory;
                
                _ = Task.Run(async () =>
                {
                    try
                    {
                        Console.WriteLine($"[METRICS] Background task started for session {sessionId}");
                        
                        // Use a new scope for the background task
                        using var scope = scopeFactory.CreateScope();
                        Console.WriteLine($"[METRICS] Created service scope for session {sessionId}");
                        
                        var scopedInterviewService = scope.ServiceProvider.GetRequiredService<IInterviewService>();
                        var scopedOpenAIService = scope.ServiceProvider.GetRequiredService<IOpenAIService>();
                        Console.WriteLine($"[METRICS] Resolved services for session {sessionId}");
                        
                        Console.WriteLine($"[METRICS] Fetching session details for session {sessionId}");
                        var endedSession = await scopedInterviewService.GetSessionByIdAsync(sessionId);
                        
                        if (endedSession == null)
                        {
                            Console.WriteLine($"[METRICS] ERROR: Session {sessionId} not found!");
                            return;
                        }
                        
                        Console.WriteLine($"[METRICS] Session {sessionId} found. JobId: {endedSession.JobId}, JobSpec length: {endedSession.Job?.JobSpec?.Length ?? 0}");
                        
                        if (endedSession.Job == null || string.IsNullOrEmpty(endedSession.Job.JobSpec))
                        {
                            Console.WriteLine($"[METRICS] ERROR: Job or JobSpec is null for session {sessionId}");
                            return;
                        }
                        
                        Console.WriteLine($"[METRICS] Fetching conversations for session {sessionId}");
                        var allConversations = await scopedInterviewService.GetConversationsBySessionIdAsync(sessionId);
                        Console.WriteLine($"[METRICS] Found {allConversations.Count} conversations for session {sessionId}");
                        
                        if (allConversations.Count == 0)
                        {
                            Console.WriteLine($"[METRICS] WARNING: No conversations found for session {sessionId}");
                            return;
                        }
                        
                        Console.WriteLine($"[METRICS] Calling GenerateMetricsAsync for session {sessionId}");
                        await scopedOpenAIService.GenerateMetricsAsync(sessionId, endedSession.Job.JobSpec, allConversations);
                        Console.WriteLine($"[METRICS] SUCCESS: Metrics generated successfully for session {sessionId} at {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[METRICS] ERROR: Exception in background task for session {sessionId}: {ex.Message}");
                        Console.WriteLine($"[METRICS] ERROR: Stack trace: {ex.StackTrace}");
                        if (ex.InnerException != null)
                        {
                            Console.WriteLine($"[METRICS] ERROR: Inner exception: {ex.InnerException.Message}");
                        }
                    }
                });
            }

            return Ok(new ConversationResponse
            {
                Message = aiResponseResult.Message,
                Role = "Assistant",
                ShouldEndInterview = aiResponseResult.ShouldEndInterview
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{sessionId}/end")]
    public async Task<IActionResult> EndInterview(int sessionId)
    {
        var ended = await _interviewService.EndInterviewAsync(sessionId);
        if (!ended)
        {
            return NotFound(new { message = "Session not found" });
        }

        // Trigger metrics generation in background
        var scopeFactory = _serviceScopeFactory;
        _ = Task.Run(async () =>
        {
            try
            {
                // Use a new scope for the background task
                using var scope = scopeFactory.CreateScope();
                var scopedInterviewService = scope.ServiceProvider.GetRequiredService<IInterviewService>();
                var scopedOpenAIService = scope.ServiceProvider.GetRequiredService<IOpenAIService>();
                
                var session = await scopedInterviewService.GetSessionByIdAsync(sessionId);
                if (session != null && session.Job != null && !string.IsNullOrEmpty(session.Job.JobSpec))
                {
                    var conversations = await scopedInterviewService.GetConversationsBySessionIdAsync(sessionId);
                    await scopedOpenAIService.GenerateMetricsAsync(sessionId, session.Job.JobSpec, conversations);
                    Console.WriteLine($"[METRICS] Metrics generated successfully for session {sessionId}");
                }
                else
                {
                    Console.WriteLine($"[METRICS] ERROR: Session {sessionId} or Job/JobSpec is null");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[METRICS] Error generating metrics for session {sessionId}: {ex.Message}");
                Console.WriteLine($"[METRICS] Stack trace: {ex.StackTrace}");
            }
        });

        return Ok(new { message = "Interview ended successfully" });
    }
}

