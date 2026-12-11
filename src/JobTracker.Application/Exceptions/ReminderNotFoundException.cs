namespace JobTracker.Application.Exceptions;

public class ReminderNotFoundException : Exception
{
    public ReminderNotFoundException(int reminderId) : base($"Reminder with ID {reminderId} not found.")
    {
    }
}
