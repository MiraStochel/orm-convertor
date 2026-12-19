FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

// Table: [{{schema}}].[ShopCustomers]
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

// Table: [{{schema}}].[ShopOrders], primary key (CompanyId, OrderId)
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

// Table: [{{schema}}].[ShopOrderLines], primary key (CompanyId, OrderId, LineNumber)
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

// Table: [{{schema}}].[ShopOrderLineAllocations], primary key (CompanyId, OrderId, LineNumber, AllocationId)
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

// Table: [{{schema}}].[ShopProducts]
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

// Table: [{{schema}}].[ShopDepartments]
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

// Table: [{{schema}}].[ShopProductLinks]
public class ShopProductLink
{
    public int LinkId { get; set; }

    public int FromProductId { get; set; }

    public int ToProductId { get; set; }
}
```

FILE: FindCollectionParameter.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class ShopOrderLineQueries
{
    public static List<ShopOrderLine> FindCollectionParameter(IDbConnection connection, IEnumerable<int> ids)
    {
        const string sql = """
            SELECT [ol].[CompanyId], [ol].[OrderId], [ol].[LineNumber], [ol].[ProductId],
                   [ol].[Description], [ol].[Quantity], [ol].[UnitPrice]
            FROM [{{schema}}].[ShopOrderLines] AS [ol]
            WHERE [ol].[ProductId] IN @ids
            """;

        return connection.Query<ShopOrderLine>(sql, new { ids }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not certain from my side",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are plain POCOs; Dapper maps columns to properties by name (case-insensitive), and every column name equals its property name, so no mapping attributes are needed. Dapper has no table annotation without an extra package, so the table and schema are recorded as a comment with [{{schema}}] in each entity file.",
    "Java Integer maps to int, and int to int; Java boolean maps to bool; LocalDateTime maps to DateTime (DATETIME2(3) has no time zone); BigDecimal maps to decimal (DECIMAL(18,4)); String maps to string.",
    "Nullability follows the SQL schema: Notes (ShopCustomers and ShopOrderLineAllocations) is string?, ParentDepartmentId is int?, and all NOT NULL columns are non-nullable. Non-nullable strings are initialised to string.Empty to satisfy nullable reference types.",
    "The Java @IdClass composite keys have no runtime meaning in Dapper and are not translated; the composite primary keys are noted in comments only.",
    "The JPQL 'select ol from ShopOrderLine ol where ol.ProductId in :ids' is translated to a T-SQL SELECT over [{{schema}}].[ShopOrderLines] that returns the seven columns of the entity, with no ORDER BY, because the order of rows is not compared.",
    "The collection parameter is passed as an anonymous object member 'ids'; Dapper expands the IN list. The parameter type is IEnumerable<int> so that a List<int> or an array can be passed. An empty collection produces no rows, as the JPQL IN with an empty list does.",
    "The query class is named ShopOrderLineQueries because a C# class cannot have the same name as its method; the file is named FindCollectionParameter.cs, as required by the .cs extension rule.",
    "The query method does not open or close the connection; it uses the open connection it is given. Dapper's Query call buffers the rows into a list before returning.",
    "The SQL uses the raw string literal form (C# 11 and later), which is valid in C# 14. The projection in the query file uses the same column names as the entities, so Dapper maps the rows into ShopOrderLine instances."
  ]
}
```