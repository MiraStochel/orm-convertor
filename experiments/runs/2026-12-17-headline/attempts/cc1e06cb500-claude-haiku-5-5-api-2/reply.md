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
    public string ProductName { get; set; } = string.Empty;

    [Required]
    [MaxLength(32)]
    [Column("Sku", TypeName = "varchar(32)")]
    public string Sku { get; set; } = string.Empty;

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
        IQueryable<ShopProduct> query = ctx.Set<ShopProduct>().AsNoTracking();

        if (ids is null || ids.Count == 0)
        {
            return query;
        }

        List<int> idList = ids;
        return query.Where(p => idList.Contains(p.ProductId));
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
            .AsNoTracking()
            .Where(p => EF.Functions.Like(p.ProductName, pattern));
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only the table ShopProducts is mapped, because the input's only mapper and entity use it. ShopCustomers and ShopOrders get no entity classes.",
    "ProductId is the primary key and is not an identity column in the table, so it is mapped with DatabaseGenerated None.",
    "Column types are declared with TypeName for Sku (varchar(32)) and UnitPrice (decimal(18,4)) so the mapping matches the table.",
    "The MyBatis queries have no ORDER BY, so the translations have none either; row order is unspecified in both, and the comparison should be order-insensitive or follow the database's natural order.",
    "findProductsByIds: MyBatis omits the WHERE clause when ids is null or empty, so the translation returns all rows in that case. For a non-empty list it filters with IN, translated by EF Core as Contains.",
    "A null element inside the ids list cannot be represented by List<int> and is not handled.",
    "findProductsMatching: the bind value '%' + text + '%' is assumed to yield '%null%' when text is null, based on OGNL string concatenation; this was not verified.",
    "The pattern is not escaped, so % and _ inside text act as wildcards as they do in MyBatis; EF.Functions.Like is used instead of Contains so the LIKE semantics are kept.",
    "Nullable reference annotations are used for the parameters (List<int>? and string?) because the Java arguments may be null.",
    "AsNoTracking() is applied to both queries; it does not change the returned values.",
    "No SqlQuery file was written, because both queries are written in LINQ."
  ]
}
```