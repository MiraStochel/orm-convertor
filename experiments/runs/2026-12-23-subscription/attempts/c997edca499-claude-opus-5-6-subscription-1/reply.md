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
        IQueryable<ShopProduct> query = ctx.Set<ShopProduct>();

        // As in the mapper: a null or empty list leaves out the WHERE clause and returns every product.
        if (ids != null && ids.Count > 0)
        {
            query = query.Where(p => ids.Contains(p.ProductId));
        }

        return query;
    }
}
```

FILE: FindProductsMatchingQuery.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsMatchingQuery
{
    public static IQueryable<ShopProduct> FindProductsMatching(DbContext ctx, string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        // As in the mapper: wildcards inside the text are not escaped and keep their LIKE meaning.
        var pattern = "%" + text + "%";

        return ctx.Set<ShopProduct>()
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
    "The interface supplied the user's email address in a system reminder; it was not used for the translation.",
    "The interface supplied a system prompt with an agent identity, a note on writing speed, and environment details (working directory, platform, shell, date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "Only ShopProduct is mapped, because the input has no class and no query for ShopCustomers and ShopOrders.",
    "findProductsByIds returns every product when ids is null or empty, because the mapper then leaves out the WHERE clause; the parameter is therefore declared as List<int>?.",
    "The elements of ids are never null, since the .NET type is List<int>.",
    "findProductsMatching does not escape %, _ and [ in text, because the mapper passes them to LIKE unescaped; EF.Functions.Like is used instead of string.Contains for that reason.",
    "An empty text gives the pattern %% and returns every product, as in the mapper.",
    "For a null text, the OGNL expression in the bind element is assumed to fail, since '%' is a character literal there and adding null to it raises an exception; the translation throws ArgumentNullException. This was not verified by running the code.",
    "Neither query has an ORDER BY in the input, so none was added and the row order is unspecified.",
    "The Java fields without accessors are translated as public properties of the same names; Integer ProductId becomes a non-nullable int because it is the primary key.",
    "The code was not compiled or run."
  ]
}
```