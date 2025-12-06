namespace Recruitment.Core.Entities;

public enum MessageRole
{
    User,
    Assistant
}

public class Conversation
{
    public int Id { get; set; }
    public int SessionId { get; set; }
    public MessageRole Role { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public InterviewSession Session { get; set; } = null!;
}

