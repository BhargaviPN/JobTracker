using JobTracker.Domain;

namespace JobTracker.Application.Interfaces;

public interface IInterviewRepository
{
    Task<Interview?> GetInterviewByIdAsync(int id);
    Task<IEnumerable<Interview>> GetAllInterviewsAsync();
    Task<IEnumerable<Interview>> GetInterviewsByJobApplicationIdAsync(int jobApplicationId);
    Interview AddInterview(Interview interview);
    Interview UpdateInterview(Interview interview);

}
