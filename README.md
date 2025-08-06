# Scheduler System

## Overview
The Scheduler System is a full-featured scheduling application that allows users to manage forms and schedules with various frequencies. It supports daily, periodic, and manual job scheduling, integrates with Azure Storage Queue for job enqueuing, and tracks the last successful run of each schedule.

## Project Structure
The project is organized into several components:

- **SchedulerSystem.Core**: Contains the core entities, enums, and DTOs.
- **SchedulerSystem.Infrastructure**: Manages the database context, migrations, and repositories.
- **SchedulerSystem.API**: Provides the ASP.NET Core Web API for managing forms and schedules.
- **SchedulerSystem.Functions**: Contains Azure Functions for scheduled and manual job execution.
- **Postman**: Includes a collection of Postman requests for testing the API.

## Setup Instructions

### Prerequisites
- .NET 6 or .NET 8 SDK
- SQL Server
- Azure Storage Account
- Azure Functions Core Tools

### Database Setup
1. Create a new SQL Server database.
2. Run the SQL scripts located in `SchedulerSystem.Infrastructure/SQL` to create the necessary tables:
   - `CreateFormsTable.sql`
   - `CreateSchedulesTable.sql`
   - `CreateScheduleRunLogTable.sql`
   - `CreateLastRunTrackerTable.sql`

### EF Core Migrations
1. Navigate to the `SchedulerSystem.Infrastructure` project.
2. Run the following command to apply migrations:
   ```
   dotnet ef database update
   ```

### Running the API
1. Navigate to the `SchedulerSystem.API` project.
2. Run the application using:
   ```
   dotnet run
   ```
3. The API will be available at `http://localhost:5000`.

### Testing Azure Functions
1. Navigate to the `SchedulerSystem.Functions` project.
2. Run the Azure Functions locally using:
   ```
   func start
   ```
3. The timer functions will run based on the configured schedule, and the HTTP functions can be triggered via Postman.

### Seeding Initial Data
You can seed initial data by creating forms and schedules through the API endpoints. Use the Postman collection provided in the `Postman` directory to test the API.

## API Endpoints
- **Forms**
  - `POST /api/forms`: Create a new form.
  - `GET /api/forms`: Retrieve all forms.

- **Schedules**
  - `POST /api/schedules`: Create a new schedule.
  - `GET /api/schedules`: Retrieve all schedules.

- **Manual Run**
  - `POST /api/manualrun`: Trigger a manual run of a schedule.

## Postman Collection
The Postman collection is located in the `Postman` directory and contains all the requests needed to test the API endpoints.

## Conclusion
This Scheduler System is designed to be scalable and decoupled, with logging for all schedule executions. It supports future enhancements such as retry logic and secure endpoints. For any issues or contributions, please refer to the project's repository.