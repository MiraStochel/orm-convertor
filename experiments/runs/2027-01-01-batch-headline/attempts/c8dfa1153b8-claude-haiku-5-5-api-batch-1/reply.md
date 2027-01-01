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

FILE: FindResultQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<ShopOrderLine> FindResult(IDbConnection connection, List<int> ids)
    {
        const string sql = """
            SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice
            FROM {{schema}}.ShopOrderLines AS ol
            WHERE ol.ProductId IN @ids
            """;

        return connection.Query<ShopOrderLine>(sql, new { ids }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model; exact version not stated)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each entity class is written to its own file named after the class; the entity files carry no Dapper or NHibernate attributes, because Dapper maps columns to properties by name (case-insensitive, no underscore matching).",
    "Table and schema information from Shop.hbm.xml is carried only by the SQL text: the table is {{schema}}.ShopOrderLines. No repository, configuration or mapping file is produced.",
    "Entity properties keep the names and types of the input; the 'virtual' modifiers were dropped because the classes are plain. Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; nullable columns (Notes, ParentDepartmentId) keep nullable types.",
    "The HQL 'from ShopOrderLine ol where ol.ProductId in (:ids)' is translated to a SELECT of the seven mapped columns of ShopOrderLines with WHERE ProductId IN @ids; the columns are selected under their own names so that Dapper maps them onto ShopOrderLine.",
    "Dapper's list expansion is relied on for 'IN @ids' with a List<int>. An empty list yields no rows through Dapper's expansion; the source HQL behaviour for an empty list was not verified.",
    "The query class is named FindResultQuery, and its method is named FindResult, taking (IDbConnection connection, List<int> ids) and returning List<ShopOrderLine>.",
    "The query is not DISTINCT, matching the HQL, which returns one row per ShopOrderLine row.",
    "Usings: only 'using Dapper;' and 'using System.Data;' are written in the query file; System, System.Collections.Generic and System.Linq come from the implicit usings, and the entity files need none beyond them for DateTime.",
    "The SQL is T-SQL written for SQL Server 2022 with the environment described in the task; no session setting, collation or time-zone conversion was needed for the selected columns."
  ]
}
```