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
    public static IQueryable<ShopProduct> FindProductsByIds(DbContext ctx, List<int>? ids)
    {
        IQueryable<ShopProduct> query = ctx.Set<ShopProduct>();

        // Mirrors the MyBatis <where>/<if>: with a null or empty list no filter is added.
        if (ids is { Count: > 0 } present)
        {
            query = query.Where(p => present.Contains(p.ProductId));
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
        // Mirrors the MyBatis <bind> '%' + text + '%'; a null text is concatenated as "null".
        string pattern = "%" + (text ?? "null") + "%";

        // EF.Functions.Like emits a plain LIKE without ESCAPE, as the mapper's LIKE does.
        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(p.ProductName, pattern));
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only the table ShopProducts is mapped, because only it is used by the input's queries; ShopCustomers and ShopOrders have no input class and no query, so no entity class was written for them.",
    "The Java class ShopProduct is mapped to the C# entity ShopProduct with properties ProductId (int, NOT NULL column), ProductName (string), Sku (string), UnitPrice (decimal, decimal(18,4)) and IsDiscontinued (bool).",
    "ProductId is marked DatabaseGenerated None, because the table column has no IDENTITY.",
    "Mapper findProductsByIds: when ids is null or empty, MyBatis's <where> adds no condition, so the query returns all rows; the C# method does the same by adding the filter only when the list has elements.",
    "The IN list is translated by EF Core's Contains on a captured List<int>; the matching rows are the same whatever the provider's SQL form (parameterized IN or OPENJSON).",
    "Mapper findProductsMatching: the OGNL expression '%' + text + '%' is assumed to render a null text as the string 'null', so the C# code uses text ?? \"null\". If OGNL renders null differently, the null case differs; non-null arguments are unaffected.",
    "EF.Functions.Like is used instead of Contains so that the pattern keeps the caller's % and _ wildcards unescaped, as the raw MyBatis LIKE does; no ESCAPE clause is emitted.",
    "Case-insensitive matching comes from the database collation SQL_Latin1_General_CP1_CI_AS, as in the original LIKE.",
    "Neither query has an ORDER BY, as in the input, so the order of rows is not specified by the translation.",
    "Nullable reference annotations were added to the parameters (List<int>? ids, string? text); they do not change the .NET types List<int> and string.",
    "Query class names FindProductsByIdsQuery and FindProductsMatchingQuery were chosen because the method names are fixed and a class name is required; the method names keep the input's spelling in upper-case form.",
    "The input has no Java class for the tables with the composite key, and no SqlQuery file was needed, because both queries are written in LINQ."
  ]
}
```