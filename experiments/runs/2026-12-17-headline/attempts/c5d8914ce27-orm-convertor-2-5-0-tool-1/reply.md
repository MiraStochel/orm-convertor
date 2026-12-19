FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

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

FILE: CSharpQuery.cs | CSharpQuery
```csharp
public static IQueryable FindProductsMatching(DbContext ctx, string pattern)
{
    return ctx.Set<ShopProduct>()
        .Where(p => EF.Functions.Like(p.ProductName, pattern))
        .Select(p => new { ProductId = p.ProductId, ProductName = p.ProductName, Sku = p.Sku, UnitPrice = p.UnitPrice, IsDiscontinued = p.IsDiscontinued });
}
```

REPORT:
```json
{
  "model": "tool 2.5.0",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Incompleteness: No database connection is configured, so the catalog cannot supply the facts the target could express; missing facts fall back to conventions (decision 015).",
    "Loss (query findProductsByIds, unit ShopProductMapper.xml, artifact XML): The statement states resultType=\"Shop.ShopProduct\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Failure (query findProductsByIds, unit ShopProductMapper.xml, artifact XML): The statement carries <if test=\"ids != null and !ids.isEmpty()\">, whose test tests 'ids', the list a <foreach> binds, which has no single value a condition of SQL could test; the branch could not be written as a condition of one statement, and a single member of the family would return other rows; no artifact was generated.",
    "Loss (query findProductsMatching, unit ShopProductMapper.xml, artifact XML): The statement states resultType=\"Shop.ShopProduct\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Loss (query findProductsMatching, unit ShopProductMapper.xml, artifact XML): The statement binds 'pattern' to the value of the OGNL expression ''%' + text + '%'', which MyBatis computes before the statement; the generated method takes it as a parameter, so its caller computes the value.",
    "Convention (ShopProduct, query findProductsMatching, unit ShopProductMapper.xml, artifact CSharpQuery): No entity was mapped to table '{{schema}}.ShopProducts', so the entity name 'ShopProduct' was derived from it."
  ]
}
```
