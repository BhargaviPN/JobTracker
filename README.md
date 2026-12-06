# JobTracker – Job Application Tracking System

## Overview

JobTracker is a personal job application management system built using ASP.NET Core and C#.

The goal of this project is to help job seekers organize and track their job applications, manage company information, monitor application progress, and keep track of interviews and reminders.

This project is being developed using a layered architecture with a focus on clean code, separation of concerns, and maintainability.

## Tech Stack

- **Language:** C#
- **Framework:** .NET 10
- **Backend:** ASP.NET Core Web API
- **ORM:** Entity Framework Core
- **Database:** SQL Server
- **Architecture:** Layered Architecture
- **API Documentation:** OpenAPI

## Project Architecture

The solution is organized into the following layers:

- **Domain:** Contains core business entities and enums.
- **Application:** Contains application services, interfaces, and DTOs.
- **Infrastructure:** Handles database access and repository implementations.
- **API:** Handles HTTP requests, dependency injection, and application configuration.

## Core Domain Entities

The initial domain model includes:

- Company
- JobApplication
- StatusHistory
- Interview
- Reminder

Application statuses include:

- Applied
- Screening
- Interview
- Accepted
- Rejected

## Current Development Progress

- [x] Solution and project structure setup
- [x] Initial domain entities and enums
- [x] Entity Framework Core configuration
- [x] Repository abstraction and implementation setup
- [x] Application service layer setup
- [x] Dependency injection configuration
- [ ] Complete database migrations and integration
- [ ] Implement API endpoints
- [ ] Implement application management operations
- [ ] Implement interview and reminder management
- [ ] Add validation and exception handling
- [ ] Add testing

## Getting Started

### Prerequisites

- .NET 10 SDK
- SQL Server
- Visual Studio or Visual Studio Code

### Setup

1. Clone the repository:

   ```bash
   git clone https://github.com/BhargaviPN/JobTracker.git
   ```

2. Navigate to the project directory:

   ```bash
   cd JobTracker
   ```

3. Configure the SQL Server connection string in `appsettings.json`.

4. Restore dependencies:

   ```bash
   dotnet restore
   ```

5. Build the solution:

   ```bash
   dotnet build
   ```

6. Run the API project:

   ```bash
   dotnet run --project src/JobTracker.Api
   ```

## Project Status

This project is currently under active development. New features and improvements are being implemented incrementally.

## Author

Bhargavi P N

[GitHub Profile](https://github.com/BhargaviPN)
