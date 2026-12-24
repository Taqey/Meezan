using FluentValidation;
using Meezan.Application.Common.Behaviors;
using Microsoft.Extensions.DependencyInjection;

namespace Meezan.Application;

public static class DependencyInjection
{
    /// <summary>Every handler and validator, with what runs around them.</summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;
        services.AddMediatR(options =>
        {
            options.RegisterServicesFromAssembly(assembly);
            options.AddOpenBehavior(typeof(ValidationBehavior<,>));
            options.AddOpenBehavior(typeof(UserCacheBehavior<,>));
        });
        services.AddValidatorsFromAssembly(assembly);
        return services;
    }
}
