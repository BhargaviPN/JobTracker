using JobTracker.Domain;

namespace JobTracker.Application.DTOs;

public class CreateInterviewRequest
{
    public int JobApplicationId { get; set; }
    public DateTime InterviewDate { get; set; }
    public string InterviewerName { get; set; } = string.Empty;
    public InterviewMode Mode{ get; set; }
    public InterviewType Type { get; set; }
    public InterviewStatus Status { get; set; }
}
