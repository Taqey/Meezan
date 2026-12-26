using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Domain.Entities.Money;
using Meezan.Domain.Entities.Users;
using Meezan.Domain.Enums.Money;
using Meezan.Domain.Enums.Platform;
using Meezan.Domain.Enums.Users;
using System.Globalization;

namespace Meezan.Application.Features.Users.Commands.UpdateAccount;

/// <summary>
/// Changes the personal details, or writes them for the first time for an account moved from the old site, together with its acceptance of the terms.
/// A new kind of income has no amount yet, so the money setup asks about it again.
/// </summary>
public sealed class UpdateAccountCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<UpdateAccountCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(UpdateAccountCommand request, CancellationToken cancellationToken)
    {
        var (body, userId, now) = (request.Body, currentUser.RequiredId(), time.UtcNow());
        var isFirstTime = !await work.Accounts.HasDetailsAsync(userId, cancellationToken);
        var (terms, privacy) = isFirstTime
            ? (await work.Accounts.GetCurrentLegalDocumentAsync(LegalKind.Terms, cancellationToken), await work.Accounts.GetCurrentLegalDocumentAsync(LegalKind.Privacy, cancellationToken))
            : (null, null);
        if (isFirstTime && (terms is null || privacy is null || terms.Version != body.AcceptedTermsVersion || privacy.Version != body.AcceptedPrivacyVersion))
        {
            return ApiResponse.Refused(Messages.TermsRequired, AccountCodes.TermsRequired);
        }

        await work.ExecuteOnceAsync(async token =>
        {
            if (await work.Accounts.GetDetailsAsync(userId, token) is { } details)
            {
                details.Update(body.FirstName, body.LastName, body.BirthYear, body.Gender, body.Dependants, body.HasSecondIncome, now);
            }
            else
            {
                work.Accounts.Add(PersonalDetails.Create(userId, body.FirstName, body.LastName, body.BirthYear, body.Gender, body.Dependants, body.HasSecondIncome, now));
                foreach (var document in new[] { terms!, privacy! }) work.Accounts.Add(new LegalAcceptance { UserId = userId, LegalDocumentId = document.Id, AcceptedAt = now });
                if (await work.Settings.GetAsync(userId, token) is null) work.Settings.Add(new UserSettings { UserId = userId, Language = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "en" ? AppLanguage.En : AppLanguage.Ar, UpdatedAt = now });
            }

            var sources = await work.Money.GetIncomeSourcesAsync(userId, token);
            var previousUsual = sources.Sum(s => s.UsualAmount ?? 0m);
            var kept = sources.Where(s => body.IncomeKinds.Contains(s.Kind)).ToList();
            foreach (var source in sources.Where(s => !body.IncomeKinds.Contains(s.Kind))) work.Money.Remove(source);
            var added = body.IncomeKinds.Where(k => sources.All(s => s.Kind != k)).Select(k => IncomeSource.Create(userId, k, now)).ToList();
            if (previousUsual > 0 && kept.All(s => (s.UsualAmount ?? 0m) == 0m) && added.Count > 0)
            {
                var main = added.FirstOrDefault(s => s.Kind == IncomeKind.Salary) ?? added[0];
                main.SetUsualAmount(previousUsual, now);
            }
            foreach (var source in added) work.Money.Add(source);
            await work.SaveChangesAsync(token);
        }, cancellationToken);
        return ApiResponse.Success(Messages.Saved);
    }
}
