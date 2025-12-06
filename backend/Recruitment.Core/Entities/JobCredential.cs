namespace Recruitment.Core.Entities;

public class JobCredential
{
    public int Id { get; set; }
    public int JobId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool IsUsed { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public Job Job { get; set; } = null!;
    public Candidate? Candidate { get; set; }
}

