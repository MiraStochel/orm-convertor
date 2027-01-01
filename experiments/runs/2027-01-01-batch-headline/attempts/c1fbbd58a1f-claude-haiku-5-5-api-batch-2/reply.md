FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int? CustomerId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrder
{
    public int? CompanyId { get; set; }

    public int? OrderId { get; set; }

    public int? CustomerId { get; set; }

    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLine
{
    public int? CompanyId { get; set; }

    public int? OrderId { get; set; }

    public int? LineNumber { get; set; }

    public int? ProductId { get; set; }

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
    public int? CompanyId { get; set; }

    public int? OrderId { get; set; }

    public int? LineNumber { get; set; }

    public int? AllocationId { get; set; }

    public int AllocatedQuantity { get; set; }

    public string? Notes { get; set; }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProduct
{
    public int? ProductId { get; set; }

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
    public int? DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    public string Name { get; set; } = string.Empty;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProductLink
{
    public int? LinkId { get; set; }

    public int? FromProductId { get; set; }

    public int? ToProductId { get; set; }
}
```

FILE: FindResult.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = "SELECT ProductId, CAST(COUNT(*) AS bigint) AS Lines FROM {{schema}}.ShopOrderLines GROUP BY ProductId ORDER BY COUNT(*) DESC, ProductId ASC";
        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every Java Integer property maps to a C# int? property, including those with nullable = false, so that the entity matches the Java boxed type; Java primitive int maps to int, boolean to bool, BigDecimal to decimal, LocalDateTime to DateTime, and String with nullable = false to a non-null string initialised to string.Empty, while String without nullable = false maps to string?.",
    "Column types in SQL Server are assumed to correspond to these .NET types (int, bit, decimal, datetime2, nvarchar); the input gives no DDL, so no column type was checked.",
    "The JPA annotations (@Id, @IdClass, @GeneratedValue, nested CustomerOrderId/OrderLineId/OrderLineAllocationId classes) have no Dapper equivalent and were not translated. Dapper does not know the composite keys; Dapper only maps columns to properties by name, and the entity classes carry no key attributes.",
    "The @GeneratedValue(IDENTITY) of ShopCustomer has no effect in Dapper; no insert is translated, since the input has no insert.",
    "The schema placeholder {{schema}} is written unquoted as a schema prefix in the SQL text, because the task's placeholder is replaced before compilation and its replacement is assumed to be a plain identifier.",
    "The JPQL count(ol) is translated to COUNT(*). Hibernate returns count as Long, so the SQL casts it to bigint to give the same column type; the ordering is the same: Lines descending, then ProductId ascending.",
    "The FindResult method returns List<dynamic> from Dapper's non-generic Query, so each row carries the columns ProductId and Lines in that order, as the SQL selects them.",
    "The query file's class is named FindResultQuery, because the method is named FindResult and a class and method cannot share the same name in the same scope while keeping the method name the task asks for.",
    "The entity classes are not used by the FindResult query, which returns dynamic rows; they are translated because every input file must be translated.",
    "The name of every file ends in .cs, as the role CSharpEntity and CSharpQuery require, and every file uses a file-scoped namespace Shop.",
    "The query file lists only the using directives for Dapper and System.Data; System, System.Collections.Generic and System.Linq are left to the implicit usings supplied by the caller."
  ]
}
```