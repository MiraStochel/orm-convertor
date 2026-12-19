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
    public string ProductName { get; set; } = string.Empty;

    [Required]
    public string Sku { get; set; } = string.Empty;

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
    public static IQueryable<ShopProduct> FindProductsByIds(DbContext ctx, List<int> ids)
    {
        IQueryable<ShopProduct> query = ctx.Set<ShopProduct>();
        if (ids is not null && ids.Count > 0)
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
        return ctx.Set<ShopProduct>().Where(p => EF.Functions.Like(p.ProductName, pattern));
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The table {{schema}}.ShopProducts has the columns ProductId, ProductName, Sku, UnitPrice and IsDiscontinued, as the SELECT list names them; the entity maps them with identical property names.",
    "ProductId is the primary key ([Key]). It is not annotated with DatabaseGenerated, so EF Core's convention applies; this does not affect the queries.",
    "All columns are assumed NOT NULL, so the entity properties are non-nullable (string, int, decimal, bool). ProductName and Sku carry [Required]; UnitPrice has no TypeName because the decimal precision and scale are unknown, and reads return the stored value unchanged.",
    "The input does not state the schema of the tables; every table reference uses the placeholder {{schema}} as required.",
    "findProductsByIds: MyBatis omits the WHERE clause when ids is null or empty, so the translation returns all rows in that case. A non-empty list becomes ids.Contains(p.ProductId), which EF Core translates to an IN predicate with the same matching rows.",
    "findProductsMatching: the LIKE pattern is built in C# as '%' + text + '%', as the bind element does. The LIKE is expressed with EF.Functions.Like and a parameter; like MyBatis, no escaping of % or _ in text is applied.",
    "If text is null, the OGNL bind expression is assumed to produce the string 'null' inside the pattern (for example '%null%'); the translation uses text ?? \"null\" to mirror this. I am not certain of OGNL's exact null-concatenation behaviour, so this is a guess.",
    "Neither query has an ORDER BY, and none was added. Row order is therefore whatever SQL Server returns, as in the MyBatis queries; the caller should compare rows as sets or rely on the same plan.",
    "Both queries return entities of the class ShopProduct; the query classes are named FindProductsByIdsQuery and FindProductsMatchingQuery, each in its own file, and the methods are named after the mapper methods as the input requires.",
    "Both queries are written in LINQ, so no SqlQuery file is needed.",
    "The entity namespace is Shop, from the Java package of the input."
  ]
}
```