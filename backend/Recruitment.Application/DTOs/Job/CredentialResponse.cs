namespace Recruitment.Application.DTOs.Job;

public class CredentialResponse
{
    public int Id { get; set; }
    public int JobId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool IsUsed { get; set; }
    public DateTime CreatedAt { get; set; }
}

