using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Account.Helpers;
using Meezan.Application.V1.Account.ReadServices;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Money.ReadServices;

namespace Meezan.Application.V1.Account.Queries.ExportData;

public sealed class ExportDataQueryHandler(IAccountReadService accounts, IMoneyReadService money, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<ExportDataQuery, ApiResponse<byte[]>>
{
    public async Task<ApiResponse<byte[]>> Handle(ExportDataQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUser.RequiredId();
        if (await accounts.GetAccountAsync(userId, cancellationToken) is not { } account) return ApiResponse<byte[]>.Unauthorized(Messages.SessionExpired);

        var facts = await money.GetFactsAsync(userId, time.CairoToday(), cancellationToken);
        var file = new CsvFile();
        foreach (var part in request.Parts.Distinct().Order())
        {
            if (part == ExportPart.Expenses) ExportBlocks.Expenses(file, await accounts.GetAllExpensesAsync(userId, cancellationToken));
            if (part == ExportPart.Commitments) ExportBlocks.Commitments(file, facts);
            if (part == ExportPart.Savings) ExportBlocks.Savings(file, await money.GetSavingsAsync(userId, cancellationToken));
            if (part == ExportPart.Profile) ExportBlocks.Profile(file, account, facts);
        }

        return ApiResponse<byte[]>.Success(file.ToBytes(), Messages.Done);
    }
}
