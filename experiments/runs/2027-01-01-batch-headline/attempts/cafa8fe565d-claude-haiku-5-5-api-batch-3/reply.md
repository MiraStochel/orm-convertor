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

FILE: FindResult.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = @"
SELECT p.[ProductId] AS [ProductId],
       CONCAT(N'#', CAST(p.[ProductId] AS NVARCHAR(30)), N' ', p.[ProductName]) AS [Label]
FROM [{{schema}}].[ShopProducts] AS p
WHERE CAST(p.[UnitPrice] AS INT) > 100";

        return connection.Query<dynamic>(sql, new { }).ToList();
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
    "Only the query in FindResult.jpql is translated into a query file; the Java entity classes are translated into CSharpEntity files, and the composite-key @IdClass types are not translated because Dapper needs no key class.",
    "The entity classes carry a System.ComponentModel.DataAnnotations.Schema.TableAttribute with Schema = \"{{schema}}\" as documentation of the mapping; Dapper does not read it.",
    "Java Integer and int map to C# int; String maps to string, nullable Java String (Notes) maps to string?; BigDecimal maps to decimal; LocalDateTime maps to DateTime; boolean maps to bool; the nullable ParentDepartmentId maps to int?.",
    "Non-nullable reference properties are initialised to string.Empty to avoid nullable-reference warnings.",
    "The Hibernate cast of UnitPrice to Integer is rendered as CAST(... AS INT) in T-SQL, which truncates the fractional part toward zero, so a price of 100.5000 is not greater than 100; this matches the source semantics as assumed.",
    "The Hibernate concat with the cast of ProductId to String is rendered with CONCAT(N'#', CAST(ProductId AS NVARCHAR(30)), N' ', ProductName); the integer is rendered without padding and the result is not truncated since it is at most about 116 characters.",
    "The query has no parameters, so the method takes only the connection and passes an empty anonymous object to Dapper.",
    "The result is returned as List<dynamic> with the columns ProductId and Label, as the task specifies for projections.",
    "The class name FindResultQuery is chosen for the static class holding the method FindResult, since the file name and class name must not clash with the method name.",
    "The schema placeholder {{schema}} is written in the SQL text and in the Table attributes exactly as given, without any other change."
  ]
}
```