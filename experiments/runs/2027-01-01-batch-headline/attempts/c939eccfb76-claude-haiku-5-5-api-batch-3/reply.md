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

    public System.DateTime PlacedAt { get; set; }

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

FILE: FindResult.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = @"SELECT p.ProductId AS ProductId, CONCAT('#', CAST(p.ProductId AS NVARCHAR(MAX)), ' ', p.ProductName) AS Label FROM {{schema}}.ShopProducts AS p WHERE CAST(p.UnitPrice AS INT) > 100";

    public static List<dynamic> FindResult(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact model version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Java Integer and int key and non-nullable columns are mapped to C# int; the nullable column ParentDepartmentId is mapped to int?; nullable String columns (Notes) are mapped to string?; non-nullable String columns are mapped to string with an empty-string initializer.",
    "BigDecimal is mapped to decimal, LocalDateTime to System.DateTime, boolean to bool; System.DateTime is written fully qualified so the entity files need no using directives.",
    "Entity classes carry no mapping attributes, since Dapper maps by property name and the task asks for plain classes; composite keys from @IdClass are therefore not represented and need no translation for Dapper.",
    "The JPQL cast(... as Integer) is translated to CAST(... AS INT) in T-SQL; its truncation of the decimal UnitPrice toward zero matches SQL Server's decimal-to-int conversion.",
    "The JPQL cast(... as String) is translated to CAST(... AS NVARCHAR(MAX)), and concat(...) to T-SQL CONCAT; all concatenated values are non-null, so NULL handling does not differ.",
    "The JPQL projection keeps its aliases ProductId and Label, so the dynamic rows carry these column names in the order ProductId, Label.",
    "The FindResult query takes no parameters, so its method receives only the connection and calls Query without a parameter object; the result is materialized with ToList into List<dynamic>.",
    "The class holding the FindResult method is named FindResultQuery, since the input names only the query, and the file is named FindResult.cs.",
    "The table reference uses the placeholder {{schema}} unbracketed as {{schema}}.ShopProducts, as the task requires the placeholder as the schema of every table in SQL text.",
    "No transaction, no explicit isolation and no command timeout are set in the code, as the caller supplies the environment."
  ]
}
```