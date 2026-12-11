using JobTracker.Application.DTOs;
using JobTracker.Application.Exceptions;
using JobTracker.Application.Interfaces;
using JobTracker.Domain;

namespace JobTracker.Application.Services;

public class InterviewService
{
    private readonly IInterviewRepository _interviewRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJobApplicationRepository _jobApplicationRepository;
    public InterviewService(IInterviewRepository interviewRepository, IUnitOfWork unitOfWork, IJobApplicationRepository jobApplicationRepository)
    {
        _interviewRepository = interviewRepository;
        _unitOfWork = unitOfWork;
        _jobApplicationRepository = jobApplicationRepository;
    }
    public async Task<InterviewResponse?> GetInterviewByIdAsync(int id)
    {
        var interviewresponse = await _interviewRepository.GetInterviewByIdAsync(id);
        if (interviewresponse == null)
        {
            return null;
        }
        var result = new InterviewResponse
        {
            Id = interviewresponse.Id,
            JobApplicationId = interviewresponse.JobApplicationId,
            InterviewDate = interviewresponse.ScheduledAt,
            Type = interviewresponse.Type,
            InterviewerName = interviewresponse.InterviewerName,
            Mode = interviewresponse.Mode,
            Status = interviewresponse.Status,
            CompanyName = interviewresponse.JobApplication.Company.Name,
            JobTitle = interviewresponse.JobApplication.JobTitle
        };
        return result;
    }
    public async Task<IEnumerable<InterviewResponse>> GetAllInterviewsAsync()
    {
        var interviews = await _interviewRepository.GetAllInterviewsAsync();
        return interviews.Select(i => new InterviewResponse
        {
            Id = i.Id,
            JobApplicationId = i.JobApplicationId,
            InterviewDate = i.ScheduledAt,
            Type = i.Type,
            InterviewerName = i.InterviewerName,
            Mode = i.Mode,
            Status = i.Status,
            CompanyName = i.JobApplication.Company.Name,
            JobTitle = i.JobApplication.JobTitle
        });
    }
    public async Task<IEnumerable<InterviewResponse>> GetInterviewsByJobApplicationIdAsync(int jobApplicationId)
    {
        if (jobApplicationId <= 0)
        {
            throw new ArgumentException("Job application ID must be greater than zero.");
        }

        var jobApplication = await _jobApplicationRepository.GetByIdAsync(jobApplicationId);

        if (jobApplication == null)
        {
            throw new JobApplicationNotFoundException(jobApplicationId);
        }

        var interviews = await _interviewRepository
            .GetInterviewsByJobApplicationIdAsync(jobApplicationId);

        return interviews.Select(i => new InterviewResponse
        {
            Id = i.Id,
            JobApplicationId = i.JobApplicationId,
            InterviewDate = i.ScheduledAt,
            Type = i.Type,
            InterviewerName = i.InterviewerName,
            Mode = i.Mode,
            Status = i.Status,
            CompanyName = i.JobApplication.Company.Name,
            JobTitle = i.JobApplication.JobTitle
        });
    }
    public async Task<int> AddInterviewAsync(CreateInterviewRequest request)
    {
        if (request.JobApplicationId <= 0)
        {
            throw new ArgumentException("Job application ID must be greater than zero.");
        }

        var jobApplication = await _jobApplicationRepository
            .GetByIdAsync(request.JobApplicationId);

        if (jobApplication == null)
        {
            throw new JobApplicationNotFoundException(request.JobApplicationId);
        }

        var interview = new Interview
        {
            JobApplicationId = request.JobApplicationId,
            ScheduledAt = request.InterviewDate,
            Type = request.Type,
            InterviewerName = request.InterviewerName,
            Mode = request.Mode,
            Status = InterviewStatus.Pending,
            JobApplication = jobApplication
        };

        var addedInterview = _interviewRepository.AddInterview(interview);

        await _unitOfWork.SaveChangesAsync();

        return addedInterview.Id;
    }
    public async Task UpdateInterviewAsync(int id, UpdateInterviewRequest request)
    {
        var interview = await _interviewRepository.GetInterviewByIdAsync(id);
        if (interview == null)
        {
            throw new InterviewNotFoundException(id);
        }
        interview.ScheduledAt = request.ScheduledAt;
        interview.Mode = request.Mode;
        interview.InterviewerName = request.InterviewerName;
        interview.Type = request.Type;
        interview.Status = request.Status;
        await _unitOfWork.SaveChangesAsync();
    }

}
