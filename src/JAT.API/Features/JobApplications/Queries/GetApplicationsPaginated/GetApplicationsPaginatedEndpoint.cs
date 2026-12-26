using JAT.API.Common.Endpoints;
using JAT.API.Common.Handlers;
using JAT.API.Common.Pagination;
using JAT.API.Common.Results;
using JAT.API.Domain.Enums;
using JAT.API.Features.JobApplications.Dtos;

namespace JAT.API.Features.JobApplications.Queries.GetApplicationsPaginated;

public sealed record GetApplicationsPaginatedRequest(
    JobApplicationStatus? Status = null,
    int PageNumber = 1,
    int PageSize = 10);

public sealed class GetApplicationsPaginatedEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/applications", HandleAsync)
            .WithName("GetApplicationsPaginated")
            .WithSummary("Get applications records by pages")
            .WithDescription("Gets applications records with its tags by pages")
            .WithTags("JobApplications")
            .Produces<PaginatedList<JobApplicationListDto>>(StatusCodes.Status200OK);
    }

    public static async Task<IResult> HandleAsync(
        [AsParameters] GetApplicationsPaginatedRequest request,
        IHandler<GetApplicationsPaginatedQuery, Result<PaginatedList<JobApplicationListDto>>> handler,
        CancellationToken ct)
    {
        var query = new GetApplicationsPaginatedQuery(request.Status, request.PageNumber, request.PageSize);
        var result = await handler.HandleAsync(query, ct);

        if (result.IsFailure)
        {
            return result.ToProblem();
        }

        return TypedResults.Ok(result.Value);
    }
}
