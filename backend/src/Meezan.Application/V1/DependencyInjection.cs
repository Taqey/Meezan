using FluentValidation;
using Meezan.Application.Common.Behaviors;
using Meezan.Application.V1.Common.Behaviors;
using Microsoft.Extensions.DependencyInjection;

namespace Meezan.Application.V1;

public static class DependencyInjection
{
    private const string Namespace = "Meezan.Application.V1";

    /// <summary>Handlers and validators of /api/v1, apart from the old ones in the same assembly.</summary>
    public static IServiceCollection AddApplicationV1(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;
        services.AddMediatR(options =>
        {
            options.TypeEvaluator = IsV1;
            options.RegisterServicesFromAssembly(assembly);
            options.AddOpenBehavior(typeof(ValidationBehavior<,>));
            options.AddOpenBehavior(typeof(UserCacheBehavior<,>));
        });
        services.AddValidatorsFromAssembly(assembly, filter: scan => IsV1(scan.ValidatorType));
        return services;
    }

    public static bool IsV1(Type type) => type.Namespace?.StartsWith(Namespace, StringComparison.Ordinal) == true;
}
