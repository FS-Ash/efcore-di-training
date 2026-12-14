# TrainingPlan

An ASP.NET Core training project demonstrating dependency injection, Entity Framework Core, transaction management, structured logging, integration testing, frontend automated testing, and continuous integration.

## Prerequisites

- .NET 10 SDK
- Docker Desktop with Docker Compose
- Entity Framework Core CLI tools (10.0.14)
- Node.js (version specified in `frontend/.nvmrc`)
- npm

All commands below are executed from the repository root using PowerShell unless otherwise specified.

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
dotnet restore TrainingPlan.slnx --locked-mode

dotnet ef database update --project TrainingPlan/TrainingPlan.csproj --startup-project TrainingPlan/TrainingPlan.csproj -- --environment Development
```

NuGet lockfiles are committed for both the application and test projects. Locked-mode restoration ensures that dependency resolution remains consistent with the committed lockfiles.

### 4. Run the Application

```powershell
dotnet run --project TrainingPlan/TrainingPlan.csproj -- --environment Development
```

Use the application URL displayed in the terminal to access the API.

## Frontend Development

The frontend is a Vue 3 application built with Vite.

Use the Node.js version specified in `frontend/.nvmrc` to remain consistent with the CI environment.

```powershell
Push-Location frontend

npm ci
npm run dev

Pop-Location
```

Use the development server URL displayed in the terminal.

See [Frontend README](frontend/README.md) for available commands, testing coverage, and limitations.

## Automated Testing

### Backend — SQLite

SQLite in-memory databases are used by default for database integration tests. A running SQL Server container is not required.

Ensure the SQL Server test connection string is not set:

```powershell
Remove-Item Env:TRAININGPLAN_TEST_SQLSERVER_CONNECTION_STRING -ErrorAction SilentlyContinue

dotnet test TrainingPlan.slnx
```

### Backend — SQL Server

The same backend test suite can be executed against SQL Server by setting the `TRAININGPLAN_TEST_SQLSERVER_CONNECTION_STRING` environment variable.

Start the local SQL Server container and ensure it is healthy before running these tests.

```powershell
$credential = Get-Credential -UserName "sa" -Message "Enter your local SQL Server password"

$builder = New-Object System.Data.SqlClient.SqlConnectionStringBuilder
$builder["Data Source"] = "tcp:127.0.0.1,14333"
$builder["Initial Catalog"] = "master"
$builder["User ID"] = "sa"
$builder["Password"] = $credential.GetNetworkCredential().Password
$builder["Encrypt"] = $true
$builder["TrustServerCertificate"] = $true

$env:TRAININGPLAN_TEST_SQLSERVER_CONNECTION_STRING = $builder.ConnectionString

Remove-Variable credential, builder

try {
    dotnet test TrainingPlan.slnx
}
finally {
    Remove-Item Env:TRAININGPLAN_TEST_SQLSERVER_CONNECTION_STRING -ErrorAction SilentlyContinue
}
```

The test infrastructure creates isolated SQL Server databases with unique names, applies EF Core migrations, and removes the databases during normal test cleanup.

The supplied SQL Server account must have permission to create and delete test databases. Use a dedicated local development or test SQL Server instance, never a production database.

Running integration tests against SQL Server provides coverage of database-provider-specific behavior that SQLite alone cannot guarantee.

### Frontend

```powershell
Push-Location frontend

npm ci
npm run lint
npm test
npm run build

Pop-Location
```

Frontend tests use Vitest, Vue Test Utils, and jsdom. Test APIs are explicitly imported from Vitest rather than exposed globally.

## Continuous Integration

The GitHub Actions workflow is defined in `.github/workflows/ci.yml`.

The workflow runs on:

- Pull requests targeting `main`.
- Pushes to `main`.
- Manual workflow dispatch.

Superseded workflow runs for the same workflow and Git reference are cancelled through concurrency control.

### Required Status Checks

The `main` branch ruleset requires the following GitHub Actions status checks to pass before merging:

| Status Check | Verification |
|---|---|
| Backend | Locked NuGet restore, Release build, xUnit tests against SQLite and SQL Server. |
| Frontend | Locked npm installation, ESLint, Vitest, and production build. |

Both jobs must pass, and the pull request branch must be up to date with `main` before merging.

### Backend CI

The backend job:

1. Installs the .NET 10 SDK.
2. Restores the NuGet package cache using the committed lockfiles.
3. Restores dependencies in locked mode.
4. Builds the solution in Release configuration.
5. Runs the backend test suite using SQLite.
6. Runs the backend test suite using an isolated SQL Server service container.

The SQL Server service uses the same pinned container image as the local Docker Compose configuration.

The SQL Server credentials defined in the CI workflow are disposable, test-only credentials for the temporary service container. They must not be reused for local development or production systems.

### Frontend CI

The frontend job:

1. Installs the Node.js version specified in `frontend/.nvmrc`.
2. Restores the npm dependency cache using `frontend/package-lock.json`.
3. Installs dependencies using `npm ci`.
4. Runs ESLint with zero warnings permitted.
5. Runs the Vitest test suite.
6. Generates a production build.

### Reproducing CI Locally

Before opening or updating a pull request, reproduce the backend and frontend verification steps locally.

#### Backend

```powershell
Remove-Item Env:TRAININGPLAN_TEST_SQLSERVER_CONNECTION_STRING -ErrorAction SilentlyContinue

dotnet restore TrainingPlan.slnx --locked-mode

dotnet build TrainingPlan.slnx --configuration Release --no-restore

dotnet test TrainingPlan.slnx --configuration Release --no-build --no-restore --logger "console;verbosity=detailed"
```

For SQL Server verification, repeat the connection string setup in the
Backend — SQL Server section up to and including
`Remove-Variable credential, builder`.

Instead of running the test command from that section, execute the
following Release configuration test command:

```powershell
try {
    dotnet test TrainingPlan.slnx --configuration Release --no-build --no-restore --logger "console;verbosity=detailed"
}
finally {
    Remove-Item Env:TRAININGPLAN_TEST_SQLSERVER_CONNECTION_STRING -ErrorAction SilentlyContinue
}
```

The SQL Server test connection string must remain set until this command completes.

#### Frontend

```powershell
Push-Location frontend

npm ci
npm run lint
npm test
npm run build

Pop-Location
```

Resolve all build, lint, and test failures before requesting a review.

Local verification complements, but does not replace, the required GitHub Actions status checks.

## Stopping SQL Server

```powershell
docker compose -f TrainingPlan/docker-compose.yml down
```

The named Docker volume preserves database data between container restarts.

Do not use `docker compose down -v` unless you intentionally want to delete the persisted database data.