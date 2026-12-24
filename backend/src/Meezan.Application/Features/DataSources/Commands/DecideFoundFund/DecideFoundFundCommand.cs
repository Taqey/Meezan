using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.DataSources.Commands.DecideFoundFund;

/// <summary>Closes a reported fund without adding it: it is one of ours, or not wanted. The check never reports it again.</summary>
/// <param name="SameAs">Our code when it is one of ours. Null means not wanted.</param>
public sealed record DecideFoundFundCommand(string Code, string? SameAs) : IRequest<ApiResponse>;
