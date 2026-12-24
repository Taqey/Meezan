using Meezan.Domain.Enums.Money;
using Meezan.Domain.Enums.Users;

namespace Meezan.Application.Features.Users.Common.Dtos;

public sealed record PersonalDetailsDto(
    string FirstName,
    string LastName,
    int BirthYear,
    Gender Gender,
    IReadOnlyList<IncomeKind> IncomeKinds,
    int Dependants,
    bool? HasSecondIncome);
