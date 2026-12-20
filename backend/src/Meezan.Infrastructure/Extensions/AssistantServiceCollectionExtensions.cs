using Meezan.Application.Common.Interfaces.ReadServices.Assistant;
using Meezan.Infrastructure.Persistence.ReadServices.Assistant;
using Microsoft.Extensions.DependencyInjection;

namespace Meezan.Infrastructure.Extensions;

public static class AssistantServiceCollectionExtensions
{
    public static IServiceCollection AddAssistantServices(this IServiceCollection services)
    {
        services.AddScoped<IFundRecommendationsReadService, FundRecommendationsReadService>();
        return services;
    }
}
