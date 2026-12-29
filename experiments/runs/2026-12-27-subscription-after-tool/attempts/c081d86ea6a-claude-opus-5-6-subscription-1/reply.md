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

        // <if test="ids != null and !ids.isEmpty()">: without ids the statement has no WHERE clause.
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

        // <bind name="pattern" value="'%' + text + '%'"/>: wildcards inside text stay active.
        var pattern = "%" + text + "%";

        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(p.ProductName, pattern));
    }
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the agent interface with environment information (working directory, platform, shell, date): not used for the translation",
    "The user's e-mail address, supplied by the interface: not used for the translation"
  ],
  "assumptions": [
    "FindProductsByIds: the <if> is evaluated in C# before the query is built. A null or empty list gives the statement without a WHERE clause, so all products are returned, as in the mapper; otherwise the rows are filtered by ProductId IN (ids).",
    "FindProductsByIds: the parameter is declared as List<int>? because the mapper explicitly handles a null list; the runtime type is List<int>.",
    "FindProductsMatching: the program's method took the finished pattern as its parameter and returned an anonymous projection. It now takes 'text', the @Param of the mapper method, builds '%' + text + '%' itself and returns ShopProduct entities, the class resultType names.",
    "FindProductsMatching: the characters %, _ and [ in 'text' are not escaped, because the mapper does not escape them; EF.Functions.Like is used instead of Contains for that reason. An empty text gives the pattern '%%', which matches every product.",
    "FindProductsMatching: for a null 'text' the OGNL expression is assumed to fail, because OGNL reads '%' as a character and refuses to add null to it; the method therefore throws ArgumentNullException instead of returning rows.",
    "Neither query has an ORDER BY in the input, so none was added and the order of the rows is undefined in both versions.",
    "The entity class ShopProduct is kept as the program wrote it. ShopCustomers and ShopOrders have no class and no query in the input, so they are not mapped.",
    "The input held everything both queries need. The code was neither compiled nor run while this answer was written."
  ]
}
```