using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Common.Results;
using Meezan.Infrastructure.Persistence;
using Meezan.WebApi.Controllers.Public;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using NetArchTest.Rules;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace Meezan.ArchitectureTests;

public sealed class CleanArchitectureGuardrailTests
{
    private static readonly Assembly ApplicationAssembly = typeof(Result).Assembly;
    private static readonly Assembly InfrastructureAssembly = typeof(ApplicationDbContext).Assembly;
    private static readonly Assembly WebApiAssembly = typeof(StocksController).Assembly;

    [Fact]
    public void Application_Should_Not_DependOn_DataAccess_Or_CacheDrivers()
    {
        var result = Types.InAssembly(ApplicationAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(
                "Dapper",
                "StackExchange.Redis",
                "MongoDB",
                "Microsoft.EntityFrameworkCore",
                "Meezan.Infrastructure",
                "Meezan.WebApi")
            .GetResult();

        Assert.True(result.IsSuccessful, FormatFailures(result));
    }

    [Fact]
    public void WebApi_Controllers_Should_Only_DependOn_IMediator_And_ILogger()
    {
        var controllerTypes = WebApiAssembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract
                && typeof(ControllerBase).IsAssignableFrom(t)
                && t.Namespace is not null
                && t.Namespace.StartsWith("Meezan.WebApi.Controllers", StringComparison.Ordinal))
            .ToList();

        Assert.NotEmpty(controllerTypes);

        var violations = new List<string>();
        foreach (var controller in controllerTypes)
        {
            foreach (var ctor in controller.GetConstructors(BindingFlags.Public | BindingFlags.Instance))
            {
                foreach (var param in ctor.GetParameters())
                {
                    var pType = param.ParameterType;
                    bool isMediator = pType == typeof(IMediator);
                    bool isLogger = pType.IsGenericType && pType.GetGenericTypeDefinition() == typeof(ILogger<>);
                    if (!isMediator && !isLogger)
                    {
                        violations.Add($"{controller.Name}({param.Name}: {pType.FullName})");
                    }
                }
            }
        }

        Assert.True(violations.Count == 0, $"Forbidden controller dependencies: {string.Join(", ", violations)}");
    }

    [Fact]
    public void No_Source_Code_Should_Use_ISender()
    {
        var root = FindRepoRoot();
        var srcDir = Path.Combine(root, "backend", "src");
        Assert.True(Directory.Exists(srcDir), $"Source directory not found: {srcDir}");

        var isenderRegex = new Regex(@"\bISender\b");
        var violations = new List<string>();
        foreach (var file in Directory.EnumerateFiles(srcDir, "*.cs", SearchOption.AllDirectories))
        {
            if (file.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.OrdinalIgnoreCase)
                || file.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (isenderRegex.IsMatch(File.ReadAllText(file)))
            {
                violations.Add(Path.GetRelativePath(root, file));
            }
        }

        Assert.True(violations.Count == 0, $"Source files referencing ISender: {string.Join(", ", violations)}");
    }

    [Fact]
    public void Handlers_Should_Not_Return_RawObject_Or_IReadOnlyListOfObject()
    {
        var handlerTypes = GetMediatRHandlerTypes();
        Assert.NotEmpty(handlerTypes);

        var violations = new List<string>();
        foreach (var handler in handlerTypes)
        {
            var handlerIfaces = handler.GetInterfaces()
                .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRequestHandler<,>));

