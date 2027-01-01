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
        IQueryable<ShopProduct> products = ctx.Set<ShopProduct>();
        if (ids is not null && ids.Count > 0)
        {
            products = products.Where(p => ids.Contains(p.ProductId));
        }
        return products;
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
        string pattern = "%" + (text ?? string.Empty) + "%";
        return ctx.Set<ShopProduct>().Where(p => EF.Functions.Like(p.ProductName, pattern));
    }
}
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only the ShopProducts table is mapped, because the input has a class and mapper only for it; ShopCustomers and ShopOrders get no entity class.",
    "The Java class ShopProduct maps to the C# entity Shop.ShopProduct, which is the resultType of both queries; its properties keep the input names.",
    "ProductId is the primary key and is not database-generated (the column is INT NOT NULL without IDENTITY), so DatabaseGeneratedOption.None is declared.",
    "Column types are declared with TypeName: nvarchar(100), varchar(32) for Sku, and decimal(18,4) for UnitPrice, so that the scale of 4 is kept and the model matches the table.",
    "The MyBatis <where> block in findProductsByIds adds no WHERE clause when ids is null or empty, so the translation returns all rows in that case; otherwise it filters with ProductId IN the list.",
    "The input has no ORDER BY, so no ordering is added; the row order of both queries is unspecified, and the caller is assumed to compare rows without depending on order.",
    "findProductsMatching builds the pattern as '%' + text + '%' and uses LIKE without an ESCAPE clause, so wildcards inside text act as in the mapper; EF.Functions.Like reproduces this.",
    "A null text is treated as the empty string in the translation (pattern '%%'). The OGNL result of concatenating null in the mapper's bind expression was not verified, so the behaviour for null text may differ.",
    "Query results are tracked, since the caller does not configure tracking and the task says queries track their entities; no AsNoTracking is added.",
    "The translation uses LINQ only, so no SqlQuery file is needed.",
    "The query classes FindProductsByIdsQuery and FindProductsMatchingQuery are the holders of the public static methods; they are not entity types."
  ]
}
```