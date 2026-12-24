using MediatR;
using Meezan.Application.Common.Interfaces.Identity;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Meezan.FunctionalTests.Guards;

public sealed class HandlerGuardTests
{
    private static readonly Type[] Handlers = [.. typeof(IUserAccounts).Assembly.GetTypes().Where(t => t is { IsClass: true, IsAbstract: false } && RequestOf(t) is not null)];

    private static readonly string[] OutsideServices = [.. new[] { "DataSources", "Files", "Identity", "Jobs" }.Select(x => $"Meezan.Application.Common.Interfaces.{x}")];

    /// <summary>Not storage: sign-in, email, and readers of files and outside sources. They live in Common/Interfaces, beside Repositories and ReadServices.</summary>
    private static bool IsOutsideService(Type type) => type.IsInterface && OutsideServices.Contains(type.Namespace);

    [Fact]
    public void Commands_write_through_the_unit_of_work_only()
    {
        Type[] allowed = [typeof(IUnitOfWork), typeof(ICurrentUser), typeof(TimeProvider)];
        AssertNone(from handler in Commands() from type in Dependencies(handler) where !allowed.Contains(type) && !IsOutsideService(type) select $"{handler.Name} takes {type.Name}");
    }

    [Fact]
    public void Queries_read_through_read_services_only() =>
        AssertNone(from handler in Queries()
                   from type in Dependencies(handler)
                   where type != typeof(ICurrentUser) && type != typeof(TimeProvider) && !type.Name.EndsWith("ReadService", StringComparison.Ordinal)
                   select $"{handler.Name} takes {type.Name}");

    [Fact]
    public void Handlers_hold_a_constructor_and_handle() =>
        AssertNone(from handler in Handlers
                   from method in handler.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly)
                   where method.Name != "Handle" && !method.IsDefined(typeof(CompilerGeneratedAttribute)) && !method.Name.Contains('<')
                   select $"{handler.Name}.{method.Name}");

    [Fact]
    public void Every_request_is_a_command_or_a_query()
    {
        Assert.InRange(Handlers.Length, 70, 400);
        AssertNone(Handlers.Where(h => !IsCommand(h) && !IsQuery(h)).Select(h => h.Name));
    }

    private static IEnumerable<Type> Commands() => Handlers.Where(IsCommand);

    private static IEnumerable<Type> Queries() => Handlers.Where(IsQuery);

    private static bool IsCommand(Type handler) => RequestOf(handler)!.Name.EndsWith("Command", StringComparison.Ordinal);

    private static bool IsQuery(Type handler) => RequestOf(handler)!.Name.EndsWith("Query", StringComparison.Ordinal);

    private static IEnumerable<Type> Dependencies(Type handler) => handler.GetConstructors().Single().GetParameters().Select(p => p.ParameterType);

    private static Type? RequestOf(Type type) => type.GetInterfaces().FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRequestHandler<,>))?.GenericTypeArguments[0];

    private static void AssertNone(IEnumerable<string> problems) => Assert.Empty(problems);
}
