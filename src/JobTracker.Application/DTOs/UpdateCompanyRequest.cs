namespace JobTracker.Application.DTOs;

public class UpdateCompanyRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Location { get; set; }
}
