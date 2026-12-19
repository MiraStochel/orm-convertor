FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    public int? CustomerId { get; set; }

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
    public int? CompanyId { get; set; }

    public int? OrderId { get; set; }

    public int? CustomerId { get; set; }

    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }

    public class CustomerOrderId
    {
        public int? CompanyId { get; set; }

        public int? OrderId { get; set; }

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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
public class ShopOrderLine
{
    public int? CompanyId { get; set; }

    public int? OrderId { get; set; }

    public int? LineNumber { get; set; }

    public int? ProductId { get; set; }

    public string Description { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public class OrderLineId
    {
        public int? CompanyId { get; set; }

        public int? OrderId { get; set; }

        public int? LineNumber { get; set; }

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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
public class ShopOrderLineAllocation
{
    public int? CompanyId { get; set; }

    public int? OrderId { get; set; }

    public int? LineNumber { get; set; }

    public int? AllocationId { get; set; }

    public int AllocatedQuantity { get; set; }

    public string? Notes { get; set; }

    public class OrderLineAllocationId
    {
        public int? CompanyId { get; set; }

        public int? OrderId { get; set; }

        public int? LineNumber { get; set; }

        public int? AllocationId { get; set; }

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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    public int? ProductId { get; set; }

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
    public int? DepartmentId { get; set; }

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
    public int? LinkId { get; set; }

    public int? FromProductId { get; set; }

    public int? ToProductId { get; set; }
}
```

FILE: FindSubqueryWithAJoinAsTheRightSideOfIn.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindSubqueryWithAJoinAsTheRightSideOfInQuery
{
    private const string Sql = @"
SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice
FROM {{schema}}.ShopOrderLines AS ol
WHERE ol.ProductId IN (
    SELECT ol2.ProductId
    FROM {{schema}}.ShopOrderLines AS ol2
    INNER JOIN {{schema}}.ShopOrders AS o
        ON o.CompanyId = ol2.CompanyId AND o.OrderId = ol2.OrderId
    WHERE o.CustomerId > 1
)";

    public static List<ShopOrderLine> FindSubqueryWithAJoinAsTheRightSideOfIn(IDbConnection connection)
        => connection.Query<ShopOrderLine>(Sql).AsList();
}
```

REPORT:

```json
{
  "model": "Claude, a model made by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query class is named FindSubqueryWithAJoinAsTheRightSideOfInQuery because a C# member cannot have the same name as its enclosing type; the method keeps the source name FindSubqueryWithAJoinAsTheRightSideOfIn.",
    "Java Integer maps to int? and Java primitive int/boolean map to int/bool; Java String maps to string (with an empty default) when the column is not nullable and to string? when it is nullable; BigDecimal maps to decimal; LocalDateTime maps to DateTime.",
    "Property names equal the column names, so Dapper maps columns to properties by name without column attributes.",
    "The TableAttribute from System.ComponentModel.DataAnnotations.Schema documents the table and schema placeholder only; Dapper does not read it. The SQL text carries the real table names with the {{schema}} placeholder.",
    "The composite-key helper classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are translated as nested public classes with Equals and GetHashCode; Dapper does not use them.",
    "The query has no parameters; the literal 1 in o.CustomerId > 1 is kept as written in the source.",
    "The IN subquery and inner join are translated directly to T-SQL with the same aliases; ProductId is not nullable, so the IN semantics match the source.",
    "The outer query returns each ShopOrderLines row once, because the primary key is (CompanyId, OrderId, LineNumber); no DISTINCT is added.",
    "Implicit usings (System, System.Collections.Generic, System.Linq) are not repeated in the files, as the caller supplies them.",
    "The translation was not executed against a database; the equivalence of rows is argued from the SQL, not measured."
  ]
}
```