            foreach (var iface in handlerIfaces)
            {
                var responseType = iface.GetGenericArguments()[1];
                if (IsForbiddenResponseType(responseType))
                {
                    violations.Add($"{handler.Name} -> {responseType}");
                }
            }
        }

        Assert.True(violations.Count == 0, $"Forbidden handler return types: {string.Join(", ", violations)}");
    }

    [Fact]
    public void MediatR_Handlers_Should_Only_Contain_Handle_Method()
    {
        var handlerTypes = GetMediatRHandlerTypes();
        Assert.NotEmpty(handlerTypes);

        var violations = new List<string>();
        foreach (var handler in handlerTypes)
        {
            var extraMethods = handler.GetMethods(
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly)
                .Where(m => !m.IsSpecialName
                    && !m.IsDefined(typeof(CompilerGeneratedAttribute), inherit: false)
                    && m.Name != "Handle"
                    && m.Name != "ToString"
                    && m.Name != "Equals"
                    && m.Name != "GetHashCode")
                .Select(m => m.Name)
                .ToList();

            if (extraMethods.Count > 0)
            {
                violations.Add($"{handler.Name}: [{string.Join(", ", extraMethods)}]");
            }
        }

        Assert.True(violations.Count == 0, $"Handlers with helper methods: {string.Join("; ", violations)}");
    }

    [Fact]
    public void All_Source_Files_Should_Contain_AtMost_One_Type()
    {
        var root = FindRepoRoot();
        var srcDir = Path.Combine(root, "backend", "src");
        Assert.True(Directory.Exists(srcDir), $"Source directory not found: {srcDir}");

        var typeDeclRegex = new Regex(
            @"^\s*(?:public|internal|private|protected)?\s*(?:static\s+|sealed\s+|abstract\s+|partial\s+)*(?:class|record|struct|interface|enum)\s+\w+",
            RegexOptions.Multiline);

        var violations = new List<string>();
        foreach (var file in Directory.EnumerateFiles(srcDir, "*.cs", SearchOption.AllDirectories))
        {
            if (file.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.OrdinalIgnoreCase)
                || file.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}", StringComparison.OrdinalIgnoreCase)
                || file.Contains($"{Path.DirectorySeparatorChar}Migrations{Path.DirectorySeparatorChar}", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var content = File.ReadAllText(file);
            var matches = typeDeclRegex.Matches(content);
            if (matches.Count > 1)
            {
                violations.Add($"{Path.GetRelativePath(root, file)} ({matches.Count})");
            }
        }

        Assert.True(violations.Count == 0, $"Multi-type files found: {string.Join(", ", violations)}");
    }

    [Fact]
    public void All_MediatR_Requests_Should_Not_Return_Legacy_Result()
    {
        var handlerTypes = GetMediatRHandlerTypes();
        Assert.NotEmpty(handlerTypes);

        var violations = new List<string>();
        foreach (var handler in handlerTypes)
        {
            var handlerIfaces = handler.GetInterfaces()
                .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRequestHandler<,>));

            foreach (var iface in handlerIfaces)
            {
                var responseType = iface.GetGenericArguments()[1];
                bool isLegacyResult = responseType == typeof(Result)
                    || (responseType.IsGenericType && responseType.GetGenericTypeDefinition() == typeof(Result<>));
                if (isLegacyResult)
                {
                    violations.Add($"{handler.Name} -> {responseType.Name}");
                }
            }
        }

        Assert.True(violations.Count == 0, $"Handlers still returning legacy Result/Result<T>: {string.Join(", ", violations)}");
    }

    private static List<Type> GetMediatRHandlerTypes()
        => ApplicationAssembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract
                && t.GetInterfaces().Any(i => i.IsGenericType
                    && (i.GetGenericTypeDefinition() == typeof(IRequestHandler<,>)
                        || i.GetGenericTypeDefinition() == typeof(IRequestHandler<>))))
            .ToList();

    private static bool IsForbiddenResponseType(Type t)
    {
        if (t == typeof(object) || t == typeof(IReadOnlyList<object>))
            return true;

        if (t.IsGenericType)
        {
            var def = t.GetGenericTypeDefinition();
            if (def == typeof(Result<>) || def == typeof(ApiResponse<>))
            {
                var inner = t.GetGenericArguments()[0];
                if (inner == typeof(object) || inner == typeof(IReadOnlyList<object>))
                    return true;
            }
        }

        return false;
    }

    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "backend", "Meezan.slnx")))
                return dir.FullName;
            dir = dir.Parent;
        }
        throw new DirectoryNotFoundException("Could not locate repository root containing backend/Meezan.slnx.");
    }

    private static string FormatFailures(TestResult result)
        => result.FailingTypeNames is { Count: > 0 }
            ? $"Violating types: {string.Join(", ", result.FailingTypeNames)}"
            : "Architecture guardrail failed.";
}
