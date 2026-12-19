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

    public class CustomerOrderId
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public CustomerOrderId()
        {
        }

        public override bool Equals(object? obj) =>
            obj is CustomerOrderId other
            && CompanyId == other.CompanyId
            && OrderId == other.OrderId;

        public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId);
    }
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

    public class OrderLineId
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public int LineNumber { get; set; }

        public OrderLineId()
        {
        }

        public override bool Equals(object? obj) =>
            obj is OrderLineId other
            && CompanyId == other.CompanyId
            && OrderId == other.OrderId
            && LineNumber == other.LineNumber;

        public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId, LineNumber);
    }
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

    public class OrderLineAllocationId
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public int LineNumber { get; set; }

        public int AllocationId { get; set; }

        public OrderLineAllocationId()
        {
        }

        public override bool Equals(object? obj) =>
            obj is OrderLineAllocationId other
            && CompanyId == other.CompanyId
            && OrderId == other.OrderId
            && LineNumber == other.LineNumber
            && AllocationId == other.AllocationId;

        public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
    }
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
using Dapper;
using System.Data;

namespace Shop;

public static class FindSubqueryWithAJoinAsTheRightSideOfInQuery
{
    private const string Sql = """
        SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId],
               ol.[Description], ol.[Quantity], ol.[UnitPrice]
        FROM [{{schema}}].[ShopOrderLines] AS ol
        WHERE ol.[ProductId] IN (
            SELECT ol2.[ProductId]
            FROM [{{schema}}].[ShopOrderLines] AS ol2
            INNER JOIN [{{schema}}].[ShopOrders] AS o
                ON o.[CompanyId] = ol2.[CompanyId] AND o.[OrderId] = ol2.[OrderId]
            WHERE o.[CustomerId] > 1
        )
        """;

    public static List<ShopOrderLine> FindSubqueryWithAJoinAsTheRightSideOfIn(IDbConnection connection)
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
    "The Java package Shop maps to the file-scoped namespace Shop in every C# file.",
    "Dapper maps rows by column name, so the entity classes carry no table or column attributes; property names equal the column names and the SQL selects explicit column lists.",
    "Java Integer and int columns map to C# int; nullable columns (ShopCustomers.Notes, ShopOrderLineAllocations.Notes, ShopDepartments.ParentDepartmentId) map to string? and int?; LocalDateTime maps to DateTime; boolean maps to bool; BigDecimal maps to decimal.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings; this does not change the mapping.",
    "The composite-key classes nested in ShopOrder, ShopOrderLine and ShopOrderLineAllocation (the Java IdClass types) are translated as public nested classes with properties and Equals/GetHashCode overrides. They are not used by the query.",
    "The JPQL entity names are mapped to the tables ShopOrderLines (ShopOrderLine, alias ol and ol2) and ShopOrders (ShopOrder, alias o) in the schema {{schema}}; the JPQL select of the entity becomes a select of its columns.",
    "The JPQL literal 1 is kept as a literal in the SQL; the query has no parameters, so the method takes only the connection.",
    "The SQL has no ORDER BY, because the caller does not compare the order of rows.",
    "The IN subquery needs no NULL handling, because ShopOrderLines.ProductId is NOT NULL.",
    "The query class name FindSubqueryWithAJoinAsTheRightSideOfInQuery was chosen so that it does not clash with the method name; the method name is kept as given.",
    "The query file carries only the using directives Dapper and System.Data, because System, System.Collections.Generic and System.Linq are implicit in the caller's project.",
    "The method returns List<ShopOrderLine> by calling ToList() on Dapper's Query<T> result, and the query returns whole entities as the task requires.",
    "Java ShopCustomer, ShopProduct, ShopDepartment and ShopProductLink have no composite keys, so they map directly to single-table entity classes with no nested types."
  ]
}
```