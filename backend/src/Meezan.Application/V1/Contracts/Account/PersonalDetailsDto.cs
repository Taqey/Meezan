using Meezan.Domain.Identity;
using Meezan.Domain.Money;

namespace Meezan.Application.V1.Contracts.Account;

public sealed record PersonalDetailsDto(
    string FirstName,
    string LastName,
    int BirthYear,
    Gender Gender,
    IReadOnlyList<IncomeKind> IncomeKinds,
    int Dependants,
    bool? HasSecondIncome);
