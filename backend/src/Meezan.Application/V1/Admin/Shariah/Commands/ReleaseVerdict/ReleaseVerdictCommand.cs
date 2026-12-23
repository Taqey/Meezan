using MediatR;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.V1.Admin.Shariah.Commands.ReleaseVerdict;

/// <summary>Gives the verdict back to the rule and the feed.</summary>
public sealed record ReleaseVerdictCommand(string Ticker) : IRequest<ApiResponse>;
