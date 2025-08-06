# SchedulerSystem.Functions README.md

# Scheduler System Functions

This project contains Azure Functions that handle the scheduling and execution of jobs for the Scheduler System. It includes both timer-triggered and HTTP-triggered functions to manage job execution based on defined schedules.

## Project Structure

- **TimerFunctions**
  - `ScheduledJobTimerFunction.cs`: Contains the Azure Function that triggers scheduled jobs based on their defined frequencies (Daily, Monthly, Quarterly, Annual).
  
- **HttpFunctions**
  - `ManualJobTriggerFunction.cs`: Contains the Azure Function that allows manual triggering of jobs via HTTP requests.

- **Queue**
  - `AzureQueueService.cs`: Provides methods for interacting with Azure Storage Queue to enqueue job messages.

- **Models**
  - `QueueMessageModel.cs`: Defines the model for messages sent to the Azure Storage Queue.

## Setup Instructions

1. **Azure Functions Core Tools**: Ensure you have the Azure Functions Core Tools installed to run and test the functions locally.

2. **Local Settings**: Configure your `local.settings.json` file with the necessary Azure Storage connection strings and any other required settings.

3. **Dependencies**: Restore the NuGet packages required for the Azure Functions project.

## How to Run the Functions

1. Open the project in your preferred IDE.
2. Use the Azure Functions Core Tools to run the functions locally:
   ```
   func start
   ```

3. Access the timer function via the Azure Functions runtime, or trigger the HTTP function using a tool like Postman.

## Testing the Functions

- **Timer Function**: The timer function will run based on the schedule defined in the Azure Functions configuration. Ensure that the timer is set correctly in the `function.json` file.

- **Manual Trigger Function**: You can test the manual trigger function by sending an HTTP request to the endpoint defined in `ManualJobTriggerFunction.cs`. Use Postman or any other API testing tool to send a request with the necessary parameters.

## Seeding Initial Data

To seed initial data for testing, you can create forms and schedules using the API endpoints provided in the SchedulerSystem.API project. Ensure that the necessary forms are created before scheduling jobs against them.

## Logging

All executions of scheduled jobs will be logged. Ensure that logging is configured properly to capture success and failure statuses for each job execution.

## Additional Notes

- Ensure that you have the necessary permissions to access Azure Storage Queue and other Azure resources.
- Consider implementing retry logic for failed job executions in future iterations of the project.