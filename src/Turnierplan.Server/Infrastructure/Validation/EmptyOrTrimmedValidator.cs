using FluentValidation;
using FluentValidation.Validators;

namespace Turnierplan.Server.Infrastructure.Validation;

internal sealed class EmptyOrTrimmedValidator<T> : PropertyValidator<T, string?>
{
    public override string Name => nameof(EmptyOrTrimmedValidator<>);

    public override bool IsValid(ValidationContext<T> context, string? value)
    {
        if (value == null)
        {
            return false;
        }

        if (value.Length == 0)
        {
            return true;
        }

        return value.Trim().Length == value.Length;
    }

    protected override string GetDefaultMessageTemplate(string errorCode)
    {
        return "'{PropertyName}' must be an empty string or a non-empty string without whitespace at the start or end.";
    }
}
