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

FILE: FindJoinBeyondEqualities.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindJoinBeyondEqualitiesQuery
{
    private const string Sql = @"
SELECT p.[ProductName] AS [ProductName], ol.[Description] AS [Description]
FROM [{{schema}}].[ShopProducts] AS p
LEFT JOIN [{{schema}}].[ShopOrderLines] AS ol
    ON ol.[ProductId] = p.[ProductId]
   AND ol.[UnitPrice] < p.[UnitPrice]";

    public static List<dynamic> FindJoinBeyondEqualities(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, Anthropic large language model (exact version not verified)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml has no Dapper counterpart and produces no file; its table names, column names and key columns are carried into the SQL text, and the entity classes carry the property names and types.",
    "Entity classes are plain classes: the NHibernate 'virtual' modifiers are dropped and no table, column or key attributes are added, because Dapper maps columns to properties by name.",
    "Non-nullable reference-type properties are initialized to string.Empty so that the entity files compile without nullable warnings; nullable columns (Notes, ParentDepartmentId) are typed string? and int?.",
    "Column types follow the mapping: INT as int, DATETIME2(3) as DateTime, BIT as bool, DECIMAL(18,4) as decimal, NVARCHAR/VARCHAR as string.",
    "One entity file is written per class of Shop.cs, each in the namespace Shop, with no using directives because the System namespace is supplied by the caller's implicit usings.",
    "The HQL query is translated to T-SQL with a LEFT JOIN from ShopProducts to ShopOrderLines; the HQL 'with' clause (ProductId equality and UnitPrice less-than) is kept in the ON clause, so unmatched products still return one row with a NULL Description.",
    "The SQL text uses the schema placeholder {{schema}} for both tables, as required by the rules; it is not replaced by the translation.",
    "The query takes only the connection, since the HQL has no parameters, and returns List<dynamic> built with Query<dynamic>(...).ToList(), so each row exposes ProductName and Description by name.",
    "The query class is named FindJoinBeyondEqualitiesQuery so that it does not clash with the method name; the file name is FindJoinBeyondEqualities.cs.",
    "The SQL is held in a verbatim string constant; no ordering is added, because the row order is not compared.",
    "No tool, web source, file or saved context was used in producing this answer."
  ]
}
```