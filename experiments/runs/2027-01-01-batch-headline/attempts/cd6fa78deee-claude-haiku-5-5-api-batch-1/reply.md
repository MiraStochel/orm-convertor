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

        public override bool Equals(object? obj)
            => obj is CustomerOrderId other
               && CompanyId == other.CompanyId
               && OrderId == other.OrderId;

        public override int GetHashCode()
            => HashCode.Combine(CompanyId, OrderId);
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

        public override bool Equals(object? obj)
            => obj is OrderLineId other
               && CompanyId == other.CompanyId
               && OrderId == other.OrderId
               && LineNumber == other.LineNumber;

        public override int GetHashCode()
            => HashCode.Combine(CompanyId, OrderId, LineNumber);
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

        public override bool Equals(object? obj)
            => obj is OrderLineAllocationId other
               && CompanyId == other.CompanyId
               && OrderId == other.OrderId
               && LineNumber == other.LineNumber
               && AllocationId == other.AllocationId;

        public override int GetHashCode()
            => HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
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

FILE: FindResultQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = """
        SELECT CompanyId, OrderId, LineNumber, ProductId, Description, Quantity, UnitPrice
        FROM {{schema}}.ShopOrderLines
        WHERE ProductId IN (1, 2, 3)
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
  "model": "Claude (Anthropic); exact version not certain",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every Java class becomes a C# entity file named after the class (ShopCustomer.cs, ShopOrder.cs, ShopOrderLine.cs, ShopOrderLineAllocation.cs, ShopProduct.cs, ShopDepartment.cs, ShopProductLink.cs), all in namespace Shop.",
    "Entity properties keep the Java field names, which equal the column names. Dapper maps them case-insensitively by default.",
    "Java Integer key columns and Java primitives are mapped to int. Columns declared nullable=false map to non-nullable types (string with string.Empty initializer, int, bool, decimal, DateTime). Columns without nullable=false map to nullable types (Notes as string?, ParentDepartmentId as int?). This assumes the database columns have the same nullability as the annotations; a NULL in a column mapped to int or string would make Dapper fail or produce an invalid value.",
    "LocalDateTime maps to DateTime, and BigDecimal maps to decimal; the SQL Server column types are assumed to be datetime2 and decimal/money respectively.",
    "The IdClass key classes (ShopOrder.CustomerOrderId, ShopOrderLine.OrderLineId, ShopOrderLineAllocation.OrderLineAllocationId) are translated as public nested classes with public properties, parameterless constructors, and Equals/GetHashCode overrides. Serializable is dropped because it has no role in Dapper. Dapper does not use these classes.",
    "Table annotations are dropped because Dapper does not use them. Each table is referenced in SQL text as {{schema}}.TableName, with the placeholder left unquoted.",
    "The query class is named FindResultQuery, not FindResult, because a C# member cannot have the same name as its enclosing type. Its file is FindResultQuery.cs, and the method is FindResult(IDbConnection connection), which takes no other argument as the caller requires.",
    "The JPQL 'ol.ProductId in (1, 2, 3)' becomes 'WHERE ProductId IN (1, 2, 3)' with the literals kept inline. The select lists the seven ShopOrderLines columns in the order required by the caller. No ORDER BY is added, since the caller does not compare row order.",
    "The query returns the whole ShopOrderLine entity, so Dapper maps the rows to ShopOrderLine.",
    "Connection-level settings, the command timeout and the transaction behaviour are left to the caller, as the task specifies. No other packages or drivers are referenced, and no configuration is added."
  ]
}
```