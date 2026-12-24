using Meezan.Application.Common.Text;
using System.Globalization;
using System.Resources;

namespace Meezan.UnitTests.Application;

/// <summary>A verdict names who said it, so a raw key such as "egx33" must never reach the screen.</summary>
public sealed class ShariahNameTests
{
    [Theory]
    [InlineData("Standard_egx33")]
    [InlineData("Source_EGX33")]
    [InlineData("Source_dfm")]
    [InlineData("Source_aaoifi")]
    [InlineData("Source_sp")]
    [InlineData("Source_klsi")]
    [InlineData("Source_scholars")]
    public void Every_standard_has_a_name_in_both_languages(string key)
    {
        var texts = new ResourceManager(typeof(Messages).FullName!, typeof(Messages).Assembly);
        Assert.False(string.IsNullOrWhiteSpace(texts.GetString(key, new CultureInfo("ar"))));
        Assert.False(string.IsNullOrWhiteSpace(texts.GetString(key, new CultureInfo("en"))));
    }
}
