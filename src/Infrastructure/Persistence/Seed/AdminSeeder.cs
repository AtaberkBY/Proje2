using Domain.Enums;
using Microsoft.Extensions.Configuration;
using Application.Features.Abstractions.Persistence;
using Domain.Entities;
using Microsoft.Extensions.DependencyInjection;
using Application.Features.Abstractions.Authentication;
using Application.Features.Users.GetUser.DTOs;

namespace Infrastructure.Persistence.Seed;

public static class AdminSeeder
{
    public static async Task SeedAdminAsync(IConfiguration configuration, IServiceProvider serviceProvider, CancellationToken cancellationToken = default)
    {
        using var scope = serviceProvider.CreateScope();
        var userRepository = scope.ServiceProvider.GetRequiredService<IUserRepository>();
        var adminUser = await userRepository.GetUserByFilterAsync(new GetUserQueryDto(Email: configuration["AdminConfiguration:Email"]!), cancellationToken: cancellationToken);
        if (adminUser is null)
        {
            var user = new User(name: "Admin", email: configuration["AdminConfiguration:Email"]!, passwordHash: scope.ServiceProvider.GetRequiredService<IPasswordHashingService>().HashPassword(configuration["AdminConfiguration:Password"]!), role: RoleTypes.Admin);
            await userRepository.AddAsync(user, cancellationToken);
        }
    }
}