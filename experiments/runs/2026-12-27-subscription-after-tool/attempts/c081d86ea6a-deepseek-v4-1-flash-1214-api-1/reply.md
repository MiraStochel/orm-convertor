FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [Column(TypeName="int")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ProductId { get; set; }

    [Required]
    [Column(TypeName="nvarchar")]
    [MaxLength(100)]
    public string? ProductName { get; set; }

    [Required]
    [Column(TypeName="varchar")]
    [MaxLength(32)]
    public string? Sku { get; set; }

    [Required]
    [Column(TypeName="decimal")]
    [Precision(18, 4)]
    public decimal? UnitPrice { get; set; }

    [Column(TypeName="bit")]
    public required bool IsDiscontinued { get; set; }

}
```

FILE: FindProductsByIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsByIdsQuery
{
    public static IQueryable<ShopProduct> FindProductsByIds(DbContext ctx, List<int>? ids)
    {
        var query = ctx.Set<ShopProduct>();

        if (ids is null || ids.Count == 0)
        {
            return query;
        }

        var idList = ids;
        return query.Where(p => idList.Contains(p.ProductId));
    }
}
```

FILE: FindProductsMatchingQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsMatchingQuery
{
    public static IQueryable<ShopProduct> FindProductsMatching(DbContext ctx, string? text)
    {
        var pattern = string.Concat("%", text, "%");

        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(p.ProductName, pattern));
    }
}
```

REPORT:
```json
{
  "model": "OpenAI ChatGPT (exact version not stated in the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Assumption (FindProductsByIds): the ids parameter may be null; a null or empty list makes the MyBatis <if> branch false, so the query returns all ShopProducts without a WHERE clause.",
    "Assumption (FindProductsMatching): when text is null, the concatenation used by the MyBatis bind expression produces a wildcard-only LIKE pattern, so every non-null ProductName matches; string.Concat reproduces that behavior.",
    "Assumption: nullable reference annotations on the translated method parameters do not change their required runtime types, List<int> and string.",
    "No input value needed to translate either query was missing."
  ]
}
```