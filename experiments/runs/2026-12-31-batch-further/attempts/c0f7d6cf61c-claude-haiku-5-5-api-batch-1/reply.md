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
        // The OGNL concatenation of the bind turns a null text into the string "null".
        string pattern = "%" + (text ?? "null") + "%";
        return ctx.Set<ShopProduct>().Where(p => EF.Functions.Like(p.ProductName, pattern));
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
    "Only ShopProduct is mapped; ShopCustomers and ShopOrders have no Java class in the input, so no entity classes are written for them.",
    "The entity class ShopProduct is in namespace Shop, matching the Java package.",
    "findProductsByIds: when ids is null or empty the MyBatis where clause is omitted, so all rows are returned; otherwise the query filters with ProductId IN the ids.",
    "findProductsMatching: the bind pattern is built as in OGNL; a null text yields the string 'null', so the pattern becomes '%null%'.",
    "The LIKE is translated with EF.Functions.Like so the pattern is passed unchanged, with no wildcard escaping, as in MyBatis.",
    "No ordering is added, since the MyBatis queries have no ORDER BY.",
    "ProductId is not database generated (plain INT primary key in the table), hence DatabaseGenerated None.",
    "Column type names varchar(32) and decimal(18,4) are given explicitly to match the table definition.",
    "No SqlQuery file is written, since both queries are expressed in LINQ.",
    "Queries are tracked, as the environment specifies; tracking does not change the returned rows."
  ]
}
```