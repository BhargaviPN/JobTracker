using JobTracker.Domain;

namespace JobTracker.Application.Interfaces;

public interface IReminderRepository
{
    void AddReminder(Reminder reminder);
    Task<Reminder?> GetReminderByIdAsync(int reminderId);
    Task<IEnumerable<Reminder>> GetAllRemindersAsync();
    Task<IEnumerable<Reminder>> GetRemindersByJobApplicationIdAsync(int JobApplicationId);
    void DeleteReminder(Reminder reminder);
}
