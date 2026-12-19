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
    public static IQueryable<ShopProduct> FindProductsByIds(DbContext ctx, List<int> ids)
    {
        IQueryable<ShopProduct> query = ctx.Set<ShopProduct>();

        if (ids != null && ids.Count > 0)
        {
            var idList = ids;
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
    public static IQueryable<ShopProduct> FindProductsMatching(DbContext ctx, string text)
    {
        // Same as MyBatis <bind>: '%' + text + '%', no escaping of wildcards; null text becomes "null" as in OGNL.
        string pattern = "%" + (text ?? "null") + "%";

        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(p.ProductName, pattern));
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The Java fields are private and have no accessors; I mapped them to public auto-properties with the same names. Integer ProductId becomes int because the column is NOT NULL, and boolean IsDiscontinued becomes bool.",
    "ProductId is not an identity column, so it has [DatabaseGenerated(None)].",
    "FindProductsByIds returns all rows when ids is null or empty, as the MyBatis <where>/<if> does. Otherwise it filters with IN. No ordering is applied, as in the original.",
    "FindProductsMatching uses EF.Functions.Like with the pattern '%' + text + '%' and no escaping, so %, _ and [ in the text act as wildcards, as in the MyBatis LIKE. Case sensitivity follows the database collation in both versions.",
    "A null text is turned into the literal \"null\", because OGNL string concatenation with null gives \"%null%\".",
    "The static classes are named FindProductsByIdsQuery and FindProductsMatchingQuery so they differ from the method names. Both are in the namespace Shop.",
    "The tables ShopCustomers and ShopOrders are not used by the input, so no entities are created for them.",
    "No SqlQuery files are needed because both queries are written in LINQ."
  ]
}
```