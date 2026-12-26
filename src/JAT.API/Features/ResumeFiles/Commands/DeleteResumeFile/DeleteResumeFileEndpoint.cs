using JAT.API.Common.Endpoints;
using JAT.API.Common.Handlers;
using JAT.API.Common.Results;

namespace JAT.API.Features.ResumeFiles.Commands.DeleteResumeFile;

public sealed class DeleteResumeFileEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("/applications/{applicationId:guid}/resume", HandleAsync)
            .WithName("DeleteResumeFile")
            .WithSummary("Delete resume file for job application")
            .WithDescription("Deletes the resume file metadata and removes the blob from storage")
            .WithTags("ResumeFiles")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }

    public static async Task<IResult> HandleAsync(
        Guid applicationId,
        IHandler<DeleteResumeFileCommand, Result> handler,
        CancellationToken ct)
    {
        var result = await handler.HandleAsync(new DeleteResumeFileCommand(applicationId), ct);

        if (result.IsFailure)
        {
            return result.ToProblem();
        }

        return TypedResults.NoContent();
    }
}
