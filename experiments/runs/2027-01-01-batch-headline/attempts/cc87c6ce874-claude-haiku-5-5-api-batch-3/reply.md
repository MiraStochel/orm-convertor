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
    private const string Sql = """
        SELECT ol.LineNumber AS LineNumber,
               CASE WHEN ol.Quantity > 10 THEN 'bulk'
                    WHEN ol.Quantity > 5 THEN 'several'
                    ELSE 'single' END AS Volume
        FROM {{schema}}.ShopOrderLines AS ol
        """;

    public static List<dynamic> FindResult(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not disclosed to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each Java entity becomes one C# entity class in namespace Shop with properties named after the columns (Java field names equal column names).",
    "Java Integer @Id fields and primitive int/boolean fields map to int/bool; Integer fields without nullable=false map to int?; String fields with nullable=false map to string initialized to string.Empty; String fields without nullable=false map to string?; LocalDateTime maps to DateTime; BigDecimal maps to decimal. Nullability is taken from the Java annotations, since the tables already exist and their exact nullability is not given.",
    "The nested IdClass helper classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated: Dapper needs no composite-key type, and the query returns no entity of that type.",
    "No [Key] or other Dapper attributes are used; the entity classes are plain POCOs and Dapper maps them by property name with default settings.",
    "The only query, FindResult.jpql, is translated to T-SQL reading {{schema}}.ShopOrderLines with the alias ol; the JPQL entity name ShopOrderLine is replaced by that table.",
    "The nested JPQL CASE is translated to a single searched CASE with WHEN Quantity > 10 THEN 'bulk', WHEN Quantity > 5 THEN 'several', ELSE 'single', which preserves the evaluation order of the nested form.",
    "The JPQL query has no parameters, so FindResult takes only the IDbConnection, as the caller specification requires.",
    "Rows are returned as dynamic via connection.Query<dynamic>(...).ToList(), so the column names LineNumber and Volume are those of the SQL aliases.",
    "The schema placeholder {{schema}} is written unquoted in the SQL text, assuming it is replaced with a valid plain identifier.",
    "No ORDER BY is added, since the row order is not compared.",
    "The Volume column is assumed to be returned as a string (varchar from the string literals), and LineNumber as int.",
    "The query uses Dapper's default buffered execution and does not set a command timeout, relying on the caller's 120-second setting."
  ]
}
```