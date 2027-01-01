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
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        const string sql = @"
SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId], ol.[Description], ol.[Quantity], ol.[UnitPrice]
FROM [{{schema}}].[ShopOrderLines] AS ol
WHERE ol.[Quantity] > 1
  AND ol.[ProductId] IN (
        SELECT l2.[ToProductId]
        FROM [{{schema}}].[ShopProductLinks] AS l2
        WHERE l2.[FromProductId] = 3
           OR l2.[FromProductId] IN (
                SELECT l1.[ToProductId]
                FROM [{{schema}}].[ShopProductLinks] AS l1
                WHERE l1.[FromProductId] = 3
           )
  )";

        return connection.Query<ShopOrderLine>(sql, new { }, commandTimeout: 120).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated by the model itself)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "One entity file per entity class; every class of Shop.cs is kept with its name, its properties and their types.",
    "The 'virtual' modifiers of the NHibernate entities are dropped, because Dapper needs no proxies; the properties keep getters and setters.",
    "Non-nullable reference-type properties are initialised to string.Empty to avoid nullable warnings; nullable ones keep the '?' marker, matching NOT NULL / NULL in the tables.",
    "Column types map as: INT to int, int?, NVARCHAR/VARCHAR to string, DECIMAL(18,4) to decimal, BIT to bool, DATETIME2(3) to DateTime (the NHibernate DateTime type).",
    "ShopOrder.cs keeps 'using System;' for DateTime; the other entity files rely on the implicit System using supplied by the caller.",
    "FindResult.hql is translated to T-SQL with the same semantics: the outer filter Quantity > 1, ProductId IN the set of ToProductId of links whose FromProductId = 3 or is in the set of ToProductId of links whose FromProductId = 3. The literals 1 and 3 are kept as written in the HQL.",
    "The HQL selects from ShopOrderLine, so the FindResult method returns List<ShopOrderLine>; the ShopOrder entity is not used by this query.",
    "The SQL selects the seven columns in the order given by the caller (CompanyId, OrderId, LineNumber, ProductId, Description, Quantity, UnitPrice) and aliases nothing; Dapper maps them onto the properties by name, case-insensitively.",
    "The ToProductId and FromProductId columns are NOT NULL, so the IN subqueries have no NULL-related differences from the HQL semantics.",
    "No ORDER BY is added, because the caller does not compare the order of the rows.",
    "The command timeout of 120 seconds is passed explicitly as commandTimeout: 120, matching the environment described by the caller.",
    "The query method takes only the connection, because the FindResult query has no parameters; the empty anonymous object is passed so the call keeps the form connection.Query<TRow>(sql, new { ... }).",
    "The {{schema}} placeholder is written in every table reference (in the SQL text) and is not otherwise interpreted by the translation.",
    "The files were written without being compiled or run; correctness rests on the reading of the input and of the Dapper 2.1.79 API (Query<T>(sql, param, commandTimeout: ...) returning IEnumerable<T>)."
  ]
}
```