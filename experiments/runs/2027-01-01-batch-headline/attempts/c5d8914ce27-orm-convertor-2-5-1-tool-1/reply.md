FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ShopProducts", Schema = "{{schema}}")]
[Keyless]
public class ShopProduct
{
    public int? ProductId { get; set; }

    public string? ProductName { get; set; }

    public string? Sku { get; set; }

    public decimal? UnitPrice { get; set; }

    public required bool IsDiscontinued { get; set; }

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
public static IQueryable FindProductsMatching(DbContext ctx, string pattern)
{
    return ctx.Set<ShopProduct>()
        .Where(p => EF.Functions.Like(p.ProductName, pattern))
        .Select(p => new { ProductId = p.ProductId, ProductName = p.ProductName, Sku = p.Sku, UnitPrice = p.UnitPrice, IsDiscontinued = p.IsDiscontinued });
}
}
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Incompleteness: No database connection is configured, so the catalog cannot supply the facts the target could express; missing facts fall back to conventions (decision 015).",
    "Convention (ShopProduct, unit ShopProductMapper.xml): The source maps the entity to no table; it was mapped to '{{schema}}.ShopProducts', the table its queries name and the naming rule pairs with the entity (decisions 050 and 264).",
    "Loss (query findProductsByIds, unit ShopProductMapper.xml, artifact XML): The statement states resultType=\"Shop.ShopProduct\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Failure (query findProductsByIds, unit ShopProductMapper.xml, artifact XML): The statement carries <if test=\"ids != null and !ids.isEmpty()\">, whose test tests 'ids', the list a <foreach> binds, which has no single value a condition of SQL could test; the branch could not be written as a condition of one statement, and a single member of the family would return other rows; no artifact was generated.",
    "Loss (query findProductsMatching, unit ShopProductMapper.xml, artifact XML): The statement states resultType=\"Shop.ShopProduct\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Loss (query findProductsMatching, unit ShopProductMapper.xml, artifact XML): The statement binds 'pattern' to the value of the OGNL expression ''%' + text + '%'', which MyBatis computes before the statement; the generated method takes it as a parameter, so its caller computes the value."
  ]
}
```
