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
    [Column("ProductName")]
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

        // As in the mapper, a null or empty list adds no condition: every product is returned.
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
        ArgumentNullException.ThrowIfNull(text);

        // As in the mapper, wildcards inside the text (%, _, [ ]) are not escaped and stay active.
        string pattern = "%" + text + "%";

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
    "A system prompt with an instruction on how to state time estimates; it did not affect the translation"
  ],
  "assumptions": [
    "Only ShopProducts is mapped, because the input has a class and queries for that table alone; ShopCustomers and ShopOrders have no class in the input, so no entity was invented for them.",
    "findProductsByIds: a null or empty list returns every product, because the <if> inside <where> then adds no condition. The parameter is therefore declared as List<int>?. The list is assumed to hold no null elements.",
    "findProductsMatching: the mapper does not escape LIKE wildcards in the text, so %, _ and [ ] in the argument keep their wildcard meaning. EF.Functions.Like with the concatenated pattern is used instead of string.Contains, which would escape them.",
    "findProductsMatching with a null text: as far as I know, OGNL reads the single-quoted '%' as a character literal and throws when null is added to it, so the mapper method fails for null. The translation throws ArgumentNullException in that case. This was not verified by running code.",
    "ProductId is Integer in the input but NOT NULL and the primary key in the table, so it is mapped as int. It is not an identity column, so its value generation is set to None.",
    "Neither query has an ORDER BY in the input, so none was added and the row order is unspecified in both versions.",
    "The mapper interface and its XML are translated together into the two query classes. The classes carry the suffix Query because a C# method cannot have the name of its enclosing class.",
    "Both queries are written in LINQ, so there is no file of role SqlQuery."
  ]
}
```