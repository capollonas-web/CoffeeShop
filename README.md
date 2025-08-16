# Coffee Order Processing System

A .NET-based Web API and background service for processing coffee orders, built with asynchronous programming, Entity Framework Core, and SQLite.

## Prerequisites
- Visual Studio Community 2022 with ASP.NET and web development workload.
- .NET 8 SDK.
- SQLite (handled via NuGet package `Microsoft.Data.Sqlite`).

## Setup Instructions
1. **Clone or Extract**:
   - Clone the repository or extract the ZIP file to a directory named `CoffeeShop`.
2. **Open Solution**:
   - Open `CoffeeShop.sln` in Visual Studio Community 2022.
3. **Restore NuGet Packages**:
   - Right-click the solution in Solution Explorer and select "Restore NuGet Packages."
4. **Set Startup Project**:
   - Set `CoffeeShop.Api` as the startup project.
5. **Run the Application**:
   - Press F5 or select "Start Debugging" to run the API.
   - The SQLite database (`coffee.db`) will be created automatically in the `CoffeeShop.Api` directory.
6. **Test the API**:
   - Open Swagger UI at `https://localhost:<port>/swagger` (port is typically 5001 or 7182).
   - Use the `POST /orders` endpoint to submit orders, `GET /orders` to list all orders, and `GET /orders/{id}` to check order status.

## Design Decisions
- **Architecture**: Follows clean architecture with separate projects for API, core domain, infrastructure, and tests to adhere to SOLID principles.
- **Database**: Uses SQLite for simplicity and portability, with Entity Framework Core for data access.
- **Background Service**: Implemented using `BackgroundService` for continuous order processing with retry logic.
- **Error Handling**: Includes retry logic (up to 3 attempts) for order processing with logging of failures.
- **Testing**: Includes unit tests for the order processing logic using xUnit and Moq.

## Assumptions
- The `PayloadJson` field stores the coffee order payload as a JSON string, validated on submission.
- Simulated errors in the background service occur randomly (10% chance) for testing retry logic.
- The API runs on HTTPS by default in Visual Studio's Debug mode.
- No authentication is implemented, as it was not specified in the requirements.

## Testing
- Use Swagger UI to test endpoints.
- Example `POST /orders` payload:
  ```json
  {
    "size": "Medium",
    "coffeeType": "Latte",
    "milkType": "Almond",
    "sugarCount": 1,
    "extraShot": true,
    "temperature": "Hot",
    "notes": "No foam, please"
  }