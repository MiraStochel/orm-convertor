FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    public int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    public string Name { get; set; } = string.Empty;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProductLinks", Schema = "{{schema}}")]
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
    private const string Sql =
        "SELECT p.[ProductId] AS ProductId, " +
        "ROUND(p.[UnitPrice], 0) AS RoundedPrice, " +
        "SQRT(p.[UnitPrice]) AS PriceRoot " +
        "FROM [{{schema}}].[ShopProducts] AS p " +
        "WHERE ROUND(p.[UnitPrice], 0) > 50";

    public static List<dynamic> FindResult(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model, version not stated)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each JPA entity becomes a plain C# class in file-scoped namespace Shop, named as the Java class, with one property per mapped column, named as the column. Nullable columns become nullable C# types (string?, int?); NOT NULL string columns are initialised to string.Empty.",
    "Each entity carries a System.ComponentModel.DataAnnotations.Schema TableAttribute with the table name and Schema = \"{{schema}}\". Dapper ignores this attribute under default settings, so it does not change mapping; it only records the table and schema as the form requires.",
    "Column-to-type mapping: INT to int, NVARCHAR/VARCHAR to string, DECIMAL(18,4) to decimal, BIT to bool, DATETIME2(3) to DateTime (the Java LocalDateTime).",
    "Composite keys (ShopOrder, ShopOrderLine, ShopOrderLineAllocation) are expressed as plain properties; no IdClass equivalent is needed, since Dapper does not track entities.",
    "The JPQL FindResult query has no parameters, so its method takes only the IDbConnection, as the task specifies.",
    "The query class is named FindResultQuery because a class named FindResult would clash with the method name FindResult (CS0542).",
    "The JPQL is translated to T-SQL as SELECT ProductId, ROUND(UnitPrice, 0) AS RoundedPrice, SQRT(UnitPrice) AS PriceRoot FROM the ShopProducts table in {{schema}} WHERE ROUND(UnitPrice, 0) > 50. The JPQL round(x, 0) is assumed to map to SQL Server ROUND(x, 0) (round half away from zero for positive values), and sqrt to SQRT.",
    "ROUND on DECIMAL(18,4) in SQL Server keeps the scale 4, so RoundedPrice values carry four decimal places (for example 51.0000). The numeric value is what is intended to match.",
    "SQRT takes a float in SQL Server, so PriceRoot is returned as a double. Rows with UnitPrice at or below 50.5 are excluded by the WHERE clause before the square root matters, and UnitPrice is assumed non-negative, so SQRT never receives a negative argument.",
    "The query uses Dapper's non-generic-shaped dynamic query (Query<dynamic>) and returns List<dynamic> through ToList(); the System.Linq implicit using supplies ToList.",
    "The command timeout of 120 seconds is set by the caller on the connection or the environment; the method does not set a per-command timeout.",
    "The SQL text uses bracketed identifiers and the schema placeholder {{schema}} in the FROM clause, as required by rule 4."
  ]
}
```