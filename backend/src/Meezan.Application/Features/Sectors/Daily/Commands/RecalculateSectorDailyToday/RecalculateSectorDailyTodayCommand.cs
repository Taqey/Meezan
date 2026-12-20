using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Sectors.Daily.Dtos;

namespace Meezan.Application.Features.Sectors.Daily.Commands.RecalculateSectorDailyToday;

public sealed record RecalculateSectorDailyTodayCommand : IRequest<ApiResponse<RecalculateSectorDailyResultDto>>;
