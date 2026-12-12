using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using System.Security.Claims;

namespace JAT.API.Features.Auth
{
    public static class AuthApi
    {
        public static void MapAuthApi(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("auth").WithTags("Auth");

            group.MapGet("login", Login)
                .WithName("Login")
                .WithSummary("Challenges to provider's login page")
                .AllowAnonymous();

            group.MapGet("me", Me)
                .WithName("Me")
                .WithSummary("Current user information")
                .RequireAuthorization();

            group.MapPost("logout", Logout)
                .WithName("Logout")
                .WithSummary("User logout")
                .RequireAuthorization();
        }

        public static IResult Login() => 
            Results.Challenge(
                new AuthenticationProperties { RedirectUri = "/" },
                [OpenIdConnectDefaults.AuthenticationScheme]);

        public sealed record CurrentUserDto(string? Name, string? Email);
        public static IResult Me(ClaimsPrincipal user) =>
            Results.Ok(new CurrentUserDto(
                user.Identity?.Name,
                user.FindFirstValue("email") ?? user.FindFirstValue(ClaimTypes.Email)));
            
        public static IResult Logout() =>
            Results.SignOut(
                new AuthenticationProperties { RedirectUri = "/" },
                [OpenIdConnectDefaults.AuthenticationScheme, CookieAuthenticationDefaults.AuthenticationScheme]);
    }
}
