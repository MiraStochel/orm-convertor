FILE: ShopProduct.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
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

    [Required]
    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    [Column("IsDiscontinued", TypeName = "bit")]
    public bool IsDiscontinued { get; set; }
}
```

FILE: FindProductsByIds.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Linq;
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
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsMatchingQuery
{
    private const string SelectProductsMatching =
        "SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued "
        + "FROM {{schema}}.ShopProducts AS p "
        + "WHERE p.ProductName LIKE @pattern";

    public static IQueryable<ShopProduct> FindProductsMatching(DbContext ctx, string text)
    {
        var pattern = "%" + text + "%";

        return ctx.Set<ShopProduct>()
            .FromSqlRaw(SelectProductsMatching, new SqlParameter("@pattern", pattern));
    }
}
```

FILE: FindProductsMatching.sql | SqlQuery

```sql
SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
FROM {{schema}}.ShopProducts AS p
WHERE p.ProductName LIKE @pattern;
```

REPORT:

```json
{
  "model": "Anthropic Claude (Opus), exact build/version not verifiable from inside the session",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The literal text {{schema}} is replaced before compilation, so it is written directly as the Table attribute's Schema and inside the raw SQL string of FindProductsMatching; nothing is interpolated at runtime.",
    "The input writes no ORDER BY in either select, so no ordering is added; rows are compared as the database returns them.",
    "findProductsByIds: the MyBatis <if> test 'ids != null and !ids.isEmpty()' is reproduced with a client-side branch - when ids is null or empty the query is unfiltered (all products), otherwise it filters with ids.Contains(ProductId).",
    "findProductsMatching: the pattern is built in C# exactly as the MyBatis <bind> does ('%' + text + '%') and sent as one nvarchar parameter to a plain 'LIKE @pattern', so SQL Server LIKE semantics (wildcards inside the argument still act as wildcards, collation-driven matching) are identical to the mapper. Raw SQL was chosen over LINQ Contains/EF.Functions.Like to avoid any provider-side pattern translation or escaping.",
    "text is assumed never null; if it were null, C# concatenation yields '%%' while Java/OGNL would yield '%null%', and that difference is not reproduced.",
    "Column names equal the Java field names, so each property maps 1:1; the store types are mirrored with TypeName (int, nvarchar(100), varchar(32), decimal(18,4), bit) although only the column names affect the compared rows. ProductId is not an IDENTITY column in ShopProducts, so no [DatabaseGenerated] is set.",
    "Nullable reference types are on: string properties are declared non-nullable with a null-forgiving initializer, matching the NOT NULL columns; [Required] is set on them and omitted on the non-nullable value types (ProductId, UnitPrice, IsDiscontinued).",
    "The specification does not name the classes that hold the query methods, so they are named FindProductsByIdsQuery and FindProductsMatchingQuery, one file per query as required; the method names FindProductsByIds and FindProductsMatching follow the mapper methods with an upper-case first letter, and the parameters keep their names ids and text with types List<int> and string.",
    "Only the five columns selected by the mapper are modelled as properties; no navigation properties are added although the DDL has a foreign key from ShopOrders, because no input class maps ShopOrders or ShopCustomers."
  ]
}
```