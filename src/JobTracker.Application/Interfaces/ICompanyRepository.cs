using JobTracker.Domain;

namespace JobTracker.Application.Interfaces;

public interface ICompanyRepository
{
    Task<Company?> GetByIdAsync(int id);
    Task AddAsync(Company company);
    Task<List<Company>> GetAllAsync();
    Task UpdateAsync(Company company);
    Task DeleteAsync(Company company);
}
