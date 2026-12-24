using Meezan.Domain.Enums.Money;
using Meezan.Domain.Enums.Users;

namespace Meezan.Application.Features.Auth.Commands.Register;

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
