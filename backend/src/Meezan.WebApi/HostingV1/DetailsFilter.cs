using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.V1.Account.ReadServices;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Account;
using Meezan.WebApi.Contracts.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Meezan.WebApi.HostingV1;

/// <summary>Closed by default: every personal endpoint asks for the missing details first. Public and admin ones do not.</summary>
public sealed class DetailsFilter(IAccountReadService accounts, ICurrentUser user) : IAsyncResourceFilter
{
    public async Task OnResourceExecutionAsync(ResourceExecutingContext context, ResourceExecutionDelegate next)
    {
        var (http, metadata) = (context.HttpContext, context.ActionDescriptor.EndpointMetadata);
        var rules = metadata.OfType<IAuthorizeData>().ToList();
        var isPersonal = rules.Count > 0 && rules.All(rule => rule.Roles is null) && !metadata.OfType<OpenWithoutDetailsAttribute>().Any();
        if (isPersonal && user.UserId is { } userId && await accounts.NeedsDetailsAsync(userId, http.RequestAborted))
        {
            context.Result = new ConflictObjectResult(new ApiErrorResponse(Messages.DetailsRequired, http.TraceIdentifier, AccountCodes.DetailsRequired));
            return;
        }

        await next();
    }
}
