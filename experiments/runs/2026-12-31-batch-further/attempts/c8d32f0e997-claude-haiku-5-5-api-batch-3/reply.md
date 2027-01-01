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

FILE: FindProductsByIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsByIdsQuery
{
    public static IQueryable<ShopProduct> FindProductsByIds(DbContext ctx, List<int>? ids)
    {
        IQueryable<ShopProduct> query = ctx.Set<ShopProduct>();
        if (ids is { Count: > 0 } idList)
        {
            query = query.Where(p => idList.Contains(p.ProductId));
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
    public static IQueryable<ShopProduct> FindProductsMatching(DbContext ctx, string? text)
    {
        string pattern = "%" + (text ?? "null") + "%";
        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(p.ProductName, pattern));
    }
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only the ShopProduct table is mapped, because the input contains only ShopProduct and its two queries. ShopCustomers and ShopOrders are not mapped.",
    "ShopProduct.cs is the only entity file. It is registered by the caller as the one entity type.",
    "Each query file contains one static class (FindProductsByIdsQuery, FindProductsMatchingQuery) with the method named after the mapper method. No SQL file is needed because both queries are written in LINQ.",
    "ProductId uses DatabaseGenerated None, because EF Core would otherwise treat an int key as an identity column, and the table declares no identity on ProductId.",
    "UnitPrice uses TypeName decimal(18,4) and Sku uses TypeName varchar(32), so the column types match the table rather than EF Core's defaults (decimal(18,2), nvarchar).",
    "ProductName is NVARCHAR(100) and maps to a string with MaxLength 100 and Required. Sku is required with MaxLength 32.",
    "The Java Integer and boolean fields are mapped to int and bool, because their columns are NOT NULL.",
    "findProductsByIds takes List<int>? and treats a null or empty list the same way: no filter, so all rows are returned. This matches the MyBatis <where><if> that drops the condition when ids is null or empty. The filter uses Contains only when the list is non-empty, because EF Core translates Contains over an empty list to a false condition.",
    "A null element inside the Java list cannot be represented in List<int>, so this case is not translated.",
    "findProductsMatching takes string? text. A null text is assumed to produce the pattern '%null%', because the OGNL string concatenation in the <bind> element is assumed to render a null operand as the text 'null'. This assumption is unverified.",
    "The pattern is applied with EF.Functions.Like, not with Contains, so that % and _ in text act as wildcards as they do in the MyBatis LIKE. Both queries use the database default collation for the comparison.",
    "Neither query has an ORDER BY, as in the mapper XML. The row order is therefore not defined by the translation, and the comparison should not depend on it.",
    "The queries return tracked entities, and the caller's context has no no-tracking configuration, as stated in the environment description.",
    "The IN list of the first query is translated by EF Core into a parameterized list or JSON-based form. The row set is the same as with MyBatis's IN (?, ?, ...)."
  ]
}
```