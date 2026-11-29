using JobTracker.Application.DTOs;
using JobTracker.Application.Interfaces;
using JobTracker.Domain;

namespace JobTracker.Application.Services;

public class JobApplicationService
{
    private readonly IJobApplicationRepository _jobApplicationRepository;
    public JobApplicationService(IJobApplicationRepository jobApplicationRepository)
    {
        _jobApplicationRepository = jobApplicationRepository;
    }
    public async Task CreateAsync(CreateJobApplicationRequest request) {
        var jobApplication = new JobApplication
        {
            CompanyId = request.CompanyId,
            JobTitle = request.JobTitle,
            Location = request.Location,
            PostedDate = request.PostedDate,
            AppliedDate = request.AppliedDate,
            ApplicationDeadline = request.ApplicationDeadline,
            Salary = request.Salary,
            Status = ApplicationStatus.Applied
        };
        await _jobApplicationRepository.AddAsync(jobApplication);
      
    }
}
