namespace Recruitment.Core.Entities;

public class Metric
{
    public int Id { get; set; }
    public int SessionId { get; set; }
    public decimal Interest { get; set; }
    public decimal Talent { get; set; }
    public decimal PreviousHistory { get; set; }
    public decimal JobFit { get; set; }
    public decimal HRFit { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public InterviewSession Session { get; set; } = null!;
}

