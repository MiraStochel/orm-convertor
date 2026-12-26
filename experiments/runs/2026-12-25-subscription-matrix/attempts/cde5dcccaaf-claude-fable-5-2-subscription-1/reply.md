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
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = @"
SELECT ol.[CompanyId],
       ol.[OrderId],
       ol.[LineNumber],
       ol.[ProductId],
       ol.[Description],
       ol.[Quantity],
       ol.[UnitPrice]
FROM [{{schema}}].[ShopOrderLines] AS ol
WHERE ol.[ProductId] IN (SELECT CAST(j.[value] AS INT) FROM OPENJSON(@ids) AS j)";

    public static List<ShopOrderLine> FindResult(IDbConnection connection, IEnumerable<int> ids)
    {
        // The list is sent as one JSON array parameter, so the query does not depend
        // on the limit of 2100 parameters of SQL Server and works with an empty list.
        string idsJson = "[" + string.Join(
            ",",
            (ids ?? Enumerable.Empty<int>()).Select(id => id.ToString(CultureInfo.InvariantCulture))) + "]";

        return connection.Query<ShopOrderLine>(Sql, new { ids = idsJson }).ToList();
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
    "The interface attached a system reminder with the email address of the user's account; it was ignored and is not repeated here.",
    "The interface supplied environment information (working directory, platform, shell, operating system version, current date, model name); only the model name was used, to fill the model field of this report."
  ],
  "assumptions": [
    "The nested Hibernate @IdClass classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated: they exist only for the composite-key mapping of Hibernate, and Dapper has no use for them.",
    "Java Integer and int fields map to C# int because their columns are NOT NULL; ShopDepartment.ParentDepartmentId maps to int? because its column is nullable. BigDecimal maps to decimal, LocalDateTime to DateTime, boolean to bool, and nullable NVARCHAR columns to string?.",
    "Non-nullable string properties are initialised with string.Empty to compile without warnings under nullable reference types.",
    "The class holding the query is named FindResultQuery, because a C# class cannot contain a method with its own name; the method is named FindResult and the file FindResult.cs.",
    "The parameter ids is declared as IEnumerable<int>, so that a List<int> or an int[] can be passed.",
    "The list is not expanded by Dapper into one parameter per element. It is sent as one JSON array string in the parameter @ids and read with OPENJSON (available at compatibility level 160), so the query also works for lists above the limit of 2100 parameters of SQL Server.",
    "An empty list returns no rows, as the Hibernate query does; a null list is treated as an empty list.",
    "Duplicate values in ids do not change the result, because IN is a semi-join.",
    "The query sets no command timeout and begins no transaction; both are left to the caller.",
    "The System, System.Collections.Generic and System.Linq using directives are written out in FindResult.cs although the caller supplies them implicitly; this causes at most a hidden diagnostic."
  ]
}
```