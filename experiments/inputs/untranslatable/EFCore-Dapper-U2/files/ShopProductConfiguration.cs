using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Shop;

public class ShopProductConfiguration : IEntityTypeConfiguration<ShopProduct>
{
    public void Configure(EntityTypeBuilder<ShopProduct> builder)
    {
        builder.HasKey(p => p.ProductId);
        builder.Property(p => p.ProductId).ValueGeneratedNever();
        builder.Property(p => p.ProductName).HasMaxLength(100);
        builder.Property(p => p.Sku).HasMaxLength(32).IsUnicode(false);
        builder.Property(p => p.UnitPrice).HasPrecision(18, 4);
    }
}
