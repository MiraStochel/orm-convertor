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

FILE: FindNestedInUnderADisjunctionAsTheRightSideOfIn.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindNestedInUnderADisjunctionAsTheRightSideOfInQuery
{
    public static List<ShopOrderLine> FindNestedInUnderADisjunctionAsTheRightSideOfIn(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId],
                   ol.[Description], ol.[Quantity], ol.[UnitPrice]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            WHERE ol.[Quantity] > 1
              AND ol.[ProductId] IN (
                  SELECT l2.[ToProductId]
                  FROM [{{schema}}].[ShopProductLinks] AS l2
                  WHERE l2.[FromProductId] = 3
                     OR l2.[FromProductId] IN (
                         SELECT l1.[ToProductId]
                         FROM [{{schema}}].[ShopProductLinks] AS l1
                         WHERE l1.[FromProductId] = 3))
            """;

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each entity class is written to its own file, named after the class, in namespace Shop; the NHibernate virtual modifiers are dropped because the classes are plain.",
    "Non-nullable string properties are initialised to string.Empty so that nullable reference types produce no warnings; nullable columns (Notes) are typed string?, and ParentDepartmentId is int?.",
    "The entity properties are typed after the database columns: int, DateTime (DATETIME2), bool (BIT), decimal (DECIMAL(18,4)), string (NVARCHAR and VARCHAR; the NHibernate AnsiString type maps to string).",
    "Dapper maps columns to properties by case-insensitive name, so the aliases in the SELECT list are the column names themselves.",
    "The HQL query is translated to T-SQL with the same semantics: the outer ShopOrderLines rows where Quantity > 1 and ProductId is in the ToProductId set of the nested ShopProductLinks subquery; the constant 3 is kept as a literal, because the caller passes no parameter.",
    "The schema placeholder {{schema}} is written in the SQL text of the query as the schema of every table, as the rules require.",
    "The query class is named FindNestedInUnderADisjunctionAsTheRightSideOfInQuery because a C# member cannot have the same name as its enclosing class.",
    "The query runs with the connection as given; no transaction, command timeout or isolation level is set, and the result is materialised with ToList().",
    "No joins to ShopOrders, ShopCustomers or ShopProducts are needed, since the HQL selects only ShopOrderLine rows and filters by the link table."
  ]
}
```