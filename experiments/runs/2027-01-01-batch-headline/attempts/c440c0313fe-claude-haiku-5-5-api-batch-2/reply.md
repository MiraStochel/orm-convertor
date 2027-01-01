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
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    public static List<ShopDepartment> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT d.DepartmentId, d.ParentDepartmentId, d.Name
            FROM {{schema}}.ShopDepartments AS d
            WHERE d.DepartmentId < ALL (
                SELECT c.ParentDepartmentId
                FROM {{schema}}.ShopDepartments AS c
                WHERE c.DepartmentId > d.DepartmentId)
            """;

        return connection.Query<ShopDepartment>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Java Integer primary-key columns are mapped to C# int; the nullable non-key column ParentDepartmentId is mapped to int?, and the nullable Notes and Notes-like columns to string?; non-null String columns are string initialised to string.Empty.",
    "Java int and boolean map to C# int and bool; BigDecimal maps to decimal; LocalDateTime maps to DateTime (assumed to be read from datetime2).",
    "Dapper maps columns to properties case-insensitively with default settings, so the entity properties match the column names exactly and no mapping attributes are needed.",
    "Entity classes are plain: the table annotations are not translated into attributes, because Dapper does not use them; the table name and schema appear only in the SQL text, written as {{schema}}.ShopDepartments.",
    "The nested IdClass types (ShopOrder.CustomerOrderId, ShopOrderLine.OrderLineId, ShopOrderLineAllocation.OrderLineAllocationId) are translated as public nested classes with properties and Equals/GetHashCode overrides, preserving the names; Dapper does not use them.",
    "The JPQL query is translated to T-SQL with the same structure: d.DepartmentId < ALL over the correlated subquery of ParentDepartmentId values. ALL over an empty subquery yields true and NULL values in the subquery make the comparison unknown, as in the SQL standard; T-SQL and EclipseLink are assumed to agree on this.",
    "The query is a SELECT of the three columns DepartmentId, ParentDepartmentId and Name of ShopDepartments, aliasing the table as d, so the rows are read into ShopDepartment by name.",
    "The FindResult query takes no parameters, so the method is called without a parameter object, and the rows are buffered into a List<ShopDepartment> by Query<T>(...).ToList().",
    "The query class is named FindResultQuery, to avoid a clash with the method name FindResult inside the file; the file is named FindResult.cs as the role requires.",
    "The entity files are named after the Java classes with the .cs extension, and each file contains only its entity class, with the nested key class where the Java source has one.",
    "The SQL text is written as a C# raw string literal, which is a compile-time constant and contains no interpolation, so the {{schema}} placeholder reaches the SQL unchanged until the real schema replaces it."
  ]
}
```