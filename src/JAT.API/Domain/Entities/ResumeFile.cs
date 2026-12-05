using JAT.API.Domain.Exceptions;

namespace JAT.API.Domain.Entities
{
    public class ResumeFile
    {
        private ResumeFile() { }

        public Guid Id { get; private set; }
        public Guid JobApplicationId { get; private set; }
        public JobApplication JobApplication { get; private set; } = default!;

        public string OriginalName { get; private set; } = default!;
        public string StorageName { get; private set; } = default!;
        public string ContentType { get; private set; } = default!;
        public long Size { get; private set; }

        internal static ResumeFile Create(
            Guid jobApplicationId,
            string originalName,
            string contentType,
            long size) =>
            Create(jobApplicationId, originalName, GetStorageName(originalName), contentType, size);

        internal static ResumeFile Create(
            Guid jobApplicationId,
            string originalName,
            string storageName,
            string contentType,
            long size)
        {
            if (jobApplicationId == Guid.Empty)
                throw new DomainException("Job application id is required.");

            var (normalizedOriginalName, normalizedStorageName, normalizedContentType) =
                NormalizeAndValidate(originalName, storageName, contentType, size);

            return new()
            {
                Id = Guid.CreateVersion7(),
                JobApplicationId = jobApplicationId,
                OriginalName = normalizedOriginalName,
                StorageName = normalizedStorageName,
                ContentType = normalizedContentType,
                Size = size
            };
        }

        internal void Update(
            string originalName,
            string storageName,
            string contentType,
            long size)
        {
            var (normalizedOriginalName, normalizedStorageName, normalizedContentType) =
                NormalizeAndValidate(originalName, storageName, contentType, size);

            OriginalName = normalizedOriginalName;
            StorageName = normalizedStorageName;
            ContentType = normalizedContentType;
            Size = size;
        }

        public static string GetStorageName(string originalName)
        {
            var extension = Path.GetExtension(originalName)?.ToLowerInvariant() ?? string.Empty;
            return $"{Guid.CreateVersion7()}{extension}";
        }

        private static (string OriginalName, string StorageName, string ContentType) NormalizeAndValidate(
            string originalName,
            string storageName,
            string contentType,
            long size)
        {
            if (string.IsNullOrWhiteSpace(originalName))
                throw new DomainException("Original file name is required.");

            if (string.IsNullOrWhiteSpace(storageName))
                throw new DomainException("Storage file name is required.");

            if (string.IsNullOrWhiteSpace(contentType))
                throw new DomainException("Content type is required.");

            if (size <= 0)
                throw new DomainException("File size must be greater than zero.");

            return (
                originalName.Trim(),
                storageName.Trim(),
                contentType.Trim().ToLowerInvariant());
        }
    }
}
