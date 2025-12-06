namespace Recruitment.Core.Entities;

public class VideoRecording
{
    public int Id { get; set; }
    public int SessionId { get; set; }
    public string FilePath { get; set; } = string.Empty;
    public int Duration { get; set; } // Duration in seconds
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public InterviewSession Session { get; set; } = null!;
}

