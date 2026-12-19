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
    public int CompanyId { get; set; }

    [Key]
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
    public int CompanyId { get; set; }

    [Key]
    public int OrderId { get; set; }

    [Key]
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
    public int CompanyId { get; set; }

    [Key]
    public int OrderId { get; set; }

    [Key]
    public int LineNumber { get; set; }

    [Key]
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

FILE: FindDateArithmetic.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindDateArithmeticQuery
{
    public static List<dynamic> FindDateArithmetic(IDbConnection connection)
    {
        const string sql = """
            SELECT o.[CompanyId] AS [CompanyId],
                   o.[OrderId] AS [OrderId],
                   DATEADD(day, 30, o.[PlacedAt]) AS [DueAt],
                   DATEDIFF(hour, CAST('2025-01-01T00:00:00' AS DATETIME2(3)), o.[PlacedAt]) AS [HoursFromNewYear]
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE DATEDIFF(day, o.[PlacedAt], CAST('2025-03-01T00:00:00' AS DATETIME2(3))) > 0
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, an Anthropic model (exact version not stated in this context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each Java entity became a C# class in namespace Shop with one property per column, named as the Java field; nullable columns (Notes, ParentDepartmentId) are nullable C# types; NOT NULL string columns are initialised to string.Empty to avoid nullability warnings.",
    "Java @Table schema attributes were translated to [Table(name, Schema = \"{{schema}}\")] using System.ComponentModel.DataAnnotations.Schema; key columns carry [Key] from System.ComponentModel.DataAnnotations. Dapper does not need these attributes for mapping; they only record the table and key.",
    "Java composite-key classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) and their @IdClass annotations were not translated as separate classes, because Dapper does not use id classes; the key information is kept as [Key] on the entity properties.",
    "The Java field IsCancelled, IsDiscontinued and Quantity types were mapped to bool and int; LocalDateTime to DateTime; BigDecimal to decimal; Integer to int (the columns are NOT NULL for the keys and required fields).",
    "The JPQL query FindDateArithmetic was translated to T-SQL on table [{{schema}}].[ShopOrders] (entity ShopOrder); the JPQL is in a file named FindDateArithmetic.jpql and the translation is in FindDateArithmetic.cs with class FindDateArithmeticQuery.",
    "timestampadd(day, 30, x) was translated to DATEADD(day, 30, x), and timestampdiff(unit, a, b) to DATEDIFF(unit, a, b), which is the Hibernate 7 semantics (value of b minus a). Assumed that Hibernate's SQL Server dialect renders timestampdiff as DATEDIFF, which counts datepart boundaries crossed rather than whole elapsed units; this is taken as the same behaviour as the source.",
    "The JDBC escape literals {ts '2025-01-01 00:00:00'} and {ts '2025-03-01 00:00:00'} were translated to CAST('...' AS DATETIME2(3)) so that the comparison and date arithmetic are typed as datetime2 on SQL Server.",
    "The FindDateArithmetic method takes only the IDbConnection parameter, returns List<dynamic>, and uses connection.Query<dynamic>(sql) with no parameters; the columns CompanyId, OrderId, DueAt and HoursFromNewYear are aliased explicitly to match the required names.",
    "The FindDateArithmetic query file declares only the usings it needs (Dapper and System.Data); System, System.Collections.Generic and System.Linq come from the implicit usings.",
    "The SQL text is a raw string literal (C# 11 and later, valid under C# 14); the {{schema}} placeholder appears inside it in the FROM clause, as required.",
    "No repository class, configuration, connection string or database driver was written, as the task forbids them.",
    "The input files were not run and the tables were not inspected; the database definition was taken from the message as given."
  ]
}
```