using Meezan.Application.Common.Models.Stocks;
using Meezan.Application.Features.Indices.Services;

namespace Meezan.Infrastructure.Tests.Features.Indices;

/// <summary>Characterization of the weight-sum warning that used to live inline in UploadIndexFileCommandHandler.</summary>
public class IndexWeightValidatorTests
{
    private static ParsedConstituentDto Row(string sectorEn, decimal? weight)
        => new() { SectorEn = sectorEn, Weight = weight };

    [Fact]
    public void SectoralUpload_NeverWarns()
    {
        var rows = new[] { Row("Banks", 10m), Row("Banks", 10m) };

        Assert.Null(IndexWeightValidator.GetWarning(rows, isSectoralUpload: true));
    }

    [Fact]
    public void NoWeights_NeverWarns()
    {
        var rows = new[] { Row("Banks", null), Row("Banks", 0m) };

        Assert.Null(IndexWeightValidator.GetWarning(rows, isSectoralUpload: false));
    }

    [Fact]
    public void SingleSector_TotalNearHundred_NoWarning()
    {
        var rows = new[] { Row("Banks", 60m), Row("Banks", 40.5m) };

        Assert.Null(IndexWeightValidator.GetWarning(rows, isSectoralUpload: false));
    }

    [Fact]
    public void SingleSector_TotalOffHundred_WarnsWithActualSum()
    {
        var rows = new[] { Row("Banks", 60m), Row("Banks", 30m) };

        var warning = IndexWeightValidator.GetWarning(rows, isSectoralUpload: false);

        Assert.Equal("تنبيه: إجمالي أوزان المؤشر لا يساوي 100% (المجموع الفعلي: 90.00%)", warning);
    }

    [Fact]
    public void MultipleSectors_ListsOnlyAnomalousGroups()
    {
        var rows = new[]
        {
            Row("Banks", 100m),
            Row("Energy", 50m),
            Row("Energy", 10m),
        };

        var warning = IndexWeightValidator.GetWarning(rows, isSectoralUpload: false);

        Assert.Equal("تنبيه: مجموع أوزان بعض القطاعات لا يساوي 100% (Energy: 60.00%)", warning);
    }

    [Fact]
    public void MultipleSectors_AllGroupsNearHundred_NoWarning()
    {
        var rows = new[] { Row("Banks", 100m), Row("Energy", 99.5m) };

        Assert.Null(IndexWeightValidator.GetWarning(rows, isSectoralUpload: false));
    }

    [Fact]
    public void Boundary_ExactlyNinetyNineAndHundredOne_AreAccepted()
    {
        Assert.Null(IndexWeightValidator.GetWarning(new[] { Row("A", 99m) }, isSectoralUpload: false));
        Assert.Null(IndexWeightValidator.GetWarning(new[] { Row("A", 101m) }, isSectoralUpload: false));
        Assert.NotNull(IndexWeightValidator.GetWarning(new[] { Row("A", 98.99m) }, isSectoralUpload: false));
    }
}
