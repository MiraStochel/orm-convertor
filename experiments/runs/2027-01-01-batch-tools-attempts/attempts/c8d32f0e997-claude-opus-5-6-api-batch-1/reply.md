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
    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("ProductName", TypeName = "nvarchar(100)")]
    public string ProductName { get; set; } = null!;

    [Required]
    [MaxLength(32)]
    [Column("Sku", TypeName = "varchar(32)")]
    public string Sku { get; set; } = null!;

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    [Column("IsDiscontinued")]
    public bool IsDiscontinued { get; set; }
}
```

FILE: FindProductsByIdsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsByIdsQuery
{
    public static IQueryable<ShopProduct> FindProductsByIds(DbContext ctx, List<int>? ids)
    {
        IQueryable<ShopProduct> query = ctx.Set<ShopProduct>();

        // As in the mapper: a null or empty list adds no condition, so every product is returned.
        if (ids != null && ids.Count > 0)
        {
            query = query.Where(p => ids.Contains(p.ProductId));
        }

        return query;
    }
}
```

FILE: FindProductsMatchingQuery.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsMatchingQuery
{
    public static IQueryable<ShopProduct> FindProductsMatching(DbContext ctx, string text)
    {
        // The mapper's <bind> expression fails for a null text as well.
        ArgumentNullException.ThrowIfNull(text);

        // Wildcards inside the text (%, _, [) stay active, as in the mapper, so LIKE is used and not Contains.
        var pattern = "%" + text + "%";

        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(p.ProductName, pattern));
    }
}
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction of the interface about how to state time estimates; it had no bearing on the translation"
  ],
  "assumptions": [
    "Only ShopProducts is mapped: the input has no class and no query for ShopCustomers or ShopOrders, so no entity classes were invented for them.",
    "findProductsByIds: a null or empty list leaves the WHERE clause out in MyBatis, so the translation returns all products in that case.",
    "findProductsByIds: the list holds no null elements, since the task prescribes List<int> for List<Integer>.",
    "findProductsMatching: the text is not escaped in the mapper, so %, _ and [ in it act as LIKE wildcards; EF.Functions.Like with the concatenated pattern keeps this, and an empty text matches every product.",
    "findProductsMatching: for a null text the OGNL expression '%' + text + '%' is taken to fail, because '%' is a character literal and OGNL refuses to add null to it; the translation throws ArgumentNullException instead of returning rows.",
    "Neither query has an ORDER BY in the input, so the order of the rows is unspecified in the translation too.",
    "ProductId is no IDENTITY column, so it is mapped with DatabaseGeneratedOption.None.",
    "The Java fields ProductId (Integer) and UnitPrice (BigDecimal) are mapped as non-nullable int and decimal, because their columns are NOT NULL."
  ]
}
```