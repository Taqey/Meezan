using FluentValidation;
using MediatR;
using Meezan.Application.Common.Behaviors;
using Microsoft.Extensions.DependencyInjection;

namespace Meezan.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
        {
            cfg.TypeEvaluator = type => !V1.DependencyInjection.IsV1(type);
            cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(TransactionBehavior<,>));
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(CacheInvalidationBehavior<,>));
        });

        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly, filter: scan => !V1.DependencyInjection.IsV1(scan.ValidatorType));

        return services;
    }
}
