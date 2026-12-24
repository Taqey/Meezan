using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.Identity;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Auth.Common.Models;
using Meezan.Domain.Entities.Money;
using Meezan.Domain.Entities.Users;
using Meezan.Domain.Enums.Platform;
using Meezan.Domain.Enums.Users;

namespace Meezan.Application.Features.Auth.Commands.Register;

/// <summary>Answers the same way whether the email is new or already used, and writes to the owner of the email instead.</summary>
public sealed class RegisterCommandHandler(IUnitOfWork work, IUserAccounts accounts, IAccountEmails emails, TimeProvider time) : IRequestHandler<RegisterCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var body = request.Body;
        var now = time.UtcNow();
        var terms = await work.Accounts.GetLegalDocumentAsync(LegalKind.Terms, body.AcceptedTermsVersion, cancellationToken);
        var privacy = await work.Accounts.GetLegalDocumentAsync(LegalKind.Privacy, body.AcceptedPrivacyVersion, cancellationToken);
        if (terms is null || privacy is null) return ApiResponse.Failure(Messages.TermsRequired);

        var existing = await accounts.FindByEmailAsync(body.Email);
        if (existing is { EmailConfirmed: true })
        {
            await emails.SendAsync(AccountEmail.Exists, existing.Email, cancellationToken: cancellationToken);
            return ApiResponse.Success(Messages.CodeSent);
        }

        AccountUser? user = null;
        await work.ExecuteInTransactionAsync(async token =>
        {
            // Nobody proved they own the email yet, so the older attempt and its password are dropped.
            if (existing is not null) await work.Accounts.DeleteUserAsync(existing.Id, token);

            user = await accounts.CreateAsync(body.Email, body.Password);
            work.Accounts.Add(PersonalDetails.Create(user.Id, body.FirstName, body.LastName, body.BirthYear, body.Gender, body.Dependants, body.HasSecondIncome, now));
            foreach (var kind in body.IncomeKinds) work.Money.Add(IncomeSource.Create(user.Id, kind, now));
            work.Settings.Add(new UserSettings { UserId = user.Id, Language = body.Lang, UpdatedAt = now });
            foreach (var document in new[] { terms, privacy }) work.Accounts.Add(new LegalAcceptance { UserId = user.Id, LegalDocumentId = document.Id, AcceptedAt = now });
            await work.SaveChangesAsync(token);
        }, cancellationToken);

        await emails.SendAsync(AccountEmail.Verify, user!.Email, await accounts.CreateEmailCodeAsync(user.Id, EmailCodePurpose.VerifyEmail), cancellationToken);
        return ApiResponse.Success(Messages.CodeSent);
    }
}
