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
    [Column("ProductName", TypeName = "nvarchar(100)")]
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
        // MyBatis/OGNL: '%' + text + '%' ; a null text becomes the literal "null".
        string pattern = "%" + (text ?? "null") + "%";

        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(p.ProductName, pattern));
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), Claude Opus 4.5 class model",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only ShopProduct appears in the input, so only that entity is mapped; ShopCustomers and ShopOrders are not mapped because no input file uses them.",
    "ProductId is not identity in the table, so it is mapped with DatabaseGenerated(None).",
    "Sku is mapped as varchar(32), ProductName as nvarchar(100) and UnitPrice as decimal(18,4), as in the DDL. The Java Integer ProductId becomes int because the column is NOT NULL.",
    "The Java field names are kept as property names. The Java class has no accessors, which I treated as irrelevant to the mapping.",
    "FindProductsByIds: a null or empty ids list drops the WHERE clause, as the MyBatis <where>/<if> does, so all rows are returned. Otherwise the query filters with ids.Contains, which is IN.",
    "FindProductsMatching: the pattern is '%' + text + '%' and is passed to LIKE unescaped through EF.Functions.Like, so % and _ inside text act as wildcards, as in MyBatis. A null text gives the pattern '%null%', which I assume is what OGNL string concatenation yields.",
    "No ORDER BY is applied, because neither mapper query has one.",
    "Collation and case sensitivity of LIKE are left to the database defaults, the same as in the MyBatis queries.",
    "Query classes are named FindProductsByIdsQuery and FindProductsMatchingQuery, and the methods carry the required names, so the classes do not collide with entity names.",
    "No tools, sources or extra context were used."
  ]
}
```