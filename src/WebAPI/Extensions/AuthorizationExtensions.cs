using Domain.Enums;

namespace WebAPI.Extensions;

public static class AuthorizationExtensions
{
    public static void AddPolicyAuthorization(this IServiceCollection services)
    {
        services.AddAuthorization(
        o => o.AddPolicy("GetAll", p => p.RequireRole(nameof(RoleTypes.Admin), nameof(RoleTypes.User)))
        );

    }
}