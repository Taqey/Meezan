using System.Reflection;
using System.Runtime.CompilerServices;
using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.V1.Admin.Indices.Interfaces;
using Meezan.Application.V1.Admin.Jobs.Interfaces;
using Meezan.Application.V1.Admin.Shariah.Interfaces;
using Meezan.Application.V1.Admin.Sync.Interfaces;
using Meezan.Application.V1.Auth.Interfaces;

namespace Meezan.V1.Tests.Guards;

public sealed class HandlerGuardTests
{
    private static readonly Type[] Handlers = [.. typeof(IUserAccounts).Assembly.GetTypes().Where(t => t is { IsClass: true, IsAbstract: false } && Application.V1.DependencyInjection.IsV1(t) && RequestOf(t) is not null)];

    /// <summary>Sign-in services keep no data of their own to the handlers: Identity, tokens and email.</summary>
    private static readonly Type[] SignInServices = [typeof(IUserAccounts), typeof(ISessionTokens), typeof(IAccountEmails)];

    /// <summary>Websites, uploaded files and background jobs. Nothing of ours is stored through them except the PDF lists.</summary>
    private static readonly Type[] OutsideWorld =
        [typeof(IQuoteSource), typeof(IAccountsSource), typeof(IIndexValueSource), typeof(IShariahFeed), typeof(IIndexFileReader), typeof(IReportFiles), typeof(IJobRunner)];

    [Fact]
    public void Commands_write_through_the_unit_of_work_only()
    {
        Type[] allowed = [typeof(IUnitOfWork), typeof(ICurrentUser), typeof(TimeProvider), .. SignInServices, .. OutsideWorld];
        AssertNone(from handler in Commands() from type in Dependencies(handler) where !allowed.Contains(type) select $"{handler.Name} takes {type.Name}");
    }

    [Fact]
    public void Queries_read_through_read_services_only() =>
        AssertNone(from handler in Queries() from type in Dependencies(handler)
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
