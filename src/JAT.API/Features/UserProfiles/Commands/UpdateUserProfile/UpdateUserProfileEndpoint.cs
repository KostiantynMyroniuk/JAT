using JAT.API.Common.Endpoints;
using JAT.API.Common.Handlers;
using JAT.API.Common.Results;

namespace JAT.API.Features.UserProfiles.Commands.UpdateUserProfile
{
    public sealed record UpdateUserProfileRequest(string Username, string Email);

    public sealed class UpdateUserProfileEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPut("/profile", HandleAsync)
                .WithName("UpdateProfile")
                .WithSummary("Updates user profile")
                .WithTags("Profile")
                .Produces(StatusCodes.Status204NoContent)
                .ProducesProblem(StatusCodes.Status409Conflict)
                .ProducesProblem(StatusCodes.Status404NotFound)
                .ProducesValidationProblem();
        }

        private async Task<IResult> HandleAsync(
            UpdateUserProfileRequest request,
            IHandler<UpdateUserProfileCommand, Result> handler,
            CancellationToken ct)
        {
            var result = await handler.HandleAsync(
                new UpdateUserProfileCommand(request.Username, request.Email), ct);

            if (result.IsFailure)
                return result.ToProblem();

            return Results.NoContent();
        }
    }
}
