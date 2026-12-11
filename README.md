# NET LEARN

A learning project built with ASP.NET Core, Entity Framework Core, and SQLite. It exposes a work-items API with CRUD operations and paging.

## Requirements

- .NET 10 SDK

## Run tests

From this directory, run the focused WorkItem tests:

```sh
dotnet test tests/NetLearn.Tests/NetLearn.Tests.csproj
```

## Run locally

From this directory, restore the local Entity Framework tool and NuGet packages, create the SQLite schema, and start the API:

```sh
dotnet tool restore
dotnet restore
dotnet ef database update
dotnet run
```

The API uses `netlearn.db` in the project directory by default. This local database is ignored by Git.

## Seed sample data

To insert 10,000 deterministic sample work items into the database:

```sh
dotnet run -- --seed-sample-data
```

## Endpoints

All endpoints are under `/api/WorkItems`:

| Method | Path | Purpose |
| --- | --- | --- |
| `GET` | `/api/WorkItems?page=1&pageSize=50` | List a page of work items |
| `GET` | `/api/WorkItems/{id}` | Get one work item |
| `POST` | `/api/WorkItems` | Create a work item |
| `PUT` | `/api/WorkItems/{id}` | Update a work item |
| `DELETE` | `/api/WorkItems/{id}` | Delete a work item |
