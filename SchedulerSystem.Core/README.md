# SchedulerSystem.Core/README.md

# Scheduler System Core

This project contains the core components of the Scheduler System, including entities, enums, and Data Transfer Objects (DTOs) that are essential for the application's functionality.

## Project Structure

- **Entities**: Contains the definitions of the main entities used in the application.
  - `Form.cs`: Represents a form that can be scheduled.
  - `Schedule.cs`: Represents a schedule associated with a form.
  - `ScheduleRunLog.cs`: Logs the execution details of a schedule.
  - `LastRunTracker.cs`: Tracks the last run time and status of a schedule.

- **Enums**: Contains enumerations used throughout the application.
  - `FrequencyType.cs`: Defines the frequency types for scheduling jobs (Daily, Monthly, Quarterly, Annual).

- **DTOs**: Contains Data Transfer Objects for transferring data between layers.
  - `FormDto.cs`: DTO for the Form entity.
  - `ScheduleDto.cs`: DTO for the Schedule entity.
  - `ScheduleRunLogDto.cs`: DTO for the ScheduleRunLog entity.

## Usage

This core library is intended to be used by the Infrastructure and API projects to manage scheduling functionalities. It provides a clear structure for defining the data models and their interactions.

## Development

To contribute to this project, please follow the coding standards and guidelines established in the main repository. Ensure that all new features are covered by unit tests.

## License

This project is licensed under the MIT License. See the LICENSE file for more details.