using Meezan.Domain.Enums.Money;
using Meezan.Domain.Enums.Users;

namespace Meezan.Application.Features.Users.Commands.UpdateAccount;

/// <param name="AcceptedTermsVersion">Needed only while NeedsDetails is true, and must be the current one; ignored otherwise. The same for the privacy policy.</param>
public sealed record UpdateAccountBody(
    string FirstName,
    string LastName,
    int BirthYear,
    Gender Gender,
    IReadOnlyList<IncomeKind> IncomeKinds,
    int Dependants,
    bool? HasSecondIncome,
    int? AcceptedTermsVersion = null,
    int? AcceptedPrivacyVersion = null);
