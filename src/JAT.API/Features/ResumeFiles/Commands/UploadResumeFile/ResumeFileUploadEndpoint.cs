using JAT.API.Common.Endpoints;
using JAT.API.Common.Handlers;
using JAT.API.Common.Results;

namespace JAT.API.Features.ResumeFiles.Commands.UploadResumeFile;

public sealed class ResumeFileUploadEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/applications/{applicationId:guid}/resume", HandleAsync)
            .WithName("UploadResumeFile")
            .WithSummary("Upload resume file for job application")
            .WithDescription("Uploads a PDF or DOCX resume file to blob storage and attaches it to the job application")
            .WithTags("ResumeFiles")
            .DisableAntiforgery()
            .Accepts<IFormFile>("multipart/form-data")
            .Produces<Guid>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }

    public static async Task<IResult> HandleAsync(
        Guid applicationId,
        IFormFile file,
        IHandler<ResumeFileUploadCommand, Result<Guid>> handler,
        CancellationToken ct)
    {
        await using var stream = file.OpenReadStream();

        var command = new ResumeFileUploadCommand(
            applicationId,
            stream,
            Path.GetFileName(file.FileName),
            file.ContentType ?? string.Empty,
            file.Length);

        var result = await handler.HandleAsync(command, ct);

        if (result.IsFailure)
        {
            return result.ToProblem();
        }

        return TypedResults.Ok(result.Value);
    }
}
