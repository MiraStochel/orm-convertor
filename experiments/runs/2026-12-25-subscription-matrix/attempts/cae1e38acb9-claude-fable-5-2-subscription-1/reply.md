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
using System.Linq;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql =
        "SELECT p.[ProductId] AS [ProductId], " +
        "ROUND(p.[UnitPrice], 0) AS [RoundedPrice], " +
        "SQRT(p.[UnitPrice]) AS [PriceRoot] " +
        "FROM [{{schema}}].[ShopProducts] AS p " +
        "WHERE ROUND(p.[UnitPrice], 0) > 50";

    public static List<dynamic> FindResult(IDbConnection connection)
    {
        IEnumerable<dynamic> rows = connection.Query(Sql);
        return rows.ToList();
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
    "The interface automatically attached an account context containing the user's e-mail address; it was ignored and is not used anywhere in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "EclipseLink 5.0.0 on SQL Server renders JPQL round(p.UnitPrice, 0) as ROUND(UnitPrice, 0) and sqrt(p.UnitPrice) as SQRT(UnitPrice), so the same T-SQL functions are used and the WHERE clause selects the same rows.",
    "RoundedPrice is returned as the native result of ROUND on DECIMAL(18,4), a .NET decimal with scale 4 such as 51.0000. I am not certain whether EclipseLink hands this value back as BigDecimal or converts it to Double; I assumed the caller compares numeric values by value, not by CLR/Java type or scale.",
    "PriceRoot is returned as the native result of SQRT, a T-SQL float read as a .NET double, which matches the Double that EclipseLink returns for SQRT.",
    "The static class holding the query is named FindResultQuery, because C# does not allow a method to carry the name of its enclosing type; the method keeps the query name FindResult and the file is FindResult.cs.",
    "The nested JPA IdClass types (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated as separate classes, because Dapper has no composite-key mapping concept; the key columns remain plain properties of the entity classes.",
    "Java Integer fields that map NOT NULL columns are translated to non-nullable int; only ParentDepartmentId (nullable column) is int?. Nullable NVARCHAR columns are string?, and NOT NULL string columns are non-nullable string initialised to string.Empty.",
    "PlacedAt (DATETIME2(3), LocalDateTime) is mapped to System.DateTime.",
    "No command timeout is set in the query method; the 120-second timeout is assumed to be supplied by the caller's environment (for example the connection string), as the task says the translation does not configure the environment.",
    "The explicit using directives for System.Collections.Generic and System.Linq duplicate the caller's implicit usings; this is harmless and keeps the file self-contained.",
    "The schema placeholder {{schema}} is written inside square brackets in the SQL text and is assumed to be replaced with a plain schema name that needs no further escaping."
  ]
}
```