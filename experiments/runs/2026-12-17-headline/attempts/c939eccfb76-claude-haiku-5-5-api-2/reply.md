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

FILE: FindCastInAConcatenation.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCastInAConcatenationQuery
{
    public const string Sql =
        "SELECT p.ProductId AS ProductId, " +
        "CONCAT(N'#', CAST(p.ProductId AS NVARCHAR(MAX)), N' ', p.ProductName) AS Label " +
        "FROM {{schema}}.ShopProducts AS p " +
        "WHERE CAST(p.UnitPrice AS INT) > 100";

    public static List<dynamic> FindCastInAConcatenation(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, Anthropic model (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity properties keep the Java field names. Integer primary keys map to int, nullable Integer columns (no nullable = false) map to int?, nullable String columns map to string?, non-nullable String columns map to string with an empty default, int maps to int, boolean to bool, BigDecimal to decimal, LocalDateTime to DateTime.",
    "Entity classes are plain classes without Dapper or table attributes; the table mapping lives only in the query SQL, which uses the placeholder {{schema}} for every table.",
    "The JPQL query was translated to T-SQL against the table {{schema}}.ShopProducts, since the entity ShopProduct maps that table; the JPQL names ProductId, ProductName and UnitPrice are the column names of that table.",
    "cast(... as Integer) is translated to CAST(... AS INT), which truncates a decimal value toward zero in SQL Server, as Hibernate's cast does on this database.",
    "cast(... as String) is translated to CAST(... AS NVARCHAR(MAX)); the exact string type Hibernate would emit may differ, but the produced characters are the same for an integer value.",
    "concat is translated to T-SQL CONCAT; ProductName is NOT NULL in the table, so CONCAT and the + operator give the same result here.",
    "The literal 100 is kept inline in the SQL, since the query method takes only the connection and no parameters.",
    "The projection is read with the non-generic Dapper Query, which returns dynamic rows whose columns are named ProductId and Label as the SQL aliases them; the result is returned as List<dynamic>.",
    "The query class is named FindCastInAConcatenationQuery to avoid a name clash with its method FindCastInAConcatenation inside the same class scope; the method name keeps the source query name.",
    "The Sql constant is public so that the SQL text is visible to the caller; it is not required by the calling contract.",
    "Only the query-result columns of the JPQL are translated; no other query exists in the input."
  ]
}
```