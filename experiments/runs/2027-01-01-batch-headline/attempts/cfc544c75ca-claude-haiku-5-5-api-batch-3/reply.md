FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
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
    [Key, Column(Order = 0)]
    public int CompanyId { get; set; }

    [Key, Column(Order = 1)]
    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }

    public class CustomerOrderId
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public override bool Equals(object? obj) =>
            obj is CustomerOrderId other
            && CompanyId == other.CompanyId
            && OrderId == other.OrderId;

        public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId);
    }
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
    [Key, Column(Order = 0)]
    public int CompanyId { get; set; }

    [Key, Column(Order = 1)]
    public int OrderId { get; set; }

    [Key, Column(Order = 2)]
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

        public override bool Equals(object? obj) =>
            obj is OrderLineId other
            && CompanyId == other.CompanyId
            && OrderId == other.OrderId
            && LineNumber == other.LineNumber;

        public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId, LineNumber);
    }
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
    [Key, Column(Order = 0)]
    public int CompanyId { get; set; }

    [Key, Column(Order = 1)]
    public int OrderId { get; set; }

    [Key, Column(Order = 2)]
    public int LineNumber { get; set; }

    [Key, Column(Order = 3)]
    public int AllocationId { get; set; }

    public int AllocatedQuantity { get; set; }

    public string? Notes { get; set; }

    public class OrderLineAllocationId
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public int LineNumber { get; set; }

        public int AllocationId { get; set; }

        public override bool Equals(object? obj) =>
            obj is OrderLineAllocationId other
            && CompanyId == other.CompanyId
            && OrderId == other.OrderId
            && LineNumber == other.LineNumber
            && AllocationId == other.AllocationId;

        public override int GetHashCode() =>
            HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
    }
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
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT o.[CompanyId] AS [CompanyId],
                   o.[OrderId] AS [OrderId],
                   DATEADD(day, 30, o.[PlacedAt]) AS [DueAt],
                   DATEDIFF(hour, CAST('2025-01-01T00:00:00' AS DATETIME2(3)), o.[PlacedAt]) AS [HoursFromNewYear]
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
  "model": "Claude, by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The JPQL timestampadd(day, 30, PlacedAt) is translated as DATEADD(day, 30, PlacedAt); DueAt therefore has the type DATETIME2(3) of PlacedAt.",
    "The JPQL timestampdiff(unit, from, to) is translated as DATEDIFF(unit, from, to) with the same argument order, so it yields to minus from and uses SQL Server's boundary-crossing count.",
    "The {ts '...'} literals are written as CAST('...T...' AS DATETIME2(3)) with ISO 8601 text, so the result does not depend on DATEFORMAT or language.",
    "The projection is read with connection.Query(sql).ToList(), which returns List<dynamic>; the rows keep the column names CompanyId, OrderId, DueAt and HoursFromNewYear.",
    "The query class is named FindResultQuery because a C# class cannot share its name with a member method FindResult; the method name is kept as required.",
    "The query has no parameters, so the method takes only the connection.",
    "Java types map as: Integer and int to int (non-nullable primary and required columns), nullable columns to int? or string?, boolean to bool, BigDecimal to decimal, LocalDateTime to DateTime, String to string.",
    "Non-nullable string properties are initialized to string.Empty to avoid nullable warnings; this does not change the mapping.",
    "The JPA @Table annotations are translated as System.ComponentModel.DataAnnotations.Schema.Table attributes with Schema set to {{schema}}; the @Id annotations as Key attributes, with Column(Order) for composite keys; the IDENTITY generation as DatabaseGenerated. Dapper does not read these attributes.",
    "The nested IdClass key types (CustomerOrderId, OrderLineId, OrderLineAllocationId) are kept as nested public classes with Equals and GetHashCode, using non-nullable int properties because their key columns are NOT NULL.",
    "Entity classes are written for every input entity, including those not used by the FindResult query.",
    "The Java field names are kept as C# property names, which match the column names, so Dapper maps them without a type map or column attribute."
  ]
}
```