namespace JobTracker.Application.Exceptions;

public class JobApplicationNotFoundException : Exception
{
    public JobApplicationNotFoundException(int jobApplicationId)
        : base($"Job application with ID {jobApplicationId} does not exist.")
    {
    }
}