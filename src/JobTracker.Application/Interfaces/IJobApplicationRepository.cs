using JobTracker.Domain;

namespace JobTracker.Application.Interfaces;

public interface IJobApplicationRepository
{
    Task AddAsync(JobApplication jobApplication);
    Task<List<JobApplication>> GetAllAsync();
    Task<JobApplication?> GetByIdAsync(int id);
    Task UpdateAsync(JobApplication jobApplication);
    Task DeleteAsync(JobApplication jobApplication);
}
