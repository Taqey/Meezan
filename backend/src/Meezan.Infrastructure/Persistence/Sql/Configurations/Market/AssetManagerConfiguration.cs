using Meezan.Domain.Entities.Funds;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.Market;

internal sealed class AssetManagerConfiguration : IEntityTypeConfiguration<AssetManager>
{
    internal AssetManagerConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<AssetManager> builder)
    {
        builder.ToTable("AssetManagers", SqlSchemas.Market);
        builder.Property(x => x.Code).HasMaxLength(40);
        builder.Property(x => x.NameAr).HasMaxLength(150);
        builder.Property(x => x.NameEn).HasMaxLength(150);
        builder.Property(x => x.Logo).HasMaxLength(300);
        builder.HasIndex(x => x.Code).IsUnique();
    }
}
