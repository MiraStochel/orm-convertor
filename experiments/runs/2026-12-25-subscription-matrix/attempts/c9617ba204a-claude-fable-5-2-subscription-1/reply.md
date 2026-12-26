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
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        const string sql =
            "SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId], " +
            "ol.[Description], ol.[Quantity], ol.[UnitPrice] " +
            "FROM [{{schema}}].[ShopOrderLines] AS ol " +
            "WHERE ol.[ProductId] IN (" +
            "SELECT p.[ProductId] FROM [{{schema}}].[ShopProducts] AS p " +
            "WHERE p.[UnitPrice] > 100)";

        return connection.Query<ShopOrderLine>(sql).AsList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder containing the user's account email address; it was ignored and is not reproduced here.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date, model name and ID); only the model name and ID were used, to fill the 'model' field of this report, and the rest was ignored."
  ],
  "assumptions": [
    "The query method is named FindResult after the query; because a C# member cannot share the name of its enclosing type, the static class is named FindResultQuery.",
    "The JPA @IdClass nested classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) have no counterpart in Dapper and were not translated; the key columns are plain properties of the entity classes.",
    "Columns that are NOT NULL are mapped to non-nullable C# types (int, decimal, bool, DateTime, string initialised to string.Empty); nullable columns (Notes, ParentDepartmentId) are mapped to string? and int?.",
    "Java Integer/int map to C# int, BigDecimal to decimal, boolean to bool, LocalDateTime to DateTime, String to string.",
    "The JPQL literal 100 is kept as the integer literal 100 in T-SQL; compared with DECIMAL(18,4) it gives the same result as the SQL EclipseLink generates.",
    "No command timeout is set in the query method; the caller's environment is taken to supply the 120-second timeout.",
    "The result is returned with Dapper's AsList() on the default buffered query, so no System.Linq call is needed.",
    "No ORDER BY is added, since the source query has none and the row order is not compared."
  ]
}
```