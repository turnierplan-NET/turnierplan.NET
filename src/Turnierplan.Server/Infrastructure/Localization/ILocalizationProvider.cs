using System.Diagnostics.CodeAnalysis;

namespace Turnierplan.Server.Infrastructure.Localization;

internal interface ILocalizationProvider
{
    bool TryGetLocalization(string languageCode, [NotNullWhen(true)] out ILocalization? localization);
}
