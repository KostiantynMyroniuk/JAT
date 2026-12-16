using JAT.API.Domain.Exceptions;

namespace JAT.API.Domain.Entities
{
    public class UserProfile
    {
        private UserProfile() { }

        public Guid Id { get; private set; }
        public Guid UserId { get; private set; }
        public string Username { get; private set; } = default!;
        public string Email { get; private set; } = default!;

        public static UserProfile Create(
            Guid userId,
            string username,
            string email)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new DomainException("Username is required");

            if (string.IsNullOrWhiteSpace(email))
                throw new DomainException("Email is required");

            return new UserProfile
            {
                Id = Guid.CreateVersion7(),
                UserId = userId,
                Username = username.Trim(),
                Email = email.Trim().ToLowerInvariant()
            };
        }

        public void Update(
            string username,
            string email)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new DomainException("Username is required");

            if (string.IsNullOrWhiteSpace(email))
                throw new DomainException("Email is required");

            Username = username.Trim();
            Email = email.Trim().ToLowerInvariant();
        }
    }
}
