using Meezan.Domain.Enums.Money;

namespace Meezan.Application.Features.Income.Commands.AddPayment;

/// <summary>salary, job and ownerDraw start a new month; leftover says where the old month's money goes.</summary>
public sealed record PaymentBody(
    string ClientId,
    PaymentKind Kind,
    decimal Amount,
    DateOnly On,
    PaymentDestination? Destination = null,
    LeftoverDestination? Leftover = null);
