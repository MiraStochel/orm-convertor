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

    public sealed class CustomerOrderId
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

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

    public sealed class OrderLineId
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public int LineNumber { get; set; }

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

    public sealed class OrderLineAllocationId
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public int LineNumber { get; set; }

        public int AllocationId { get; set; }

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

FILE: FindResult.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    private const string FindResultSql = """
        SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId], ol.[Description], ol.[Quantity], ol.[UnitPrice]
        FROM [{{schema}}].[ShopOrderLines] AS ol
        WHERE ol.[ProductId] IN (
            SELECT ol2.[ProductId]
            FROM [{{schema}}].[ShopOrderLines] AS ol2
            INNER JOIN [{{schema}}].[ShopOrders] AS o
                ON o.[CompanyId] = ol2.[CompanyId] AND o.[OrderId] = ol2.[OrderId]
            WHERE o.[CustomerId] > 1)
        """;

    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(FindResultSql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table is written as [{{schema}}].[Table] in the SQL text; no entity attributes exist because Dapper does not use mapping attributes.",
    "Entity namespace is Shop, taken from the Java package Shop; each entity file has a file-scoped namespace and no using directives, since it needs only System types.",
    "NOT NULL INT and BIGINT-free integer columns map to int; the nullable ParentDepartmentId maps to int?, and the nullable Notes columns map to string?.",
    "NOT NULL NVARCHAR, VARCHAR columns map to string initialised to string.Empty; DECIMAL(18,4) maps to decimal; BIT maps to bool; DATETIME2(3) maps to DateTime (Kind Unspecified, UTC process and server).",
    "The Java boxed Integer fields were translated to value types because every column they read is NOT NULL.",
    "The Java nested key classes (ShopOrder.CustomerOrderId, ShopOrderLine.OrderLineId, ShopOrderLineAllocation.OrderLineAllocationId) were kept as public nested classes with Equals and GetHashCode; Dapper does not use them, and they are not mapped to any table.",
    "Java's IDENTITY generation on CustomerId and the JPA @GeneratedValue strategy have no counterpart in Dapper; the translation performs no inserts.",
    "The JPQL query selects whole ShopOrderLine entities, so the SQL selects the seven ShopOrderLines columns in the order the caller reads them and the method returns List<ShopOrderLine>.",
    "The JPQL IN subquery was translated as a T-SQL IN with the same inner join and the filter o.CustomerId > 1; ProductId is NOT NULL, so no NULL handling changes the result set.",
    "The query class is named FindResultQuery because a nested or enclosing class cannot share the name of its member FindResult; the public method is named FindResult as the caller expects.",
    "The query takes no parameters beyond the connection, so Dapper is called without a parameter object.",
    "The SQL is written as a C# raw string literal, which is valid under C# 14 and contains no interpolation, so the {{schema}} placeholder stays literal until the real schema is substituted.",
    "The file names end in .cs for both roles; the entity nested classes are part of their entity files, so no extra file was created for them."
  ]
}
```