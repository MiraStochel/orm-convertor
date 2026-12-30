FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    public string ProductName { get; set; }

    [Required]
    [MaxLength(32)]
    public string Sku { get; set; }

    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopProductQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class ShopProductQuery
{
    public static IQueryable<ShopProduct> FindProductsByIds(DbContext ctx, List<int> ids)
    {
        if (ids is null || ids.Count == 0)
        {
            return ctx.Set<ShopProduct>();
        }

        return ctx.Set<ShopProduct>()
            .Where(p => ids.Contains(p.ProductId));
    }

    public static IQueryable<ShopProduct> FindProductsMatching(DbContext ctx, string text)
    {
        var pattern = "%" + text + "%";

        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(p.ProductName, pattern));
    }
}
```

REPORT:

```json
{
  "model": "Qwen (developed by Alibaba Group); the exact model/version identifier was not disclosed to me in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only ShopProduct.java was supplied as an entity, so only ShopProducts is mapped; the ShopCustomers and ShopOrders tables listed in the database section are touched by no mapper statement in the input, so no entity types are declared for them and no navigation properties are configured.",
    "ProductId is the primary key but is not IDENTITY, so it is annotated with [Key] and no [DatabaseGenerated].",
    "findProductsByIds mirrors the MyBatis <where><if test=\"ids != null and !ids.isEmpty()\"> guard: when ids is null or empty the query has no WHERE clause and returns every row, which the translation reproduces by returning ctx.Set<ShopProduct>() unfiltered; otherwise it becomes WHERE ProductId IN (...) through List<int>.Contains.",
    "findProductsMatching mirrors the MyBatis <bind name=\"pattern\" value=\"'%' + text + '%'\"/> plus LIKE #{pattern}: the pattern is built in C# and passed as a single parameter through EF.Functions.Like, so no SQL wildcard escaping is applied on either side; matching is case-insensitive because the database collation is SQL_Latin1_General_CP1_CI_AS.",
    "A null text argument is not expected: Java's bind would yield the pattern \"%null%\" whereas the C# translation yields \"%%\"; this difference was left as it is.",
    "String lengths were declared with [MaxLength] to match the table definitions (100 for ProductName, 32 for Sku). Since the caller generates no schema, the existing columns (NVARCHAR(100), VARCHAR(32)) stay as they are.",
    "Both methods return the query without executing it, and each query method is named after its mapper method with an upper-case first letter, in one static class named ShopProductQuery after the single mapper interface of the input."
  ]
}
```