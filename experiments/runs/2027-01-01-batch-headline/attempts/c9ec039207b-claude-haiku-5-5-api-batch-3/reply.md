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
    public static List<ShopOrderLine> FindResult(IDbConnection connection, List<int> ids)
    {
        const string sql = """
            SELECT CompanyId, OrderId, LineNumber, ProductId, Description, Quantity, UnitPrice
            FROM {{schema}}.ShopOrderLines
            WHERE ProductId IN @ids
            """;

        return connection.Query<ShopOrderLine>(sql, new { ids }).ToList();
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
    "The JPQL query 'select ol from ShopOrderLine ol where ol.ProductId in :ids' is translated to a T-SQL SELECT over {{schema}}.ShopOrderLines with all seven mapped columns, filtered by ProductId IN @ids; Dapper expands the list parameter.",
    "The query method is named FindResult, as in the source; its class is named FindResultQuery because a C# member cannot carry the name of its enclosing type.",
    "The parameter ids is typed List<int>, the list of integers the caller is said to pass.",
    "Entity property types follow the Java field types: Integer primary and foreign key columns become int, int becomes int, BigDecimal becomes decimal, LocalDateTime becomes DateTime, boolean becomes bool, and String becomes string.",
    "Columns declared nullable=false become non-nullable C# properties; the nullable Notes columns become string?, and the nullable ParentDepartmentId column becomes int?.",
    "Primary key columns are non-null in SQL Server, so they are mapped to non-nullable int even where the Java field is Integer (including the identity CustomerId).",
    "The SQL Server column types are assumed to be compatible with these CLR types (for example datetime2 for PlacedAt, decimal for UnitPrice, int for Quantity, bit for the boolean flags).",
    "Composite keys (@IdClass) have no Dapper equivalent and are not enforced; the nested key classes are kept as plain public classes with Equals and GetHashCode, without ORM meaning.",
    "Table mapping is expressed only in the SQL text, because Dapper has no table annotations; the {{schema}} placeholder is written in front of each table name in the SQL text.",
    "Dapper maps result columns to properties by case-insensitive name, as its default settings do, so no column aliases are needed.",
    "The entity files carry no using directives, since System, System.Collections.Generic and System.Linq are supplied by the caller and nothing else is needed.",
    "For an empty ids list, Dapper's list expansion yields no rows, which matches the behaviour of the source query with an empty IN list.",
    "The query class and entity classes are all in the namespace Shop, as the input's package is Shop."
  ]
}
```