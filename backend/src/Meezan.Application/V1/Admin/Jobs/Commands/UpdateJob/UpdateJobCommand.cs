using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Jobs.Commands.UpdateJob;

public sealed record UpdateJobCommand(string Name, UpdateJobBody Body) : IRequest<ApiResponse>;
