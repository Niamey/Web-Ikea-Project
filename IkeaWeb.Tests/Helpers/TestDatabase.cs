using IkeaWeb.Data;
using Microsoft.EntityFrameworkCore;

namespace IkeaWeb.Tests.Helpers;

public sealed class TestDatabase : IAsyncDisposable
{
    public ApplicationContext Context { get; }

    private TestDatabase(ApplicationContext context)
    {
        Context = context;
    }

    public static async Task<TestDatabase> CreateAsync()
    {
        var databaseName =
            $"IkeaWebTests_{Guid.NewGuid():N}";

        var connectionString =
            $@"Server=(localdb)\MSSQLLocalDB;" +
            $"Database={databaseName};" +
            "Trusted_Connection=True;" +
            "TrustServerCertificate=True;";

        var options =
            new DbContextOptionsBuilder<ApplicationContext>()
                .UseSqlServer(connectionString)
                .Options;

        var context = new ApplicationContext(options);

        var database = new TestDatabase(context);

        try
        {
            await context.Database.MigrateAsync();

            DbInitializer.Initialize(context);

            CollectionInitializer.Initialize(context);

            ArticleInitializer.Initialize(context);

            BannerInitializer.Initialize(context);

            StoreInitializer.Initialize(context);

            return database;
        }
        catch
        {
            try
            {
                await database.DisposeAsync();
            }
            catch
            {
            }

            throw;
        }
    }

    public async ValueTask DisposeAsync()
    {
        try
        {
            await Context.Database.EnsureDeletedAsync();
        }
        finally
        {
            await Context.DisposeAsync();
        }
    }
}