using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common.Behaviors;
using Meezan.Application.V1.Contracts.Assistant;
using Meezan.Application.V1.Contracts.Common;

namespace Meezan.Application.V1.Assistant.Commands.AddPurchase;

/// <summary>Something bought for the plan. It raises the savings it sits in; the app never buys anything itself.</summary>
public sealed record AddPurchaseCommand(PurchaseBody Body) : IRequest<ApiResponse<IdDto>>, IChangesUserData;
