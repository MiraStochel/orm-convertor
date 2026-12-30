FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("ProductName")]
    public string ProductName { get; set; } = null!;

    [Required]
    [MaxLength(32)]
    [Column("Sku")]
    public string Sku { get; set; } = null!;

    [Column("UnitPrice")]
    public decimal UnitPrice { get; set; }

    [Required]
    [Column("IsDiscontinued")]
    public bool IsDiscontinued { get; set; }
}
```

FILE: FindProductsByIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsByIds
{
    public static IQueryable<ShopProduct> FindProductsByIds(DbContext ctx, List<int> ids)
    {
        IQueryable<ShopProduct> query = ctx.Set<ShopProduct>();

        if (ids != null && ids.Count > 0)
        {
            query = query.Where(p => ids.Contains(p.ProductId));
        }

        return query;
    }
}
```

FILE: FindProductsMatching.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsMatching
{
    public static IQueryable<ShopProduct> FindProductsMatching(DbContext ctx, string text)
    {
        string pattern = "%" + text + "%";

        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(p.ProductName, pattern));
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic assistant), answering as the model behind this request",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only the input files were translated: one entity (ShopProduct, mapped to {{schema}}.ShopProducts) and the two mapper queries. The other tables of the database (ShopCustomers, ShopOrders) have no input file, so they are not mapped.",
    "The dynamic <where>/<if> of findProductsByIds was translated into a C# condition (ids != null && ids.Count > 0) that adds the ProductId IN filter only in that case, so the query returns all rows for null or an empty list, exactly like the MyBatis mapping.",
    "The <bind> pattern '%' + text + '%' of findProductsMatching was translated by building the same pattern in C# and applying it with EF.Functions.Like, so the SQL is ProductName LIKE @pattern with the wildcards supplied by the parameter, as in MyBatis.",
    "Nullable reference types are enabled, so the non-nullable string properties are declared with the null-forgiving initializer.",
    "No [Required]/[MaxLength] constraints influence the queries; they only mirror the nullability and lengths of the existing table columns."
  ]
}
```