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
    public string ProductName { get; set; } = string.Empty;

    [Required]
    [MaxLength(32)]
    [Column(TypeName = "varchar(32)")]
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
    public static IQueryable<ShopProduct> FindProductsByIds(DbContext ctx, List<int>? ids)
    {
        if (ids is null || ids.Count == 0)
        {
            return ctx.Set<ShopProduct>();
        }

        return ctx.Set<ShopProduct>().Where(p => ids.Contains(p.ProductId));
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
        string pattern = "%" + text + "%";
        return ctx.Set<ShopProduct>().Where(p => EF.Functions.Like(p.ProductName, pattern));
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only the files ShopProduct.java and ShopProductMapper.java (with its XML) were translated. ShopCustomers and ShopOrders have no mapping in the input, so no entity class was written for them.",
    "ShopProduct maps to [{{schema}}].[ShopProducts]. ProductId is not an IDENTITY column, so it is declared with DatabaseGenerated(None). Sku is mapped to varchar(32) and UnitPrice to decimal(18,4) through explicit column type names.",
    "The Java fields ProductId (Integer), ProductName, Sku, UnitPrice and IsDiscontinued are non-null in the database, so they are non-nullable in C#: int, string, string, decimal and bool.",
    "findProductsByIds: MyBatis adds the WHERE ... IN clause only when ids is non-null and non-empty. A null or empty list therefore returns all rows, and the C# method does the same. The parameter is declared as List<int>? because the Java mapper accepts null.",
    "findProductsMatching: the pattern is built as '%' + text + '%' and applied with EF.Functions.Like, without escaping, so LIKE wildcards inside text stay wildcards, as in the MyBatis mapper. string.Contains was not used, because it would escape them.",
    "findProductsMatching with text null: C# string concatenation makes the pattern '%%', which matches every non-null ProductName. The behaviour of OGNL's bind expression with a null operand was not verified, so this may differ from MyBatis for a null argument.",
    "Neither query has an ORDER BY, matching the mapper. Row order is not guaranteed in either version, so the comparison should not depend on order.",
    "The queries use the default change-tracking behaviour of ctx.Set<ShopProduct>(). Only the returned values matter for the comparison, so this does not change the rows.",
    "No SqlQuery file was needed, because both queries are written in LINQ.",
    "Schema placeholder {{schema}} was written in the Table attribute only, since the entity is the only file that names a table."
  ]
}
```