using JAT.API.Features.ResumeFiles.Commands.DeleteResumeFile;
using JAT.API.Features.ResumeFiles.Queries.GetResumeFileSas;

namespace JAT.UnitTests.Features.ResumeFiles;

public class ResumeFileLookupValidatorsTests
{
    [Fact]
    public async Task GetResumeFileSasQueryValidator_WithEmptyGuid_Fails()
    {
        var validator = new GetResumeFileSasQueryValidator();

        var result = await validator.ValidateAsync(new GetResumeFileSasQuery(Guid.Empty));

        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task GetResumeFileSasQueryValidator_WithValidGuid_Passes()
    {
        var validator = new GetResumeFileSasQueryValidator();

        var result = await validator.ValidateAsync(new GetResumeFileSasQuery(Guid.NewGuid()));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task DeleteResumeFileCommandValidator_WithEmptyGuid_Fails()
    {
        var validator = new DeleteResumeFileCommandValidator();

        var result = await validator.ValidateAsync(new DeleteResumeFileCommand(Guid.Empty));

        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task DeleteResumeFileCommandValidator_WithValidGuid_Passes()
    {
        var validator = new DeleteResumeFileCommandValidator();

        var result = await validator.ValidateAsync(new DeleteResumeFileCommand(Guid.NewGuid()));

        Assert.True(result.IsValid);
    }
}
