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

FILE: FindResultQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = "SELECT [ProductId], COUNT_BIG(*) AS [Lines] FROM [{{schema}}].[ShopOrderLines] GROUP BY [ProductId] ORDER BY COUNT_BIG(*) DESC, [ProductId] ASC";

    public static List<dynamic> FindResult(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes are plain classes without Dapper or data-annotation attributes, since Dapper maps by column name and needs no mapping attributes; the table name and schema appear only in the SQL text, written as [{{schema}}].[ShopOrderLines].",
    "Non-nullable reference-type properties are initialized to string.Empty to avoid nullable warnings; nullable columns map to string? and int? (ParentDepartmentId, Notes).",
    "Column types: INT to int, NVARCHAR/VARCHAR to string, DECIMAL(18,4) to decimal, BIT to bool, DATETIME2(3) to DateTime.",
    "The source query has no parameters, so the query method takes only IDbConnection connection, as the caller specified.",
    "The JPQL count(ol) produces a Long in Hibernate; COUNT_BIG(*) is used so that Lines is a BIGINT, matching that type. The ORDER BY repeats COUNT_BIG(*) DESC, ProductId ASC, which is the JPQL ordering.",
    "The query class is named FindResultQuery because C# forbids a member with the same name as its enclosing type, so the method FindResult cannot sit in a class named FindResult.",
    "The projection rows are returned as List<dynamic> via connection.Query<dynamic>(...).ToList(), and the column names ProductId and Lines match the aliases of the source query.",
    "The query file uses a file-scoped namespace Shop, as the entity classes do, and declares its own using directives for Dapper and System.Data only; System, System.Collections.Generic and System.Linq come from the implicit usings.",
    "The Java IdClass types (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated, because the composite keys are represented only by the plain properties of each entity class and the entities are not used for keyed lookups.",
    "The database is accessed only through the given open connection; no transaction, timeout or session setting is added, as the caller supplies them."
  ]
}
```