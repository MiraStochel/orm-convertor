FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    public string ProductName { get; set; } = string.Empty;

    [Required]
    [MaxLength(32)]
    [Unicode(false)]
    public string Sku { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,4)")]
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
        // Same pattern as the MyBatis bind '%' + text + '%', without escaping of wildcards.
        string pattern = "%" + (text ?? "null") + "%";
        return ctx.Set<ShopProduct>().Where(p => EF.Functions.Like(p.ProductName, pattern));
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model; exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only the table ShopProducts is mapped, because only the two queries of the input are translated and they read only that table. ShopCustomers and ShopOrders get no entity class.",
    "The entity ShopProduct is in namespace Shop and uses the Java property names. Java Integer ProductId becomes int, and the NOT NULL columns become non-nullable C# types.",
    "ProductId is declared with [Key] and [DatabaseGenerated(DatabaseGeneratedOption.None)] because the table has no IDENTITY on it.",
    "UnitPrice is mapped with the explicit column type decimal(18,4), because the default SQL Server mapping for decimal would be decimal(18,2).",
    "Sku is VARCHAR(32), so it is mapped with [Unicode(false)] and [MaxLength(32)]. ProductName is NVARCHAR(100), so it is mapped with [MaxLength(100)].",
    "The dynamic IN clause of findProductsByIds is translated as follows: when ids is null or empty, no filter is applied and all rows are returned, as the MyBatis where element does. Otherwise the filter is ids.Contains(ProductId). The provider chooses between an IN list and OPENJSON; both give the same rows.",
    "Neither query has an ORDER BY, which matches the mapper. Row order is not defined by either side, so the caller must compare the rows in a manner that does not depend on order.",
    "findProductsMatching uses EF.Functions.Like instead of string.Contains. Contains would escape % and _ in the parameter, while the MyBatis LIKE does not, so the translation keeps the wildcards of the text as the mapper does.",
    "The MyBatis bind '%' + text + '%' is reproduced in C# as '%' + text + '%'. For a null text, OGNL concatenation is assumed to produce the string 'null', so the C# code substitutes 'null' for a null text.",
    "The ids parameter is declared as List<int>, as the task requires. The null check is kept because MyBatis handles a null list the same way as an empty one.",
    "The schema placeholder is written literally as {{schema}} in the Table attribute, as the rules require.",
    "The query classes are named FindProductsByIdsQuery and FindProductsMatchingQuery, and the methods keep the names FindProductsByIds and FindProductsMatching. No SqlQuery file is needed because both queries are written in LINQ.",
    "Entity properties are initialised with string.Empty so that the file compiles without nullable warnings. EF Core overwrites these values when it materialises entities."
  ]
}
```