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

FILE: FindGroupingOverAGroupedResult.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindGroupingOverAGroupedResultQuery
{
    private const string Sql = """
        SELECT lc.Lines AS Lines, COUNT(*) AS Orders
        FROM (
            SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
            FROM [{{schema}}].[ShopOrderLines] ol
            GROUP BY ol.CompanyId, ol.OrderId
        ) lc
        WHERE lc.CompanyId > 1
        GROUP BY lc.Lines
        """;

    public static List<dynamic> FindGroupingOverAGroupedResult(IDbConnection connection)
    {
        return new List<dynamic>(connection.Query(Sql));
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic), exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Dapper maps rows to entity properties by column name, so the entity classes carry no table or column attributes; the table binding lives only in the SQL text, which uses [{{schema}}].[ShopOrderLines].",
    "The JPQL selects from the entity ShopOrderLine, which maps to the table ShopOrderLines in the schema {{schema}}; the translation reads that table directly.",
    "The JPQL derived table (subquery in the from clause) is translated to a T-SQL derived table with the alias lc.",
    "count(ol) is translated to COUNT(*). Both count every line row in the group, because the entity key columns are NOT NULL and no row is excluded.",
    "The outer WHERE lc.CompanyId > 1 is applied before the outer GROUP BY lc.Lines, as in the JPQL.",
    "The result columns are named Lines and Orders, as the caller requires. Both are typed int in SQL Server (COUNT returns int). Hibernate may return Long for count, so the caller's value comparison may need to account for the type difference.",
    "The query method takes no parameters, so the anonymous parameter object is omitted and connection.Query(Sql) is called without arguments.",
    "The query method returns List<dynamic> built from the Dapper result, which is the projection shape the spec requires.",
    "Entity property types follow the column types: INT as int (int? for the nullable ParentDepartmentId), NVARCHAR and VARCHAR as string (string? for nullable Notes), DECIMAL(18,4) as decimal, BIT as bool, DATETIME2(3) as DateTime.",
    "Non-nullable string properties are initialized to string.Empty to avoid nullable warnings. Nullable string properties use string?.",
    "The query class is named FindGroupingOverAGroupedResultQuery; the spec does not fix the class name, and the method name matches the query name.",
    "The raw string literal in the query file requires C# 11 or later, which is satisfied by C# 14.",
    "The using directives in the query file are only System.Data and Dapper; System, System.Collections.Generic and System.Linq come from the caller's implicit usings.",
    "The ShopOrderLine entity is not used by the query method's return type, since the query is a projection; the entity file is still translated as required."
  ]
}
```