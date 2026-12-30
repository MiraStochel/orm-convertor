FILE: ShopProduct.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [Column("ProductName")]
    [StringLength(100)]
    public string ProductName { get; set; } = null!;

    [Required]
    [Column("Sku")]
    [StringLength(32)]
    public string Sku { get; set; } = null!;

    [Required]
    [Column("UnitPrice")]
    public decimal UnitPrice { get; set; }

    [Required]
    [Column("IsDiscontinued")]
    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopProductMapper.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class ShopProductMapper
{
    public static IQueryable<ShopProduct> FindProductsByIds(DbContext ctx, List<int> ids)
    {
        IQueryable<ShopProduct> query = ctx.Set<ShopProduct>();

        if (ids != null && ids.Count > 0)
        {
            List<int> selectedIds = ids;
            query = query.Where(p => selectedIds.Contains(p.ProductId));
        }

        return query;
    }

    public static IQueryable<ShopProduct> FindProductsMatching(DbContext ctx, string text)
    {
        string pattern = "%" + text + "%";
        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(p.ProductName, pattern));
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic assistant), responding as the translator for this EF Core 10.0.10 task",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The <if> test of findProductsByIds is expressed as a C# branch: when ids is null or empty the query has no WHERE clause (all rows), otherwise ProductId IN (ids) via List.Contains, which EF Core translates to an IN parameter list.",
    "The MyBatis <bind> pattern '%' + text + '%' is reproduced in C# by string concatenation and matched with EF.Functions.Like, which emits T-SQL LIKE with the same semantics; no escaping of LIKE wildcards is added because the Java input does not escape them either.",
    "ProductKey is a single column, so [Key] on ProductId is used instead of [PrimaryKey]; no navigation properties are declared because the input models no relationships.",
    "Sku is declared with [StringLength(32)] and the other strings with [StringLength(100)] to reflect the column sizes; UnitPrice is decimal (DECIMAL(18,4)) and the BIT columns are bool.",
    "Query methods return IQueryable<ShopProduct> and do not execute the query, as required."
  ]
}
```