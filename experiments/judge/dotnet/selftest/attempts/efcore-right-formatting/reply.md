Here is the translation.

**FILE: ShopCustomer.cs | CSharpEntity**
````csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    public int CustomerId { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(400)]
    public string? Notes { get; set; }
}
````

### FILE: `ShopProduct.cs` | `CSharpEntity`
````csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ProductId { get; set; }

    [MaxLength(100)]
    public string ProductName { get; set; } = string.Empty;

    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; } = string.Empty;

    [Precision(18, 4)]
    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}
````

> FILE: ShopOrder.cs | csharpentity
````csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    [Precision(3)]
    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }
}
````

FILE: ShopOrderLine.cs | CSharpEntity
~~~csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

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

    [Precision(18, 4)]
    public decimal UnitPrice { get; set; }
}
~~~

FILE: FindAverageInAProjection.cs | CSharpQuery
````
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAverageInAProjectionQuery
{
    public static IQueryable FindAverageInAProjection(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .GroupBy(ol => ol.ProductId)
            .Select(g => new { ProductId = g.Key, AverageQuantity = (int)g.Average(ol => ol.Quantity), AveragePrice = g.Average(ol => ol.UnitPrice) });
    }
}
````

FILE: FindLinesFromAQuantity.cs | CSharpQuery
````csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindLinesFromAQuantityQuery
{
    public static IQueryable<ShopOrderLine> FindLinesFromAQuantity(DbContext ctx, int minQuantity)
    {
        return ctx.Set<ShopOrderLine>()
            .Where(ol => ol.Quantity >= minQuantity)
            .OrderBy(ol => ol.LineNumber);
    }
}
````

REPORT:
````json
{ "model": "hand-written for the self-test", "toolsUsed": [], "sourcesConsulted": [], "contextUsed": [], "assumptions": [] }
````

That is all.
