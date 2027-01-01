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

FILE: FindResult.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Description], [Quantity], [UnitPrice]
            FROM [{{schema}}].[ShopOrderLines]
            WHERE [ProductId] IN (1, 2, 3)
            """;

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), Claude Opus; exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Dapper has no table or column mapping attributes in the allowed package set, so the Java annotations (@Table, @Column, @Id, @IdClass, @GeneratedValue, nullable flags) have no C# counterpart. Table and schema are carried in the SQL text as [{{schema}}].[TableName].",
    "Column names equal property names, so Dapper's default case-insensitive name matching maps every selected column without a type map.",
    "Nullability is expressed by types: NOT NULL columns map to non-nullable C# types and nullable columns (Notes, ParentDepartmentId) to nullable types. Non-nullable reference properties are initialised to string.Empty to satisfy nullable reference types; the database guarantees non-null values for them.",
    "Java Integer and int fields map to C# int, since every mapped column is NOT NULL except those explicitly nullable; BigDecimal maps to decimal for DECIMAL(18,4); LocalDateTime maps to DateTime for DATETIME2(3); boolean and BIT map to bool; String and NVARCHAR/VARCHAR map to string.",
    "The JPA composite-key helper classes (ShopOrder.CustomerOrderId, ShopOrderLine.OrderLineId, ShopOrderLineAllocation.OrderLineAllocationId) are translated as public nested classes with property-based equality and hash code. Dapper does not use them.",
    "The query class is named FindResultQuery, because a C# method may not have the same name as its enclosing class; the method keeps the name FindResult and the file is FindResult.cs.",
    "The JPQL query 'select ol from ShopOrderLine ol where ol.ProductId in (1, 2, 3)' is translated to a T-SQL SELECT of the seven mapped columns from [{{schema}}].[ShopOrderLines] with WHERE [ProductId] IN (1, 2, 3). The IN list is kept as literals, as in the source; no parameters are added, since the method takes only the connection.",
    "No ORDER BY is added, since the order of rows is not compared.",
    "The query uses Dapper's buffered Query<T> on the given IDbConnection and returns a List<ShopOrderLine> through ToList(), with no transaction and no command timeout set by the code.",
    "The C# raw string literal used for the SQL requires C# 11 or later, which is within the stated C# 14 target. The {{schema}} placeholder inside it is not interpolated and is replaced textually before compilation.",
    "Only entity classes and the single query are produced; no repository, configuration or connection string, as required. The entity files need no using directives, since DateTime, decimal, HashCode and the object type come from the implicit System using."
  ]
}
```