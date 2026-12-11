using JobTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using JobTracker.Application.Interfaces;
using JobTracker.Infrastructure.Repositories;
using JobTracker.Application.Services;
using JobTracker.Application.DTOs;
using JobTracker.Api.Exceptions;
using JobTracker.Infrastructure.UnitOfWork;
var builder = WebApplication.CreateBuilder(args);
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(
        new System.Text.Json.Serialization.JsonStringEnumConverter());
});

// Add services to the container.
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<
    IJobApplicationRepository,
    JobApplicationRepository>();
builder.Services.AddScoped<ICompanyRepository, CompanyRepository>();
builder.Services.AddScoped<IStatusHistoryRepository, StatusHistoryRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IInterviewRepository, InterviewRepository>();
builder.Services.AddScoped<IReminderRepository, ReminderRepository>();

builder.Services.AddScoped<JobApplicationService>();
builder.Services.AddScoped<CompanyService>();
builder.Services.AddScoped<InterviewService>();
builder.Services.AddScoped<ReminderService>();
var app = builder.Build();
app.UseExceptionHandler();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Job Application Endpoints
app.MapPost("/jobapplications", async (CreateJobApplicationRequest request, JobApplicationService service) =>
{
    var id = await service.CreateAsync(request);
    return Results.Created($"/jobapplications/{id}", new { Id = id, Message = "Job application created successfully." });
});

app.MapGet("/jobapplications", async (JobApplicationService service) =>
{
    var jobApplications = await service.GetAllAsync();
    return Results.Ok(jobApplications);
});
app.MapGet("/jobapplications/{id:int}", async (int id, JobApplicationService service) =>
{
    var jobApplication = await service.GetByIdAsync(id);
    if (jobApplication == null)
    {
        return Results.NotFound(new { Message = $"Job application with ID {id} not found." });
    }
    return Results.Ok(jobApplication);
});


app.MapPut("/jobapplications/{id:int}", async (
int id, UpdateJobApplicationRequest request, JobApplicationService service) =>
{
    await service.UpdateAsync(id, request);
    return Results.NoContent();
});

app.MapDelete("/jobapplications/{id:int}", async (int id, JobApplicationService service) =>
{
    await service.DeleteAsync(id);
    return Results.NoContent();
});


// Company Endpoints
app.MapGet("/companies", async (CompanyService service) =>
{
    var companies = await service.GetAllAsync();
    return Results.Ok(companies);
});

app.MapGet("/companies/{id:int}", async (int id, CompanyService service) =>
{
    var company = await service.GetByIdAsync(id);
    return Results.Ok(company);
});

app.MapPost("/companies", async (CreateCompanyRequest request, CompanyService service) =>
{
    var id = await service.CreateAsync(request);
    return Results.Created($"/companies/{id}", new { Id = id, Message = "Company created successfully." });
});

app.MapPut("/companies/{id:int}", async (int id, UpdateCompanyRequest request, CompanyService service) =>
{
    await service.UpdateAsync(id, request);
    return Results.NoContent();
});

app.MapDelete("/companies/{id:int}", async (int id, CompanyService service) =>
{
    await service.DeleteAsync(id);
    return Results.NoContent();
});


//Status History Endpoints
app.MapGet("/jobapplications/{id:int}/statushistory", async (int id, JobApplicationService service) =>
{
    var statusHistory = await service.GetStatusHistoryByJobIdAsync(id);
    return Results.Ok(statusHistory);
});


// Interview Endpoints
app.MapPost("/interviews", async (CreateInterviewRequest request, InterviewService service) =>
{
    var id = await service.AddInterviewAsync(request);
    return Results.Created($"/interviews/{id}", new { Id = id, Message = "Interview created successfully." });
});

app.MapGet("/interviews", async (InterviewService service) =>
{
    var interviews = await service.GetAllInterviewsAsync();
    return Results.Ok(interviews);
});

app.MapGet("/interviews/{id:int}", async (int id, InterviewService service) =>
{
    var interview = await service.GetInterviewByIdAsync(id);
    if (interview == null)
    {
        return Results.NotFound(new { Message = $"Interview with ID {id} not found." });
    }
    return Results.Ok(interview);
});

app.MapGet("/jobapplications/{id:int}/interviews", async (int id, InterviewService service) =>
{
    var interviews = await service.GetInterviewsByJobApplicationIdAsync(id);
    return Results.Ok(interviews);
});
app.MapPut("/interviews/{id:int}", async (int id, UpdateInterviewRequest request, InterviewService service) =>
{
    await service.UpdateInterviewAsync(id, request);
    return Results.NoContent();
});

// Reminder Endpoints
app.MapPost("/reminders", async (CreateReminderRequest request, ReminderService service) =>
{
    var id = await service.CreateReminderAsync(request);
    return Results.Created($"/reminders/{id}", new { Id = id, Message = "Reminder created successfully." });
});
app.MapGet("/reminders/{id:int}", async (int id, ReminderService service) =>
{
    var reminder = await service.GetReminderByIdAsync(id);
    if (reminder == null)
    {
        return Results.NotFound(new { Message = $"Reminder with ID {id} not found." });
    }
    return Results.Ok(reminder);
});
app.MapGet("/reminders", async (ReminderService service) =>
{
    var reminders = await service.GetAllRemindersAsync();
    return Results.Ok(reminders);
});
app.MapDelete("/reminders/{id:int}", async (int id, ReminderService service) =>
{
    await service.DeleteReminderAsync(id);
    return Results.NoContent();
});
app.MapPut("/reminders/{id:int}", async (int id, UpdateReminderRequest request, ReminderService service) =>
{
    await service.UpdateReminderAsync(id, request);
    return Results.NoContent();
});
app.MapGet("/jobapplications/{id:int}/reminders", async (int id, ReminderService service) =>
{
    var reminders = await service.GetRemindersByJobApplicationIdAsync(id);
    return Results.Ok(reminders);
});

app.Run();


