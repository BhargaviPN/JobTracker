namespace JobTracker.Application.Exceptions;

public class InterviewNotFoundException : Exception
{
    public InterviewNotFoundException(int interviewId)
        : base($"Interview with ID {interviewId} does not exist.")
    {
    }

}
