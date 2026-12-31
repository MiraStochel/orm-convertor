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

    [Column("ProductName")]
    public string? ProductName { get; set; }

    [Column("Sku")]
    public string? Sku { get; set; }

    [Column("UnitPrice")]
    public decimal UnitPrice { get; set; }

    [Column("IsDiscontinued")]
    public bool IsDiscontinued { get; set; }
}
```

FILE: FindProductsByIds.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsByIds
{
    public static IQueryable<ShopProduct> FindProductsByIds(DbContext ctx, List<int> ids)
    {
        IQueryable<ShopProduct> query = ctx.Set<ShopProduct>();

        if (ids is null || ids.Count == 0)
        {
            return query;
        }

        return query.Where(p => ids.Contains(p.ProductId));
    }
}
```

FILE: FindProductsMatching.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsMatching
{
    public static IQueryable<ShopProduct> FindProductsMatching(DbContext ctx, string text)
    {
        string pattern = "%" + text + "%";

        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(p.ProductName!, pattern));
    }
}
```

REPORT:

```json
{
  "model": "Qwen (developed by Alibaba Cloud); the exact version identifier was not stated in this session",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Type mapping of the entity properties: Integer -> int (ProductId, the key), String -> string? (ProductName, Sku, since the input states no nullability), BigDecimal -> decimal (UnitPrice), boolean -> bool (IsDiscontinued). ProductId, UnitPrice and IsDiscontinued are assumed NOT NULL in the database, matching the Java primitive/non-null usage; MyBatis reads a NULL bit as false, so a non-nullable bool is the closest match.",
    "The table name ShopProducts and the schema {{schema}} are taken from the FROM clause of both statements; {{schema}} is written literally in the [Table] attribute and in no other place, and is replaced with the real schema before compilation as the task states. Column names are taken verbatim from the SELECT list and repeated in [Column] so the casing is exact.",
    "[Key] is put on ProductId explicitly: EF Core's key-discovery convention would not recognise ProductId (it looks for Id or ShopProductId), so without it the model would have no key. No [DatabaseGenerated] is declared, because the input says nothing about generation and it cannot affect the SELECT statements.",
    "findProductsByIds: the MyBatis <where><if test=\"ids != null and !ids.isEmpty()\"> is expressed as a C# branch, because the caller runs the returned IQueryable. A null or empty list yields no WHERE clause, i.e. every row of {{schema}}.ShopProducts, exactly as the mapper does; a non-empty list yields WHERE [p].[ProductId] IN (...) through List<int>.Contains.",
    "findProductsMatching: the MyBatis <bind> value '%' + text + '%' is built in C# before the query and handed to EF.Functions.Like as a single parameter, so the generated SQL is WHERE [p].[ProductName] LIKE @pattern with the same value the mapper binds. EF.Functions.Like is used rather than string.Contains because Contains translates to CHARINDEX on SQL Server, which would not interpret LIKE metacharacters in the argument; EF.Functions.Like keeps the wildcards in text meaningful and keeps the comparison case-insensitive through the database collation, as the mapper does.",
    "A null text argument gives the pattern \"%%\" in C#, whereas the Java bind would produce \"%null%\"; assumed not exercised by the caller. An empty text gives \"%%\" in both, matching ProductName rows containing two consecutive percent signs, as the mapper does.",
    "No DbContext, OnModelCreating or connection configuration is supplied, per the rules; the caller builds the context and registers the entity class.",
    "No raw SQL was needed, so no SqlQuery file is provided."
  ]
}
```