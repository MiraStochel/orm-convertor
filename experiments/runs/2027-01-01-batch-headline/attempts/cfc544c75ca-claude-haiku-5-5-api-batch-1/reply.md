FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    public int CustomerId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    [Key]
    [Column(Order = 0)]
    public int CompanyId { get; set; }

    [Key]
    [Column(Order = 1)]
    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
public class ShopOrderLine
{
    [Key]
    [Column(Order = 0)]
    public int CompanyId { get; set; }

    [Key]
    [Column(Order = 1)]
    public int OrderId { get; set; }

    [Key]
    [Column(Order = 2)]
    public int LineNumber { get; set; }

    public int ProductId { get; set; }

    public string Description { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
public class ShopOrderLineAllocation
{
    [Key]
    [Column(Order = 0)]
    public int CompanyId { get; set; }

    [Key]
    [Column(Order = 1)]
    public int OrderId { get; set; }

    [Key]
    [Column(Order = 2)]
    public int LineNumber { get; set; }

    [Key]
    [Column(Order = 3)]
    public int AllocationId { get; set; }

    public int AllocatedQuantity { get; set; }

    public string? Notes { get; set; }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string Sku { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    public string Name { get; set; } = string.Empty;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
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
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT o.[CompanyId] AS CompanyId,
                   o.[OrderId] AS OrderId,
                   DATEADD(day, 30, o.[PlacedAt]) AS DueAt,
                   DATEDIFF(hour, CAST('2025-01-01T00:00:00' AS DATETIME2(3)), o.[PlacedAt]) AS HoursFromNewYear
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE DATEDIFF(day, o.[PlacedAt], CAST('2025-03-01T00:00:00' AS DATETIME2(3))) > 0
            """;
        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Hibernate 7.4.5 on SQL Server renders timestampadd(unit, n, x) as DATEADD(unit, n, x) and timestampdiff(unit, a, b) as DATEDIFF(unit, a, b); the translation therefore keeps DATEDIFF boundary-count semantics, as the source query would.",
    "The JDBC timestamp literals {ts '2025-01-01 00:00:00'} and {ts '2025-03-01 00:00:00'} denote the same instants as CAST('...T...' AS DATETIME2(3)); the ISO 8601 form is independent of DATEFORMAT and language.",
    "The JPQL entity ShopOrder maps to table [{{schema}}].[ShopOrders], and the aliases o.CompanyId, o.OrderId map to its columns of the same names.",
    "FindResult is a projection, so it returns List<dynamic> via the non-generic Dapper Query(sql) overload; the dynamic rows carry the aliases CompanyId, OrderId, DueAt, HoursFromNewYear.",
    "The query class is named FindResultQuery, because the method FindResult must not share the name of its enclosing class; the method takes only IDbConnection connection, since the source query has no parameters.",
    "Entity class names and property names follow the Java class names and field names; the Java-only nested CustomerOrderId, OrderLineId and OrderLineAllocationId classes (used by @IdClass) are not translated, because Dapper maps rows by column name and needs no id class.",
    "Java Integer and int map to C# int, or int? for nullable columns; BigDecimal maps to decimal; boolean maps to bool; LocalDateTime maps to DateTime; String maps to string, and string? where the column is nullable.",
    "Non-nullable reference-type properties are initialised to string.Empty so that the files compile without nullable warnings.",
    "The Table, Key and Column attributes (System.ComponentModel.DataAnnotations) only document the mapping; Dapper does not read them, and the default DefaultTypeMap matching by name is used unchanged.",
    "Column values are read as written by the database: DATETIME2(3) as DateTime, DECIMAL(18,4) as decimal, BIT as bool, INT as int.",
    "The Java field PlacedAt and the DueAt and HoursFromNewYear results are compared as returned by the driver; no time-zone conversion is applied, since the process and server run in UTC and DATETIME2 carries no time zone."
  ]
}
```