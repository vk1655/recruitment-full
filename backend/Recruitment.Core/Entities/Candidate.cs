namespace Recruitment.Core.Entities;

public class Candidate
{
    public int Id { get; set; }
    public int JobCredentialId { get; set; }
    public string? Name { get; set; }
    public string? Email { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    
    // Navigation properties
    public JobCredential JobCredential { get; set; } = null!;
    public ICollection<InterviewSession> InterviewSessions { get; set; } = new List<InterviewSession>();
}

