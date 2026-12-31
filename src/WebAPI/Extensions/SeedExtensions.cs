using Infrastructure.Persistence.Seed;

namespace WebAPI.Extensions;

public static class SeedExtensions
{
    public static async Task SeedAdminAsync(this WebApplication app)
    {
        await AdminSeeder.SeedAdminAsync(app.Configuration, app.Services);
    }
}