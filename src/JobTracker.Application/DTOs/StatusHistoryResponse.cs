namespace JobTracker.Application.DTOs;

public class StatusHistoryResponse
{
    public int JobApplicationId { get; set; }
    public string PreviousStatus { get; set; } = string.Empty;
    public string NewStatus { get; set; } = string.Empty;
    public DateTime ChangedAt { get; set; }
}
