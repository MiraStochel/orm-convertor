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
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Supplied (ShopProduct): Table name 'ShopProducts' supplied by the database catalog.",
    "Supplied (ShopProduct): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ShopProduct.ProductId): Database type Integer supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.ProductId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.ProductName): Database type VarChar supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.ProductName): Length 100 supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.ProductName): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.Sku): Database type VarChar supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.Sku): Length 32 supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.Sku): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.UnitPrice): Database type Decimal supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.UnitPrice): Precision and scale (18, 4) supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.UnitPrice): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.IsDiscontinued): Database type Boolean supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.IsDiscontinued): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct): Primary key (ProductId) supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Loss (ShopProduct.ProductId, artifact CSharpEntity): The source declares the key part as nullable; an identifier cannot be nullable in the target, so the property is emitted without the language nullability.",
    "Loss (query findProductsByIds, unit ShopProductMapper.xml, artifact XML): The statement states resultType=\"Shop.ShopProduct\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Failure (query findProductsByIds, unit ShopProductMapper.xml, artifact XML): The statement carries <if test=\"ids != null and !ids.isEmpty()\">, whose test tests 'ids', the list a <foreach> binds, which has no single value a condition of SQL could test; the branch could not be written as a condition of one statement, and a single member of the family would return other rows; no artifact was generated.",
    "Loss (query findProductsMatching, unit ShopProductMapper.xml, artifact XML): The statement states resultType=\"Shop.ShopProduct\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Loss (query findProductsMatching, unit ShopProductMapper.xml, artifact XML): The statement binds 'pattern' to the value of the OGNL expression ''%' + text + '%'', which MyBatis computes before the statement; the generated method takes it as a parameter, so its caller computes the value."
  ]
}
```
