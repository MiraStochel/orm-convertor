FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int CustomerId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [MaxLength(400)]
    public string? Notes { get; set; }
}
```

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
    public string ProductName { get; set; } = null!;

    [Required]
    [MaxLength(32)]
    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; } = null!;

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    [Column(TypeName = "datetime2(3)")]
    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }
}
```

FILE: FindProductsByIdsQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsByIdsQuery
{
    public static IQueryable<ShopProduct> FindProductsByIds(DbContext ctx, List<int> ids)
    {
        IQueryable<ShopProduct> query = ctx.Set<ShopProduct>();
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
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsMatchingQuery
{
    public static IQueryable<ShopProduct> FindProductsMatching(DbContext ctx, string text)
    {
        string pattern = "%" + (text ?? "null") + "%";
        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(p.ProductName, pattern));
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not known to me with certainty)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All three tables of the input (ShopCustomers, ShopProducts, ShopOrders) are mapped as entity classes, because the input says the translation maps them. No input class exists for the two tables other than ShopProducts, so the classes ShopCustomer and ShopOrder were named by me after the tables.",
    "ShopOrder.CustomerId is a plain scalar column with no navigation property, since the queries do not need one and no fluent configuration is allowed; the foreign key to ShopCustomers is therefore not modelled as a relationship. This has no effect on the rows returned.",
    "ShopProduct keys: ProductId is a non-generated key; ShopCustomer.CustomerId is an identity key; ShopOrder has the composite key (CompanyId, OrderId) declared with PrimaryKey and both parts non-generated.",
    "Column types are declared explicitly to match the SQL: nvarchar(n) as string with MaxLength, varchar(32) for Sku, decimal(18,4) for UnitPrice, datetime2(3) for PlacedAt; NOT NULL columns are Required, and the nullable Notes column is string?.",
    "Non-nullable reference properties are initialised with null! so that the entity files compile without nullable warnings; EF Core overwrites them on materialisation.",
    "The MyBatis entity ShopProduct has no getters or table annotation; its properties are mapped by name to the columns of ShopProducts, and the SQL selects the same five columns that the entity maps.",
    "findProductsByIds: MyBatis drops the whole WHERE clause when ids is null or empty, so the translation returns all rows in that case. A List<int> cannot hold null elements, so the case of a null element in the IN list does not arise.",
    "findProductsMatching: the pattern is built as '%' + text + '%' without escaping LIKE wildcards, as the mapper does, and EF.Functions.Like is used so that the SQL LIKE semantics and the column collation apply unchanged.",
    "findProductsMatching with a null text: I assumed that OGNL string concatenation renders null as the text null, so the pattern becomes '%null%'; the translation reproduces this with text ?? 'null'. This assumption is not verified.",
    "No ordering is added to either query, since the MyBatis mappers have no ORDER BY; the order of rows is therefore whatever the server returns, as in the original.",
    "Entity files carry only the using directives they need; the query files rely on the implicit usings System, System.Collections.Generic and System.Linq that the caller supplies.",
    "No SqlQuery file is written, because both queries are expressed in LINQ.",
    "The schema placeholder {{schema}} is written in every table annotation, as the rules require."
  ]
}
```