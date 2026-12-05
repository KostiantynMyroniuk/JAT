using JAT.API.Common.Abstractions;
using System;
using System.Collections.Concurrent;

namespace JAT.IntegrationTests.Fakes
{
    public sealed class FakeEventPublisher : IEventPublisher
    {
        private readonly ConcurrentQueue<object> _events = new();

        public Task PublishAsync<T>(T @event, CancellationToken ct = default) where T : class
        {
            _events.Enqueue(@event!);
            return Task.CompletedTask;
        }

        public IReadOnlyList<T> Get<T>() => _events.OfType<T>().ToList();
        public void Clear() => _events.Clear();
    }

    public sealed class FakeFileStorage : IFileStorage
    {
        private readonly ConcurrentDictionary<string, StoredFile> _files = new();

        public async Task UploadFileAsync(
            string storageFileName,
            Stream content,
            string contentType,
            CancellationToken ct = default)
        {
            using var ms = new MemoryStream();
            await content.CopyToAsync(ms, ct);
            _files[storageFileName] = new StoredFile(ms.ToArray(), contentType);
        }

        public Task<string> GetReadSasUrlAsync(
            string storageFileName,
            string? downloadFileName = null,
            CancellationToken ct = default)
        {
            var url = $"https://fake-storage.test/{Uri.EscapeDataString(storageFileName)}?sig=fake";
            if (downloadFileName is not null)
                url += $"&download={Uri.EscapeDataString(downloadFileName)}";

            return Task.FromResult(url);
        }

        public Task DeleteFileAsync(string storageFileName, CancellationToken ct = default)
        {
            _files.TryRemove(storageFileName, out _);
            return Task.CompletedTask;
        }

        public bool Exists(string storageFileName) => _files.ContainsKey(storageFileName);
        public byte[]? GetContent(string storageFileName) =>
            _files.TryGetValue(storageFileName, out var f) ? f.Content : null;
        public string? GetContentType(string storageFileName) =>
            _files.TryGetValue(storageFileName, out var f) ? f.ContentType : null;
        public IReadOnlyCollection<string> FileNames => _files.Keys.ToList();
        public void Clear() => _files.Clear();

        private sealed record StoredFile(byte[] Content, string ContentType);
    }
}
