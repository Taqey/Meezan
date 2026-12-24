using MediatR;
using Meezan.Application.Common.Behaviors;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Assistant.Commands.AddPurchase;

/// <summary>Something bought for the plan. It raises the savings it sits in; the app never buys anything itself.</summary>
public sealed record AddPurchaseCommand(PurchaseBody Body) : IRequest<ApiResponse<IdDto>>, IChangesUserData;
