using System.Text;

namespace Meezan.Application.Features.Funds.Services;

public static class FundSlugGenerator
{
    public static string GenerateForCategory(string input)
        => input.ToLowerInvariant()
            .Replace(" ", "-")
            .Replace("_", "-")
            .Replace(".", "")
            .Replace("/", "-");

    public static string GenerateForType(string input)
    {
        var s = input.ToLowerInvariant().Replace(" ", "-").Replace("_", "-");
        var sb = new StringBuilder();
        foreach (var ch in s)
        {
            if (char.IsLetterOrDigit(ch) || ch == '-')
            {
                sb.Append(ch);
            }
        }
        return sb.ToString().Trim('-');
    }
}
