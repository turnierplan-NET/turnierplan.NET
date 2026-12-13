namespace Turnierplan.Server.Infrastructure.Localization.Extensions;

internal static class ServiceCollectionExtensions
{
    public static void AddTurnierplanLocalization(this IServiceCollection services)
    {
        services.AddSingleton<LocalizationProvider>();
    }
}
