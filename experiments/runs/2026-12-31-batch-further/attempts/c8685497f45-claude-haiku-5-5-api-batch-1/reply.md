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
    public int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    public string ProductName { get; set; } = string.Empty;

    [Required]
    [MaxLength(32)]
    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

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

        if (ids is { Count: > 0 })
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
        string pattern = "%" + text + "%";

        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(p.ProductName, pattern));
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only the table ShopProducts is mapped, because only ShopProduct is used by the input. ShopCustomers and ShopOrders are not mapped, since no input code uses them.",
    "ShopProduct.java is translated to the entity class ShopProduct in ShopProduct.cs. ShopProductMapper.java and ShopProductMapper.xml are translated into the two query files, one per mapper method.",
    "findProductsByIds: when ids is null or empty, the MyBatis <where> block emits no WHERE clause, so the query returns all rows. The C# method mirrors this by applying no filter in that case.",
    "findProductsByIds: the IN list is translated with List<int>.Contains, which EF Core renders as a parameterised IN list (or an equivalent form) with the same semantics as the MyBatis foreach.",
    "findProductsMatching: the LIKE is translated with EF.Functions.Like using the same pattern string '%' + text + '%', so wildcards in text behave as in the MyBatis LIKE. string.Contains was not used because it does not treat wildcards the same way.",
    "findProductsMatching with a null text: the C# concatenation yields '%%', which matches every row with a non-null ProductName. I did not verify how OGNL evaluates '%' + null + '%' (it may give '%null%'), so a null argument may differ from the MyBatis result.",
    "Neither MyBatis query has an ORDER BY, and none was added. Row order is therefore unspecified in both versions; the comparison is assumed to be insensitive to order.",
    "ProductId is the primary key and is not database-generated (DatabaseGeneratedOption.None), matching the SQL table definition.",
    "Sku is mapped as varchar(32) and ProductName as nvarchar(100) (MaxLength and TypeName attributes). UnitPrice is mapped as decimal(18,4), because the EF Core default for decimal is decimal(18,2).",
    "The Java class ShopProduct has no getters or setters. It is assumed that MyBatis maps its columns to its fields by name, and the C# properties keep the same names.",
    "The entity classes and the query classes carry no fluent configuration, as required. The query methods use the tracking default of the caller.",
    "The query methods return IQueryable<ShopProduct> and do not run the query. The C# class holding each method has a name ending in Query, to avoid clashing with the method name."
  ]
}
```