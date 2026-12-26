using JAT.API.Common.Endpoints;
using JAT.API.Common.Handlers;
using JAT.API.Common.Results;
using JAT.API.Features.UserProfiles.Dtos;

namespace JAT.API.Features.UserProfiles.Queries.GetUserProfile
{
    public sealed class GetUserProfileEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("/profile", HandleAsync)
                .WithName("GetUserProfile")
                .WithSummary("Gets user profile")
                .WithTags("Profile")
                .Produces<UserProfileDto>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status404NotFound);
        }

        private static async Task<IResult> HandleAsync(
            IHandler<GetUserProfileQuery, Result<UserProfileDto>> handler,
            CancellationToken ct)
        {
            var result = await handler.HandleAsync(new GetUserProfileQuery(), ct);

            if (result.IsFailure)
                return result.ToProblem();

            return Results.Ok(result.Value);
        }
    }
}
