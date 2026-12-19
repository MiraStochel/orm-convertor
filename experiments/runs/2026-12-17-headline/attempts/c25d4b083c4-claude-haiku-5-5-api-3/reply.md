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

FILE: FindInOverASetOperation.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindInOverASetOperationQueries
{
    public static List<dynamic> FindInOverASetOperation(IDbConnection connection)
    {
        const string sql = """
            SELECT p.[ProductName], p.[UnitPrice]
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.[ProductId] IN (
                SELECT ol.[ProductId]
                FROM [{{schema}}].[ShopOrderLines] AS ol
                WHERE ol.[Quantity] > 5
                UNION
                SELECT l.[ToProductId]
                FROM [{{schema}}].[ShopProductLinks] AS l
                WHERE l.[FromProductId] = 4)
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes carry no table, column or key attributes, because Dapper's core package has no mapping attributes and no other package may be referenced; the schema placeholder therefore appears only in the SQL text.",
    "The SQL text uses T-SQL bracketed identifiers and writes {{schema}} as the schema of every table it references.",
    "The JPQL entity names are mapped to their tables: ShopProduct to ShopProducts, ShopOrderLine to ShopOrderLines, ShopProductLink to ShopProductLinks.",
    "The JPQL has no parameters and the required signature takes only the connection, so the literals 5 and 4 are kept inline in the SQL.",
    "The JPQL 'union' inside the IN subquery is translated as a T-SQL UNION (distinct), which is the same semantics; no ORDER BY is added because the order of rows is not compared.",
    "The query class is named FindInOverASetOperationQueries because a C# member cannot have the same name as its enclosing type; the public static method is named FindInOverASetOperation as required.",
    "The projection is returned as List<dynamic> via connection.Query<dynamic>(sql).ToList(); the column names ProductName and UnitPrice are those produced by the SELECT list.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; nullable columns (ShopCustomers.Notes, ShopOrderLineAllocations.Notes) are string?, and ShopDepartments.ParentDepartmentId is int?.",
    "Property types follow the SQL types: INT as int, NVARCHAR/VARCHAR as string, DECIMAL(18,4) as decimal, BIT as bool, DATETIME2(3) as DateTime.",
    "Composite keys are not expressed in the entity classes, since Dapper needs no key declaration for these reads.",
    "File names are the class names with the .cs extension, and each file uses the file-scoped namespace Shop from the input's package."
  ]
}
```