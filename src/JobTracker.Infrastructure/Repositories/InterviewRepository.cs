using JobTracker.Application.Interfaces;
using JobTracker.Domain;
using JobTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace JobTracker.Infrastructure.Repositories;

public class InterviewRepository : IInterviewRepository
{
    private readonly AppDbContext _context;
    public InterviewRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<Interview?> GetInterviewByIdAsync(int id)
    {
        var interview = await _context.Interviews.Include(i => i.JobApplication).ThenInclude(j => j.Company).FirstOrDefaultAsync(i => i.Id == id);
        return interview;
    }
    public async Task<IEnumerable<Interview>> GetAllInterviewsAsync()
    {
        var interviews = await _context.Interviews.Include(i => i.JobApplication).ThenInclude(j => j.Company).ToListAsync();
        return interviews;
    }
    public async Task<IEnumerable<Interview>> GetInterviewsByJobApplicationIdAsync(int jobApplicationId)
    {
        var interviews = await _context.Interviews.Where(i => i.JobApplicationId == jobApplicationId).Include(i => i.JobApplication).ThenInclude(j => j.Company).ToListAsync();
        return interviews;
    }

    public Interview AddInterview(Interview interview)
    {
        _context.Interviews.Add(interview);
        return interview;
    }

    public Interview UpdateInterview(Interview interview)
    {
        _context.Interviews.Update(interview);
        return interview;
    }

    
}
