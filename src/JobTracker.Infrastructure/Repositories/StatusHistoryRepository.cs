using JobTracker.Application.Interfaces;
using JobTracker.Domain;
using JobTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace JobTracker.Infrastructure.Repositories;

public class StatusHistoryRepository : IStatusHistoryRepository
{
    private readonly AppDbContext _context; 

    public StatusHistoryRepository(AppDbContext context)
    {
        _context = context;
    }
    public void AddStatusHistory(StatusHistory statusHistory)
    {
        _context.StatusHistories.Add(statusHistory);
    }
    public async Task<IEnumerable<StatusHistory>> GetStatusHistoryByJobIdAsync(int jobId)
    {
        return await _context.StatusHistories
            .Where(sh => sh.JobApplicationId == jobId).ToListAsync();
    }
}
