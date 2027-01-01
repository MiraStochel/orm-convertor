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
    private const string Sql = """
        SELECT p.ProductId AS ProductId,
               ROUND(p.UnitPrice, 0) AS RoundedPrice,
               SQRT(p.UnitPrice) AS PriceRoot
        FROM {{schema}}.ShopProducts AS p
        WHERE ROUND(p.UnitPrice, 0) > 50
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
  "model": "Claude, made by Anthropic (exact model version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The six JPA entity classes and the nested IdClass key classes are translated to plain C# classes with get/set properties named after the Java fields; no Dapper mapping attributes are used because Dapper maps by column name and the column names equal the property names. The nested key classes are kept as public nested classes with Equals/GetHashCode, though Dapper does not use them.",
    "Integer primary keys and non-nullable Integer/int columns map to int; the nullable columns Notes (ShopCustomers, ShopOrderLineAllocations) and ParentDepartmentId (ShopDepartments) map to int? / string?; non-nullable String columns map to string initialised to string.Empty; BigDecimal maps to decimal; LocalDateTime maps to DateTime; boolean maps to bool.",
    "The {{schema}} placeholder is written as the schema prefix of every table in the SQL text, as required; the entity classes carry no table annotation because Dapper does not use one.",
    "The SQL of FindResult.jpql is translated to T-SQL: round(p.UnitPrice, 0) becomes ROUND(p.UnitPrice, 0), sqrt(p.UnitPrice) becomes SQRT(p.UnitPrice), and the where clause keeps the condition ROUND(p.UnitPrice, 0) > 50 with the same table ShopProducts.",
    "It is assumed that EclipseLink's round on a decimal with scale 0 rounds the same way as T-SQL ROUND (half away from zero); if EclipseLink rounds half to even or otherwise, rows with a price whose fraction is exactly .5 could differ, and the caller should check that case.",
    "UnitPrice is assumed to be a decimal column, so SQRT receives an implicit conversion to float and PriceRoot is returned as a float value; the result is a dynamic row with the columns ProductId, RoundedPrice and PriceRoot.",
    "The query class is named FindResultQuery, because a class and its method cannot share the name FindResult in C#; the method keeps the name FindResult and takes only the IDbConnection parameter, since the source query has no parameters.",
    "The SQL is a C# raw string literal, which requires C# 11 or later; the build is C# 14, so this is allowed. Dapper's Query<dynamic> is materialised with ToList() to return List<dynamic>, and the System.Linq implicit using provides ToList."
  ]
}
```