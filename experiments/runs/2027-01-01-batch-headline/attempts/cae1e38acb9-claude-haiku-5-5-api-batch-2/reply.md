FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

// Table [{{schema}}].[ShopCustomers]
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

// Table [{{schema}}].[ShopOrders], primary key (CompanyId, OrderId)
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

// Table [{{schema}}].[ShopOrderLines], primary key (CompanyId, OrderId, LineNumber)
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

// Table [{{schema}}].[ShopOrderLineAllocations], primary key (CompanyId, OrderId, LineNumber, AllocationId)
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

// Table [{{schema}}].[ShopProducts]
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

// Table [{{schema}}].[ShopDepartments]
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

// Table [{{schema}}].[ShopProductLinks]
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

public static class FindResultQuery
{
    private const string Sql = """
        SELECT [p].[ProductId] AS [ProductId],
               ROUND([p].[UnitPrice], 0) AS [RoundedPrice],
               SQRT([p].[UnitPrice]) AS [PriceRoot]
        FROM [{{schema}}].[ShopProducts] AS [p]
        WHERE ROUND([p].[UnitPrice], 0) > 50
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
  "model": "Claude (Anthropic); exact model version not stated in the context available to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The JPQL round(p.UnitPrice, 0) is translated to T-SQL ROUND([UnitPrice], 0), and sqrt(p.UnitPrice) to SQRT([UnitPrice]); DECIMAL(18,4) is implicitly converted to float by SQRT.",
    "The WHERE clause round(p.UnitPrice, 0) > 50 is translated to ROUND([UnitPrice], 0) > 50 with the integer literal 50, evaluated by SQL Server.",
    "The query class is named FindResultQuery, because a class cannot have a member with its own name (CS0542); the file is named FindResult.cs as the query is named FindResult, and the method is FindResult(IDbConnection connection) returning List<dynamic>.",
    "The FindResult query takes no parameters; the SQL is a constant with the table in [{{schema}}].[ShopProducts].",
    "The projection columns are ProductId, RoundedPrice and PriceRoot, aliased explicitly so the dynamic rows carry these names; the row order is not defined and is not compared.",
    "Entity classes are plain classes with get/set properties; Java types are mapped to int, int?, string, string?, DateTime, bool and decimal, with non-nullable strings initialised to string.Empty to satisfy nullable reference types.",
    "The JPA @IdClass composite key classes are kept as nested public classes with Equals and GetHashCode, since Dapper has no identity map and they are not used by the query.",
    "The JPA @GeneratedValue(IDENTITY) on ShopCustomer has no Dapper equivalent; no insert is translated, so the identity is not used.",
    "Table annotations have no Dapper equivalent; the schema placeholder is written in a comment on each entity class and in the SQL text of the query.",
    "Nullable Java columns (Notes, ParentDepartmentId) are mapped to nullable C# types, and the NOT NULL columns to non-nullable C# types.",
    "No using directive is needed in the entity files, because System, System.Collections.Generic and System.Linq are supplied as implicit usings by the caller."
  ]
}
```