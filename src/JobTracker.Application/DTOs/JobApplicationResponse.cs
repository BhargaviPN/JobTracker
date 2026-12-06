using System;
using System.Collections.Generic;
using System.Text;

namespace JobTracker.Application.DTOs;

public class JobApplicationResponse
{
    public int Id { get; set; }
    public string JobTitle { get; set; } = string.Empty;
    public string? Location { get; set; }
    public decimal Salary { get; set; }
    public string Status { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
}
