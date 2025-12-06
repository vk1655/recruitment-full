namespace Recruitment.Application.DTOs.Candidate;

public class CandidateResponse
{
    public int Id { get; set; }
    public int JobCredentialId { get; set; }
    public string? Name { get; set; }
    public string? Email { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public List<InterviewSessionInfo> InterviewSessions { get; set; } = new();
}

public class InterviewSessionInfo
{
    public int Id { get; set; }
    public int JobId { get; set; }
    public string JobTitle { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
    public MetricInfo? Metrics { get; set; }
    public bool HasVideo { get; set; }
    public List<ConversationItem> Conversations { get; set; } = new();
}

public class ConversationItem
{
    public string Role { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
}

public class MetricInfo
{
    public decimal Interest { get; set; }
    public decimal Talent { get; set; }
    public decimal PreviousHistory { get; set; }
    public decimal JobFit { get; set; }
    public decimal HRFit { get; set; }
    public string? Notes { get; set; }
}

