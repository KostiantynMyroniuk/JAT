using JAT.API.Common.Endpoints;
using JAT.API.Common.Handlers;
using JAT.API.Common.Results;
using JAT.API.Features.ResumeFiles.Dtos;

namespace JAT.API.Features.ResumeFiles.Queries.GetResumeFileSas;

public sealed class GetResumeFileSasEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/applications/{applicationId:guid}/resume", HandleAsync)
            .WithName("GetResumeFileSas")
            .WithSummary("Get resume file download SAS URL")
            .WithDescription("Returns resume file metadata and a time-limited read SAS URL for a job application")
            .WithTags("ResumeFiles")
            .Produces<ResumeFileSasDto>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }

    public static async Task<IResult> HandleAsync(
        Guid applicationId,
        IHandler<GetResumeFileSasQuery, Result<ResumeFileSasDto>> handler,
        CancellationToken ct)
    {
        var result = await handler.HandleAsync(new GetResumeFileSasQuery(applicationId), ct);

        if (result.IsFailure)
        {
            return result.ToProblem();
        }

        return TypedResults.Ok(result.Value);
    }
}
