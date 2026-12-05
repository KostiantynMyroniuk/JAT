using System.Text;
using JAT.API.Features.ResumeFiles;

namespace JAT.UnitTests.Features.ResumeFiles;

public class ResumeFilePolicyTests
{
    [Theory]
    [InlineData("resume.pdf", ".pdf")]
    [InlineData("RESUME.PDF", ".PDF")]
    [InlineData("cv.docx", ".docx")]
    [InlineData("cv.DOCX", ".DOCX")]
    public void TryGetExtension_WithAllowedExtensions_ReturnsTrue(string fileName, string expectedExt)
    {
        var result = ResumeFilePolicy.TryGetExtension(fileName, out var ext);

        Assert.True(result);
        Assert.Equal(expectedExt, ext);
    }

    [Theory]
    [InlineData("resume.exe")]
    [InlineData("resume.txt")]
    [InlineData("resume")]
    [InlineData("")]
    public void TryGetExtension_WithDisallowedExtensions_ReturnsFalse(string fileName)
    {
        var result = ResumeFilePolicy.TryGetExtension(fileName, out _);

        Assert.False(result);
    }

    [Theory]
    [InlineData(".pdf", "application/pdf", true)]
    [InlineData(".pdf", "APPLICATION/PDF", true)]
    [InlineData(".docx", "application/vnd.openxmlformats-officedocument.wordprocessingml.document", true)]
    [InlineData(".pdf", "text/plain", false)]
    [InlineData(".docx", "application/pdf", false)]
    public void IsContentTypeAllowed_ValidatesExtensionAndMimePair(
        string ext,
        string contentType,
        bool expected)
    {
        var actual = ResumeFilePolicy.IsContentTypeAllowed(ext, contentType);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public async Task HasValidSignatureAsync_WithValidPdfHeader_ReturnsTrueAndRewindsStream()
    {
        using var stream = new MemoryStream(Encoding.ASCII.GetBytes("%PDF-1.7\ncontent"));

        var valid = await ResumeFilePolicy.HasValidSignatureAsync(".pdf", stream);

        Assert.True(valid);
        Assert.Equal(0, stream.Position);
    }

    [Fact]
    public async Task HasValidSignatureAsync_WithValidDocxHeader_ReturnsTrueAndRewindsStream()
    {
        using var stream = new MemoryStream([0x50, 0x4B, 0x03, 0x04, 0x14, 0x00]);

        var valid = await ResumeFilePolicy.HasValidSignatureAsync(".docx", stream);

        Assert.True(valid);
        Assert.Equal(0, stream.Position);
    }

    [Theory]
    [InlineData(".pdf", new byte[] { 0x4D, 0x5A, 0x90, 0x00, 0x03 })] // MZ executable spoofed as PDF
    [InlineData(".pdf", new byte[] { 0x25, 0x50, 0x44 })]             // Too short
    [InlineData(".docx", new byte[] { 0x25, 0x50, 0x44, 0x46, 0x2D })] // PDF bytes spoofed as DOCX
    public async Task HasValidSignatureAsync_WithSpoofedOrShortBytes_ReturnsFalse(
        string ext,
        byte[] bytes)
    {
        using var stream = new MemoryStream(bytes);

        var valid = await ResumeFilePolicy.HasValidSignatureAsync(ext, stream);

        Assert.False(valid);
        Assert.Equal(0, stream.Position);
    }
}
