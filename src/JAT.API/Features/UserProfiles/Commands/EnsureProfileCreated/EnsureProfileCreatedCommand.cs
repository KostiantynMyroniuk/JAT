using JAT.API.Common.Abstractions;
using JAT.API.Domain.Entities;
using JAT.API.Extensions;
using JAT.API.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace JAT.API.Features.UserProfiles.Commands.EnsureProfileCreated
{
    public sealed record EnsureProfileCreatedCommand(
        Guid UserId,
        string Username,
        string Email);

    public class EnsureProfileCreatedCommandHandler(
        ApplicationDbContext context) : IHandler<EnsureProfileCreatedCommand, EnsureProfileCreatedResult>
    {
        public async Task<EnsureProfileCreatedResult> HandleAsync(EnsureProfileCreatedCommand request, CancellationToken ct = default)
        {
            var profile = await context.UserProfiles
                .FirstOrDefaultAsync(p => p.UserId == request.UserId);

            if (profile is not null)
                return EnsureProfileCreatedResult.Success;

            profile = UserProfile.Create(
                request.UserId,
                request.Username,
                request.Email);

            context.UserProfiles.Add(profile);

            try
            {
                await context.SaveChangesAsync(ct);
                return EnsureProfileCreatedResult.Success;
            }
            catch (Exception ex) when (ex.IsUniqueViolation())
            {
                return await context.UserProfiles.AnyAsync(p => p.Email == request.Email, ct)
                    ? EnsureProfileCreatedResult.Success
                    : EnsureProfileCreatedResult.EmailTaken;
            }
        }
    }
}
