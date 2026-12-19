FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

// Table: {{schema}}.ShopCustomers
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

// Table: {{schema}}.ShopOrders (composite key: CompanyId, OrderId)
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

// Table: {{schema}}.ShopOrderLines (composite key: CompanyId, OrderId, LineNumber)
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

// Table: {{schema}}.ShopOrderLineAllocations (composite key: CompanyId, OrderId, LineNumber, AllocationId)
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

// Table: {{schema}}.ShopProducts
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

// Table: {{schema}}.ShopDepartments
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

// Table: {{schema}}.ShopProductLinks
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
        const string sql = """
            SELECT d.DepartmentId, d.ParentDepartmentId, d.Name
            FROM {{schema}}.ShopDepartments AS d
            WHERE d.DepartmentId < ALL (
                SELECT c.ParentDepartmentId
                FROM {{schema}}.ShopDepartments AS c
                WHERE c.DepartmentId > d.DepartmentId)
            """;

        return new List<ShopDepartment>(connection.Query<ShopDepartment>(sql));
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query class is named FindQuantifiedComparisonOverAllQuery because C# forbids a member having the same name as its enclosing type; the public static method is FindQuantifiedComparisonOverAll as required.",
    "The JPQL quantified comparison 'x < ALL (subquery)' is taken to have standard SQL semantics, which SQL Server's '< ALL' also has: an empty subquery makes the condition true, and a NULL ParentDepartmentId in the subquery makes the condition unknown, so the row is excluded. EclipseLink's translation is assumed to behave the same way.",
    "The JPQL SELECT of the entity is translated to an explicit column list (DepartmentId, ParentDepartmentId, Name) rather than SELECT *, matching the entity's mapped columns.",
    "Dapper maps columns to properties by case-insensitive name using its default mapping, so no column attributes are needed.",
    "The @IdClass helper classes (ShopOrder.CustomerOrderId, ShopOrderLine.OrderLineId, ShopOrderLineAllocation.OrderLineAllocationId) are not translated as separate types. Dapper has no identity map or composite-key mapping, so the entity classes keep the key properties and the helpers are not needed.",
    "Java annotations (@Entity, @Table, @Column, @Id, @GeneratedValue) have no Dapper equivalent. The table is given as {{schema}}.<TableName> in comments and in the SQL text, and the IDENTITY generation of ShopCustomer is not represented because no insert is translated.",
    "Java Integer and int types map to C# int; a nullable Java Integer (ShopDepartment.ParentDepartmentId) maps to int?; boolean maps to bool; BigDecimal maps to decimal; LocalDateTime maps to DateTime; String maps to string, with string? for nullable columns (Notes) and string initialized to string.Empty for NOT NULL columns.",
    "Java key-column Integer fields are mapped to non-nullable int because the database keys are assumed NOT NULL.",
    "The SQL text uses a C# raw string literal (C# 11 or later, valid under C# 14) and is passed to Dapper's Query<T> extension on IDbConnection with no parameters, since the source query has none.",
    "The result is copied into a List<ShopDepartment>, so the method returns a concrete list as the signature requires.",
    "The entity files need no using directives because DateTime, decimal, string and bool are available from the implicit System using."
  ]
}
```