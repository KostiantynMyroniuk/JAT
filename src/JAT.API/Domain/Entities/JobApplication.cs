using JAT.API.Domain.Enums;

namespace JAT.API.Domain.Entities
{
    public class JobApplication
    {
        public Guid Id { get; private set; }
        public Guid UserId { get; set; }
        public Contact? Contact { get; private set; }
        public ResumeFile? ResumeFile { get; private set; }

        public string Title { get; set; } = default!;
        public string? Notes { get; set; }
        public JobApplicationStatus Status { get; set; }
        public string? Url { get; set; }

        public DateTimeOffset CreatedAt { get; private set; }
        public DateTimeOffset? AppliedAt { get; set; }

        public decimal? SalaryMin { get; set; }
        public decimal? SalaryMax { get; set; }

        private readonly List<Tag> _tags = [];
        public IReadOnlyList<Tag> Tags => _tags;

        private readonly List<Interview> _interviews = [];
        public IReadOnlyList<Interview> Interviews => _interviews;

        public JobApplication()
        {
            Id = Guid.CreateVersion7();
            CreatedAt = DateTimeOffset.UtcNow;
        }

        public void SetTags(IEnumerable<Tag> tags)
        {
            _tags.Clear();
            _tags.AddRange(tags);
        }

        public void Update(
            string title,
            string? notes,
            JobApplicationStatus status,
            string? url,
            DateTimeOffset? appliedAt,
            decimal? salaryMin,
            decimal? salaryMax)
        {
            Title = title;
            Notes = notes;
            Status = status;
            Url = url;
            AppliedAt = appliedAt;
            SalaryMin = salaryMin;
            SalaryMax = salaryMax;
        }

        public ResumeFile AddResumeFile(
            Guid userId,
            string originalName,
            string storageName,
            string contentType,
            long size)
        {

            ResumeFile = ResumeFile.Create(
                Id,
                userId,
                originalName,
                storageName,
                contentType,
                size);

            return ResumeFile;
        }
    }
}
