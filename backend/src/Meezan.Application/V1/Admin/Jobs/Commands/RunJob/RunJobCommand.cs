using MediatR;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.V1.Admin.Jobs.Commands.RunJob;

public sealed record RunJobCommand(string Name) : IRequest<ApiResponse>;
