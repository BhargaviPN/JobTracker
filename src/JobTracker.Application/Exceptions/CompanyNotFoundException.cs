namespace JobTracker.Application.Exceptions;

public class CompanyNotFoundException : Exception
{
    public CompanyNotFoundException(int companyId) : base($"Company with ID {companyId} not found.")
    {

    }
}
