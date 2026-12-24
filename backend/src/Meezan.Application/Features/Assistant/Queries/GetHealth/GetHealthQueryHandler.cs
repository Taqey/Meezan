using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Domain.Services.Assistant;
using Meezan.Domain.Services.Commitments;
using Meezan.Domain.Services.MoneyFacts;

namespace Meezan.Application.Features.Assistant.Queries.GetHealth;

public sealed class GetHealthQueryHandler(IMoneyReadService money, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<GetHealthQuery, ApiResponse<HealthDto>>
{
    public async Task<ApiResponse<HealthDto>> Handle(GetHealthQuery request, CancellationToken cancellationToken)
    {
        var picture = MoneyPicture.From(await money.GetFactsAsync(currentUser.RequiredId(), time.CairoToday(), cancellationToken));
        var debts = picture.Commitments.Where(c => AmountOwed.Calculate(CommitmentPictures.State(c.Fact), picture.Facts.Today) > 0).Sum(c => c.MonthlyReserve);
        var health = HealthScore.Calculate(new(picture.Facts.EmergencyFund, picture.Emergency.Target, debts, picture.UsualIncome, picture.Usual.Surplus, picture.ExtrasSpent, picture.Limits.ExtrasLimit));
        return ApiResponse<HealthDto>.Success(new(health.Score, [.. health.Parts.Select(p => new HealthPartDto(p.Code, p.Score, p.OutOf))], health.Lowest), Messages.Done);
    }
}
