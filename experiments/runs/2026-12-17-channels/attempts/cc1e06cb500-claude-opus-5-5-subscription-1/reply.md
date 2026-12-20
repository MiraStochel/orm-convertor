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
    public static IQueryable<ShopProduct> FindProductsMatching(DbContext ctx, string? text)
    {
        // Mirrors <bind name="pattern" value="'%' + text + '%'"/>: OGNL concatenates a null as "null",
        // and the bound value is used as a raw LIKE pattern (wildcards in text stay active).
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
    "The interface attached a system reminder with the user's account email address; it was ignored and is not reproduced here.",
    "The interface attached environment details (working directory, platform, OS version, shell, current date, model name); they were ignored apart from the model name used in this report."
  ],
  "assumptions": [
    "Only ShopProducts is mapped, because the input contains an entity class and queries only for that table; ShopCustomers and ShopOrders have no class in the input and are therefore not translated.",
    "ShopProductMapper.java and ShopProductMapper.xml are translated together into one query file per mapper method; each query lives in its own static class (FindProductsByIdsQuery, FindProductsMatchingQuery), since two files cannot both declare a non-partial class named ShopProductMapper.",
    "ProductId is mapped as a non-nullable int key with DatabaseGeneratedOption.None, matching the INT NOT NULL non-identity primary key; the Java Integer wrapper type does not imply a nullable column.",
    "The Java field names, which are written in PascalCase, are kept unchanged as the C# property names and match the column names.",
    "Sku is mapped as varchar(32) and UnitPrice as decimal(18,4), so that parameters and values use the exact column types.",
    "findProductsByIds returns every row when ids is null or empty, as the MyBatis <where>/<if> does in that case; otherwise it filters with IN, which Contains reproduces, duplicates included.",
    "findProductsMatching builds the pattern '%' + text + '%' on the client and passes it to EF.Functions.Like unescaped, so LIKE wildcards inside text keep their meaning as in MyBatis; a null text yields '%null%', matching OGNL string concatenation.",
    "Neither query has an ORDER BY in the input, so none is added; the rows are assumed to be compared regardless of order.",
    "AsNoTracking is used so that repeated calls with different arguments always return the current database values without identity resolution against earlier results."
  ]
}
```