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
    [Column(TypeName = "nvarchar(100)")]
    public string ProductName { get; set; } = null!;

    [Required]
    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; } = null!;

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}
```

FILE: FindProductsByIdsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsByIdsQuery
{
    public static IQueryable<ShopProduct> FindProductsByIds(DbContext ctx, List<int>? ids)
    {
        if (ids is null || ids.Count == 0)
        {
            return ctx.Set<ShopProduct>();
        }

        return ctx.Set<ShopProduct>()
            .Where(p => ids.Contains(p.ProductId));
    }
}
```

FILE: FindProductsMatchingQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsMatchingQuery
{
    public static IQueryable<ShopProduct> FindProductsMatching(DbContext ctx, string? text)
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
  "model": "OpenAI ChatGPT (exact model version not exposed by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Nullable annotations on the translated query parameters do not change their CLR types and allow the null values handled by the MyBatis dynamic SQL.",
    "The OGNL expression '%' + text + '%' produces '%%' when text is null; C# string concatenation has the same result for this expression.",
    "EF.Functions.Like is used instead of string.Contains so SQL Server LIKE wildcard characters and collation behavior remain unchanged.",
    "Only tables represented by input entity classes are mapped; no entities are introduced for tables absent from the input."
  ]
}
```