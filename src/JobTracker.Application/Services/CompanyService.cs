using JobTracker.Application.DTOs;
using JobTracker.Application.Exceptions;
using JobTracker.Application.Interfaces;
using JobTracker.Domain;

namespace JobTracker.Application.Services;

public class CompanyService
{
    private readonly ICompanyRepository _companyRepository;
    private readonly IUnitOfWork _unitOfWork;
    public CompanyService(ICompanyRepository companyRepository, IUnitOfWork unitOfWork)
    {
        _companyRepository = companyRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<CompanyResponse> GetByIdAsync(int id)
    {
        var company = await _companyRepository.GetByIdAsync(id);
        if(company == null)
        {
            throw new CompanyNotFoundException(id);
        }
        var response = new CompanyResponse
        {
            Id = company.Id,
            Name = company.Name,
            Location = company.Location
        };
        return response;
    }

    public async Task<List<CompanyResponse>> GetAllAsync()
    {
        var companies = await _companyRepository.GetAllAsync();
        var response = companies.Select(c => new CompanyResponse
        {
            Id = c.Id,
            Name = c.Name,
            Location = c.Location
        }).ToList();
        return response;
    }

    public async Task<int> CreateAsync(CreateCompanyRequest request)
    {
        var company = new Company
        {
            Name = request.Name,
            Location = request.Location
        };
        await _companyRepository.AddAsync(company);
        await _unitOfWork.SaveChangesAsync();
        return company.Id;
    }

    public async Task UpdateAsync(int id, UpdateCompanyRequest request)
    {
        var company = await _companyRepository.GetByIdAsync(id);
        if (company == null)
        {
            throw new CompanyNotFoundException(id);
        }
        company.Name = request.Name;
        company.Location = request.Location;
        await _companyRepository.UpdateAsync(company);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var company = await _companyRepository.GetByIdAsync(id);
        if (company == null)
        {
            throw new CompanyNotFoundException(id);
        }
        await _companyRepository.DeleteAsync(company);
        await _unitOfWork.SaveChangesAsync();
    }
}
