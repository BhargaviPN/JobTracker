namespace JobTracker.Domain;

public class StatusHistory
{
    public int Id { get; set; }
    public int JobApplicationId { get; set; }
    public DateTime ChangedAt { get; set; }
    public ApplicationStatus PreviousStatus { get; set; }
    public ApplicationStatus NewStatus { get; set; }
    public JobApplication JobApplication { get; set; } = null!;
}
