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

FILE: FindCollectionParameter.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCollectionParameterQuery
{
    public static List<ShopOrderLine> FindCollectionParameter(IDbConnection connection, List<int> ids)
    {
        const string sql = @"
SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Description], [Quantity], [UnitPrice]
FROM [{{schema}}].[ShopOrderLines]
WHERE [ProductId] IN @ids";

        return connection.Query<ShopOrderLine>(sql, new { ids }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The source query 'from ShopOrderLine ol where ol.ProductId in (:ids)' is translated to a T-SQL SELECT over [{{schema}}].[ShopOrderLines] with the columns of ShopOrderLine, filtered by WHERE [ProductId] IN @ids.",
    "Dapper expands the list parameter 'ids' into the IN list; no other parameter is needed.",
    "An empty ids list is handled by Dapper's list expansion, which yields a condition that matches no rows, as NHibernate's empty-IN case would be expected to return no rows. This was not verified by running code.",
    "Lists longer than about 2100 values exceed the SQL Server parameter limit; the source query has the same kind of limit, so no chunking was added.",
    "The NHibernate mapping is not translated into a separate file: Dapper has no mapping layer, so table, schema and column names are carried in the SQL text and the entity properties are named after the columns.",
    "Table names use the schema placeholder {{schema}} in bracketed form: [{{schema}}].[ShopOrderLines].",
    "The 'virtual' modifiers of the NHibernate entities are dropped, since Dapper does not need lazy-loading proxies.",
    "Non-nullable string properties are initialized to string.Empty so the entity classes compile without nullable warnings under nullable reference types; nullable columns (Notes, ParentDepartmentId) are declared nullable.",
    "Each entity class is written to its own file, named after the class, with the file-scoped namespace Shop; no using directives are written for System, System.Collections.Generic or System.Linq because the caller supplies them as implicit usings.",
    "The query class is named FindCollectionParameterQuery because a class may not share its name with its member method FindCollectionParameter; the file name is FindCollectionParameter.cs.",
    "The method returns List<ShopOrderLine> built with ToList(), so System.Linq is needed, which the caller supplies as an implicit using.",
    "Column names are written in brackets in the SQL; Dapper maps columns to properties by name, case-insensitively.",
    "Only the FindCollectionParameter query was required by the call specification, so no methods for other queries were written.",
    "The ShopProduct.Sku property is typed as string; the source AnsiString mapping affects only how NHibernate sends values, and this query does not compare Sku."
  ]
}
```