namespace JAT.API.Common.Abstractions
{
    public interface ICurrentUserService
    {
        Guid UserId { get; }
    }
}
