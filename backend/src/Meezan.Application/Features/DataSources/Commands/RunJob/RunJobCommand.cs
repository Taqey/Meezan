using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.DataSources.Commands.RunJob;

public sealed record RunJobCommand(string Name) : IRequest<ApiResponse>;
