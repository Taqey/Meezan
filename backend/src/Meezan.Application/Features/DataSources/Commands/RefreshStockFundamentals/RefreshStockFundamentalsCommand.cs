using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Dtos;

namespace Meezan.Application.Features.DataSources.Commands.RefreshStockFundamentals;

/// <summary>Earnings, book value and share count from every company's page. Takes many minutes, so it only runs as a job.</summary>
public sealed record RefreshStockFundamentalsCommand : IRequest<ApiResponse<SyncResultDto>>;
