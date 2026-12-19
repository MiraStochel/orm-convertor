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

FILE: FindCorrelatedExistsOverThreeColumns.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCorrelatedExistsOverThreeColumnsQuery
{
    public static List<ShopOrderLine> FindCorrelatedExistsOverThreeColumns(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice
            FROM {{schema}}.ShopOrderLines AS ol
            WHERE EXISTS (
                SELECT a.AllocationId
                FROM {{schema}}.ShopOrderLineAllocations AS a
                WHERE a.CompanyId = ol.CompanyId
                  AND a.OrderId = ol.OrderId
                  AND a.LineNumber = ol.LineNumber)
            """;

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, an Anthropic model (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are plain C# classes without attributes, because Dapper core does not use mapping attributes and Dapper.Contrib is not referenced; the table names are therefore carried only in the SQL text of the query file.",
    "Primary-key columns and columns declared nullable=false are mapped to non-nullable C# types (int, bool, decimal, DateTime, string with empty default); columns without nullable=false (ShopCustomer.Notes, ShopOrderLineAllocation.Notes, ShopDepartment.ParentDepartmentId) are mapped to nullable types (string?, int?).",
    "The Java composite-key classes (ShopOrder.CustomerOrderId, ShopOrderLine.OrderLineId, ShopOrderLineAllocation.OrderLineAllocationId) are translated as nested public classes with equality members; Dapper does not use them, since it has no identity map and no IdClass concept.",
    "The JPQL entity names ShopOrderLine and ShopOrderLineAllocation are mapped to the tables ShopOrderLines and ShopOrderLineAllocations named in their @Table annotations, in schema {{schema}}.",
    "The JPQL query is translated to T-SQL as a SELECT over the columns of ShopOrderLines, with the EXISTS subquery correlated on CompanyId, OrderId and LineNumber; the subquery projects AllocationId as in the source. The result contains whole ShopOrderLine rows, one per line that has at least one allocation, and no duplicates arise because EXISTS is a semi-join.",
    "Column names in the SQL match the entity property names exactly, so Dapper's default name mapping (case-insensitive) fills every property without a custom type map.",
    "The query class is named FindCorrelatedExistsOverThreeColumnsQuery, because a C# member cannot carry the name of its enclosing class; the public static method keeps the required name FindCorrelatedExistsOverThreeColumns.",
    "The query takes only the connection parameter, as the calling convention for this query requires; the SQL uses no parameters, so no anonymous parameter object is passed to Dapper.",
    "The {{schema}} placeholder is written as literal text inside a C# raw string literal without interpolation, so it is replaced before compilation as required."
  ]
}
```