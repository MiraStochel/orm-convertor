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

    public string? ProductName { get; set; }

    public string? Sku { get; set; }

    public decimal? UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}
```

FILE: FindProductsByIdsQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsByIdsQuery
{
    // MyBatis: the <where> block is omitted when ids is null or empty, so all rows are returned.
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

FILE: FindProductsMatchingQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsMatchingQuery
{
    public static IQueryable<ShopProduct> FindProductsMatching(DbContext ctx, string text)
    {
        // MyBatis bind: pattern = '%' + text + '%' (OGNL concatenation; a null text becomes "null").
        // EF.Functions.Like keeps the raw LIKE semantics of the mapper (no escaping of % and _).
        string pattern = "%" + (text ?? "null") + "%";
        return ctx.Set<ShopProduct>().Where(p => EF.Functions.Like(p.ProductName, pattern));
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), large language model; exact version not verified",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The table is {{schema}}.ShopProducts with columns ProductId (int, primary key), ProductName, Sku (character types), UnitPrice (decimal) and IsDiscontinued (bit, NOT NULL); the input gives no column types, so none are annotated and EF Core reads them by their natural CLR types.",
    "ProductId is the primary key; it is marked DatabaseGenerated None because the translated code only reads rows.",
    "ProductName, Sku and UnitPrice are nullable in C# because the Java fields are reference types that may hold null; ProductId and IsDiscontinued are non-nullable.",
    "The class names of the query files are FindProductsByIdsQuery and FindProductsMatchingQuery, because a static class cannot share its name with its own method; the methods are named as the mapper methods, with an upper-case first letter.",
    "findProductsByIds: MyBatis omits the WHERE clause when ids is null or empty, so the query then returns all rows; the translation does the same. The IN filter uses Contains, which EF Core translates to IN with parameters; duplicate ids have no effect on the result.",
    "findProductsMatching: the bind expression '%' + text + '%' is evaluated by OGNL; a null text is assumed to concatenate as the string \"null\", so the pattern becomes \"%null%\". If the OGNL behaviour differs, the null case differs.",
    "The LIKE filter uses EF.Functions.Like with the computed pattern, not Contains, so that % and _ inside the text act as wildcards exactly as in the mapper's LIKE #{pattern}; the comparison follows the database collation SQL_Latin1_General_CP1_CI_AS.",
    "Neither mapper query has an ORDER BY, so no ordering is added; the rows are compared without relying on order.",
    "No TypeName or other column configuration is given, because the column types are unknown and the caller forbids schema validation; decimal values are read with the scale stored in the database.",
    "The ids parameter is kept as List<int> as the specification requires, although the method checks for null; the text parameter is kept as string."
  ]
}
```