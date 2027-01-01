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
    public decimal? UnitPrice { get; set; }

    [Column("IsDiscontinued")]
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

        if (ids is null || ids.Count == 0)
        {
            return query;
        }

        List<int> idList = ids;
        return query.Where(p => idList.Contains(p.ProductId));
    }
}
```

FILE: FindProductsMatchingQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsMatchingQuery
{
    public static IQueryable<ShopProduct> FindProductsMatching(DbContext ctx, string? text)
    {
        string pattern = "%" + (text ?? string.Empty) + "%";

        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(p.ProductName, pattern));
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), version not stated precisely by the model",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The table {{schema}}.ShopProducts has columns ProductId, ProductName, Sku, UnitPrice and IsDiscontinued with the names used in the SQL; the column types are not given, so no TypeName is set.",
    "ProductId is the primary key and is not database-generated (DatabaseGeneratedOption.None).",
    "ProductName, Sku and UnitPrice may be NULL and are mapped as nullable (string?, decimal?); IsDiscontinued is assumed NOT NULL and is mapped as bool, since the Java side uses the primitive boolean.",
    "findProductsByIds: when ids is null or empty, the MyBatis <where>/<if> emits no WHERE clause, so the query returns all rows; this is mirrored. Otherwise the result is filtered with IN over the list, which EF Core translates to a parameterized IN or OPENJSON form.",
    "The List<int> parameter is declared as List<int>? because the Java parameter may be null; the type itself is List<int>.",
    "findProductsMatching: the OGNL bind '%' + text + '%' is assumed to treat a null text as an empty string; this behaviour of OGNL was not verified.",
    "The LIKE is produced with EF.Functions.Like and the pattern is passed unchanged, as MyBatis does: no escaping and no ESCAPE clause, so % and _ in the text act as wildcards in both versions. Comparison follows the database collation SQL_Latin1_General_CP1_CI_AS.",
    "Neither query has an ORDER BY, as in the input; the row order is whatever SQL Server returns, so the caller is assumed to compare rows independently of order.",
    "The query class names FindProductsByIdsQuery and FindProductsMatchingQuery are chosen so that the two public static classes do not collide in namespace Shop.",
    "No FromSqlRaw or SqlQueryRaw is needed, so no SqlQuery file is supplied."
  ]
}
```