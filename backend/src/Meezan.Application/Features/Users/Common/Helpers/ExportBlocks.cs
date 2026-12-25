using Meezan.Application.Common.Text;
using Meezan.Application.Features.Commitments.Common.Helpers;
using Meezan.Application.Features.Savings.Common.Dtos;
using Meezan.Application.Features.Users.Common.Dtos;
using Meezan.Application.Features.Users.Common.Models;
using Meezan.Domain.Services.MoneyFacts;

namespace Meezan.Application.Features.Users.Common.Helpers;

public static class ExportBlocks
{
    public static void Expenses(CsvFile file, IEnumerable<ExportedExpense> expenses) =>
        file.Block(Title("Expenses"), Titles("Date", "Category", "Amount", "Note"), expenses.Select(e => new object?[] { e.On, e.Category, e.Amount, e.Note }));

    public static void Commitments(CsvFile file, MoneyFacts facts) =>
        file.Block(Title("Commitments"), Titles("Name", "Amount", "EveryMonths", "NextDue", "PaymentsLeft"), facts.Commitments.Select(c => new object?[] { CommitmentNames.Of(c), c.Amount, c.EveryMonths, c.NextDue, c.PaymentsLeft }));

    public static void Savings(CsvFile file, IEnumerable<SavingsDto> savings, decimal emergencyFund)
    {
        if (emergencyFund > 0) file.Block(Title("Emergency"), Titles("Amount"), [[emergencyFund]]);
        file.Block(Title("Savings"), Titles("Category", "Amount", "Place", "Maturity", "Grams", "Karat"), savings.Select(s => new object?[] { Messages.Get($"Kind_{s.Kind}"), s.Amount, s.Place is null ? null : Messages.Get($"Place_{s.Place}"), s.MaturesOn, s.Grams, s.Karat }));
    }

    public static void Profile(CsvFile file, AccountDto account, MoneyFacts facts)
    {
        if (account.Details is { } details) file.Block(Title("Profile"), Titles("Name", "Email", "BirthYear", "Dependants"), [[$"{details.FirstName} {details.LastName}", account.Email, details.BirthYear, details.Dependants]]);
        file.Block(Title("Income"), Titles("Category", "Amount"), facts.Income.Select(i => new object?[] { Messages.Get($"Income_{i.Kind}"), i.UsualAmount }));
    }

    private static string Title(string key) => Messages.Get($"Csv_{key}");

    private static IEnumerable<string> Titles(params string[] keys) => keys.Select(Title);
}
