# PC Components Manager API

A lightweight, asynchronous REST Web API built with **ASP.NET Core** and **Entity Framework Core (Code First)** to manage computer setups and their respective components.

## Architecture & Layout

The project strictly follows a layered architecture to maintain a clean separation of concerns:

* **Presentation Layer (API):** Handles incoming HTTP requests and returns standardized status codes.
* **Business Logic / DTO Layer:** Prevents database leakage by utilizing dedicated Data Transfer Objects (DTOs) for data modification, creation, and presentation.
* **Data Layer:** Utilizes Entity Framework Core with an underlying file-based SQLite relational database.

---

## Database Schema & Configurations

The database model is configured dynamically via EF Core Migrations and utilizes Fluent API to map complex relationships:
* **Many-to-Many Relationship:** Configured between `PCs` and `Components` via the junction entity `PCComponents` using a composite primary key (`PCId`, `ComponentCode`).
* **One-to-Many Relationships:** Links components to their distinct `ComponentTypes` and `ComponentManufacturers`.
* **Constraints:** Enforces strict limits including data types, field requirements, and character length limits (e.g., `char(10)` code keys).
* **Seeding:** The database is automatically populated with initial development data (minimum of 3 records per table) upon the execution of migrations.

---

## API Endpoints & Logic

### Computers Management (`api/pcs`)

* **`GET api/pcs`**
  Returns a comprehensive list of all stored computer sets with basic details (Name, Weight, Warranty, Creation Timestamp, and Stock status).
  
* **`POST api/pcs`**
  Creates and registers a new computer system in the database using a request DTO. Returns a `201 Created` status code along with the created resource upon success.
  
* **`PUT api/pcs/{id}`**
  Modifies the details of an existing computer system mapped to the provided ID. Returns `200 OK`.
  
* **`DELETE api/pcs/{id}`**
  Permanently removes a computer setup from the store. Configured cascade rules automatically clear out the associated `PCComponents` links. Returns `204 No Content`.

### Component Inspection (`api/pcs/{id}/components`)

* **`GET api/pcs/{id}/components`**
  Fetches a breakdown of the specific components assigned to a computer system, displaying component codes, names, and the quantities present in that exact build. Returns a `404 Not Found` if the targeted PC ID does not exist.

---

## Technical Stack & Dependencies

* **Runtime:** .NET 9.0 SDK
* **Database Engine:** Microsoft.EntityFrameworkCore.Sqlite (v9.0.0)
* **Design & Tooling:** Microsoft.EntityFrameworkCore.Design (v9.0.0)
* **API Documentation:** Swashbuckle.AspNetCore (v7.2.0) / Swagger UI

---

## Quick Start & Local Execution

### 1. Prerequisites
Ensure you have the global Entity Framework tools installed on your machine:
```bash
dotnet tool install --global dotnet-ef
