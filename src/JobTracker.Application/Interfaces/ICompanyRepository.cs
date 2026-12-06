using JobTracker.Domain;

namespace JobTracker.Application.Interfaces;

public interface ICompanyRepository
{
    Task<Company?> GetByIdAsync(int id);
}
