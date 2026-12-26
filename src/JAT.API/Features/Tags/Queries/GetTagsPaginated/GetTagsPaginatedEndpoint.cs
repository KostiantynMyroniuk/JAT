using JAT.API.Common.Endpoints;
using JAT.API.Common.Handlers;
using JAT.API.Common.Pagination;
using JAT.API.Common.Results;
using JAT.API.Features.Tags.Dtos;

namespace JAT.API.Features.Tags.Queries.GetTagsPaginated;

public sealed record GetTagsPaginatedRequest(
    int PageNumber = 1,
    int PageSize = 10);

public sealed class GetTagsPaginatedEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/tags", HandleAsync)
            .WithName("GetTagsPaginated")
            .WithSummary("Get tags by pages")
            .WithTags("Tags")
            .Produces<PaginatedList<TagDto>>(StatusCodes.Status200OK);
    }

    public static async Task<IResult> HandleAsync(
        [AsParameters] GetTagsPaginatedRequest request,
        IHandler<GetTagsPaginatedQuery, Result<PaginatedList<TagDto>>> handler,
        CancellationToken ct)
    {
        var query = new GetTagsPaginatedQuery(request.PageNumber, request.PageSize);
        var result = await handler.HandleAsync(query, ct);

        if (result.IsFailure)
        {
            return result.ToProblem();
        }

        return TypedResults.Ok(result.Value);
    }
}
