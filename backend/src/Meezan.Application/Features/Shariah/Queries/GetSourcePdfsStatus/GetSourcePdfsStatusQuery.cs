using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Shariah.DTOs;

namespace Meezan.Application.Features.Shariah.Queries.GetSourcePdfsStatus;

public sealed record GetSourcePdfsStatusQuery : IRequest<ApiResponse<List<SourcePdfStatusDto>>>;
