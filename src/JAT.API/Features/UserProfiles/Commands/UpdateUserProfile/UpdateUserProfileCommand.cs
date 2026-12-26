using FluentValidation;
using JAT.API.Common.Abstractions;
using JAT.API.Common.Handlers;
using JAT.API.Common.Results;
using JAT.API.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace JAT.API.Features.UserProfiles.Commands.UpdateUserProfile
{
    public sealed record UpdateUserProfileCommand(
        string Username,
        string Email);

    public sealed class UpdateUserProfileValidator : AbstractValidator<UpdateUserProfileCommand>
    {
        public UpdateUserProfileValidator()
        {
            RuleFor(p => p.Username)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(p => p.Email)
                .NotEmpty()
                .EmailAddress();
        }
    }

    public sealed class UpdateUserProfileCommandHandler(
        IValidator<UpdateUserProfileCommand> validator,
        ICurrentUserService user,
        ApplicationDbContext context) : IHandler<UpdateUserProfileCommand, Result>
    {
        public async Task<Result> HandleAsync(UpdateUserProfileCommand request, CancellationToken ct = default)
        {
            var validationResult = await validator.ValidateAsync(request, ct);

            if (!validationResult.IsValid)
                return Result.Failure(validationResult.ToValidationError());

            var normalizedEmail = request.Email.Trim().ToLowerInvariant();

            var emailTaken = await context.UserProfiles
                .AnyAsync(p => p.Email == normalizedEmail && p.UserId != user.UserId, ct);

            if (emailTaken)
                return Result.Failure(Error.Conflict("Email is already taken"));

            var profile = await context.UserProfiles
                .Where(p => p.UserId == user.UserId)
                .FirstOrDefaultAsync(ct);

            if (profile == null)
                return Result.Failure(Error.NotFound("User profile not found"));

            profile.Update(request.Username, request.Email);
            try
            {
                await context.SaveChangesAsync(ct);
            }
            catch (Exception ex) when (ex.IsUniqueViolation())
            {
                return Result.Failure(Error.Conflict("Email is already taken"));
            }

            return Result.Success();
        }
    }
}
