FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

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
    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; } = null!;

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}
```

FILE: FindProductsByIdsQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsByIdsQuery
{
    public static IQueryable<ShopProduct> FindProductsByIds(DbContext ctx, List<int>? ids)
    {
        IQueryable<ShopProduct> query = ctx.Set<ShopProduct>();

        // As in the mapper, a null or empty list means no filter at all.
        if (ids is { Count: > 0 })
        {
            query = query.Where(p => ids.Contains(p.ProductId));
        }

        return query;
    }
}
```

FILE: FindProductsMatchingQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsMatchingQuery
{
    public static IQueryable<ShopProduct> FindProductsMatching(DbContext ctx, string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        // Wildcards inside the text stay active, as in the mapper; Contains would escape them.
        var pattern = "%" + text + "%";

        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(p.ProductName, pattern));
    }
}
```

REPORT:
```json
{
  "model": "Claude (made by Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only ShopProducts is mapped: the input contains no class and no query for ShopCustomers or ShopOrders, so no entity was invented for them.",
    "A null or empty ids list returns all products, because the <where>/<if> of the mapper then emits no WHERE clause.",
    "The wildcards %, _ and [ ] inside text stay active, because the mapper does not escape them; therefore EF.Functions.Like is used instead of string.Contains.",
    "A null text throws an ArgumentNullException: from my knowledge of OGNL, not verified here, the <bind> expression '%' + text + '%' also fails for null, since '%' is a character literal there.",
    "ProductId is mapped as a non-nullable int although the Java field is Integer, because the column is the primary key.",
    "Neither source query has an ORDER BY, so the order of the rows is left unspecified in the translation as well."
  ]
}
```