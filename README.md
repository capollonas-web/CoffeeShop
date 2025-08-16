# Coffee Order Processing System

A .NET-based Web API and background service for processing coffee orders, built with asynchronous programming, Entity Framework Core, SQLite, and an Angular frontend.

---

## Prerequisites

- Visual Studio Community 2022 with **ASP.NET and Web Development** workload  
- .NET 8 SDK  
- SQLite (handled via NuGet package `Microsoft.Data.Sqlite`)  
- Node.js 18+  
- Angular CLI (install globally):
  ```bash
  npm install -g @angular/cli
  ```

---

## Setup Instructions

### Clone or Extract
Clone the repository or extract the ZIP file to a directory named **CoffeeShop**.

---

### Backend (API)

1. Open **CoffeeShop.sln** in Visual Studio Community 2022.  
2. **Restore NuGet Packages**:  
   Right-click the solution in Solution Explorer and select **"Restore NuGet Packages."**  
3. **Set Startup Project**:  
   Set `CoffeeShop.Api` as the startup project.  
4. **Run the Application**:  
   Press **F5** or select **"Start Debugging"** to run the API.  
   - The SQLite database (`coffee.db`) will be created automatically in the `CoffeeShop.Api` directory.  
5. **Test the API**:  
   - Open Swagger UI at `https://localhost:<port>/swagger` (port typically `55027`, `5001`, or `7182`).  
   - Endpoints:  
     - `POST /api/orders` → Submit orders  
     - `GET /api/orders` → List all orders  
     - `GET /api/orders/{id}` → Check order status  

---

### Frontend (Angular)

1. Open a terminal and navigate to the `coffee-frontend` folder:
   ```bash
   cd coffee-frontend
   ```
2. Install dependencies:
   ```bash
   npm install
   ```
3. Run the Angular app:
   ```bash
   npm run start
   ```
4. Open the UI in a browser at [http://localhost:4200](http://localhost:4200).

---

## Design Decisions

- **Architecture**: Clean separation with projects for API, Core Domain, Infrastructure, and Frontend; adheres to SOLID principles.  
- **Database**: Uses SQLite for simplicity and portability, with Entity Framework Core for data access.  
- **Background Service**: Implemented using `BackgroundService` for continuous order processing with retry logic.  
- **Error Handling**: Retry logic (up to 3 attempts) for order processing, with failures logged and marked as `Failed`.  
- **Frontend**: Angular app restricts input to valid sizes, coffee types, milk types, and temperatures.  

---

## Assumptions

- The `PayloadJson` field stores the coffee order payload as a JSON string, validated on submission.  
- Simulated errors in the background service occur randomly (10% chance) for testing retry logic.  
- The API runs on HTTPS by default in Visual Studio’s Debug mode.  
- No authentication is implemented, as it was not specified in the requirements.  

---

## Testing

### From Swagger (API only)
Use Swagger UI to test endpoints.

Example `POST /api/orders` payload:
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
```

### From Angular (Full System)
1. Go to [http://localhost:4200](http://localhost:4200).  
2. Submit a new coffee order using the UI form.  
3. Track the order status live until it is `Ready` or `Failed`.  
4. View all orders in the **Orders List** page (with ID, Coffee Type, Status, etc.).  

---
