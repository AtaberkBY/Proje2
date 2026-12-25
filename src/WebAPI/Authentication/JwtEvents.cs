using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace WebAPI.Authentication;

public static class JwtEvents
{
    public static JwtBearerEvents Create() => new()
    {
        OnAuthenticationFailed = context =>
        {
            context.HttpContext.RequestServices
                .GetRequiredService<ILoggerFactory>()
                .CreateLogger("JwtBearer")
                .LogWarning(context.Exception, "JWT doğrulama başarısız.");

            return Task.CompletedTask;
        },

        OnChallenge = context =>
        {
            context.HandleResponse();
            context.Response.Headers.WWWAuthenticate = "Bearer";

            var detail = context.AuthenticateFailure is SecurityTokenExpiredException
                ? "Token süresi dolmuş."
                : "Geçerli bir token gerekli.";

            return WriteProblemAsync(context.HttpContext, 401, "Unauthorized", detail);
        },

        OnForbidden = context =>
            WriteProblemAsync(context.HttpContext, 403, "Forbidden", "Bu işlem için yetkiniz yok.")
    };

    private static Task WriteProblemAsync(HttpContext context, int status, string title, string detail)
    {
        context.Response.StatusCode = status;

        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        };

        return context.Response.WriteAsJsonAsync(
            problem, options: null, contentType: "application/problem+json");
    }
}