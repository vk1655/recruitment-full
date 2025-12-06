namespace Recruitment.Core.Entities;

public enum InterviewStatus
{
    Started,
    InProgress,
    Completed,
    Abandoned
}

public class InterviewSession
{
    public int Id { get; set; }
    public int CandidateId { get; set; }
    public int JobId { get; set; }
    public InterviewStatus Status { get; set; } = InterviewStatus.Started;
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime? EndedAt { get; set; }
    
    // Navigation properties
    public Candidate Candidate { get; set; } = null!;
    public Job Job { get; set; } = null!;
    public ICollection<Conversation> Conversations { get; set; } = new List<Conversation>();
    public Metric? Metric { get; set; }
    public VideoRecording? VideoRecording { get; set; }
}

