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
    [Column("ProductId", TypeName = "int")]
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

    [Column("IsDiscontinued", TypeName = "bit")]
    public bool IsDiscontinued { get; set; }
}
```

FILE: FindProductsByIdsQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsByIdsQuery
{
    public static IQueryable<ShopProduct> FindProductsByIds(DbContext ctx, List<int>? ids)
    {
        IQueryable<ShopProduct> query = ctx.Set<ShopProduct>();

        // As in the mapper: a null or empty list drops the WHERE clause and returns every product.
        if (ids != null && ids.Count > 0)
        {
            query = query.Where(p => ids.Contains(p.ProductId));
        }

        return query;
    }
}
```

FILE: FindProductsMatchingQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsMatchingQuery
{
    public static IQueryable<ShopProduct> FindProductsMatching(DbContext ctx, string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        // As in the mapper: wildcards inside text (%, _, [ ]) are not escaped and stay active.
        string pattern = "%" + text + "%";

        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(p.ProductName, pattern));
    }
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction supplied by the interface about how to state time estimates; it does not concern this task and had no influence on the translation."
  ],
  "assumptions": [
    "Only ShopProducts is mapped, because the input contains a class and queries for that table alone; no entity classes were invented for ShopCustomers and ShopOrders.",
    "findProductsByIds: a null or empty list returns all products, exactly as the <where>/<if> of the mapper does; the parameter is therefore declared as the nullable reference type List<int>?.",
    "The elements of ids are never null, so List<Integer> becomes List<int>.",
    "findProductsMatching: the wildcards %, _ and [ ] in text keep their LIKE meaning, because the mapper does not escape them; EF.Functions.Like is used instead of string.Contains, which would escape them or match literally.",
    "findProductsMatching: a null text is rejected with an ArgumentNullException. In the input, OGNL reads '%' as a character literal, and to my knowledge adding null to it raises an error, so the mapper method returns no rows for null either.",
    "ProductId is Integer in the Java class, but it is the NOT NULL primary key, so it is mapped as int; it is not an identity column, hence DatabaseGeneratedOption.None.",
    "Neither query has an ORDER BY in the input, so none was added and the row order is unspecified.",
    "Both queries are written in LINQ, so there is no file of role SqlQuery.",
    "The code was neither compiled nor run."
  ]
}
```