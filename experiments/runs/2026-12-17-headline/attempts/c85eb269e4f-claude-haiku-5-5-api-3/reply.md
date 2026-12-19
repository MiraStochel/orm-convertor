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

FILE: FindSubqueryInAJoinCondition.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindSubqueryInAJoinConditionQueries
{
    public static List<dynamic> FindSubqueryInAJoinCondition(IDbConnection connection)
    {
        const string sql = """
            SELECT p.ProductName AS ProductName, ol.Description AS Description
            FROM [{{schema}}].[ShopProducts] AS p
            LEFT JOIN [{{schema}}].[ShopOrderLines] AS ol
                ON ol.ProductId = p.ProductId
               AND p.ProductId IN (SELECT l.ProductId FROM [{{schema}}].[ShopOrderLines] AS l WHERE l.Quantity > 5)
            """;

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not disclosed to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are plain public classes with get/set properties and no mapping attributes, because Dapper maps columns to properties by name (case-insensitively) and needs no table annotation; the table names and {{schema}} therefore appear only in the SQL text, as [{{schema}}].[Table].",
    "No Dapper.Contrib or other package is used; the only package is Dapper.",
    "Java types are mapped as Integer to int, int to int, nullable Integer to int?, String to string, nullable String to string?, LocalDateTime to DateTime, BigDecimal to decimal and boolean to bool. Non-nullable string properties are initialised to string.Empty to avoid nullable warnings.",
    "The composite-key @IdClass helper classes (ShopOrder.CustomerOrderId, ShopOrderLine.OrderLineId, ShopOrderLineAllocation.OrderLineAllocationId) are not translated; Dapper needs no key type, and the keys are the primary keys of the tables in the SQL schema.",
    "Entity properties are named after the Java field names, which equal the column names in the input.",
    "The JPQL query is translated to T-SQL with the same semantics: the entity names ShopProduct and ShopOrderLine map to the tables ShopProducts and ShopOrderLines, and the uncorrelated IN subquery stays in the ON clause of the LEFT JOIN, so products outside the subquery set yield one row with Description NULL.",
    "The query method takes only the IDbConnection parameter and returns List<dynamic> via the non-generic Dapper Query, whose rows carry the column names ProductName and Description from the SQL aliases. The row order is not defined and is not compared.",
    "The query method is in a class named FindSubqueryInAJoinConditionQueries, because a class cannot share the name of its own method in C#.",
    "The SQL is a C# raw string literal, which is valid in C# 14; the {{schema}} placeholder inside it is plain text, not an interpolation.",
    "The caller opens the connection and manages its transaction; the query file does not open or close it.",
    "No file contains a repository, configuration or connection string, as the task requires."
  ]
}
```