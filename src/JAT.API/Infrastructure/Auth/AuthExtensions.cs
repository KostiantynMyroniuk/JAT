using JAT.API.Common.Abstractions;
using JAT.API.Common.Handlers;
using JAT.API.Features.UserProfiles.Commands.EnsureProfileCreated;
using JAT.API.Infrastructure.Auth.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Identity.Web;
using System.Security.Claims;

namespace JAT.API.Infrastructure.Auth
{
    public static class AuthExtensions
    {
        public static IServiceCollection AddAuth(this IServiceCollection services, IConfiguration configuration)
        {
            services
                .AddAuthentication(o =>
                {
                    o.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                    o.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
                })
                .AddMicrosoftIdentityWebApp(configuration.GetSection("AzureAd"))
                .EnableTokenAcquisitionToCallDownstreamApi()
                .AddInMemoryTokenCaches();

            services.Configure<CookieAuthenticationOptions>(
                CookieAuthenticationDefaults.AuthenticationScheme, o =>
            {
                o.Cookie.HttpOnly = true;
                o.Cookie.SameSite = SameSiteMode.Lax;
                o.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            });

            services.Configure<OpenIdConnectOptions>(OpenIdConnectDefaults.AuthenticationScheme, o =>
            {
                o.Scope.Add("email");

                var original = o.Events.OnRedirectToIdentityProvider;
                o.Events.OnRedirectToIdentityProvider = async ctx =>
                {
                    if (ctx.Request.Path.StartsWithSegments("/api"))
                    {
                        ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        ctx.HandleResponse();
                        return;
                    }
                    await original(ctx);
                };

                var previous = o.Events.OnTokenValidated;
                o.Events.OnTokenValidated = async ctx =>
                {
                    await previous(ctx);
                    if (ctx.Result is not null)
                        return;

                    var principal = ctx.Principal!;

                    var name = principal.FindFirstValue("name") ?? principal.FindFirstValue(ClaimTypes.Name);
                    var email = principal.FindFirstValue("email") ?? principal.FindFirstValue(ClaimTypes.Email);

                    if (!Guid.TryParse(principal.GetObjectId(), out var userId)
                        || string.IsNullOrWhiteSpace(name)
                        || string.IsNullOrWhiteSpace(email))
                    {
                        ctx.Response.Redirect("/auth/error?reason=MissingClaims");
                        ctx.HandleResponse();
                        return;
                    }

                    var handler = ctx.HttpContext.RequestServices
                        .GetRequiredService<IHandler<EnsureProfileCreatedCommand, EnsureProfileCreatedResult>>();

                    var result = await handler.HandleAsync(new EnsureProfileCreatedCommand(
                        userId,
                        name,
                        email));

                    if (result != EnsureProfileCreatedResult.Success)
                    {
                        ctx.Response.Redirect($"/auth/error?reason={result}");
                        ctx.HandleResponse();
                    }
                };
            });

            services.AddAuthorization(o =>
            {
                o.FallbackPolicy = new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .Build();
            });

            services.AddHttpContextAccessor();

            services.AddScoped<ICurrentUserService, CurrentUserService>();

            return services;
        }
    }
}
