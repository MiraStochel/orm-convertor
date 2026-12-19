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

    public class CustomerOrderId
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }
    }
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

    public class OrderLineId
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public int LineNumber { get; set; }
    }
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

    public class OrderLineAllocationId
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public int LineNumber { get; set; }

        public int AllocationId { get; set; }
    }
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

FILE: FindDateArithmetic.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindDateArithmeticQueries
{
    private const string Sql = @"
SELECT o.CompanyId AS CompanyId,
       o.OrderId AS OrderId,
       DATEADD(day, 30, o.PlacedAt) AS DueAt,
       DATEDIFF(hour, CAST('2025-01-01 00:00:00' AS DATETIME2(3)), o.PlacedAt) AS HoursFromNewYear
FROM [{{schema}}].[ShopOrders] o
WHERE DATEDIFF(day, o.PlacedAt, CAST('2025-03-01 00:00:00' AS DATETIME2(3))) > 0
";

    public static List<dynamic> FindDateArithmetic(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The {{schema}} placeholder is written literally in the Table attributes and in the SQL text, as rule 4 requires; Dapper itself does not read the attributes, so column mapping relies on matching property names.",
    "Each entity has a [Table] attribute carrying the table name and schema; no column attributes are added because every property name equals its column name.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings; nullable columns (Customer.Notes, OrderLineAllocation.Notes, DepartmentParentDepartmentId) are typed string? and int?.",
    "Java LocalDateTime maps to DateTime, BigDecimal to decimal, boolean to bool, Integer to int (non-nullable where the column is NOT NULL).",
    "The nested IdClass helpers (CustomerOrderId, OrderLineId, OrderLineAllocationId) are kept as nested plain classes with properties; their equals/hashCode are not carried over because Dapper does not use them.",
    "The JPQL timestampadd(day, 30, x) is translated to DATEADD(day, 30, x), and timestampdiff(unit, a, b) to DATEDIFF(unit, a, b), which is how Hibernate's SQL Server dialect renders these functions; the argument order and sign convention are kept.",
    "The JDBC escape {ts '...'} literals are translated to CAST('...' AS DATETIME2(3)) so that the comparison uses the same datetime2 type as PlacedAt.",
    "The class holding the query method is named FindDateArithmeticQueries because a class and a method cannot share the name FindDateArithmetic in C#.",
    "The query method returns List<dynamic> built from the non-generic Dapper Query(sql), so the column names CompanyId, OrderId, DueAt and HoursFromNewYear come from the SQL aliases.",
    "The query method has no parameters because the JPQL has no named parameters; the timestamp literals are embedded in the SQL text.",
    "The ShopOrders table is referenced with alias o and the schema {{schema}}; no other table is referenced by this query.",
    "The implicit usings System, System.Collections.Generic and System.Linq are supplied by the caller and are therefore not written in the query file."
  ]
}
```