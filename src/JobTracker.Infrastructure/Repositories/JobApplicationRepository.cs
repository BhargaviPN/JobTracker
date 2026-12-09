using JobTracker.Application.Interfaces;
using JobTracker.Infrastructure.Data;
using JobTracker.Domain;
using Microsoft.EntityFrameworkCore;

namespace JobTracker.Infrastructure.Repositories;

public class JobApplicationRepository : IJobApplicationRepository
{
    private readonly AppDbContext _context;

    public JobApplicationRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(JobApplication jobApplication)
    {
        await _context.JobApplications.AddAsync(jobApplication);
    }
    public async Task<List<JobApplication>> GetAllAsync()
    {
        return await _context.JobApplications.Include(j => j.Company).ToListAsync();
    }
    public async Task<JobApplication?> GetByIdAsync(int id)
    {
        return await _context.JobApplications.Include(j => j.Company).FirstOrDefaultAsync(j => j.Id == id);
    }
    public Task UpdateAsync(JobApplication jobApplication)
    {
        _context.JobApplications.Update(jobApplication);
        return Task.CompletedTask;
    }
    public Task DeleteAsync(JobApplication jobApplication)
    {
        _context.JobApplications.Remove(jobApplication);
        return Task.CompletedTask;
    }
}
