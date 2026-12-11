namespace JobTracker.Application.DTOs;
public class CreateReminderRequest
{
    public int JobApplicationId { get; set; }
    public DateTime ReminderDate { get; set; }
    public string Note { get; set; } = string.Empty;
}
