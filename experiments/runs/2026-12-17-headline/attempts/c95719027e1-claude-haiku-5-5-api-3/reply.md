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

FILE: FindSubqueryWithAJoinAsTheRightSideOfIn.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindSubqueryWithAJoinAsTheRightSideOfInQuery
{
    public static List<ShopOrderLine> FindSubqueryWithAJoinAsTheRightSideOfIn(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId],
                   ol.[Description], ol.[Quantity], ol.[UnitPrice]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            WHERE ol.[ProductId] IN (
                SELECT ol2.[ProductId]
                FROM [{{schema}}].[ShopOrderLines] AS ol2
                INNER JOIN [{{schema}}].[ShopOrders] AS o
                    ON o.[CompanyId] = ol2.[CompanyId] AND o.[OrderId] = ol2.[OrderId]
                WHERE o.[CustomerId] > 1)
            """;

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, an Anthropic model (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Dapper has no table or column mapping attributes without an extra package, so the table mapping lives in the SQL text: every table is written as [{{schema}}].[TableName], with {{schema}} left literal.",
    "The entity classes are plain classes with one property per column, named after the column. Column types follow the DDL: INT as int, int? for nullable INT; NVARCHAR/VARCHAR as string; NVARCHAR NULL as string?; DECIMAL(18,4) as decimal; BIT as bool; DATETIME2(3) as DateTime.",
    "Non-nullable string properties are initialised to string.Empty so the entity classes compile cleanly under nullable reference types.",
    "The Java @IdClass composite-key classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) have no C# counterpart: Dapper does not need them, and the composite keys stay enforced by the database.",
    "The Java entity attributes (@Table, @Column, @Id, @GeneratedValue) are not carried over as attributes; the identity behaviour of ShopCustomers.CustomerId is not needed because the query only reads.",
    "The JPQL subquery is translated to a T-SQL IN subquery with the same INNER JOIN and the same literal condition o.CustomerId > 1; no parameter is added because the caller passes only the connection.",
    "The SELECT lists every column explicitly, in the field order the caller expects, so that Dapper maps each column to the property of the same name, case-insensitively.",
    "The query class is named FindSubqueryWithAJoinAsTheRightSideOfInQuery because a class cannot have the same name as its member; the public static method keeps the query name FindSubqueryWithAJoinAsTheRightSideOfIn.",
    "The method returns a buffered List<ShopOrderLine> via Query<T>(sql).ToList(); it does not open, close or dispose the connection, which the caller owns.",
    "The order of the result rows is not guaranteed, since the source query has no ORDER BY and the caller does not compare order.",
    "ShopDepartment and ShopProductLink have entity files but no query, since the input has no query that uses them.",
    "The code was not compiled or run, and no database was queried; the translation is written from the input and the DDL alone."
  ]
}
```