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

FILE: FindQuantifiedComparisonOverAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindQuantifiedComparisonOverAllQuery
{
    public static List<ShopDepartment> FindQuantifiedComparisonOverAll(IDbConnection connection)
    {
        const string sql = @"
SELECT d.[DepartmentId], d.[ParentDepartmentId], d.[Name]
FROM [{{schema}}].[ShopDepartments] AS d
WHERE d.[DepartmentId] < ALL (
    SELECT c.[ParentDepartmentId]
    FROM [{{schema}}].[ShopDepartments] AS c
    WHERE c.[DepartmentId] > d.[DepartmentId]
)";

        return connection.Query<ShopDepartment>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The JPQL query FindQuantifiedComparisonOverAll is translated to T-SQL with the quantified predicate d.DepartmentId < ALL (subquery), which SQL Server supports. Its row semantics are taken as SQL Server defines them: ALL over an empty subquery is true, and a NULL ParentDepartmentId in the subquery makes that comparison unknown, so such a department is excluded.",
    "The query class is named FindQuantifiedComparisonOverAllQuery because C# does not allow a member with the same name as its enclosing class; the public static method keeps the name FindQuantifiedComparisonOverAll and takes only IDbConnection connection, since the query has no parameters.",
    "The query returns whole entities, so it returns List<ShopDepartment>. Its columns DepartmentId, ParentDepartmentId and Name are mapped to the properties of the same names by Dapper's default case-insensitive matching.",
    "Entity classes are generated for all seven mapped tables (ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks), since the input has one entity file per table. They contain only the scalar columns, because the Java classes declare no relationships.",
    "The JPA @IdClass nested classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are dropped: Dapper needs no key classes for composite keys, and they hold no data.",
    "Type mapping: Java Integer to int, Java int/boolean to int/bool, nullable Integer to int?, nullable String to string?, non-nullable String to string initialised with string.Empty, LocalDateTime to DateTime (DATETIME2(3)), BigDecimal to decimal (DECIMAL(18,4)).",
    "Nullability follows the table definitions: ShopDepartments.ParentDepartmentId and ShopOrderLineAllocations.Notes and ShopCustomers.Notes are nullable; all other columns are non-nullable.",
    "The placeholder {{schema}} is written literally in every table name, including the SQL text, as the task requires.",
    "The SQL is written in a C# verbatim string, and its column and table names are bracketed as in the T-SQL DDL."
  ]
}
```