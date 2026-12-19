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

FILE: FindDateArithmetic.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindDateArithmeticQuery
{
    public static List<dynamic> FindDateArithmetic(IDbConnection connection)
    {
        const string sql = """
            SELECT o.[CompanyId] AS [CompanyId],
                   o.[OrderId] AS [OrderId],
                   DATEADD(day, 30, o.[PlacedAt]) AS [DueAt],
                   DATEDIFF(hour, CAST('2025-01-01T00:00:00' AS DATETIME2(3)), o.[PlacedAt]) AS [HoursFromNewYear]
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE DATEDIFF(day, o.[PlacedAt], CAST('2025-03-01T00:00:00' AS DATETIME2(3))) > 0
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are plain POCOs with get/set properties named after the Java fields; no Dapper or table mapping attributes are used, since Dapper maps by column name and the table is named in the SQL text, which carries the {{schema}} placeholder.",
    "Java types are mapped as: Integer and int to int (int? for the nullable ParentDepartmentId), String to string (string? for nullable Notes), LocalDateTime to DateTime, boolean to bool, BigDecimal to decimal. Non-nullable strings are initialised to string.Empty.",
    "The JPA @IdClass nested classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated, because Dapper needs no composite-key class; the composite keys are only documented by the table definitions.",
    "The JPQL query FindDateArithmetic is translated to T-SQL against [{{schema}}].[ShopOrders] with alias o; the JPQL entity name ShopOrder maps to that table.",
    "Hibernate's timestampadd(day, n, x) is translated to DATEADD(day, n, x), and timestampdiff(unit, a, b) is translated to DATEDIFF(unit, a, b), which gives b minus a in units of unit with SQL Server boundary counting.",
    "The JDBC escape literal {ts 'yyyy-mm-dd hh:mm:ss'} is translated to CAST('yyyy-mm-ddThh:mm:ss' AS DATETIME2(3)), using the ISO 8601 form with T to avoid language-dependent string conversion.",
    "The C# class holding the query is named FindDateArithmeticQuery because a member cannot have the same name as its enclosing class; the public static method is FindDateArithmetic, as the call specification requires.",
    "The method returns List<dynamic> via connection.Query<dynamic>(sql).ToList(); the columns are CompanyId, OrderId, DueAt and HoursFromNewYear as aliased in the SQL.",
    "No using directive for System.Linq or System.Collections.Generic is written, because those namespaces are implicit usings of the project as the caller supplies them.",
    "The SQL is held in a local raw string literal, so its text is passed to Dapper unchanged; the {{schema}} placeholder is left in the SQL text for the later replacement."
  ]
}
```