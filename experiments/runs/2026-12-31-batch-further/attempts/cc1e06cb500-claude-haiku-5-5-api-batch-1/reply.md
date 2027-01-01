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
    [MaxLength(32)]
    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; } = null!;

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

        // Mirrors the <where><if test="ids != null and !ids.isEmpty()"> element:
        // with a null or empty list no condition is added and all rows are returned.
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
        // Mirrors <bind name="pattern" value="'%' + text + '%'"/>; a null text is
        // rendered as "null" by OGNL string concatenation (assumed).
        string pattern = "%" + (text ?? "null") + "%";

        // EF.Functions.Like keeps LIKE wildcard semantics of the mapper's
        // "LIKE #{pattern}", unlike Contains, which escapes wildcards.
        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(p.ProductName, pattern));
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only ShopProduct and its two queries are translated, because only ShopProduct.java and ShopProductMapper are in the input. ShopCustomers and ShopOrders are not mapped, since no input file uses them.",
    "The entity is mapped to the table {{schema}}.ShopProducts through [Table] with Schema = \"{{schema}}\".",
    "Java Integer ProductId is mapped to int. The key is not database-generated (DatabaseGeneratedOption.None), because the table column is a plain INT primary key without IDENTITY.",
    "Sku is mapped to varchar(32) and UnitPrice to decimal(18,4) through [Column(TypeName)], so the database types are kept. Java BigDecimal is mapped to C# decimal.",
    "Non-nullable string properties use the null-forgiving initializer '= null!' so that the entity compiles with nullable reference types enabled.",
    "FindProductsByIds: List<int> cannot hold null elements. The caller is assumed to pass only non-null ids; a Java null element would produce IN (NULL, ...).",
    "FindProductsByIds: when ids is null or empty, the MyBatis <where> element adds no condition, so all rows are returned. The C# method does the same.",
    "FindProductsByIds uses Enumerable Contains, which EF Core translates to an IN list (OPENJSON-based in EF Core 10 on SQL Server 2022). This yields the same rows as the mapper's IN (...) list.",
    "FindProductsMatching: the OGNL bind '%' + text + '%' is assumed to produce '%null%' when text is null, so the C# code substitutes \"null\" for a null text. If OGNL instead yields '%%', the result for null text would differ (all rows versus rows containing 'null').",
    "FindProductsMatching uses EF.Functions.Like instead of Contains, so the pattern is sent unchanged and its % and _ wildcards keep their LIKE meaning, as in the mapper.",
    "Neither query adds an ORDER BY, because the mapper SQL has none. Row order is therefore whatever SQL Server returns for the same statement shape.",
    "Each query file contains one public static class with one public static method, named after the mapper method with an upper-case first letter. The class names are FindProductsByIdsQuery and FindProductsMatchingQuery.",
    "No SqlQuery file is written, because both queries are expressed in LINQ.",
    "The queries return tracked entities by default, as the environment specifies. The methods only build the IQueryable and do not execute it."
  ]
}
```