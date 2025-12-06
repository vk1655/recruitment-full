namespace Recruitment.Application.DTOs.Interview;

public class ConversationResponse
{
    public string Message { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool ShouldEndInterview { get; set; } = false;
}

