using JobTracker.Application.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace JobTracker.Api.Exceptions;

public class GlobalExceptionHandler : IExceptionHandler
{
   public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is CompanyNotFoundException)
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            await context.Response.WriteAsJsonAsync(new { error = exception.Message },cancellationToken);
            return true;
        }

        if(exception is JobApplicationNotFoundException)
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            await context.Response.WriteAsJsonAsync(new { error = exception.Message }, cancellationToken);
            return true;
        }

        if(exception is InterviewNotFoundException)
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            await context.Response.WriteAsJsonAsync(new { error = exception.Message }, cancellationToken);
            return true;
        }

        if (exception is ReminderNotFoundException)
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            await context.Response.WriteAsJsonAsync(new { error = exception.Message }, cancellationToken);
            return true;
        }


        return false;
    }
}
