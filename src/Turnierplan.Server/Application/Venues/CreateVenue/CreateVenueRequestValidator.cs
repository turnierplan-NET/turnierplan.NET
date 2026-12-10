using FluentValidation;
using Turnierplan.Server.Infrastructure.Validation;

namespace Turnierplan.Server.Application.Venues.CreateVenue;

internal sealed class CreateVenueRequestValidator : AbstractValidator<CreateVenueRequest>
{
    public CreateVenueRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmptyAndTrimmed();
    }
}
