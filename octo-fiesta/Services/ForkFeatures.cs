using Microsoft.Extensions.DependencyInjection;
using octo_fiesta.Services.Subsonic;

namespace octo_fiesta.Services;

public static class ForkFeatures
{
    public static IServiceCollection AddForkFeatures(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddMemoryCache(options => options.SizeLimit = 512);

        services.AddSingleton<INavidromeUploadService, NavidromeUploadService>();

        return services;
    }
}
