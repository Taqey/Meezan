using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Shariah.Common.Dtos;

namespace Meezan.Application.Features.Shariah.Commands.ImportOpinions;

public sealed record ImportOpinionsCommand(string Source, ImportOpinionsBody Body) : IRequest<ApiResponse<ImportOpinionsDto>>;
