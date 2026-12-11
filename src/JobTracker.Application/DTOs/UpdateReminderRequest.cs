namespace JobTracker.Application.DTOs;

public class UpdateReminderRequest
{
    public DateTime ReminderDate { get; set; }
    public string Note { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
}
