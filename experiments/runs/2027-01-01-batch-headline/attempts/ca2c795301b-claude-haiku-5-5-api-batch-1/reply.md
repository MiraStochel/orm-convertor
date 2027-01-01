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
using System;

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

FILE: FindResult.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = """
        SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice
        FROM [{{schema}}].[ShopOrderLines] AS ol
        WHERE ol.Quantity > 1
          AND ol.ProductId IN (
              SELECT l2.ToProductId
              FROM [{{schema}}].[ShopProductLinks] AS l2
              WHERE l2.FromProductId = 3
                 OR l2.FromProductId IN (
                     SELECT l1.ToProductId
                     FROM [{{schema}}].[ShopProductLinks] AS l1
                     WHERE l1.FromProductId = 3))
        """;

    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql, new { }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact model version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each input entity class becomes one entity file (ShopCustomer.cs, ShopOrder.cs, ShopOrderLine.cs, ShopOrderLineAllocation.cs, ShopProduct.cs, ShopDepartment.cs, ShopProductLink.cs) in namespace Shop, with the same property names and types: Int32 to int, Boolean to bool, DateTime to DateTime, Decimal to decimal, String and AnsiString to string, nullable columns to nullable types.",
    "The NHibernate artifacts (virtual modifiers) are dropped. Non-nullable string properties get the initializer string.Empty so that the files compile without nullable warnings under nullable reference types.",
    "The mapping file Shop.hbm.xml has no Dapper counterpart and is not translated to a file. Its table names, schema and column names are carried into the SQL text, and Dapper maps result columns to entity properties by name, case-insensitively, since the column names equal the property names.",
    "No [Table] attributes are written, because Dapper core does not read them and the only place the schema is needed is the SQL text. The schema placeholder is written as [{{schema}}] in the SQL text, with the brackets around it.",
    "The HQL query has no explicit projection, so the SQL selects the seven columns of ShopOrderLines in the order given by the FindResult field list, and the rows are read into ShopOrderLine.",
    "The HQL subqueries translate one-to-one: the inner IN subquery on ShopProductLinks with FromProductId = 3 is nested inside the OR with FromProductId = 3 and the outer IN on ToProductId. Both ToProductId and ProductId are NOT NULL columns, so no NULL-handling differences arise between the HQL and the SQL.",
    "The query method is named FindResult, but its class is named FindResultQuery, because a C# type cannot have a member with the same name as itself.",
    "The method passes an empty anonymous object (new { }) to Dapper, since the source query has no parameters.",
    "The ordering of the result is not specified, since the source HQL has no order by and the caller does not compare order.",
    "The NHibernate identity and assigned generators are not translated, because the code performs no inserts or updates and only reads rows."
  ]
}
```