using PortfolioApi.Services;

namespace PortfolioApi.Extensions;

static class ServiceCollectionExtensions
{
    public static IServiceCollection AddItemServices(this IServiceCollection services)
    {
        services.AddSingleton<IItemService, ItemService>();
        return services;
    }

    public static IServiceCollection AddFrontendCors(this IServiceCollection services, IConfiguration configuration)
    {
        string[] origins = configuration.GetSection("Cors:Origins").Get<string[]>()
            ?? throw new InvalidOperationException("Cors:Origins is missing from configuration");
        services.AddCors(options =>
        {
            options.AddPolicy(CorsPolicies.Frontend, policy =>
            {
                policy.WithOrigins(origins)
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            });
        });
        return services;
    }
}