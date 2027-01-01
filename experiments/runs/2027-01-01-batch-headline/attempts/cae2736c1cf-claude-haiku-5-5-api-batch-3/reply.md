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

    public class CustomerOrderId
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public CustomerOrderId()
        {
        }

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

    public class OrderLineId
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public int LineNumber { get; set; }

        public OrderLineId()
        {
        }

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
namespace Shop;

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

        public OrderLineAllocationId()
        {
        }

        public override bool Equals(object? obj) =>
            obj is OrderLineAllocationId other
            && CompanyId == other.CompanyId
            && OrderId == other.OrderId
            && LineNumber == other.LineNumber
            && AllocationId == other.AllocationId;

        public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
    }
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
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT o.CompanyId AS CompanyId,
                   o.OrderId AS OrderId,
                   DATEADD(day, 30, o.PlacedAt) AS DueAt,
                   DATEDIFF(hour, CAST('2025-01-01T00:00:00' AS datetime2(7)), o.PlacedAt) AS HoursFromNewYear
            FROM {{schema}}.ShopOrders AS o
            WHERE DATEDIFF(day, o.PlacedAt, CAST('2025-03-01T00:00:00' AS datetime2(7))) > 0
            """;

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Hibernate's timestampdiff on SQL Server is rendered as DATEDIFF(unit, start, end), so the translation uses DATEDIFF, which counts unit boundaries crossed rather than complete elapsed units.",
    "Hibernate's timestampadd(day, 30, x) is rendered as DATEADD(day, 30, x).",
    "The JDBC escape literals {ts '...'} are translated to CAST('YYYY-MM-DDThh:mm:ss' AS datetime2(7)), an ISO 8601 form that does not depend on DATEFORMAT or language.",
    "The PlacedAt column is a datetime2 column (LocalDateTime maps to DateTime); DATEADD and DATEDIFF results are read as DateTime and int by Dapper.",
    "The schema placeholder {{schema}} is written unbracketed as the schema prefix of ShopOrders in the SQL text.",
    "The query projection is returned as List<dynamic> via connection.Query(sql).ToList(); the dynamic column names are CompanyId, OrderId, DueAt and HoursFromNewYear.",
    "The query class is named FindResultQuery so that its static method can be named FindResult as the source names the query.",
    "Primitive Java int and boolean map to C# int and bool; Java Integer primary keys and NOT NULL Integer columns map to int; nullable Integer columns map to int?.",
    "Columns declared nullable=false map to non-nullable C# types; String properties for NOT NULL columns are initialised to string.Empty, and other String columns map to string?.",
    "The Java BigDecimal columns map to C# decimal.",
    "The composite-key nested classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are translated as public nested classes with public properties, and Equals and GetHashCode are overridden to follow the Java equals and hashCode semantics; Dapper does not use them.",
    "Entity classes carry no mapping attributes, since Dapper maps columns to properties by name and the table names are used only in the SQL text of the query."
  ]
}
```