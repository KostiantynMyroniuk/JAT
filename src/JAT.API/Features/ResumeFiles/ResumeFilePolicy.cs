namespace JAT.API.Features.ResumeFiles;

public static class ResumeFilePolicy
{
    private static readonly Dictionary<string, (string ContentType, byte[] Signature)> Allowed =
        new(StringComparer.OrdinalIgnoreCase)
        {
            [".pdf"] = ("application/pdf", [0x25, 0x50, 0x44, 0x46, 0x2D]),
            [".docx"] = (
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                [0x50, 0x4B, 0x03, 0x04])
        };

    public static bool TryGetExtension(string fileName, out string extension)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            extension = string.Empty;
            return false;
        }

        extension = Path.GetExtension(fileName);
        return Allowed.ContainsKey(extension);
    }

    public static bool IsContentTypeAllowed(string ext, string contentType)
    {
        return Allowed.TryGetValue(ext, out var rule)
            && string.Equals(rule.ContentType, contentType, StringComparison.OrdinalIgnoreCase);
    }

    public static async Task<bool> HasValidSignatureAsync(
        string ext,
        Stream content,
        CancellationToken ct = default)
    {
        if (!Allowed.TryGetValue(ext, out var rule))
        {
            return false;
        }

        if (content.CanSeek)
        {
            content.Position = 0;
        }

        var expected = rule.Signature;
        var buffer = new byte[expected.Length];
        var totalRead = 0;

        while (totalRead < expected.Length)
        {
            var read = await content.ReadAsync(buffer.AsMemory(totalRead, expected.Length - totalRead), ct);
            if (read == 0)
            {
                break;
            }

            totalRead += read;
        }

        if (content.CanSeek)
        {
            content.Position = 0;
        }

        return totalRead == expected.Length && buffer.AsSpan().SequenceEqual(expected);
    }
}
