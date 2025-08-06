# SchedulerSystem.API/README.md

# Scheduler System API

This document provides an overview of the API project within the Scheduler System solution. The API is built using ASP.NET Core and provides endpoints for managing forms and schedules, as well as triggering manual runs of scheduled jobs.

## Project Structure

- **Controllers**: Contains the API controllers for managing forms and schedules.
  - `FormsController.cs`: Manages form creation and retrieval.
  - `SchedulesController.cs`: Manages schedule creation and retrieval.
  - `ManualRunController.cs`: Triggers manual runs of schedules.

- **Program.cs**: The entry point of the ASP.NET Core application.

- **Startup.cs**: Configures services and the application pipeline.

- **appsettings.json**: Contains configuration settings for the application.

- **Authentication**: Contains middleware for API key authentication.
  - `ApiKeyMiddleware.cs`: Middleware for validating API keys.

## API Endpoints

### Forms

- **POST /api/forms**: Create a new form.
- **GET /api/forms**: Retrieve all forms.

### Schedules

- **POST /api/schedules**: Create a new schedule.
- **GET /api/schedules**: Retrieve all schedules.

### Manual Runs

- **POST /api/manualrun/{scheduleId}**: Trigger a manual run for the specified schedule.

## Setup Instructions

1. Clone the repository.
2. Navigate to the `SchedulerSystem.API` directory.
3. Restore the NuGet packages:
   ```
   dotnet restore
   ```
4. Update the `appsettings.json` file with your database connection string and Azure Storage Queue settings.
5. Run the application:
   ```
   dotnet run
   ```

## Testing the API

You can use tools like Postman to test the API endpoints. Import the provided Postman collection located in the `Postman` directory to get started with testing.

## Additional Information

For more details on the overall solution, including the core and infrastructure projects, refer to their respective README files.