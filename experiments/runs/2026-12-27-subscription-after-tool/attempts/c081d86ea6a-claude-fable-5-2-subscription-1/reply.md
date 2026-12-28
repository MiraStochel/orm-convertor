FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [Column(TypeName="int")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ProductId { get; set; }

    [Required]
    [Column(TypeName="nvarchar")]
    [MaxLength(100)]
    public string? ProductName { get; set; }

    [Required]
    [Column(TypeName="varchar")]
    [MaxLength(32)]
    public string? Sku { get; set; }

    [Required]
    [Column(TypeName="decimal")]
    [Precision(18, 4)]
    public decimal? UnitPrice { get; set; }

    [Column(TypeName="bit")]
    public required bool IsDiscontinued { get; set; }

}
```

FILE: FindProductsByIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsByIdsQuery
{
public static IQueryable<ShopProduct> FindProductsByIds(DbContext ctx, List<int>? ids)
{
    IQueryable<ShopProduct> query = ctx.Set<ShopProduct>();

    if (ids != null && ids.Count > 0)
    {
        List<int> wanted = ids;
        query = query.Where(p => wanted.Contains(p.ProductId));
    }

    return query;
}
}
```

FILE: FindProductsMatchingQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsMatchingQuery
{
public static IQueryable<ShopProduct> FindProductsMatching(DbContext ctx, string text)
{
    ArgumentNullException.ThrowIfNull(text);

    string pattern = "%" + text + "%";

    return ctx.Set<ShopProduct>()
        .Where(p => EF.Functions.Like(p.ProductName, pattern));
}
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A context block attached by the interface holding the user's e-mail address: ignored, not used in the translation.",
    "An environment description attached by the interface (working directory, platform, shell, operating system version, current date, model name): ignored apart from the model name given in this report."
  ],
  "assumptions": [
    "Nothing was compiled or run for this answer; the new and corrected queries are unverified against the database.",
    "ShopProduct (entity): kept exactly as the rule-based program wrote it. Its table name, schema, column types, lengths, precision, nullability and primary key agree with the CREATE TABLE statement of the task.",
    "ShopProduct.ProductId: the source declares it as Integer (nullable); it is the primary key, so it stays a non-nullable int, as the program wrote it.",
    "ShopCustomers and ShopOrders: the input has no class for these tables, so no entity is written for them.",
    "FindProductsByIds: written new, because the program generated no artifact. The <if> inside <where> is decided in C# when the query is built: with ids null or empty no filter is added and all rows of ShopProducts are returned; otherwise the filter is ProductId IN (the ids). This is the same statement family MyBatis produces.",
    "FindProductsByIds: the parameter is declared List<int>? so that a caller may pass null as the mapper allows; the runtime type is List<int>, as the task names it.",
    "FindProductsByIds: a Java List<Integer> may hold null elements, which never match in an IN list; List<int> cannot hold them, so the case does not arise.",
    "FindProductsByIds: the file and class are named FindProductsByIdsQuery, after the program's naming of the other query.",
    "FindProductsMatching: corrected. The program's method took a parameter named 'pattern' and left the caller to add the '%' signs, so called with the mapper's argument it would return other rows. The parameter is now 'text', as @Param names it, and the method computes '%' + text + '%' itself, as the <bind> does.",
    "FindProductsMatching: corrected. The program's method returned a non-generic IQueryable of an anonymous projection; it now returns IQueryable<ShopProduct>, the class resultType names, with the same five columns.",
    "FindProductsMatching: EF.Functions.Like is kept rather than string.Contains, so that '%', '_' and '[' inside text act as LIKE wildcards exactly as in the source, which passes the pattern unescaped.",
    "FindProductsMatching: for a null text the OGNL expression '%' + text + '%' is assumed to throw in MyBatis (a character literal added to null), so the source returns no rows to compare. The method throws ArgumentNullException instead of matching every row with '%%'.",
    "Both queries: the source has no ORDER BY, so the order of the rows is undefined in the source and in the translation.",
    "No query is written as SQL, so there is no SqlQuery file."
  ]
}
```