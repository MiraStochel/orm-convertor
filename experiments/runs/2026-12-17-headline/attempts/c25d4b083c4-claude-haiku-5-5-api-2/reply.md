FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

/// <summary>Maps the table [{{schema}}].[ShopCustomers].</summary>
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

/// <summary>Maps the table [{{schema}}].[ShopOrders].</summary>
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

/// <summary>Maps the table [{{schema}}].[ShopOrderLines].</summary>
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

/// <summary>Maps the table [{{schema}}].[ShopOrderLineAllocations].</summary>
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

/// <summary>Maps the table [{{schema}}].[ShopProducts].</summary>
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

/// <summary>Maps the table [{{schema}}].[ShopDepartments].</summary>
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

/// <summary>Maps the table [{{schema}}].[ShopProductLinks].</summary>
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

public static class FindInOverASetOperationQuery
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
                WHERE l.[FromProductId] = 4
            )
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The Java composite-key helper classes (ShopOrder.CustomerOrderId, ShopOrderLine.OrderLineId, ShopOrderLineAllocation.OrderLineAllocationId) are not translated: Dapper maps rows onto plain classes and the composite key is simply the set of key properties, so no identity classes are needed.",
    "The query class is named FindInOverASetOperationQuery because a C# member cannot have the same name as its enclosing class; the method keeps the name FindInOverASetOperation and the file is named FindInOverASetOperation.cs.",
    "The JPQL literals 5 and 4 are kept inline in the SQL, so the method takes only the connection, as the caller specification requires.",
    "The subquery 'select ... union select ...' inside IN is kept as a T-SQL UNION inside IN, which gives the same set semantics; no DISTINCT is added to the outer query because ShopProducts.ProductId is its primary key and the IN predicate cannot duplicate a product row.",
    "The projection is returned as List<dynamic> via Query<dynamic>, with the columns named ProductName and UnitPrice as in the source.",
    "Type mapping: INT to int (int? for nullable), NVARCHAR and VARCHAR to string (string? for nullable), DECIMAL(18,4) to decimal, BIT to bool, DATETIME2(3) to DateTime, following the Java field types where they are primitives (int, boolean) and keeping them non-nullable.",
    "Non-nullable string properties are initialised to string.Empty so that the files compile without nullable-reference warnings.",
    "Dapper has no table or column attributes in the single permitted package, so table names appear only in the SQL texts and in XML doc comments of the entity classes, where the schema placeholder {{schema}} is written.",
    "Column-to-property mapping relies on Dapper's default name matching, which matches the column names exactly as the Java @Column names do.",
    "The Hibernate semantics of the JPQL query (including its union inside IN) are taken as given: the result is the products whose ProductId is either the ProductId of an order line with Quantity above 5 or the ToProductId of a product link whose FromProductId is 4.",
    "No transaction, command timeout or parameter is added; the connection is used as given by the caller."
  ]
}
```