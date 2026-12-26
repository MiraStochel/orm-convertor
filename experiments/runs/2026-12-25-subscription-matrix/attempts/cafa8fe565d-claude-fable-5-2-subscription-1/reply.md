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
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = @"
SELECT p.[ProductId] AS [ProductId],
       ('#' + CAST(p.[ProductId] AS varchar(max)) + ' ' + p.[ProductName]) AS [Label]
FROM [{{schema}}].[ShopProducts] AS p
WHERE CAST(p.[UnitPrice] AS int) > 100";

        return connection.Query(sql).ToList();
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
    "The interface attached a system reminder with the user's e-mail address (userEmail); it was ignored and not used in the translation.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "The query method is named FindResult after the query. Its static class is named FindResultQuery, because C# does not allow a member to carry the name of its enclosing type.",
    "Hibernate's SQL Server dialect renders cast(x as String) as CAST(x AS varchar(max)) and concat(...) with the + operator; the SQL does the same. ProductId and ProductName are NOT NULL, so the + operator and CONCAT() give the same Label.",
    "Hibernate renders cast(p.UnitPrice as Integer) as CAST(UnitPrice AS int), which truncates toward zero in SQL Server (100.9999 becomes 100 and is not returned). The same cast is kept, so a price outside the int range raises the same overflow error as in the source.",
    "The nested @IdClass classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are JPA composite-key holders with no counterpart in Dapper and were not translated; the key columns are ordinary properties of the entity classes.",
    "Java Integer fields that map NOT NULL columns (the primary keys included) became non-nullable int. Only ShopDepartment.ParentDepartmentId (int?) and the Notes columns (string?) are nullable.",
    "LocalDateTime on DATETIME2(3) became System.DateTime, and BigDecimal on DECIMAL(18,4) became decimal.",
    "Non-nullable string properties are initialised with string.Empty so that the build has no nullable warnings.",
    "The dynamic rows carry ProductId as int and Label as string, under the column aliases ProductId and Label.",
    "No command timeout is set and no transaction is opened, because the caller supplies the environment.",
    "The using directives for System.Collections.Generic and System.Linq are written out although they are implicit usings; a duplicate of a global using does not cause a compile error or warning."
  ]
}
```