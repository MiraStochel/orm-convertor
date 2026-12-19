FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    public int CustomerId { get; set; }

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
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    public int DepartmentId { get; set; }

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
    private const string Sql = """
        SELECT d.[DepartmentId], d.[ParentDepartmentId], d.[Name]
        FROM [{{schema}}].[ShopDepartments] AS d
        WHERE d.[DepartmentId] < ALL (
            SELECT c.[ParentDepartmentId]
            FROM [{{schema}}].[ShopDepartments] AS c
            WHERE c.[DepartmentId] > d.[DepartmentId])
        """;

    public static List<ShopDepartment> FindQuantifiedComparisonOverAll(IDbConnection connection)
    {
        return connection.Query<ShopDepartment>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not verified by me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Dapper maps result columns to properties by name, case-insensitively; the SQL returns the columns under the names of the entity properties (DepartmentId, ParentDepartmentId, Name).",
    "Entity properties keep the names of the Java fields, which equal the column names; Java Integer keys and non-null columns map to int, nullable columns to int? or string?, LocalDateTime to DateTime, BigDecimal to decimal, boolean to bool.",
    "Each entity carries a [Table] attribute with the placeholder schema; Dapper ignores it, it only documents the mapping.",
    "The Java IdClass helper classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated as separate classes; composite keys need no mapping for Dapper, which reads rows by column name.",
    "The JPQL 'd.DepartmentId < all (subquery)' is translated to T-SQL 'd.DepartmentId < ALL (subquery)' with the same correlation. ALL follows SQL semantics: a subquery that is empty yields true, and a NULL ParentDepartmentId in the subquery makes the comparison unknown, so the row is excluded. I assume EclipseLink produces the same semantics for this query.",
    "The query class is named FindQuantifiedComparisonOverAllQuery so that it does not share its name with the method FindQuantifiedComparisonOverAll; the method keeps the query name.",
    "The query has no parameters, so the method takes only the IDbConnection, as the calling contract requires.",
    "The SQL is a raw string literal (C# 11 or later), which is valid under C# 14; the {{schema}} placeholder is written literally in the SQL text and replaced before compilation.",
    "The SQL is written with bracketed identifiers and no GO batch separators, as Dapper executes a single statement.",
    "Column nullability follows the DDL: ParentDepartmentId and Notes are nullable, the other columns are not."
  ]
}
```