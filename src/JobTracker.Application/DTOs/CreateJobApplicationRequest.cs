namespace JobTracker.Application.DTOs;

public class CreateJobApplicationRequest
{
    public int CompanyId { get; set; }
    public string JobTitle { get; set; } = string.Empty;
    public string? Location { get; set; }
    public DateTime PostedDate { get; set; }
    public DateTime AppliedDate { get; set; }
    public DateTime ApplicationDeadline { get; set; }
    public decimal Salary { get; set; }
}
