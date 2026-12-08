# TrainingPlan

An ASP.NET Core training project demonstrating dependency injection, Entity Framework Core, transaction management, structured logging, and integration testing.

## Prerequisites

- .NET 10 SDK
- Docker Desktop with Docker Compose
- Entity Framework Core CLI tools (10.0.14)

All commands below are executed from the repository root using PowerShell.

## Local Development Setup

### 1. Start SQL Server

Ensure Docker Desktop is running.

Set a local SQL Server password:

```powershell
$env:MSSQL_SA_PASSWORD = "<your-local-password>"
```

Replace the placeholder with a password that satisfies SQL Server's password complexity requirements.

Start the SQL Server container:

```powershell
docker compose -f TrainingPlan/docker-compose.yml up -d
```

Verify the container status:

```powershell
docker compose -f TrainingPlan/docker-compose.yml ps
```

Wait until the container reports a healthy status before proceeding.

SQL Server is accessible at `127.0.0.1,14333`. Database files are persisted using a named Docker volume.

### 2. Configure the Connection String

Store the database connection string using .NET User Secrets:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=tcp:127.0.0.1,14333;Database=TrainingPlanDb;User Id=sa;Password=$env:MSSQL_SA_PASSWORD;TrustServerCertificate=True;" --project TrainingPlan/TrainingPlan.csproj
```

Use the same password configured when starting SQL Server.

User Secrets are intended for local development only. Do not commit database credentials or connection strings containing passwords to the repository.

### 3. Apply Database Migrations

If the EF Core CLI is not installed, install it:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.14
```

Verify the installation:

```powershell
dotnet ef --version
```

If the command is not recognized after installation, ensure `%USERPROFILE%\.dotnet\tools` is included in your Windows PATH.

Restore dependencies and apply database migrations:

```powershell
dotnet restore TrainingPlan.slnx

dotnet ef database update --project TrainingPlan/TrainingPlan.csproj --startup-project TrainingPlan/TrainingPlan.csproj -- --environment Development
```

### 4. Run the Application

```powershell
dotnet run --project TrainingPlan/TrainingPlan.csproj -- --environment Development
```

Use the application URL displayed in the terminal to access the API.

## Automated Testing

Run the automated tests from the repository root:

```powershell
dotnet test TrainingPlan.slnx
```

Database integration tests use SQLite in-memory databases for isolation. A running SQL Server container is not required to execute these tests.

## Stopping SQL Server

```powershell
docker compose -f TrainingPlan/docker-compose.yml down
```

The named Docker volume preserves database data between container restarts.

Do not use `docker compose down -v` unless you intentionally want to delete the persisted database data.