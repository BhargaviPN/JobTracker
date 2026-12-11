using JobTracker.Domain;

namespace JobTracker.Application.DTOs
{
    public class UpdateInterviewRequest
    {
        public int Id { get; set; }
        public DateTime ScheduledAt { get; set; }
        public InterviewMode Mode { get; set; }
        public string InterviewerName { get; set; } = string.Empty;
        public InterviewType Type { get; set; }
        public InterviewStatus Status { get; set; }
    }
}
