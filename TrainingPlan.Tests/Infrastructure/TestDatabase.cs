
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TrainingPlan.Data;
using TrainingPlan.Tests.Interceptors;

namespace TrainingPlan.Tests.Infrastructure;

public sealed class TestDatabase : IDisposable
{
    public const string ConnectionStringVariable =
        "TRAININGPLAN_TEST_SQLSERVER_CONNECTION_STRING";

    private readonly SqliteConnection? _sqliteConnection;
    private readonly string? _sqlServerConnectionString;
    private bool _disposed;

    public bool IsSqlServer => _sqlServerConnectionString is not null;

    public TestDatabase()
    {
        var connectionString =
            Environment.GetEnvironmentVariable(ConnectionStringVariable);

        if (connectionString is null)
        {
            _sqliteConnection =
                new SqliteConnection("DataSource=:memory:");

            _sqliteConnection.Open();
            return;
        }

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                $"{ConnectionStringVariable} must not be empty.");
        }

        var builder = new SqlConnectionStringBuilder(connectionString)
        {
            InitialCatalog = $"TrainingPlan_Test_{Guid.NewGuid():N}",
            Pooling = false
        };

        _sqlServerConnectionString = builder.ConnectionString;
    }

    public void Configure(
        DbContextOptionsBuilder options,
        bool shouldFail = false)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (IsSqlServer)
        {
            options.UseSqlServer(_sqlServerConnectionString!);
        }
        else
        {
            options.UseSqlite(_sqliteConnection!);
        }

        if (shouldFail)
        {
            options.AddInterceptors(
                new FailBeforeTransactionCommit());
        }
    }

    public DbContextOptions<AppDbContext> CreateOptions(
        bool shouldFail = false)
    {
        var builder = new DbContextOptionsBuilder<AppDbContext>();

        Configure(builder, shouldFail);

        return builder.Options;
    }

    public async Task InitializeAsync()
    {
        await using var db = new AppDbContext(CreateOptions());

        if (IsSqlServer)
        {
            await db.Database.MigrateAsync();
        }
        else
        {
            await db.Database.EnsureCreatedAsync();
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        try
        {
            if (IsSqlServer)
            {
                using var db = new AppDbContext(CreateOptions());

                db.Database.EnsureDeleted();
            }
        }
        finally
        {
            _sqliteConnection?.Dispose();
            _disposed = true;
        }
    }
}
