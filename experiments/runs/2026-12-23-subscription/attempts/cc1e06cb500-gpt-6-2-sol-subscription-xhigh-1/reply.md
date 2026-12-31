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
    [Column(TypeName = "nvarchar(100)")]
    public string ProductName { get; set; } = null!;

    [Required]
    [MaxLength(32)]
    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; } = null!;

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}
```
FILE: FindProductsByIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static partial class ShopProductMapper
{
    public static IQueryable<ShopProduct> FindProductsByIds(DbContext ctx, List<int>? ids)
    {
        var products = ctx.Set<ShopProduct>();

        if (ids is null || ids.Count == 0)
        {
            return products;
        }

        return products.Where(p => ids.Contains(p.ProductId));
    }
}
```
FILE: FindProductsMatching.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static partial class ShopProductMapper
{
    public static IQueryable<ShopProduct> FindProductsMatching(DbContext ctx, string? text)
    {
        var pattern = "%" + (text ?? "null") + "%";
        return ctx.Set<ShopProduct>().Where(p => EF.Functions.Like(p.ProductName, pattern));
    }
}
```
REPORT:
```json
{
  "model": "GPT-6 (Codex)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied developer instructions, a skills catalog, tool descriptions, sandbox permissions, approved command prefixes, and local workspace metadata for [redacted]. I ignored these as sources for the translation."
  ],
  "assumptions": [
    "ShopProducts is the only table mapped by the input files. ShopCustomers and ShopOrders appear only in the database description.",
    "For null text, MyBatis OGNL string concatenation produces the pattern %null%. SQL Server interprets any LIKE wildcards in text as supplied.",
    "The caller supplies integer list elements that fit the requested List<int> type. The list itself may be null.",
    "Neither input query specifies row order, so neither translation imposes one."
  ]
}
```