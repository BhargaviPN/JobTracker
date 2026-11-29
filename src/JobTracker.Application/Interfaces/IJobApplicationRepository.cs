using JobTracker.Domain;

namespace JobTracker.Application.Interfaces;

public interface IJobApplicationRepository
{
    Task AddAsync(JobApplication jobApplication);
}
