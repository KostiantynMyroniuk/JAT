using FluentValidation;
using JAT.API.Common.Abstractions;
using JAT.API.Common.Handlers;
using JAT.API.Common.Results;
using JAT.API.Domain.Entities;
using JAT.API.Domain.Enums;
using JAT.API.Infrastructure.Persistence;
using JAT.Shared.Events;
using Microsoft.EntityFrameworkCore;

namespace JAT.API.Features.Interviews.Commands.CreateInterview;

public sealed record CreateInterviewCommand(
    Guid JobApplicationId,
    InterviewType InterviewType,
    DateTimeOffset ScheduledAt,
    string? Location,
    string? Notes);

public sealed class CreateInterviewValidator : AbstractValidator<CreateInterviewCommand>
{
    public CreateInterviewValidator()
    {
        RuleFor(c => c.JobApplicationId)
            .NotEmpty();

        RuleFor(c => c.InterviewType)
            .IsInEnum();

        RuleFor(c => c.ScheduledAt)
            .NotEmpty();

        RuleFor(c => c.Location)
            .MaximumLength(200);

        RuleFor(c => c.Notes)
            .MaximumLength(500);
    }
}

public sealed class CreateInterviewHandler(
    ApplicationDbContext context,
    IValidator<CreateInterviewCommand> validator,
    IEventPublisher eventPublisher,
    ICurrentUserService user)
    : IHandler<CreateInterviewCommand, Result<Guid>>
{
    public async Task<Result<Guid>> HandleAsync(
        CreateInterviewCommand command,
        CancellationToken ct = default)
    {
        var validationResult = await validator.ValidateAsync(command, ct);
        if (!validationResult.IsValid)
        {
            return Result.Failure<Guid>(validationResult.ToValidationError());
        }

        var profile = await context.UserProfiles
            .FirstOrDefaultAsync(p => p.UserId == user.UserId, ct);

        if (profile == null)
            return Result.Failure<Guid>(Error.NotFound($"Profile for user: {user.UserId} not found"));

        var application = await context.JobApplications
            .FirstOrDefaultAsync(a => a.Id == command.JobApplicationId, ct);

        if (application == null)
        {
            return Result.Failure<Guid>(
                Error.NotFound($"Application: {command.JobApplicationId} not found"));
        }

        var interview = new Interview
        {
            JobApplicationId = command.JobApplicationId,
            InterviewType = command.InterviewType,
            ScheduledAt = command.ScheduledAt,
            Location = command.Location,
            Notes = command.Notes
        };

        context.Interviews.Add(interview);

        //outbox publisher
        await eventPublisher.PublishAsync(
            new InterviewCreatedEvent(profile.Email, application.Title, interview.ScheduledAt));

        await context.SaveChangesAsync(ct);

        return Result.Success(interview.Id);
    }
}
