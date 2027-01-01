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
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT p.[ProductName] AS [ProductName], ol.[Description] AS [Description]
            FROM [{{schema}}].[ShopProducts] AS p
            LEFT JOIN [{{schema}}].[ShopOrderLines] AS ol
                ON ol.[ProductId] = p.[ProductId]
               AND p.[ProductId] IN (SELECT l.[ProductId] FROM [{{schema}}].[ShopOrderLines] AS l WHERE l.[Quantity] > 5)
            """;
        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not determinable from within this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each entity class is written to its own file; the hbm.xml mapping is not translated into code because Dapper maps columns to properties by name and the entity property names equal the column names.",
    "No Dapper attributes or DataAnnotations Table attributes are used, since the package list allows only Dapper; the schema {{schema}} appears in the SQL text of the query.",
    "Non-nullable reference-type properties are initialized to string.Empty to avoid nullable warnings; nullable columns (Notes, ParentDepartmentId) are typed string? and int?.",
    "The virtual modifiers of the source are dropped because Dapper does not use proxies.",
    "The HQL 'left join ... with <condition>' is translated to a LEFT JOIN whose ON clause contains the with-condition, including the IN subquery; this keeps every product row, and yields NULL Description for products that are not in the subquery set.",
    "The IN subquery is uncorrelated and is placed in the ON clause; SQL Server accepts subqueries in join conditions.",
    "FindResult takes only the connection and returns List<dynamic> with the columns ProductName and Description; the row order is not guaranteed and is not compared.",
    "The query class is named FindResultQuery to distinguish it from the method FindResult.",
    "Dapper's Query<dynamic> is used without a parameter object, since the query has no parameters.",
    "Raw string literals are used for the SQL text, with square-bracket quoting of identifiers and the literal 5 as in the HQL source."
  ]
}
```