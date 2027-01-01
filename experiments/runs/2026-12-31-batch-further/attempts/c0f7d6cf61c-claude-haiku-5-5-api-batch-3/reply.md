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
        IQueryable<ShopProduct> query = ctx.Set<ShopProduct>();
        if (ids is { Count: > 0 } values)
        {
            query = query.Where(p => values.Contains(p.ProductId));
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
        string pattern = "%" + text + "%";
        return ctx.Set<ShopProduct>().Where(p => EF.Functions.Like(p.ProductName, pattern));
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic), exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only ShopProduct is mapped, because the input has a Java class and a mapper only for ShopProducts. ShopCustomers and ShopOrders are in the database but have no input class, so no entity is written for them.",
    "The schema placeholder {{schema}} is written literally in the [Table] attribute, so the caller's replacement applies to it.",
    "ProductId is mapped as a non-generated int key, because the table column is a plain INT primary key without IDENTITY.",
    "Sku is mapped to varchar(32) and UnitPrice to decimal(18,4), matching the column types of the table.",
    "The ids parameter is declared as List<int>? and the text parameter as string?, because the input allows null. A null or empty ids list applies no filter, as the MyBatis <where>/<if> does, so all rows are returned.",
    "The LIKE pattern is built in C# as '%' + text + '%' and passed to EF.Functions.Like, so the wildcards in text keep their LIKE meaning, as they do in MyBatis, instead of being escaped as Contains would do. A null text gives the pattern '%%', which I assumed is what the OGNL concatenation in the bind produces.",
    "No ORDER BY is added, because the input has none; row order is left to SQL Server as in the source.",
    "No SqlQuery file is needed, because both queries are written in LINQ."
  ]
}
```