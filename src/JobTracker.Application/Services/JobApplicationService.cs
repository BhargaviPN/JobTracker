using JobTracker.Application.DTOs;
using JobTracker.Application.Exceptions;
using JobTracker.Application.Interfaces;
using JobTracker.Domain;

namespace JobTracker.Application.Services;

public class JobApplicationService
{
    private readonly IJobApplicationRepository _jobApplicationRepository;
    private readonly ICompanyRepository _companyRepository;
    private readonly IStatusHistoryRepository _statusHistoryRepository;
    private readonly IUnitOfWork _unitOfWork;
    public JobApplicationService(IJobApplicationRepository jobApplicationRepository, 
        ICompanyRepository companyRepository, 
        IStatusHistoryRepository statusHistoryRepository,
        IUnitOfWork unitOfWork)
    {
        _jobApplicationRepository = jobApplicationRepository;
        _companyRepository = companyRepository;
        _statusHistoryRepository = statusHistoryRepository;
        _unitOfWork = unitOfWork;
    }
    public async Task<int> CreateAsync(CreateJobApplicationRequest request) {
        var company = await _companyRepository.GetByIdAsync(request.CompanyId);
        if(company == null)
        {
            throw new CompanyNotFoundException(request.CompanyId);
        }
        var jobApplication = new JobApplication
        {
            CompanyId = request.CompanyId,
            Company = company,
            JobTitle = request.JobTitle,
            Location = request.Location,
            PostedDate = request.PostedDate,
            AppliedDate = request.AppliedDate,
            ApplicationDeadline = request.ApplicationDeadline,
            Salary = request.Salary,
            Status = ApplicationStatus.Applied
        };
        await _jobApplicationRepository.AddAsync(jobApplication);
        await _unitOfWork.SaveChangesAsync();
        return jobApplication.Id;

    }
    public async Task<List<JobApplicationResponse>> GetAllAsync()
    {
        var jobApplications = await _jobApplicationRepository.GetAllAsync();
        var responseList = new List<JobApplicationResponse>();
        foreach (var jobApplication in jobApplications)
        {
            var response = new JobApplicationResponse
            {
                Id = jobApplication.Id,
                JobTitle = jobApplication.JobTitle,
                Location = jobApplication.Location,
                Salary = jobApplication.Salary,
                Status = jobApplication.Status.ToString(),
                CompanyName = jobApplication.Company?.Name ?? string.Empty
            };
            responseList.Add(response);
        }
        return responseList;
    }

    public async Task<JobApplicationResponse?> GetByIdAsync(int id)
    {
        var jobApplication = await _jobApplicationRepository.GetByIdAsync(id);
        if (jobApplication == null)
        {
            return null;
        }
        var response = new JobApplicationResponse
        {
            Id = jobApplication.Id,
            JobTitle = jobApplication.JobTitle,
            Location = jobApplication.Location,
            Salary = jobApplication.Salary,
            Status = jobApplication.Status.ToString(),
            CompanyName = jobApplication.Company?.Name ?? string.Empty
        };
        return response;
    }

    public async Task UpdateAsync(int id, UpdateJobApplicationRequest request)
    {
        var jobApplication = await _jobApplicationRepository.GetByIdAsync(id);
        if (jobApplication == null)
        {
            throw new JobApplicationNotFoundException(id);
        }
        var company = await _companyRepository.GetByIdAsync(request.CompanyId);

        if (company == null)
        {
            throw new CompanyNotFoundException(request.CompanyId);
        }
        try
        {
            await _unitOfWork.BeginTransactionAsync();
            jobApplication.CompanyId = request.CompanyId;
            jobApplication.Company = company;
            jobApplication.JobTitle = request.JobTitle;
            jobApplication.Location = request.Location;
            jobApplication.PostedDate = request.PostedDate;
            jobApplication.AppliedDate = request.AppliedDate;
            jobApplication.ApplicationDeadline = request.ApplicationDeadline;
            jobApplication.Salary = request.Salary;
            var previousStatus = jobApplication.Status;
            var statusChanged = previousStatus != request.Status;

            jobApplication.Status = request.Status;

            if (statusChanged)
            {
                AddStatusHistory(id, previousStatus, request.Status);
            }

            await _jobApplicationRepository.UpdateAsync(jobApplication);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();
        }
        catch
        {
            await _unitOfWork.RollbackAsync();
            throw;
        }
    }
    public async Task DeleteAsync(int id)
    {
        var jobApplication = await _jobApplicationRepository.GetByIdAsync(id);
        if (jobApplication == null)
        {
            throw new JobApplicationNotFoundException(id);
        }
        await _jobApplicationRepository.DeleteAsync(jobApplication);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<IEnumerable<StatusHistoryResponse>> GetStatusHistoryByJobIdAsync(int jobId)
    {
        var jobApplication = await _jobApplicationRepository.GetByIdAsync(jobId);
        if (jobApplication == null)
        {
            throw new JobApplicationNotFoundException(jobId);
        }
       
        var histories = await _statusHistoryRepository.GetStatusHistoryByJobIdAsync(jobId);
        var response = histories.Select(h => new StatusHistoryResponse
        {
            
            JobApplicationId = h.JobApplicationId,
            PreviousStatus = h.PreviousStatus.ToString(),
            NewStatus = h.NewStatus.ToString(),
            ChangedAt = h.ChangedAt
        }).ToList();
        return response;
    }

    private void AddStatusHistory(
    int jobApplicationId,
    ApplicationStatus previousStatus,
    ApplicationStatus newStatus)
    {
        StatusHistory statusHistory = new StatusHistory
        {
            JobApplicationId = jobApplicationId,
            PreviousStatus = previousStatus,
            NewStatus = newStatus,
            ChangedAt = DateTime.UtcNow
        };

        _statusHistoryRepository.AddStatusHistory(statusHistory);

    }

}
