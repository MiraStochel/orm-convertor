An entity file that also declares an owned type, a class marked [NotMapped], an enumeration and a value converter, with the entity class nested in a static class. No context.

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Shop;

public enum LineKind
{
    Regular,
    Bonus
}

[Owned]
public class LinePrice
{
    [Column("UnitPrice")]
    [Precision(18, 4)]
    public decimal UnitPrice { get; set; }
}

[NotMapped]
public class LineSummary
{
    public int LineNumber { get; set; }

    public string Text { get; set; } = string.Empty;
}

public class TrimmingConverter : ValueConverter<string, string>
{
    public TrimmingConverter()
        : base(value => value.Trim(), value => value)
    {
    }
}

public static class Sales
{
    [Table("ShopOrderLines", Schema = "{{schema}}")]
    [PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
    public class ShopOrderLine
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public int LineNumber { get; set; }

        public int ProductId { get; set; }

        [MaxLength(200)]
        public string Description { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public LinePrice Price { get; set; } = new();
    }
}
```

FILE: ShopQueries.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class ShopQueries
{
    public static IQueryable FindAverageInAProjection(DbContext ctx)
    {
        return ctx.Set<Sales.ShopOrderLine>()
            .GroupBy(ol => ol.ProductId)
            .Select(g => new { ProductId = g.Key, AverageQuantity = (int)g.Average(ol => ol.Quantity), AveragePrice = g.Average(ol => ol.Price.UnitPrice) });
    }

    public static IQueryable<Sales.ShopOrderLine> FindLinesFromAQuantity(DbContext ctx, int minQuantity)
    {
        return ctx.Set<Sales.ShopOrderLine>()
            .Where(ol => ol.Quantity >= minQuantity)
            .OrderBy(ol => ol.LineNumber);
    }
}
```
