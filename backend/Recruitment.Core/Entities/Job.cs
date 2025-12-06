namespace Recruitment.Core.Entities;

public class Job
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string JobSpec { get; set; } = string.Empty;
    public int UserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public User User { get; set; } = null!;
    public ICollection<JobCredential> JobCredentials { get; set; } = new List<JobCredential>();
    public ICollection<InterviewSession> InterviewSessions { get; set; } = new List<InterviewSession>();
}

