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
        await _context.SaveChangesAsync();
    }
    public async Task<List<JobApplication>> GetAllAsync()
    {
        return await _context.JobApplications.Include(j => j.Company).ToListAsync();
    }
    public async Task<JobApplication?> GetByIdAsync(int id)
    {
        return await _context.JobApplications.Include(j => j.Company).FirstOrDefaultAsync(j => j.Id == id);
    }
    public async Task UpdateAsync(JobApplication jobApplication)
    {
        _context.JobApplications.Update(jobApplication);
        await _context.SaveChangesAsync();
    }
    public async Task DeleteAsync(JobApplication jobApplication)
    {
        _context.JobApplications.Remove(jobApplication);
        await _context.SaveChangesAsync();
    }
}
