namespace Recruitment.Application.DTOs.Interview;

public class StartInterviewResponse
{
    public int SessionId { get; set; }
    public int JobId { get; set; }
    public string JobTitle { get; set; } = string.Empty;
}

