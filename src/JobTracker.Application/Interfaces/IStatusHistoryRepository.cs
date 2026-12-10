using JobTracker.Domain;

namespace JobTracker.Application.Interfaces;

public interface IStatusHistoryRepository
{
    void AddStatusHistory(StatusHistory statusHistory);
    Task<IEnumerable<StatusHistory>> GetStatusHistoryByJobIdAsync(int jobId);
}
