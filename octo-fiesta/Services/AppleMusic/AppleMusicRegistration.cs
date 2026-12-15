using octo_fiesta.Models.Settings;
using octo_fiesta.Services.Subsonic;

namespace octo_fiesta.Services.AppleMusic;

public static class AppleMusicRegistration
{
    /// <summary>
    /// Apple Music is enabled by pointing octo-fiesta at an alacarte instance.
    /// </summary>
    public static bool IsConfigured(IConfiguration configuration) =>
        !string.IsNullOrWhiteSpace(configuration["AppleMusic:AlacarteUrl"]) &&
        !string.IsNullOrWhiteSpace(configuration["AppleMusic:ApiToken"]);

    public static void AddClient(IServiceCollection services)
    {
        services.AddHttpClient(AlacarteClient.HttpClientName, AlacarteClient.ConfigureClient);
        services.AddSingleton<AlacarteClient>();
    }
}
