using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Domain.Primitives;
using NetArchTest.Rules;
using System.Reflection;

namespace Meezan.ArchitectureTests;

public sealed class DomainAndCqrsConventionTests
{
    private static readonly Assembly DomainAssembly = typeof(IDomainEvent).Assembly;
    private static readonly Assembly ApplicationAssembly = typeof(ApiResponse).Assembly;

    [Fact]
    public void DomainEvents_Should_BeSealed_AndEndWithDomainEvent()
    {
        var result = Types.InAssembly(DomainAssembly)
            .That()
            .ImplementInterface(typeof(IDomainEvent))
            .And()
            .AreNotInterfaces()
            .Should()
            .BeSealed()
            .And()
            .HaveNameEndingWith("DomainEvent")
            .GetResult();

        Assert.True(result.IsSuccessful, FormatFailures(result));
    }


    private static string FormatFailures(TestResult result)
        => result.FailingTypeNames is { Count: > 0 }
            ? $"Violating types: {string.Join(", ", result.FailingTypeNames)}"
            : "Architecture convention failed.";
}
