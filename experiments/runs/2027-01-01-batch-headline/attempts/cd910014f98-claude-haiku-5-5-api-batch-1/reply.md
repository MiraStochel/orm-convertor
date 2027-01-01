FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLine
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProductLink
{
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindResultQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        const string sql = @"
SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId], ol.[Description], ol.[Quantity], ol.[UnitPrice]
FROM [{{schema}}].[ShopOrderLines] AS ol
WHERE ol.[ProductId] IN (
    SELECT ol2.[ProductId]
    FROM [{{schema}}].[ShopOrderLines] AS ol2
    INNER JOIN [{{schema}}].[ShopOrders] AS o
        ON o.[CompanyId] = ol2.[CompanyId] AND o.[OrderId] = ol2.[OrderId]
    WHERE o.[CustomerId] > 1)";

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each input class of Shop.cs became its own entity file with the same name, without the NHibernate 'virtual' modifier; non-nullable string properties are initialised to string.Empty to avoid nullable warnings. Dapper does not need the mapping metadata.",
    "Shop.hbm.xml has no Dapper counterpart; its information (table names, schema, column names, types, nullability, keys) is carried by the entity property names and types and by the SQL text. No mapping file is produced.",
    "Entity files rely on the implicit usings System, System.Collections.Generic and System.Linq supplied by the caller, so they carry no using directives; DateTime comes from System.",
    "The query class is named FindResultQuery because a class cannot share its name with its own method FindResult (CS0542); the method keeps the name FindResult and returns List<ShopOrderLine>.",
    "The HQL 'from ShopOrderLine ol where ol.ProductId in (subquery)' was translated to a SQL IN predicate over [{{schema}}].[ShopOrderLines]; the HQL 'inner join ShopOrder o with ...' became an INNER JOIN with the given ON condition; the literal 1 is kept as written.",
    "ProductId is NOT NULL, so the IN predicate has no NULL-related difference from the HQL semantics; the IN subquery is a semi-join, so each order line is returned once, as in the source query.",
    "The SQL text uses bracketed identifiers and the literal schema placeholder {{schema}} in every table reference; no table annotation or mapping attribute is used, so no other schema occurrence exists.",
    "The query takes no parameters, so the method calls connection.Query<ShopOrderLine>(sql) without an anonymous parameter object; Dapper maps the selected columns to the properties of ShopOrderLine by name, with the column order as given.",
    "Type mappings assumed: INT to int, DECIMAL(18,4) to decimal, NVARCHAR and VARCHAR to string, BIT to bool, DATETIME2(3) to DateTime, nullable INT to int?, nullable NVARCHAR to string?.",
    "No tool, source or context beyond this message was used."
  ]
}
```