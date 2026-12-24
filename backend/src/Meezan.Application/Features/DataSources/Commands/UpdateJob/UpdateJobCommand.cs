using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.DataSources.Commands.UpdateJob;

public sealed record UpdateJobCommand(string Name, UpdateJobBody Body) : IRequest<ApiResponse>;
