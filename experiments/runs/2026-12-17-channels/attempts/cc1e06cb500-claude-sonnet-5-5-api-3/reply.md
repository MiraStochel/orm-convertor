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
            var idList = ids.ToList();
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
        // MyBatis <bind>: '%' + text + '%'; the text is not escaped, so its wildcards stay active.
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
    "Java Integer ProductId is mapped to non-nullable int, because the column is NOT NULL and is the primary key; it is marked DatabaseGeneratedOption.None because it is not an identity column.",
    "Java boolean IsDiscontinued maps to bool, BigDecimal to decimal with type decimal(18,4), and Sku is declared varchar(32) so that string comparisons and parameters match the column type.",
    "String properties are initialised with string.Empty to satisfy nullable reference types; the columns are NOT NULL.",
    "FindProductsByIds mirrors the MyBatis <where>/<if>: a null or empty ids list adds no filter and returns all products; otherwise it filters with IN over the ids.",
    "FindProductsMatching uses EF.Functions.Like with the pattern '%' + text + '%' built outside the query, so the LIKE wildcards inside text (%, _, [) stay active exactly as in MyBatis; string.Contains was not used because EF would escape them.",
    "A null text is turned into the literal 'null', as Java/OGNL string concatenation would do, giving '%null%'.",
    "No ordering is applied, as in the original SQL.",
    "Each query class has its own name (FindProductsByIdsQuery, FindProductsMatchingQuery) so that the two files do not collide; the method names and parameter names follow the mapper.",
    "Neither query uses raw SQL, so no SqlQuery file is supplied. The ShopCustomers and ShopOrders tables are not used by the input, so no entities are created for them."
  ]
}
```