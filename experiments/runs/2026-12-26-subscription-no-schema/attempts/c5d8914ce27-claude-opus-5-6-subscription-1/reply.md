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

FILE: FindProductsByIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsByIdsQuery
{
    public static IQueryable<ShopProduct> FindProductsByIds(DbContext ctx, List<int>? ids)
    {
        IQueryable<ShopProduct> query = ctx.Set<ShopProduct>().AsNoTracking();

        // As in the mapper, a null or empty list adds no condition: every row is returned.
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
        // As in the mapper, wildcards inside the text (%, _, [) are not escaped and stay active.
        var pattern = "%" + text + "%";

        return ctx.Set<ShopProduct>()
            .AsNoTracking()
            .Where(p => EF.Functions.Like(p.ProductName, pattern));
    }
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address in a system reminder; it was ignored.",
    "The interface supplied a system prompt with environment details (agent identity, working directory, operating system, shell, current date, model name) and general instructions, among them one on time estimates and one on handling downloaded files; only the model name was used, for this report."
  ],
  "assumptions": [
    "ProductId is the primary key of ShopProducts, or at least unique and not null. The input declares no key, and Entity Framework Core needs one; the convention would not find ProductId on a class named ShopProduct, so it is marked with [Key].",
    "IsDiscontinued is a bit column that is NOT NULL, because the Java field is the primitive boolean. MyBatis would leave the field false for a NULL, whereas Entity Framework Core would throw when reading it.",
    "ProductName, Sku and UnitPrice are mapped as nullable, because the Java types can hold null and the input does not state the nullability of the columns.",
    "The lengths of the string columns and the precision and scale of UnitPrice are not in the input, so none is declared. Entity Framework Core may log a warning about the decimal property; the values read are not affected.",
    "A null or empty ids list returns all rows, as the dynamic <where>/<if> of the mapper does. The parameter is therefore annotated List<int>?, which is the same runtime type as List<int>. The Java list is assumed to contain no null elements.",
    "The wildcards %, _ and [ in text are deliberately not escaped, because the mapper binds the pattern as '%' + text + '%' without escaping. EF.Functions.Like is used instead of string.Contains, which would escape them.",
    "text is assumed to be non-null. The behaviour of the <bind> expression for a null text is not reproduced.",
    "The queries use AsNoTracking, because MyBatis returns plain objects without change tracking; this does not change the rows.",
    "Neither mapper query has an ORDER BY, so the order of the rows is undefined in both versions and none was added.",
    "Both queries are written in LINQ, so there is no SqlQuery file."
  ]
}
```