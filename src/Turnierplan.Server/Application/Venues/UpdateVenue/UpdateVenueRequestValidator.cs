using System.Text.RegularExpressions;
using FluentValidation;
using Turnierplan.Server.Infrastructure.Validation;

namespace Turnierplan.Server.Application.Venues.UpdateVenue;

internal sealed partial class UpdateVenueRequestValidator : AbstractValidator<UpdateVenueRequest>
{
    public UpdateVenueRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmptyAndTrimmed();

        RuleFor(x => x.Description)
            .EmptyOrTrimmed();

        RuleForEach(x => x.AddressDetails)
            .NotEmptyAndTrimmed();

        RuleForEach(x => x.ExternalLinks)
            .NotEmptyAndTrimmed()
            .Matches(ExternalLinkRegex());
    }

    [GeneratedRegex(@"^https:\/\/(?:[A-Za-z0-9-]+\.)+[a-z]+(?:\/.*)?$")]
    private static partial Regex ExternalLinkRegex();
}
