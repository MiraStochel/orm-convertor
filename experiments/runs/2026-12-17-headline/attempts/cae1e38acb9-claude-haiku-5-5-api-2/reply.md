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

FILE: FindRoundingAndSquareRoot.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class ShopProductQueries
{
    public static List<dynamic> FindRoundingAndSquareRoot(IDbConnection connection)
    {
        const string sql = @"
SELECT p.[ProductId] AS [ProductId],
       ROUND(p.[UnitPrice], 0) AS [RoundedPrice],
       SQRT(p.[UnitPrice]) AS [PriceRoot]
FROM [{{schema}}].[ShopProducts] AS p
WHERE ROUND(p.[UnitPrice], 0) > 50";

        return connection.Query<dynamic>(sql).ToList();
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
    "Dapper maps columns to properties by case-insensitive name match, so the entity properties carry the column names and need no Dapper attributes.",
    "The [Table] attribute from System.ComponentModel.DataAnnotations.Schema records the mapping with the schema placeholder {{schema}}; Dapper ignores it, and it is part of the framework, not an extra package.",
    "The Java @IdClass composite keys have no Dapper counterpart and are not translated; the entity classes carry the key columns as plain properties.",
    "Java Integer maps to int where the column is NOT NULL and to int? where it is NULL (ParentDepartmentId); String maps to string, and to string? where the column is NULL (Notes). Non-null string properties are initialised to string.Empty to avoid nullable warnings.",
    "Java boolean maps to bool, BigDecimal to decimal, and LocalDateTime to DateTime (DATETIME2(3) reads as DateTime).",
    "The IDENTITY setting of ShopCustomers.CustomerId has no effect on the translation because no insert is translated.",
    "The JPQL function round(x, 0) is translated to the T-SQL ROUND(x, 0), which EclipseLink passes through to SQL Server; rounding follows SQL Server ROUND semantics (half away from zero).",
    "The JPQL function sqrt(x) is translated to SQRT; SQL Server converts the decimal(18,4) argument implicitly to float, so PriceRoot is a float.",
    "The JPQL alias p is kept as the T-SQL alias p; the where clause repeats the ROUND expression exactly as in the JPQL.",
    "The query has no parameters, so the method takes only the IDbConnection and returns List<dynamic> built with Query<dynamic>(...).ToList(); the rows are not ordered because the order is not compared.",
    "The query class is named ShopProductQueries so that its name differs from the method name FindRoundingAndSquareRoot.",
    "The {{schema}} placeholder is written in every table reference, in the Table attributes and in the SQL text, and is otherwise left untouched."
  ]
}
```