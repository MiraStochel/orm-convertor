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

    [Serializable]
    public class CustomerOrderId
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public CustomerOrderId()
        {
        }

        public override bool Equals(object? obj)
        {
            return obj is CustomerOrderId other
                && CompanyId == other.CompanyId
                && OrderId == other.OrderId;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(CompanyId, OrderId);
        }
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

    [Serializable]
    public class OrderLineId
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public int LineNumber { get; set; }

        public OrderLineId()
        {
        }

        public override bool Equals(object? obj)
        {
            return obj is OrderLineId other
                && CompanyId == other.CompanyId
                && OrderId == other.OrderId
                && LineNumber == other.LineNumber;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(CompanyId, OrderId, LineNumber);
        }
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

    [Serializable]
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
        {
            return obj is OrderLineAllocationId other
                && CompanyId == other.CompanyId
                && OrderId == other.OrderId
                && LineNumber == other.LineNumber
                && AllocationId == other.AllocationId;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
        }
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
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT p.ProductId AS ProductId,
                   ROUND(p.UnitPrice, 0) AS RoundedPrice,
                   SQRT(p.UnitPrice) AS PriceRoot
            FROM {{schema}}.ShopProducts AS p
            WHERE ROUND(p.UnitPrice, 0) > 50
            """;

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every entity is written as one file per Java class (ShopCustomer, ShopOrder, ShopOrderLine, ShopOrderLineAllocation, ShopProduct, ShopDepartment, ShopProductLink), in namespace Shop with no using directives, since only System types are needed.",
    "Java Integer primary keys and int/boolean primitives map to int and bool; nullable=false columns map to non-nullable C# types; columns without nullable=false (Notes, ParentDepartmentId) map to string? and int?.",
    "Non-nullable string properties are initialised to string.Empty to satisfy nullable reference types.",
    "BigDecimal maps to decimal and LocalDateTime maps to DateTime; the precision and scale of the SQL Server columns are not given in the input and are assumed to be compatible with decimal.",
    "The nested Java id classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are kept as nested public classes with their properties, constructor and Equals/GetHashCode; the @Serializable interface is expressed by the SerializableAttribute. Dapper does not use them.",
    "The @IdClass, @Id and @GeneratedValue annotations have no Dapper equivalent and are not translated; the entities carry no attributes.",
    "The query class is named FindResultQuery, not FindResult, because a method cannot share the name of its enclosing class in C# (CS0542); the method name FindResult is kept.",
    "The JPQL functions round and sqrt are translated to the SQL Server functions ROUND and SQRT, which EclipseLink passes through to the database; the ROUND(x, 0) semantics of SQL Server are assumed to be the ones the source relies on.",
    "The query has no ORDER BY, as the order of rows is not compared; the table is referenced as {{schema}}.ShopProducts with the alias p.",
    "The result is returned as List<dynamic> via connection.Query(sql).ToList(), so columns ProductId (int), RoundedPrice (decimal) and PriceRoot (float) keep their SQL Server types.",
    "No parameters are used, so the method takes only the IDbConnection."
  ]
}
```