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

FILE: FindResult.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQueries
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT p.[ProductId] AS [ProductId],
                   ROUND(p.[UnitPrice], 0) AS [RoundedPrice],
                   SQRT(p.[UnitPrice]) AS [PriceRoot]
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE ROUND(p.[UnitPrice], 0) > 50
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact model version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The placeholder {{schema}} is written literally in the SQL text and in no other place, since the input's table schema is replaced before compilation.",
    "The JPQL query FindResult is translated to T-SQL on ShopProducts: ROUND(UnitPrice, 0) and SQRT(UnitPrice) are rendered as SQL Server ROUND and SQRT, and the WHERE clause repeats ROUND(UnitPrice, 0) > 50 as written in the source.",
    "The EclipseLink JPQL functions round and sqrt are assumed to render on SQL Server as ROUND(x, 0) and SQRT(x), with the same semantics as the T-SQL functions.",
    "SQRT receives a DECIMAL(18,4) value, which SQL Server converts implicitly to FLOAT; the projected PriceRoot is therefore a float, and RoundedPrice is a decimal.",
    "The method is named FindResult, which is the query name; the enclosing class is named FindResultQueries because C# forbids a member with the same name as its enclosing class.",
    "The query method returns List<dynamic> built with Query<dynamic>(sql).ToList(), with no parameters, since FindResult takes only the connection.",
    "The command timeout is not set in the code; the caller's 120-second command timeout is assumed to be in effect through the connection.",
    "Entity properties keep the Java field names, which match the column names. Java Integer fields that map to NOT NULL columns become int; the nullable column ParentDepartmentId becomes int?, and the nullable Notes columns become string?.",
    "Java String fields that map to NOT NULL columns become non-nullable string properties initialized to string.Empty, to avoid nullable warnings without changing the mapped values.",
    "Java LocalDateTime maps to DateTime for DATETIME2(3), and Java BigDecimal maps to decimal for DECIMAL(18,4); Java boolean maps to bool for BIT.",
    "The composite keys declared with IdClass in the input are not represented in the C# entities, because Dapper needs no key declaration and the queries do not rely on one.",
    "Entity classes declare no relationships or navigation properties, because the input declares none and the foreign-key columns are mapped as plain columns.",
    "No entity file needs a using directive, because every type used is a keyword or an implicitly available System type."
  ]
}
```