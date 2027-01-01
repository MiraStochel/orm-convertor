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
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = """
        SELECT p.[ProductName], p.[UnitPrice]
        FROM [{{schema}}].[ShopProducts] AS p
        WHERE p.[ProductId] IN (
            SELECT ol.[ProductId]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            WHERE ol.[Quantity] > 5
            UNION
            SELECT l.[ToProductId]
            FROM [{{schema}}].[ShopProductLinks] AS l
            WHERE l.[FromProductId] = 4
        )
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
  "model": "Claude (Anthropic); exact model version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The {{schema}} placeholder is written unchanged as the schema of every table in the SQL text; no table annotations are needed because Dapper maps by names and the entities are plain classes.",
    "The entity classes are plain public classes with get/set properties named after the Java fields, typed after the SQL column types: INT as int, nullable INT as int?, NVARCHAR/VARCHAR as string (nullable as string?), DECIMAL(18,4) as decimal, DATETIME2(3) as DateTime, BIT as bool. Non-nullable string properties are initialised to string.Empty to avoid nullable warnings.",
    "The composite keys of the Java IdClass classes are not translated into separate classes; the entities carry only the column properties, since the task asks for plain classes and Dapper needs no key metadata.",
    "The JPQL query FindResult is translated to T-SQL keeping its structure: the outer query reads ShopProducts, the IN subquery is a UNION of ShopOrderLines.ProductId (Quantity > 5) and ShopProductLinks.ToProductId (FromProductId = 4). The JPQL 'union' is read as SQL UNION (duplicate-removing), which is the same for the IN test.",
    "The literals 5 and 4 are kept inline because the source query has no parameters, so the method takes only the connection.",
    "The query class is named FindResultQuery, not FindResult, because a member cannot carry the same name as its enclosing class; the public static method is FindResult as required.",
    "The method returns List<dynamic> built from connection.Query<dynamic>(Sql).ToList(); the dynamic rows carry the column names ProductName and UnitPrice from the SELECT list.",
    "Table aliases and bracketed identifiers are used in the T-SQL; the schema placeholder is the only schema written, and no table is created, altered or dropped.",
    "The file names are the entity class names with the .cs extension, and the query file is FindResultQuery.cs."
  ]
}
```