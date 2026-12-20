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
    [Column("ProductId", TypeName = "int")]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("ProductName", TypeName = "nvarchar(100)")]
    public string ProductName { get; set; } = null!;

    [Required]
    [MaxLength(32)]
    [Unicode(false)]
    [Column("Sku", TypeName = "varchar(32)")]
    public string Sku { get; set; } = null!;

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    [Precision(18, 4)]
    public decimal UnitPrice { get; set; }

    [Column("IsDiscontinued", TypeName = "bit")]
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

        if (ids != null && ids.Count > 0)
        {
            List<int> idList = ids;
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
        // MyBatis <bind value="'%' + text + '%'"/> is evaluated by OGNL, which turns a null text into "null".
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
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached a system-reminder carrying the user's account email address (userEmail); it was ignored and not used in the translation.",
    "The interface supplied environment information (working directory, platform, shell, OS version, date, model name); only the model name was used, for the report."
  ],
  "assumptions": [
    "Only ShopProduct is translated as an entity, because it is the only entity class in the input; ShopCustomers and ShopOrders are not mapped by the input and are therefore not mapped here.",
    "ShopProduct.ProductId (Java Integer) is mapped as non-nullable int, because the column is a NOT NULL primary key; it is not database-generated (no IDENTITY).",
    "String properties are non-nullable (string with null! initializer) because their columns are NOT NULL; Sku is mapped as varchar(32) (non-Unicode), ProductName as nvarchar(100).",
    "FindProductsByIds: when ids is null or empty, MyBatis's <where>/<if> produces no WHERE clause and all rows are returned; the translation does the same. Otherwise it filters with ids.Contains(ProductId), which equals the SQL IN list (duplicates in ids do not duplicate rows).",
    "FindProductsMatching: the pattern '%' + text + '%' is passed unescaped to LIKE, as in MyBatis, so LIKE wildcards inside text keep their meaning; a null text becomes the pattern '%null%' as OGNL string concatenation does.",
    "Neither mapper query has ORDER BY, so no ordering is imposed; the row order is the one SQL Server returns.",
    "AsNoTracking is used because the queries are read-only; it does not change the returned rows or values.",
    "Each query method is placed in its own public static class named <MethodName>Query so the class names do not collide with each other or with the entity."
  ]
}
```