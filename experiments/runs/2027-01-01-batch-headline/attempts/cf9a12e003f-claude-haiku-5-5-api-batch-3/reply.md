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
    private const string Sql = """
        SELECT d.[DepartmentId], d.[ParentDepartmentId], d.[Name]
        FROM [{{schema}}].[ShopDepartments] AS d
        WHERE d.[DepartmentId] < ALL (
            SELECT c.[ParentDepartmentId]
            FROM [{{schema}}].[ShopDepartments] AS c
            WHERE c.[DepartmentId] > d.[DepartmentId])
        """;

    public static List<ShopDepartment> FindResult(IDbConnection connection)
    {
        return connection.Query<ShopDepartment>(Sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact version not stated within this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Dapper maps result columns to properties by name, case-insensitively, with DefaultTypeMap.MatchNamesWithUnderscores false; entity property names equal the column names, so no mapping configuration is needed.",
    "Dapper has no table or key attributes in its default setup, so the table, schema and key information is carried by the SQL text ([{{schema}}].[ShopDepartments]) and not by the entity classes.",
    "Nullability follows the column definitions: ParentDepartmentId (NULL) is int?, Notes and ShopOrderLineAllocation.Notes are string?, NOT NULL string columns are string initialized to string.Empty, and NOT NULL int, bool, decimal and DateTime columns are non-nullable value types.",
    "The Java nested key classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are translated as nested public classes with their key properties and value equality, because they are part of the input files; no query uses them, since Dapper keeps no identity map and needs no composite key declaration.",
    "The JPQL query is translated to T-SQL with the same ALL quantifier: d.DepartmentId < ALL (subquery). An empty subquery makes the condition true, and a NULL in the subquery makes the comparison unknown unless another value is false, which excludes the row; this is the same SQL standard behaviour that EclipseLink passes to SQL Server.",
    "The query class is named FindResultQuery because C# does not allow a static class and its method to share the name FindResult inside the same namespace; the method keeps the name FindResult and returns List<ShopDepartment>.",
    "The query takes no parameters, so Dapper is called without a parameter object, and the result is buffered with ToList() (System.Linq is an implicit using of the caller).",
    "The SQL uses the column aliases of the source entity (DepartmentId, ParentDepartmentId, Name) in the order the caller reads them, and the order of rows is not guaranteed, as the caller does not compare it.",
    "The Java package Shop is used as the C# namespace Shop, as the task states for the entity namespace.",
    "The {{schema}} placeholder is written literally in every SQL text, as required, and is replaced by the caller before compilation."
  ]
}
```