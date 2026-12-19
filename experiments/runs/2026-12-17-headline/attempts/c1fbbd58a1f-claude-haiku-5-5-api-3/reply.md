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

        public override bool Equals(object? obj)
        {
            return obj is CustomerOrderId other
                && CompanyId == other.CompanyId
                && OrderId == other.OrderId;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(CompanyId, OrderId);
        }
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

        public override bool Equals(object? obj)
        {
            return obj is OrderLineId other
                && CompanyId == other.CompanyId
                && OrderId == other.OrderId
                && LineNumber == other.LineNumber;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(CompanyId, OrderId, LineNumber);
        }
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

        public override bool Equals(object? obj)
        {
            return obj is OrderLineAllocationId other
                && CompanyId == other.CompanyId
                && OrderId == other.OrderId
                && LineNumber == other.LineNumber
                && AllocationId == other.AllocationId;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
        }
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

FILE: FindOrderingByAnAggregate.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrderingByAnAggregateQueries
{
    private const string Sql = """
        SELECT ol.ProductId AS ProductId, COUNT(*) AS Lines
        FROM {{schema}}.ShopOrderLines AS ol
        GROUP BY ol.ProductId
        ORDER BY COUNT(*) DESC, ol.ProductId ASC
        """;

    public static List<dynamic> FindOrderingByAnAggregate(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model; exact version not reported by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes carry no table or mapping attributes, because Dapper needs none; the {{schema}} placeholder therefore appears only in the SQL text of the query file.",
    "Java Integer and boolean/int/BigDecimal/LocalDateTime types map to int/int?, bool/int, decimal, DateTime; nullable=false or primary-key columns are non-nullable, other nullable columns are nullable (int? for ParentDepartmentId, string? for Notes).",
    "Non-nullable string properties are initialised to string.Empty to satisfy nullable reference types; the database guarantees they are never null.",
    "The nested IdClass key classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are translated as public nested classes with the same fields, a parameterless constructor, and Equals/GetHashCode overrides; Dapper does not use them.",
    "Java field names are kept as C# property names (PascalCase), so the entity properties match the column names one to one.",
    "The query class is named FindOrderingByAnAggregateQueries because a C# member cannot share the name of its enclosing class; the public method keeps the name FindOrderingByAnAggregate and takes only IDbConnection connection.",
    "The JPQL count(ol) is translated to COUNT(*); the primary-key columns of ShopOrderLines are non-null, so both count the same rows.",
    "The JPQL ordering 'count(ol) desc, ol.ProductId asc' is translated to ORDER BY COUNT(*) DESC, ol.ProductId ASC, which keeps the row order comparable.",
    "The projection is read with the non-generic Dapper Query call returning dynamic rows, as the method signature is List<dynamic>.",
    "The SQL is T-SQL for SQL Server 2022 and uses the raw string literal syntax of C# 11 or later, which the target C# 14 supports.",
    "Only the entity classes that are mapped by the input appear as files; no repository, configuration or connection code is produced."
  ]
}
```