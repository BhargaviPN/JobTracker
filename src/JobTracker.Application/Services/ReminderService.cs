using JobTracker.Application.DTOs;
using JobTracker.Application.Exceptions;
using JobTracker.Application.Interfaces;
using JobTracker.Domain;

namespace JobTracker.Application.Services;

public class ReminderService
{
    private readonly IReminderRepository _reminderRepository;
    private readonly IJobApplicationRepository _jobApplicationRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ReminderService(IReminderRepository reminderRepository, IJobApplicationRepository jobApplicationRepository, IUnitOfWork unitOfWork)
    {
        _reminderRepository = reminderRepository;
        _jobApplicationRepository = jobApplicationRepository;
        _unitOfWork = unitOfWork;
    }
    public async Task<int> CreateReminderAsync(CreateReminderRequest request)
    {
        var jobApplication = await _jobApplicationRepository.GetByIdAsync(request.JobApplicationId);
        if (jobApplication == null)
        {
            throw new JobApplicationNotFoundException(request.JobApplicationId);
        }
        var reminder = new Reminder
        {
            JobApplicationId = request.JobApplicationId,
            ReminderDate = request.ReminderDate,
            Note = request.Note,
            IsCompleted = false,
            JobApplication = jobApplication
        };
        _reminderRepository.AddReminder(reminder);
        await _unitOfWork.SaveChangesAsync();
        return reminder.Id;
    }
    public async Task<IEnumerable<ReminderResponse>> GetRemindersByJobApplicationIdAsync(int jobApplicationId)
    {
        var jobApplication = await _jobApplicationRepository.GetByIdAsync(jobApplicationId);
        if (jobApplication == null)
        {
            throw new JobApplicationNotFoundException(jobApplicationId);
        }
        var reminders = await _reminderRepository.GetRemindersByJobApplicationIdAsync(jobApplicationId);
        return reminders.Select(r => new ReminderResponse
        {
            Id = r.Id,
            JobApplicationId = r.JobApplicationId,
            ReminderDate = r.ReminderDate,
            Note = r.Note,
            IsCompleted = r.IsCompleted
        });
    }

    public async Task<ReminderResponse?> GetReminderByIdAsync(int reminderId)
    {
        var reminder = await _reminderRepository.GetReminderByIdAsync(reminderId);
        if (reminder == null)
        {
            return null;
        }
        return new ReminderResponse
        {
            Id = reminder.Id,
            JobApplicationId = reminder.JobApplicationId,
            ReminderDate = reminder.ReminderDate,
            Note = reminder.Note,
            IsCompleted = reminder.IsCompleted
        };
    }

    public async Task<IEnumerable<ReminderResponse>> GetAllRemindersAsync()
    {
        var reminders = await _reminderRepository.GetAllRemindersAsync();
        return reminders.Select(r => new ReminderResponse
        {
            Id = r.Id,
            JobApplicationId = r.JobApplicationId,
            ReminderDate = r.ReminderDate,
            Note = r.Note,
            IsCompleted = r.IsCompleted
        });
    }
    public async Task DeleteReminderAsync(int reminderId)
    {
        var reminder = await _reminderRepository.GetReminderByIdAsync(reminderId);
        if (reminder == null)
        {
            throw new ReminderNotFoundException(reminderId);
        }
        _reminderRepository.DeleteReminder(reminder);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task UpdateReminderAsync(int id, UpdateReminderRequest request)
    {
        var reminder = await _reminderRepository.GetReminderByIdAsync(id);
        if (reminder == null)
        {
            throw new ReminderNotFoundException(id);
        }
        reminder.ReminderDate = request.ReminderDate;
        reminder.Note = request.Note;
        reminder.IsCompleted = request.IsCompleted;
        await _unitOfWork.SaveChangesAsync();
    }
}
