using JAT.API.Features.ResumeFiles;
using JAT.API.Features.ResumeFiles.Commands.UploadResumeFile;
using Microsoft.Extensions.Options;

namespace JAT.UnitTests.Features.ResumeFiles;

public class ResumeFileUploadCommandValidatorTests
{
    private readonly ResumeFileUploadCommandValidator _validator = new(
        Options.Create(new ResumeFileOptions { MaxSizeBytes = 1024 }));

    [Fact]
    public async Task ValidateAsync_WithValidPdfCommand_Passes()
    {
        using var stream = new MemoryStream([0x25, 0x50, 0x44, 0x46, 0x2D]);
        var command = new ResumeFileUploadCommand(
            Guid.NewGuid(),
            stream,
            "resume.pdf",
            "application/pdf",
            512);

        var result = await _validator.ValidateAsync(command);

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task ValidateAsync_WithEmptyApplicationId_Fails()
    {
        using var stream = new MemoryStream([1, 2, 3]);
        var command = new ResumeFileUploadCommand(
            Guid.Empty,
            stream,
            "resume.pdf",
            "application/pdf",
            512);

        var result = await _validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(ResumeFileUploadCommand.ApplicationId));
    }

    [Fact]
    public async Task ValidateAsync_WithOversizedFile_Fails()
    {
        using var stream = new MemoryStream([1, 2, 3]);
        var command = new ResumeFileUploadCommand(
            Guid.NewGuid(),
            stream,
            "resume.pdf",
            "application/pdf",
            2048);

        var result = await _validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(ResumeFileUploadCommand.Size));
    }

    [Fact]
    public async Task ValidateAsync_WithMismatchedContentType_Fails()
    {
        using var stream = new MemoryStream([1, 2, 3]);
        var command = new ResumeFileUploadCommand(
            Guid.NewGuid(),
            stream,
            "resume.pdf",
            "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            512);

        var result = await _validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(ResumeFileUploadCommand.ContentType));
    }
}
