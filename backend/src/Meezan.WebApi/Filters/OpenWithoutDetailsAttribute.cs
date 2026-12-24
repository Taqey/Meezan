namespace Meezan.WebApi.Filters;

/// <summary>For the few signed-in endpoints an account moved from the old site needs before its details are complete.</summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class OpenWithoutDetailsAttribute : Attribute;
