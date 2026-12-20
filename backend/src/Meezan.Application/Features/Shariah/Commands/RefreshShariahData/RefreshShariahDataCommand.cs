using MediatR;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Shariah.Commands.RefreshShariahData;

public record RefreshShariahDataCommand(string TriggeredBy = "Manual") : IRequest<ApiResponse<RefreshShariahDataResult>>;
