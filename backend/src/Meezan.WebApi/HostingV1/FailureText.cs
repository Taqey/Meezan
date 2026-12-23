using System.Text;
using Microsoft.Data.SqlClient;

namespace Meezan.WebApi.HostingV1;

/// <summary>What failed and where. Messages are left out: a database puts the refused values, emails included, in them.</summary>
public static class FailureText
{
    public static string Of(Exception exception)
    {
        var text = new StringBuilder();
        for (var current = exception; current is not null; current = current.InnerException)
        {
            text.Append(current.GetType().FullName);
            if (current is SqlException sql) text.Append(" number ").Append(sql.Number);
            text.AppendLine().AppendLine(current.StackTrace);
        }

        return text.ToString();
    }
}
