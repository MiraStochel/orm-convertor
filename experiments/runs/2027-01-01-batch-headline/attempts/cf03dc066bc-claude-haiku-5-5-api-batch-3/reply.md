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
using System;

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
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT c.[CustomerId] AS [CustomerId],
                   c.[Name] + N' (' + c.[Notes] + N')' AS [Label]
            FROM [{{schema}}].[ShopCustomers] AS c
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The HQL concat(...) is rendered as T-SQL '+' with N'' literals, as NHibernate's SQL Server dialect renders it. With CONCAT_NULL_YIELDS_NULL on, Label is NULL when Notes is NULL, which matches the source. T-SQL CONCAT() was not used because it would treat NULL as an empty string.",
    "The query is a raw SQL string with no parameters, so the method takes only the connection, as the call description requires.",
    "The projection is read into dynamic rows with Query<dynamic>, and the result is materialized with ToList(). Column names match the aliases CustomerId and Label, in that order.",
    "The query class is named FindResultQuery, and its public static method is FindResult. The class name was chosen because the method name must match the query name.",
    "Entity classes are plain classes, one per file. The NHibernate 'virtual' modifiers were dropped. Non-nullable string properties are initialized to string.Empty, because the matching columns are NOT NULL. Nullable columns map to nullable reference or value types.",
    "The entity files carry only the usings they need: ShopOrder.cs has 'using System;' for DateTime. Implicit usings (System.Collections.Generic, System.Linq) are not repeated.",
    "Composite keys and the NHibernate mapping are not represented in the entity classes, because Dapper does not use them for mapping. The .hbm.xml is not translated as a separate file, because the task asks only for entities and query files.",
    "The {{schema}} placeholder is used in the table name of the SQL text, as the rules require."
  ]
}
```