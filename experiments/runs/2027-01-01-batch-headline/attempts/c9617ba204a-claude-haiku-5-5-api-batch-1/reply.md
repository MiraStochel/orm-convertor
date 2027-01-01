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
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQueries
{
    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.[CompanyId],
                   ol.[OrderId],
                   ol.[LineNumber],
                   ol.[ProductId],
                   ol.[Description],
                   ol.[Quantity],
                   ol.[UnitPrice]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            WHERE ol.[ProductId] IN (
                SELECT p.[ProductId]
                FROM [{{schema}}].[ShopProducts] AS p
                WHERE p.[UnitPrice] > 100)
            """;

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not reliably known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query class is named FindResultQueries because a member cannot carry the name of its enclosing type; the public static method is FindResult as required.",
    "Entity property types follow the database columns rather than the Java types: INT to int, NVARCHAR/VARCHAR to string, DECIMAL(18,4) to decimal, BIT to bool, DATETIME2(3) to DateTime.",
    "Nullable columns (ShopCustomers.Notes, ShopOrderLineAllocations.Notes, ShopDepartments.ParentDepartmentId) are mapped to string? and int?; NOT NULL reference-type columns are initialised to string.Empty to satisfy nullable reference types.",
    "Identity and composite keys need no attributes because Dapper maps by column name; the Java @Id, @IdClass and nested CustomerOrderId/OrderLineId/OrderLineAllocationId classes were not translated, as they have no role in Dapper mapping.",
    "Column names equal property names, so Dapper's default case-insensitive name matching maps every column without a type map or attributes.",
    "The JPQL query is translated to T-SQL with the IN subquery unchanged; the literal 100 is kept in the SQL text because the method takes no parameters, and the JPQL has none.",
    "The select list is explicit and in the order the caller reads the fields; the aliases ol and p are introduced for readability and do not affect the rows.",
    "The rows are returned as a buffered List via ToList(); the order of rows is not guaranteed and is not compared.",
    "The {{schema}} placeholder is written in every table reference in the SQL text and in the entity classes contain no table annotations, as Dapper needs none; the placeholder is otherwise left to be replaced before compilation.",
    "The Java entity classes are translated one-to-one into plain C# classes, including those not used by FindResult, because the input contains them and every input file must be translated.",
    "No connection, transaction, command timeout or type handler is set in the query method; the caller's environment governs them."
  ]
}
```