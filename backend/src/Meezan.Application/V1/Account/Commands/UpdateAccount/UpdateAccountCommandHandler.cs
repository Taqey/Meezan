using System.Globalization;
using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Common.Results;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Account;
using Meezan.Domain.App;
using Meezan.Domain.Identity;
using Meezan.Domain.Money;

namespace Meezan.Application.V1.Account.Commands.UpdateAccount;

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
            return new() { Message = Messages.TermsRequired, ErrorType = ErrorType.Validation, Code = AccountCodes.TermsRequired };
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
            foreach (var source in sources.Where(s => !body.IncomeKinds.Contains(s.Kind))) work.Money.Remove(source);
            foreach (var kind in body.IncomeKinds.Where(k => sources.All(s => s.Kind != k))) work.Money.Add(IncomeSource.Create(userId, kind, now));
            await work.SaveChangesAsync(token);
        }, cancellationToken);
        return ApiResponse.Success(Messages.Saved);
    }
}
