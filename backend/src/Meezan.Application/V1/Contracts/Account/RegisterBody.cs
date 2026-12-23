using Meezan.Domain.App;
using Meezan.Domain.Identity;
using Meezan.Domain.Money;

namespace Meezan.Application.V1.Contracts.Account;

public sealed record RegisterBody(
    string FirstName,
    string LastName,
    int BirthYear,
    Gender Gender,
    IReadOnlyList<IncomeKind> IncomeKinds,
    int Dependants,
    bool? HasSecondIncome,
    string Email,
    string Password,
    AppLanguage Lang,
    int AcceptedTermsVersion,
    int AcceptedPrivacyVersion);
