using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Money;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Income.Common.Dtos;
using Meezan.Domain.Entities.Money;
using Meezan.Domain.Enums.Money;

namespace Meezan.Application.Features.Income.Commands.UpdateSetup;

/// <summary>Saves the answers that were sent and leaves the rest open. One income amount belongs to the main source: the salary when there is one.</summary>
public sealed class UpdateSetupCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<UpdateSetupCommand, ApiResponse<MoneySetupDto>>
{
    public async Task<ApiResponse<MoneySetupDto>> Handle(UpdateSetupCommand request, CancellationToken cancellationToken)
    {
        var (body, userId, today, now) = (request.Body, currentUser.RequiredId(), time.CairoToday(), time.UtcNow());
        var setup = await work.Money.GetSetupAsync(userId, cancellationToken);
        if (setup is null) work.Money.Add(setup = MoneySetup.Create(userId, today, now));

        var sources = await work.Money.GetIncomeSourcesAsync(userId, cancellationToken);
        if (sources.Count == 0) return ApiResponse<MoneySetupDto>.Failure(Messages.IncomeKindsRule);

        if (body.UsualIncome is { } income)
        {
            var main = sources.FirstOrDefault(s => s.Kind == IncomeKind.Salary) ?? sources[0];
            foreach (var source in sources) source.SetUsualAmount(source == main ? income : 0, now);
        }

        if (body.Payday is { } payday) sources.FirstOrDefault(s => s.Kind == IncomeKind.Salary)?.SetPayday(payday.FromDay, payday.ToDay, now);
        if (body.SalaryArrived is { } arrived) setup.SetSalaryArrived(arrived ? today : null, now);
        if (body.Essentials is { } essentials) setup.PlanEssentials(essentials, now);
        if (body.NoCommitments is not null) setup.FinishCommitments(now);
        if (body.SavingsDone is true) setup.FinishSavings(now);
        await work.SaveChangesAsync(cancellationToken);

        return ApiResponse<MoneySetupDto>.Success((await work.Money.GetPictureAsync(userId, today, cancellationToken)).ToSetupDto(), Messages.Saved);
    }
}
