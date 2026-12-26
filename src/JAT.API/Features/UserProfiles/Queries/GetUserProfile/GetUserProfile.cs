using FluentValidation;
using JAT.API.Common.Abstractions;
using JAT.API.Common.Handlers;
using JAT.API.Common.Results;
using JAT.API.Features.UserProfiles.Dtos;
using JAT.API.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace JAT.API.Features.UserProfiles.Queries.GetUserProfile
{
    public sealed record GetUserProfileQuery();

    public sealed class GetUserProfileQueryHandler(
        ICurrentUserService user,
        ApplicationDbContext context) : IHandler<GetUserProfileQuery, Result<UserProfileDto>>
    {
        public async Task<Result<UserProfileDto>> HandleAsync(GetUserProfileQuery request, CancellationToken ct = default)
        {
            var profile = await context.UserProfiles
                .AsNoTracking()
                .Where(p => p.UserId == user.UserId)
                .Select(p => new UserProfileDto(
                    p.Id, 
                    p.Username, 
                    p.Email))
                .FirstOrDefaultAsync(ct);

            if (profile == null)
                return Result.Failure<UserProfileDto>(
                    Error.NotFound("User profile not found"));

            return Result.Success(profile);
        }
    }
}
