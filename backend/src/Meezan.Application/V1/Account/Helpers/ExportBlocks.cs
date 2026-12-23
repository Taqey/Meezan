using Meezan.Application.V1.Account.ReadServices;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Account;
using Meezan.Application.V1.Contracts.Money;
using Meezan.Application.V1.Money.Helpers;
using Meezan.Domain.Money.Rules.Facts;

namespace Meezan.Application.V1.Account.Helpers;

public static class ExportBlocks
{
    public static void Expenses(CsvFile file, IEnumerable<ExportedExpense> expenses) =>
        file.Block(Title("Expenses"), Titles("Date", "Category", "Amount", "Note"), expenses.Select(e => new object?[] { e.On, e.Category, e.Amount, e.Note }));

    public static void Commitments(CsvFile file, MoneyFacts facts) =>
        file.Block(Title("Commitments"), Titles("Name", "Amount", "EveryMonths", "NextDue", "PaymentsLeft"), facts.Commitments.Select(c => new object?[] { CommitmentNames.Of(c), c.Amount, c.EveryMonths, c.NextDue, c.PaymentsLeft }));

    public static void Savings(CsvFile file, IEnumerable<SavingsDto> savings) =>
        file.Block(Title("Savings"), Titles("Category", "Amount", "Place", "Maturity"), savings.Select(s => new object?[] { Messages.Get($"Kind_{s.Kind}"), s.Amount, s.Place is null ? null : Messages.Get($"Place_{s.Place}"), s.MaturesOn }));

    public static void Profile(CsvFile file, AccountDto account, MoneyFacts facts)
    {
        var details = account.Details;
        file.Block(Title("Profile"), Titles("Name", "Email", "BirthYear", "Dependants"), [[$"{details.FirstName} {details.LastName}", account.Email, details.BirthYear, details.Dependants]]);
        file.Block(Title("Income"), Titles("Category", "Amount"), facts.Income.Select(i => new object?[] { Messages.Get($"Income_{i.Kind}"), i.UsualAmount }));
    }

    private static string Title(string key) => Messages.Get($"Csv_{key}");

    private static IEnumerable<string> Titles(params string[] keys) => keys.Select(Title);
}
