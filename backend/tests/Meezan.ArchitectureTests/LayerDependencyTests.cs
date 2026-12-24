using Meezan.Application.Common.Models;
using Meezan.Infrastructure.OldSchema;
using Meezan.Infrastructure.OldSchema.Primitives;
using Meezan.WebApi.Controllers;
using NetArchTest.Rules;
using System.Reflection;

namespace Meezan.ArchitectureTests;

public sealed class LayerDependencyTests
{
    private static readonly Assembly DomainAssembly = typeof(IDomainEvent).Assembly;
    private static readonly Assembly ApplicationAssembly = typeof(ApiResponse).Assembly;
    private static readonly Assembly InfrastructureAssembly = typeof(ApplicationDbContext).Assembly;
    private static readonly Assembly WebApiAssembly = typeof(StocksController).Assembly;

    [Fact]
    public void Domain_Should_Not_HaveDependencyOnOtherLayers()
    {
        var result = Types.InAssembly(DomainAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(
                "Meezan.Application",
                "Meezan.Infrastructure",
                "Meezan.WebApi",
                "Microsoft.EntityFrameworkCore",
                "MediatR",
                "Microsoft.AspNetCore")
            .GetResult();

        Assert.True(result.IsSuccessful, FormatFailures(result));
    }

    [Fact]
    public void Application_Should_Not_HaveDependencyOnInfrastructureOrWebApi()
    {
        var result = Types.InAssembly(ApplicationAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(
                "Meezan.Infrastructure",
                "Meezan.WebApi",
                "Microsoft.EntityFrameworkCore",
                "Microsoft.AspNetCore")
            .GetResult();

        Assert.True(result.IsSuccessful, FormatFailures(result));
    }

    [Fact]
    public void Infrastructure_Should_Not_HaveDependencyOnWebApi()
    {
        var result = Types.InAssembly(InfrastructureAssembly)
            .ShouldNot()
            .HaveDependencyOn("Meezan.WebApi")
            .GetResult();

        Assert.True(result.IsSuccessful, FormatFailures(result));
    }

    [Fact]
    public void WebApi_Controllers_Should_Not_DependOnEfCoreOrDbContext()
    {
        var result = Types.InAssembly(WebApiAssembly)
            .That()
            .ResideInNamespace("Meezan.WebApi.Controllers")
            .ShouldNot()
            .HaveDependencyOnAny(
                "Microsoft.EntityFrameworkCore",
                "Meezan.Infrastructure.OldSchema.ApplicationDbContext")
            .GetResult();

        Assert.True(result.IsSuccessful, FormatFailures(result));
    }


    private static string FormatFailures(TestResult result)
        => result.FailingTypeNames is { Count: > 0 }
            ? $"Violating types: {string.Join(", ", result.FailingTypeNames)}"
            : "Architecture rule failed.";
}
