using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Shariah.Commands.ImportOpinions;

public sealed record ImportOpinionsCommand(string Source, ImportOpinionsBody Body) : IRequest<ApiResponse<ImportOpinionsDto>>;
