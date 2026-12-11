using JobTracker.Domain;

namespace JobTracker.Application.DTOs
{
    public class InterviewResponse
    {
        public int Id { get; set; }
        public int JobApplicationId { get; set; }
        public string JobTitle { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public DateTime InterviewDate { get; set; }
        public string InterviewerName { get; set; } = string.Empty;
        public InterviewMode Mode { get; set; }
        public InterviewType Type { get; set; }
        public InterviewStatus Status { get; set; }

    }
}
