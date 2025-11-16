using E_Commerce.Domain.Contracts;
using ECommerce.Persistence.Data.DbContexts;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace E_Commerce.Web.Extensions
{
    public static class WebApplicationRegistration
    {
        public static async Task<WebApplication> MigrateDatabaseAsync(this WebApplication app)
        {
            await using var scope = app.Services.CreateAsyncScope();
            var dbService = scope.ServiceProvider.GetRequiredService<StoreDbContext>();
            var pendingMigrations =await dbService.Database.GetPendingMigrationsAsync();
            if (pendingMigrations.Any())
               await dbService.Database.MigrateAsync();
            return app;

        }
        public static async Task<WebApplication> SeedDatabaseAsync(this WebApplication app)
        {
            await using var scope = app.Services.CreateAsyncScope();
            var dataInitializerService = scope.ServiceProvider.GetRequiredService<IDataInitializer>();
            await dataInitializerService.InitializeAsync();
            return app;

        }

        
    }
}
