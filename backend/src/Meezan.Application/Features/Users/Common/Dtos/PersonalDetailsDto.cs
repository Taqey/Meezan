using Meezan.Domain.Identity;
using Meezan.Domain.Money;

namespace Meezan.Application.Features.Users.Common.Dtos;

public sealed record PersonalDetailsDto(
    string FirstName,
    string LastName,
    int BirthYear,
    Gender Gender,
    IReadOnlyList<IncomeKind> IncomeKinds,
    int Dependants,
    bool? HasSecondIncome);
