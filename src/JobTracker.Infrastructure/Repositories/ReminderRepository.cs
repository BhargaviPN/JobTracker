using JobTracker.Application.Interfaces;
using JobTracker.Domain;
using JobTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace JobTracker.Infrastructure.Repositories;

public class ReminderRepository : IReminderRepository
{
    private readonly AppDbContext _context;
    public ReminderRepository(AppDbContext context)
    {
        _context = context;
    }
    public void AddReminder(Reminder reminder)
    {       
        _context.Reminders.Add(reminder);
    }

    public void DeleteReminder(Reminder reminder)
    {
        _context.Reminders.Remove(reminder);
    }

    public async Task<IEnumerable<Reminder>> GetAllRemindersAsync()
    {
        return await _context.Reminders.Include(r => r.JobApplication).ToListAsync();
    }

    public async Task<Reminder?> GetReminderByIdAsync(int reminderId)
    {
        return await _context.Reminders.Include(r => r.JobApplication).FirstOrDefaultAsync(r => r.Id == reminderId);
    }

    public async Task<IEnumerable<Reminder>> GetRemindersByJobApplicationIdAsync(int JobApplicationId)
    {
        return await _context.Reminders.Include(r => r.JobApplication).Where(r => r.JobApplicationId == JobApplicationId).ToListAsync();
    }
}
