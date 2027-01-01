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

    public string? ProductName { get; set; }

    public string? Sku { get; set; }

    public decimal? UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}
```

FILE: FindProductsByIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsByIdsQuery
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
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsMatchingQuery
{
    public static IQueryable<ShopProduct> FindProductsMatching(DbContext ctx, string text)
    {
        string pattern = "%" + (text ?? "null") + "%";

        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(p.ProductName, pattern));
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model; exact version not stated)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopProduct maps to the table {{schema}}.ShopProducts; the entity uses the Table attribute with Schema = \"{{schema}}\".",
    "ProductId is the primary key, non-null, and is declared as int with [Key]; its identity or generation setting is left to the EF Core default, which does not affect reads.",
    "ProductName, Sku and UnitPrice may be NULL, so they are nullable (string?, string?, decimal?), matching the Java String and BigDecimal fields.",
    "IsDiscontinued is a non-null bit column, mapped to bool, matching the Java primitive boolean.",
    "No column type is declared in the entity (no TypeName), because the database column types already exist and only reads are performed.",
    "findProductsByIds: MyBatis's <where> emits no WHERE clause when ids is null or empty, so the method returns all rows in that case; the C# method does the same by adding the Where only when ids is non-null and non-empty.",
    "findProductsByIds: the IN list is produced by ids.Contains, which EF Core translates to a parameterised IN (or an equivalent JSON-based form) with the same semantics.",
    "findProductsMatching: the bind expression '%' + text + '%' is assumed to concatenate a null text as the string \"null\", so the C# method uses (text ?? \"null\"); this is an assumption about OGNL null concatenation.",
    "findProductsMatching: EF.Functions.Like is used instead of Contains so that the pattern is passed to LIKE unchanged, with no escaping of % or _ characters, as the MyBatis query does; the query is therefore written in LINQ and no SqlQuery file is needed.",
    "Neither query specifies an ORDER BY, as in the input; the row order is therefore unspecified, and the caller is assumed to compare rows without depending on order.",
    "The queries are written in LINQ, so no raw SQL file is produced.",
    "The class names FindProductsByIdsQuery and FindProductsMatchingQuery are used because a static class cannot share its name with a method it contains."
  ]
}
```