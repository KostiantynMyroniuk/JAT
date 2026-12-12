using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;

namespace JAT.IntegrationTests.Auth
{
    public class TestAuthHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory loggerFactory,
        UrlEncoder urlEncoder) : AuthenticationHandler<AuthenticationSchemeOptions>(options, loggerFactory, urlEncoder)
    {
        public const string Scheme = "TestScheme";

        public static readonly Guid DefaultUserId = Guid.Parse("11111111-1111-1111-1111-111111111111");

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!AuthenticationHeaderValue.TryParse(Request.Headers.Authorization, out var header) || header.Scheme != Scheme)
            {
                return Task.FromResult(AuthenticateResult.NoResult());
            }

            if (!Guid.TryParse(header.Parameter, out var userId))
            {
                return Task.FromResult(AuthenticateResult.Fail("Invalid user test id"));
            }

            var claims = new Claim[]
            {
                new Claim("oid", userId.ToString()),
                new Claim("scp", "access_as_user")
            };

            var identity = new ClaimsIdentity(claims, Scheme);
            var ticket = new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme);

            return Task.FromResult(AuthenticateResult.Success(ticket));
        }
    }
}
