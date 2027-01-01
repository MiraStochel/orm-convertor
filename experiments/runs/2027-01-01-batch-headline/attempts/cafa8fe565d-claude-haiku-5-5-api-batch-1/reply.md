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
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = @"
SELECT p.[ProductId] AS [ProductId],
       CONCAT(N'#', CAST(p.[ProductId] AS NVARCHAR(255)), N' ', p.[ProductName]) AS [Label]
FROM [{{schema}}].[ShopProducts] AS p
WHERE CAST(p.[UnitPrice] AS INT) > 100";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are plain C# classes with the Java field names as properties; Java Integer/int/boolean/BigDecimal/LocalDateTime/String map to int/int/bool/decimal/DateTime/string. Nullable columns (ShopCustomers.Notes, ShopOrderLineAllocations.Notes, ShopDepartments.ParentDepartmentId) map to nullable C# types; NOT NULL string columns are initialised to string.Empty to avoid nullable warnings.",
    "The nested IdClass key classes of ShopOrder, ShopOrderLine and ShopOrderLineAllocation are kept as nested public classes with their key properties and value-based Equals/GetHashCode; Dapper does not use them.",
    "No table attributes are written: Dapper does not read them, and the only place the schema appears is the SQL text, which names [{{schema}}].[ShopProducts].",
    "FindResult.jpql maps to a query whose method is FindResult; because a member cannot share the name of its enclosing type, the enclosing static class is named FindResultQuery.",
    "The JPQL cast(p.UnitPrice as Integer) is rendered as CAST(... AS INT), which in SQL Server truncates toward zero, as Hibernate's SQL does; the filter is therefore CAST(UnitPrice AS INT) > 100 and not UnitPrice > 100.",
    "The JPQL cast(p.ProductId as String) is rendered as CAST(... AS NVARCHAR(255)); concat is rendered as T-SQL CONCAT with an N'#' and N' ' literal. ProductName is NOT NULL, so NULL handling does not differ.",
    "The FindResult method takes only the connection, has no parameters, and returns List<dynamic> built by Query<dynamic>(sql).ToList(); the column aliases ProductId and Label match the required field names.",
    "The input has no Dapper-specific or Hibernate-specific behaviour beyond these points, and the translation creates, alters and drops no table."
  ]
}
```