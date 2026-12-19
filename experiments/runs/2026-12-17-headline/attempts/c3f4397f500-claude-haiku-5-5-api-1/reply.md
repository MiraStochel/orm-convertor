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

FILE: FindOrderingByAnAggregate.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrderingByAnAggregateQuery
{
    private const string Sql = """
        SELECT [ProductId] AS [ProductId], COUNT(*) AS [Lines]
        FROM [{{schema}}].[ShopOrderLines]
        GROUP BY [ProductId]
        ORDER BY COUNT(*) DESC, [ProductId] ASC
        """;

    public static List<dynamic> FindOrderingByAnAggregate(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, Anthropic model (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The JPQL query is translated to T-SQL over [{{schema}}].[ShopOrderLines] as the only table it reads; the entity name ShopOrderLine maps to that table, and ol.ProductId maps to the column [ProductId].",
    "count(ol) in JPQL is translated to COUNT(*); Hibernate returns a Long for count, while SQL Server COUNT(*) returns int, so the Lines value has type int in the dynamic row. The numeric values are the same.",
    "The ordering 'order by count(ol) desc, ol.ProductId asc' is kept as ORDER BY COUNT(*) DESC, [ProductId] ASC, so the row order matches the source query.",
    "The projection aliases ProductId and Lines are kept as the column names of the dynamic rows.",
    "No table annotation or mapping attribute is used on the entity classes, because Dapper needs none and the Dapper.Contrib package is not allowed; the schema {{schema}} appears only in the SQL text of the query.",
    "Entity property names are the column names given in the Java field mappings, which are identical to the Java field names; types follow the columns: int for INT, string for NVARCHAR and VARCHAR, decimal for DECIMAL(18,4), bool for BIT, DateTime for DATETIME2(3) and LocalDateTime, and int? or string? for nullable columns.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings; nullable columns use string? or int?.",
    "The Java composite-key classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are translated as public nested classes inside their entity classes, with properties and Equals/GetHashCode overrides that mirror the Java equals/hashCode.",
    "The query class is named FindOrderingByAnAggregateQuery because a C# class cannot share its name with a member method; the method is named FindOrderingByAnAggregate as the spec requires.",
    "The method uses connection.Query<dynamic>(sql) without parameters, since the source query takes none, and returns the result as List<dynamic>.",
    "The file uses the raw string literal syntax of C# 11 and later for the SQL text, which is allowed by C# 14."
  ]
}
```