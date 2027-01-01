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
    [Column("ProductName", TypeName = "nvarchar(100)")]
    public string ProductName { get; set; } = null!;

    [Required]
    [MaxLength(32)]
    [Column("Sku", TypeName = "varchar(32)")]
    public string Sku { get; set; } = null!;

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
    public static IQueryable<ShopProduct> FindProductsByIds(DbContext ctx, List<int> ids)
    {
        IQueryable<ShopProduct> query = ctx.Set<ShopProduct>();

        if (ids is not null && ids.Count > 0)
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
        string pattern = "%" + (text ?? "null") + "%";

        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(p.ProductName, pattern));
    }
}
```

REPORT:
```json
{
  "model": "Claude, a large language model by Anthropic (exact version not reliably known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only the table ShopProducts is mapped, because only it is used by the input mapper. ShopCustomers and ShopOrders exist in the database but no input query uses them, so no entity classes were written for them.",
    "The entity ShopProduct maps the table {{schema}}.ShopProducts with the column names and property names of the input. ProductId is the primary key and is marked DatabaseGenerated None because the table column is not an identity column.",
    "Column type names are set explicitly (nvarchar(100), varchar(32), decimal(18,4)) so that EF Core does not use its default decimal(18,2) mapping. The NOT NULL columns are marked Required, and the non-nullable string properties are initialized with null!.",
    "findProductsByIds: MyBatis <where> drops the whole IN condition when ids is null or empty, so the translation returns all rows of the table in that case. Otherwise it filters with ids.Contains(ProductId), which EF Core translates to IN.",
    "findProductsMatching: the MyBatis bind '%' + text + '%' is assumed to produce the string 'null' for a null text (OGNL string concatenation), so the translation uses text ?? \"null\". The LIKE is translated with EF.Functions.Like, which is the same LIKE on the database side and performs no escaping, as in MyBatis.",
    "The input has no ORDER BY, so none is added. The row order of both queries is not defined by the database, and the caller should compare rows in a manner that does not depend on order.",
    "Both query methods return IQueryable<ShopProduct> and do not execute the query. Query holder classes are named FindProductsByIdsQuery and FindProductsMatchingQuery, because two public classes of the same namespace need distinct names.",
    "No raw SQL is used, so no SqlQuery file is produced.",
    "The collation SQL_Latin1_General_CP1_CI_AS makes LIKE case-insensitive in both MyBatis and EF Core, because both run against the same database.",
    "The namespace Shop is taken from the package of the input files."
  ]
}
```