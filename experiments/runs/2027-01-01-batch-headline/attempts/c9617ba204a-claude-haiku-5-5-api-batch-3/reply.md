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
    private const string Sql = """
        SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId],
               ol.[Description], ol.[Quantity], ol.[UnitPrice]
        FROM [{{schema}}].[ShopOrderLines] AS ol
        WHERE ol.[ProductId] IN (
            SELECT p.[ProductId]
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.[UnitPrice] > 100)
        """;

    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Dapper maps no tables: the table and schema ([{{schema}}].[ShopOrderLines], [{{schema}}].[ShopProducts]) are written in the SQL text, and the entity classes carry no table attributes.",
    "The JPQL query FindResult is translated to one T-SQL SELECT over ShopOrderLines with an IN subquery over ShopProducts where UnitPrice > 100; the column list is the seven columns of ShopOrderLines, in the order given by the caller.",
    "The query class is named FindResultQuery because a class cannot share the name of its method FindResult; the method keeps the name FindResult and takes only IDbConnection, since the query has no parameters.",
    "The entity ShopOrderLine has all seven columns of its table as properties, because the JPQL selects the whole entity.",
    "The other Java files (ShopCustomer, ShopOrder, ShopOrderLineAllocation, ShopProduct, ShopDepartment, ShopProductLink) are translated to plain entity classes only, since no query uses them.",
    "Column types map as: INT to int, int? for the nullable ParentDepartmentId, NVARCHAR/VARCHAR to string, string? for nullable Notes, DECIMAL(18,4) to decimal, BIT to bool, DATETIME2(3) to DateTime.",
    "Non-nullable string properties are initialised to string.Empty so that nullable reference type warnings do not arise; this does not change any value read from the database.",
    "Java's @IdClass composite keys and their nested classes are not translated, because Dapper has no key mapping and the keys play no part in the queries.",
    "Identifiers in the SQL are bracketed, so the column Description is safe in T-SQL; the column names in the SELECT list match the property names, so Dapper maps them without aliases.",
    "The rows are returned as a List produced by ToList(); the order of rows is not specified by the SQL and is not compared by the caller.",
    "The file names are the class names with the .cs extension, and the query file is FindResultQuery.cs."
  ]
}
```