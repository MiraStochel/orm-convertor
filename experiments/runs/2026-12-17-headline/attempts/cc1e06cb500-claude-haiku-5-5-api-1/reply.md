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

        // MyBatis omits the WHERE clause entirely when ids is null or empty,
        // so every row is returned in that case.
        if (ids is { Count: > 0 } list)
        {
            query = query.Where(p => list.Contains(p.ProductId));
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
        // The <bind> value '%' + text + '%' is built here; a null text becomes an empty string.
        string pattern = "%" + (text ?? string.Empty) + "%";

        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(p.ProductName, pattern));
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not confirmed by me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only the ShopProduct class and the two queries of ShopProductMapper are translated. ShopCustomers and ShopOrders have no entity in the input, so no entity classes are written for them.",
    "The entity uses the schema placeholder {{schema}} in its Table attribute, as required by the rules.",
    "ProductId is declared DatabaseGenerated None, because the ShopProducts table has no IDENTITY on ProductId.",
    "Sku is mapped to varchar(32) and UnitPrice to decimal(18,4) explicitly, so that the SQL types match the table.",
    "findProductsByIds: MyBatis emits no WHERE clause when ids is null or empty, so the translation returns all products in that case. The ids parameter is declared List<int>? to allow null.",
    "findProductsByIds: the IN list is produced by List.Contains, which EF Core translates to a parameterized IN; duplicate ids are harmless.",
    "findProductsMatching: the text parameter is declared string? to allow null. OGNL string concatenation of a null value is assumed to yield an empty string, so a null text gives the pattern '%%', which matches every row because ProductName is NOT NULL. If OGNL instead yields 'null' in the pattern, the translation would differ for null input.",
    "findProductsMatching: EF.Functions.Like with the pattern as a parameter matches the LIKE of the mapper, with the same default collation and no ESCAPE clause; % and _ inside text act as wildcards in both.",
    "Neither query specifies an ordering, because the input specifies none; row order is whatever SQL Server returns for the same plan.",
    "The query methods return IQueryable and do not execute the query; the caller enumerates them.",
    "No SqlQuery file is written, because both queries are expressed in LINQ.",
    "The query classes are named FindProductsByIdsQuery and FindProductsMatchingQuery, to avoid a class name clashing with its method name."
  ]
}
```