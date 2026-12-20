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
    [Column("ProductId")]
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
    public decimal UnitPrice { get; set; }

    [Column("IsDiscontinued")]
    public bool IsDiscontinued { get; set; }
}
```

FILE: FindProductsByIdsQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsByIdsQuery
{
    public static IQueryable<ShopProduct> FindProductsByIds(DbContext ctx, List<int> ids)
    {
        IQueryable<ShopProduct> query = ctx.Set<ShopProduct>().AsNoTracking();

        if (ids == null || ids.Count == 0)
        {
            return query;
        }

        var idList = ids.ToList();
        return query.Where(p => idList.Contains(p.ProductId));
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
        // MyBatis <bind> evaluates '%' + text + '%' in OGNL; a null text becomes the string "null".
        // Wildcards inside text are not escaped by the mapper, so EF.Functions.Like is used as-is.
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
  "model": "Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically supplied a 'userEmail' context item (the user's email address) in a system reminder; it was ignored and not used in the translation, and the address is not repeated here because it is private."
  ],
  "assumptions": [
    "Only the input class ShopProduct is translated into an entity. ShopCustomers and ShopOrders exist in the database, but the input has no classes or queries for them, so no entity types were invented for them.",
    "ProductId is not an IDENTITY column, so it is marked [DatabaseGenerated(DatabaseGeneratedOption.None)]. The Java Integer is mapped to a non-nullable int because the column is NOT NULL.",
    "Sku is mapped as varchar(32) with [Unicode(false)], ProductName as nvarchar(100), and UnitPrice as decimal(18,4), matching the existing table definition.",
    "findProductsByIds: when ids is null or empty, the <where>/<if> block produces no WHERE clause, so all rows are returned. Otherwise the query filters with ids.Contains(ProductId), which is equivalent to the IN list.",
    "findProductsMatching: the OGNL bind '%' + text + '%' does not escape LIKE wildcards (%, _, [) in text, so EF.Functions.Like is used with the raw pattern instead of string.Contains, which would escape them.",
    "If text is null, OGNL string concatenation turns null into the literal string 'null', giving the pattern '%null%'. The translation reproduces this.",
    "Neither mapper query has an ORDER BY, so no ordering is added. The row order is left to SQL Server, just as in the original.",
    "AsNoTracking is used because the queries are read-only. It does not change which rows are returned or their values.",
    "No query is written as raw SQL, so no SqlQuery file is produced."
  ]
}
```