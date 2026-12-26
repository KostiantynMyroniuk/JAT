using FluentValidation.Results;

namespace JAT.API.Common.Results;

public static class ValidationResultExtensions
{
    public static Error ToValidationError(this ValidationResult result)
    {
        var errors = result.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(
                g => g.Key,
                g => g.Select(e => e.ErrorMessage).ToArray());

        return Error.Validation(errors);
    }
}
