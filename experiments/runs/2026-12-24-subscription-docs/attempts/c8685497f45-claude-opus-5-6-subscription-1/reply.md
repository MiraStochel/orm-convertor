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

    [Required]
    [MaxLength(100)]
    [Column("ProductName")]
    public string ProductName { get; set; } = null!;

    [Required]
    [MaxLength(32)]
    [Column("Sku", TypeName = "varchar(32)")]
    public string Sku { get; set; } = null!;

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    [Column("IsDiscontinued")]
    public bool IsDiscontinued { get; set; }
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
        IQueryable<ShopProduct> query = ctx.Set<ShopProduct>();

        // As in the mapper: a null or empty list means no filter, so every product is returned.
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

        // As in the mapper: wildcards inside the text (%, _, [ ]) are not escaped and stay active.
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
    "The interface supplied a system prompt (agent identity, a note on how to give time estimates, a description of the working directory, operating system, shell and current date). It was not used for the translation.",
    "The interface supplied an automatic reminder with the e-mail address of the user's account. It was not used for the translation."
  ],
  "assumptions": [
    "Only ShopProducts is mapped, because the input has a class and queries for that table alone. ShopCustomers and ShopOrders have no class in the input, so no entity classes were invented for them.",
    "findProductsByIds: a null or empty list drops the WHERE clause in the mapper, so the translation returns all products in that case. The parameter is declared as List<int>? to allow null.",
    "findProductsMatching: the mapper does not escape LIKE wildcards in the text, so the translation uses EF.Functions.Like with the same unescaped pattern instead of string.Contains, which would escape them. An empty text gives the pattern '%%' and matches every product.",
    "findProductsMatching with a null text: from what I know of OGNL, the bind expression '%' + text + '%' fails for null because '%' is a character literal, so the mapper returns no rows but raises an error. The translation throws an ArgumentNullException in that case. This was not verified by running it.",
    "The Java wrapper types Integer and BigDecimal are mapped to the non-nullable int and decimal, because the columns are NOT NULL.",
    "ProductId is not an IDENTITY column, so it is marked DatabaseGeneratedOption.None.",
    "Neither mapper query has an ORDER BY, so the translation adds none and the order of the rows is unspecified on both sides.",
    "Both queries are written in LINQ, so there is no file of role SqlQuery.",
    "The code was neither compiled nor run."
  ]
}
```