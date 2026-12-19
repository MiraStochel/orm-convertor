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

    [Column("ProductName")]
    public string? ProductName { get; set; }

    [Column("Sku")]
    public string? Sku { get; set; }

    [Column("UnitPrice")]
    public decimal UnitPrice { get; set; }

    [Column("IsDiscontinued")]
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

        // Mirrors the <where><if> block: with a null or empty list the mapper
        // emits no WHERE clause at all, so every row is returned.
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
        // Same pattern as the <bind> element: '%' + text + '%'.
        string pattern = "%" + text + "%";

        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(p.ProductName!, pattern));
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not reliably self-reported",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The table {{schema}}.ShopProducts has ProductId as an int NOT NULL primary key; the key is declared with DatabaseGenerated(None), so no identity is assumed. This affects inserts only, not the queries.",
    "ProductName and Sku are nullable string columns (string?); ProductId, UnitPrice and IsDiscontinued are NOT NULL. The Java Integer ProductId is mapped to a non-nullable int.",
    "UnitPrice is mapped to decimal with no explicit precision or scale attribute; the SQL column type is not changed and the queries do not depend on it.",
    "The Java classes and the mapper are in package Shop, so the C# namespace is Shop for every file.",
    "FindProductsByIds: a null or empty ids list adds no filter and returns all rows, as the MyBatis <where><if> block does; a non-empty list becomes ids.Contains(ProductId), which translates to IN.",
    "Neither query has an ORDER BY, so row order is unspecified in both the mapper and the translation. The comparison is assumed to be order-insensitive, or the rows are compared as multisets.",
    "FindProductsMatching: the text is not escaped, so LIKE wildcards inside text act as wildcards in both versions. EF.Functions.Like produces the same LIKE comparison with a parameter, and the database collation decides case sensitivity in both.",
    "A null text argument is not handled explicitly. MyBatis/OGNL string concatenation with null may produce a different pattern than C# string concatenation, which yields '%%'. The caller is assumed not to pass null.",
    "The null-forgiving operator on p.ProductName avoids a nullable warning for EF.Functions.Like; it has no runtime effect in the expression tree.",
    "Both queries are written in LINQ, so no SqlQuery file was needed."
  ]
}
```