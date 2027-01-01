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
    public string ProductName { get; set; } = string.Empty;

    [Required]
    [MaxLength(32)]
    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; } = string.Empty;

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
        if (ids is { Count: > 0 } wanted)
        {
            return ctx.Set<ShopProduct>().Where(p => wanted.Contains(p.ProductId));
        }

        return ctx.Set<ShopProduct>();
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
        string pattern = "%" + text + "%";
        return ctx.Set<ShopProduct>().Where(p => EF.Functions.Like(p.ProductName, pattern));
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact version is not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only ShopProducts is mapped. ShopCustomers and ShopOrders are not used by any input query, so no entity classes were written for them.",
    "findProductsByIds: MyBatis omits the WHERE clause when ids is null or empty, so the translation returns all rows in that case. The ids parameter is typed List<int>? to allow null; a non-empty list becomes a Contains filter on ProductId.",
    "findProductsMatching: the LIKE pattern is built as '%' + text + '%' and applied with EF.Functions.Like, not string.Contains, so % and _ in the argument act as wildcards exactly as in the mapper (Contains would escape them).",
    "findProductsMatching: a null text is assumed to yield an empty fragment, so the pattern is '%%'. If OGNL instead renders null as the text 'null', results would differ for a null argument. Non-null arguments are assumed.",
    "Neither the MyBatis query nor the translation has an ORDER BY, so row order is not guaranteed by either. No ordering was added.",
    "ProductId is not an IDENTITY column in the table, so it is mapped with DatabaseGenerated(None).",
    "Sku is VARCHAR(32), mapped with Column TypeName varchar(32) and MaxLength 32. ProductName is NVARCHAR(100), mapped with MaxLength 100. UnitPrice is DECIMAL(18,4), mapped with TypeName decimal(18,4).",
    "NOT NULL string properties are initialised to string.Empty to avoid nullable warnings; EF Core overwrites them on materialisation.",
    "The query files carry only the Microsoft.EntityFrameworkCore using, because System, System.Collections.Generic and System.Linq are supplied by the caller.",
    "The input Java class ShopProduct has no getters or setters. MyBatis maps through its fields, and the translation maps by matching property names to column names."
  ]
}
```