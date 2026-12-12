# Persons API

A small ASP.NET Core Web API that serves people records from SQL Server through **Entity Framework Core**, using the repository pattern so the data source can be swapped without touching the controller.

Built in 2020 while learning ASP.NET Core; upgraded to **.NET 8 / EF Core 8** in 2026.

## Endpoints

| Method | Route | Response |
| --- | --- | --- |
| GET | `/api/persons` | All people (200) |
| GET | `/api/persons/{id}` | One person (200), or 404 if the id doesn't exist |

## How it's built

- `Controllers/PersonsController.cs`: HTTP layer only; depends on the `IPersonRepo` interface.
- `Data/SqlPersonRepo.cs`: EF Core implementation backed by `PersonContext`.
- `Data/MockPersonRepo.cs`: in-memory implementation for running without a database.
- `Migrations/`: EF Core migration that creates the `People` table.

## Run it

Requirements: [.NET 8 SDK](https://dotnet.microsoft.com/download).

**Without a database** (mock data):

```bash
cd WebAPI
set UseMockData=true
dotnet run
```

**With SQL Server LocalDB** (the default connection string in `appsettings.json`):

```bash
dotnet tool install --global dotnet-ef
cd WebAPI
dotnet ef database update
dotnet run
```

Then open `https://localhost:5001/api/persons`.
