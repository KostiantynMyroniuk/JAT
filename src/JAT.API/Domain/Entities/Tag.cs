using JAT.API.Domain.Exceptions;

namespace JAT.API.Domain.Entities
{
    public class Tag
    {
        public Guid Id { get; private set; }
        public Guid UserId { get; private set; }
        public string Name { get; private set; } = default!;

        private Tag()
        {
            Id = Guid.CreateVersion7();
        }

        public static Tag Create(Guid userId, string name)
        {
            var normalized = name.Trim();

            return new Tag { 
                UserId = userId,
                Name = normalized 
            };
        }
    }
}
