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

FILE: FindResult.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.[LineNumber] AS [LineNumber],
                   CASE WHEN ol.[Quantity] > 10 THEN 'bulk'
                        ELSE CASE WHEN ol.[Quantity] > 5 THEN 'several' ELSE 'single' END
                   END AS [Volume]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact model version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes map every column of each table, as the Java entities do not declare all columns of the composite-key tables; the composite keys are plain properties, since Dapper needs no key declaration.",
    "Java Integer maps to int, and a nullable column maps to int? or string?; Java int and boolean map to int and bool, BigDecimal to decimal, LocalDateTime to DateTime.",
    "Non-nullable string properties are initialised to string.Empty so that the files compile without nullable warnings; nullable columns (Notes, ParentDepartmentId) are nullable types.",
    "The JPQL query is translated to T-SQL against [{{schema}}].[ShopOrderLines] with the alias ol; the JPQL entity name ShopOrderLine is the table ShopOrderLines, as the Java @Table mapping states.",
    "The JPQL nested case expression is translated to nested T-SQL CASE expressions with the same branch order (Quantity > 10 gives 'bulk', else Quantity > 5 gives 'several', else 'single').",
    "The string literals are written as plain varchar literals, as Hibernate would send them to SQL Server for a JPQL string literal.",
    "The FindResult method takes only the connection and has no parameters, so no anonymous parameter object is passed to Dapper.",
    "The query class is named FindResultQuery, because the method is named FindResult and a class of the same name would clash with it.",
    "Query<dynamic> returns dynamic rows whose column names are LineNumber and Volume, and the method returns them as List<dynamic> via ToList from System.Linq, which is an implicit using.",
    "The rows are not ordered, since the task states that the order of the rows is not compared; no ORDER BY is added.",
    "The {{schema}} placeholder is written as the schema in the SQL text and left unchanged for later replacement."
  ]
}
```