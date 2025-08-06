# SchedulerSystem.Infrastructure README.md

# Scheduler System Infrastructure

This project contains the infrastructure layer for the Scheduler System, which includes the Entity Framework Core setup, database migrations, and repository implementations for managing the application's data.

## Project Structure

- **Data**: Contains the `SchedulerDbContext` and its factory for database interactions.
- **Migrations**: Holds the migration files for creating and updating the database schema.
- **Repositories**: Implements the repository pattern for CRUD operations on the entities.
- **SQL**: Contains SQL scripts for creating the necessary tables in the database.

## Getting Started

### Prerequisites

- .NET 6 or .NET 8 SDK
- SQL Server
- Entity Framework Core

### Setup Instructions

1. **Clone the Repository**: Clone the repository to your local machine.
2. **Install Dependencies**: Navigate to the `SchedulerSystem.Infrastructure` directory and run the following command to restore the NuGet packages:
   ```
   dotnet restore
   ```
3. **Database Configuration**: Update the connection string in the `appsettings.json` file of the `SchedulerSystem.API` project to point to your SQL Server instance.

4. **Run Migrations**: Apply the migrations to create the database schema. You can do this by running:
   ```
   dotnet ef database update
   ```

### Seeding Initial Data

To seed initial data, you can create a method in the `SchedulerDbContext` to add default forms and schedules. Call this method in the `Program.cs` file after the database is created.

### Repository Usage

The repositories can be injected into your services or controllers to perform CRUD operations on the `Form`, `Schedule`, and `ScheduleRunLog` entities.

## Contributing

Contributions are welcome! Please feel free to submit a pull request or open an issue for any enhancements or bug fixes.

## License

This project is licensed under the MIT License. See the LICENSE file for details.