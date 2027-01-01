FILE: ShopProduct.cs | CSharpEntity
```csharp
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

    [Required]
    [MaxLength(100)]
    public string ProductName { get; set; } = null!;

    [Required]
    [MaxLength(32)]
    [Unicode(false)]
    public string Sku { get; set; } = null!;

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}
```

FILE: FindProductsByIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsByIdsQuery
{
    public static IQueryable<ShopProduct> FindProductsByIds(DbContext ctx, List<int>? ids)
    {
        IQueryable<ShopProduct> query = ctx.Set<ShopProduct>();

        // The mapper drops the whole WHERE clause for a null or empty list.
        if (ids is { Count: > 0 })
        {
            query = query.Where(p => ids.Contains(p.ProductId));
        }

        return query;
    }
}
```

FILE: FindProductsMatching.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsMatchingQuery
{
    public static IQueryable<ShopProduct> FindProductsMatching(DbContext ctx, string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        // Wildcards inside the text stay active, as in the mapper.
        var pattern = "%" + text + "%";

        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(p.ProductName, pattern));
    }
}
```

REPORT:
```json
{
  "model": "Claude (made by Anthropic; the exact version is not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "A null or empty ids list returns every product, because the mapper then omits the WHERE clause.",
    "The ids list holds no null elements, so List<Integer> becomes List<int>.",
    "LIKE wildcards (%, _, [) in text stay active as in the mapper, so EF.Functions.Like is used instead of string.Contains, which would escape them.",
    "A null text is taken to be an error in the mapper, since the OGNL expression '%' + text should fail for null; the translation throws ArgumentNullException. This was reasoned from knowledge of OGNL and not tested.",
    "Neither query has an ORDER BY in the source, so the row order is left unspecified.",
    "Only ShopProducts is mapped, because the input has no classes or queries for ShopCustomers and ShopOrders."
  ]
}
```