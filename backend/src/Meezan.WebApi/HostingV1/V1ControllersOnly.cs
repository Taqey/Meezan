using System.Reflection;
using Microsoft.AspNetCore.Mvc.Controllers;

namespace Meezan.WebApi.HostingV1;

/// <summary>Maps either the controllers of /api/v1 or the old ones, never both.</summary>
public sealed class V1ControllersOnly(bool isV1) : ControllerFeatureProvider
{
    protected override bool IsController(TypeInfo type) =>
        base.IsController(type) && isV1 == (type.Namespace?.StartsWith("Meezan.WebApi.Controllers.V1", StringComparison.Ordinal) == true);
}
