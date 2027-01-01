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
    [MaxLength(32)]
    [Column(TypeName = "varchar(32)")]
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

        // As in the mapper, a null or empty list applies no filter at all.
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

        // The text is not escaped: %, _ and [ ] in it act as wildcards, as in the mapper.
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
    "Only ShopProduct is mapped, because the input contains no class or query for ShopCustomers or ShopOrders.",
    "ProductId is mapped as a non-nullable int although the Java field is an Integer, because it is the NOT NULL primary key; it is marked as not database-generated because the column is no identity.",
    "A null or empty ids list returns all products, as the dynamic <where>/<if> of the mapper does.",
    "The ids list holds no null elements, since it is typed List<int>.",
    "The wildcards %, _ and [ ] in text are deliberately not escaped, because the mapper passes them to LIKE unescaped; EF.Functions.Like is used instead of Contains for that reason.",
    "A null text throws an ArgumentNullException: from what I know of OGNL, the mapper's expression '%' + text + '%' fails for null because '%' is a character literal there. This case was not verified by running it.",
    "Neither query has an ORDER BY, as in the input, so the order of the rows is unspecified."
  ]
}
```