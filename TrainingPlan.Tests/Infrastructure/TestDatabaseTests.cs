using Microsoft.EntityFrameworkCore;
using TrainingPlan.Data;
using Xunit.Abstractions;

namespace TrainingPlan.Tests.Infrastructure;

public class TestDatabaseTests
{
    private readonly ITestOutputHelper _output;

    public TestDatabaseTests(ITestOutputHelper output)
    {
        _output = output;
    }

    [Fact]
    public async Task TestDatabase_ShouldUseConfiguredProvider()
    {
        var sqlServerRequested =
            Environment.GetEnvironmentVariable(
                TestDatabase.ConnectionStringVariable) is not null;

        using var database = new TestDatabase();
        await database.InitializeAsync();

        await using var db =
            new AppDbContext(database.CreateOptions());

        var expectedProvider = sqlServerRequested
            ? "Microsoft.EntityFrameworkCore.SqlServer"
            : "Microsoft.EntityFrameworkCore.Sqlite";

        Assert.Equal(
            expectedProvider,
            db.Database.ProviderName);

        Assert.True(await db.Database.CanConnectAsync());

        _output.WriteLine(
            $"Database provider: {db.Database.ProviderName}");

        _output.WriteLine(
            "Database connection verified successfully.");
    }
}