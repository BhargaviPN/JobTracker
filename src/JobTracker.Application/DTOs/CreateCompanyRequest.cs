namespace JobTracker.Application.DTOs;

public class CreateCompanyRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Location { get; set; }
}
