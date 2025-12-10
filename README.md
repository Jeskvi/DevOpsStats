# Radiometer DevOps Project Statistics Tool  
Home assignment - Jesper Kvist

This solution collects and visualizes statistics from an Azure DevOps project.  
The system consists of three components:

1. **Console Collector** - periodically collects project statistics  
2. **REST API** - exposes collected data from the database  
3. **React UI** - visualizes data trends in a dashboard  

The architecture is intentionally simple, modular, and easy to extend and demonstrate.

---

## 1. Azure DevOps Setup

A dedicated Azure DevOps project was created using the Agile process template.  
The project includes:

- Feature work items  
- Bug work items  

These work item types form the basis of the statistics collected by the system.

---

## 2. Console Collector (DevOpsStats)

The Console Collector retrieves statistics from Azure DevOps REST API and stores them in a SQL database.

### Functionality

- Loads configuration from `appsettings.json`  
- Calls Azure DevOps REST API to count Features and Bugs  
- Inserts statistics into an SQL database  
- Uses a timer-based execution model for periodic data collection

### Architecture

- `IAzureDevOpsService` defines the API contract  
- `AzureDevOpsService` handles communication with Azure DevOps  
- `CollectAndStoreStatsAsync` performs the entire data collection workflow  
- `InsertStatsIntoDatabase` inserts results into the database  


### Configuration Requirements

Before running the solution, you must update the Azure DevOps settings in appsettings.json.
The following fields must be replaced with your own values:

"AzureDevOps": {
  "Organization": "YOUR_ORGANIZATION_NAME",
  "Project": "HelloWorld",
  "PatToken": "YOUR_PERSONAL_ACCESS_TOKEN"
}
 
### Running the collector

```
dotnet run --project DevOpsStats
```

---

## 3. REST API (DevOpsStats.Api)

The REST API exposes collected statistics for consumption by the UI.

### Endpoint

| Method | Route            | Description                      |
|--------|------------------|----------------------------------|
| GET    | /api/statistics  | Returns all stored data points   |

### Technology

- .NET 9 Web API  
- Controller-based architecture  
- Swagger UI documentation  
- CORS enabled for the frontend  

### Running the API

```
dotnet run --project DevOpsStats.Api
```

Swagger is available at:

```
https://localhost:7156/swagger
```

---

## 4. React UI (DevOpsStats.Ui)

The React application visualizes project statistics as a time-based chart.

### Functionality

- Fetches statistics via the REST API  
- Displays Feature and Bug count trends over time  
- Formats timestamps for readability  
- Styled using colors inspired by Radiometers identity  

### Technology stack

- React  
- Vite  
- Chart.js  
- Fetch API  

### Running the UI

```
npm install
npm run dev
```

Available at:

```
http://localhost:5173
```

---

## 5. SQL Database

The solution uses LocalDB for simplicity and portability.

Table definition:

```sql
CREATE TABLE ProjectStats (
    Id INT IDENTITY PRIMARY KEY,
    Timestamp DATETIME NOT NULL,
    FeatureCount INT NOT NULL,
    BugCount INT NOT NULL
);
```

A new record is inserted on each timer execution.

---

## 6. Architecture Overview

```
Azure DevOps REST API
        |
        v
Console Collector (Timer-based)
        |
        v
SQL Database (ProjectStats)
        |
        v
REST API (DevOpsStats.Api)
        |
        v
React UI (DevOpsStats.Ui)
```

---

## 7. Design Principles

- Clean and readable codebase  
- Separation of concerns  
- Interface-based architecture for flexibility and testability  
- Asynchronous operations  
- Timer instead of infinite loop for periodic processing  
- Simple setup suitable for demonstration and extension  

---

## 8. Potential Future Enhancements

- Structured logging (e.g., Serilog)  
- Dependency Injection for the Console Collector  
- Docker-compose for unified environment setup  
- Support for additional work item types and visualizations  
- Cycle time / lead time analytics  
- CI/CD pipeline using Azure DevOps pipelines  
