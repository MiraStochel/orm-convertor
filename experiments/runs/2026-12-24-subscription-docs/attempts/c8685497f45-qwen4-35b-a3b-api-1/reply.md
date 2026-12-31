FILE: ShopProduct.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [Column("ProductId", Order = 0)]
    public int ProductId { get; set; }

    [Required]
    [Column("ProductName", Order = 1, TypeName = "nvarchar(100)")]
    [MaxLength(100)]
    public string ProductName { get; set; } = null!;

    [Required]
    [Column("Sku", Order = 2, TypeName = "varchar(32)")]
    [MaxLength(32)]
    public string Sku { get; set; } = null!;

    [Required]
    [Column("UnitPrice", Order = 3, TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    [Required]
    [Column("IsDiscontinued", Order = 4, TypeName = "bit")]
    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopProductMapper.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class ShopProductMapper
{
    public static IQueryable<ShopProduct> FindProductsByIds(DbContext ctx, List<int> ids)
    {
        var query = ctx.Set<ShopProduct>();

        if (ids is not null && ids.Count > 0)
        {
            query = query.Where(p => ids.Contains(p.ProductId));
        }

        return query;
    }

    public static IQueryable<ShopProduct> FindProductsMatching(DbContext ctx, string text)
    {
        var pattern = "%" + text + "%";

        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(p.ProductName, pattern));
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only the file ShopProductMapper is translated; its two mapper methods become FindProductsByIds and FindProductsMatching in a single public static class named ShopProductMapper, since the input has one mapper interface and one mapper XML file.",
    "The mapper's dynamic <where>/<if> is reproduced at query-composition time (before any enumeration): when ids is null or empty no WHERE clause is added, so the query returns all rows, exactly as the MyBatis <if test=\"ids != null and !ids.isEmpty()\"> does.",
    "ids.Contains(p.ProductId) is used for the IN list; it is translated by EF Core to 'IN (...)' with a parameter per element for SQL Server.",
    "The MyBatis <bind> pattern '%' + text + '%' is built in C# and passed to EF.Functions.Like, which the SQL Server provider translates to 'ProductName LIKE @pattern', giving the same T-SQL LIKE semantics as the mapper (no wildcard escaping, case-insensitive because of the database collation).",
    "ShopProduct is mapped to {{schema}}.ShopProducts with ProductId as the key; the column names, types (decimal(18,4), varchar(32), nvarchar(100), bit) and column order are declared through [Column] attributes. No navigation properties are declared, because the mapper never reads ShopCustomers or ShopOrders and the caller registers every public class of the entity files as an entity type.",
    "ProductId is not marked as store-generated: the mapper only reads, and ProductId in ShopProducts is a plain INT (not IDENTITY).",
    "Non-nullable string properties are initialised with null! to satisfy nullable reference types; this only affects compilation, not the mapping.",
    "The query methods return IQueryable<ShopProduct> built from ctx.Set<ShopProduct>() and are not executed, as required."
  ]
}
```