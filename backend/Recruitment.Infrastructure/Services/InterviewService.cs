using Microsoft.EntityFrameworkCore;
using Recruitment.Core.Entities;
using Recruitment.Infrastructure.Data;

namespace Recruitment.Infrastructure.Services;

public interface IInterviewService
{
    Task<InterviewSession> StartInterviewAsync(int jobCredentialId, string? name, string? email);
    Task<InterviewSession?> GetSessionByIdAsync(int sessionId);
    Task<Conversation> AddConversationAsync(int sessionId, MessageRole role, string content);
    Task<List<Conversation>> GetConversationsBySessionIdAsync(int sessionId);
    Task<bool> EndInterviewAsync(int sessionId);
}

public class InterviewService : IInterviewService
{
    private readonly ApplicationDbContext _context;

    public InterviewService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<InterviewSession> StartInterviewAsync(int jobCredentialId, string? name, string? email)
    {
        var credential = await _context.JobCredentials
            .Include(jc => jc.Job)
            .FirstOrDefaultAsync(jc => jc.Id == jobCredentialId);

        if (credential == null)
        {
            throw new ArgumentException("Invalid job credential");
        }

        if (credential.IsUsed)
        {
            throw new InvalidOperationException("These credentials have already been used");
        }

        // Mark credential as used
        credential.IsUsed = true;

        // Create or get candidate
        var candidate = await _context.Candidates
            .FirstOrDefaultAsync(c => c.JobCredentialId == jobCredentialId);

        if (candidate == null)
        {
            candidate = new Candidate
            {
                JobCredentialId = jobCredentialId,
                Name = name,
                Email = email,
                StartedAt = DateTime.UtcNow
            };
            _context.Candidates.Add(candidate);
            // Save candidate first to get the ID
            await _context.SaveChangesAsync();
        }
        else
        {
            candidate.StartedAt = DateTime.UtcNow;
            // Update existing candidate
            await _context.SaveChangesAsync();
        }

        // Create interview session (candidate now has an ID)
        var session = new InterviewSession
        {
            CandidateId = candidate.Id,
            JobId = credential.JobId,
            Status = InterviewStatus.Started,
            StartedAt = DateTime.UtcNow
        };

        _context.InterviewSessions.Add(session);
        await _context.SaveChangesAsync();

        return session;
    }

    public async Task<InterviewSession?> GetSessionByIdAsync(int sessionId)
    {
        return await _context.InterviewSessions
            .Include(s => s.Candidate)
            .Include(s => s.Job)
            .Include(s => s.Conversations)
            .FirstOrDefaultAsync(s => s.Id == sessionId);
    }

    public async Task<Conversation> AddConversationAsync(int sessionId, MessageRole role, string content)
    {
        var session = await _context.InterviewSessions.FindAsync(sessionId);
        if (session == null)
        {
            throw new ArgumentException("Session not found");
        }

        // Update session status if it's the first message
        if (session.Status == InterviewStatus.Started)
        {
            session.Status = InterviewStatus.InProgress;
        }

        var conversation = new Conversation
        {
            SessionId = sessionId,
            Role = role,
            Content = content,
            Timestamp = DateTime.UtcNow
        };

        _context.Conversations.Add(conversation);
        await _context.SaveChangesAsync();

        return conversation;
    }

    public async Task<List<Conversation>> GetConversationsBySessionIdAsync(int sessionId)
    {
        return await _context.Conversations
            .Where(c => c.SessionId == sessionId)
            .OrderBy(c => c.Timestamp)
            .ToListAsync();
    }

    public async Task<bool> EndInterviewAsync(int sessionId)
    {
        var session = await _context.InterviewSessions
            .Include(s => s.Candidate)
            .FirstOrDefaultAsync(s => s.Id == sessionId);

        if (session == null)
        {
            return false;
        }

        session.Status = InterviewStatus.Completed;
        session.EndedAt = DateTime.UtcNow;

        if (session.Candidate != null)
        {
            session.Candidate.CompletedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();

        return true;
    }
}

