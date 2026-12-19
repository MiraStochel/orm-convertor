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

FILE: FindDateArithmetic.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindDateArithmeticQuery
{
    public static List<dynamic> FindDateArithmetic(IDbConnection connection)
    {
        const string sql = """
            SELECT o.CompanyId AS CompanyId,
                   o.OrderId AS OrderId,
                   DATEADD(day, 30, o.PlacedAt) AS DueAt,
                   DATEDIFF(hour, CAST('2025-01-01T00:00:00' AS datetime2(7)), o.PlacedAt) AS HoursFromNewYear
            FROM {{schema}}.ShopOrders AS o
            WHERE DATEDIFF(day, o.PlacedAt, CAST('2025-03-01T00:00:00' AS datetime2(7))) > 0
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model made by Anthropic; the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every entity table is mapped by its @Table name in the schema {{schema}}; the SQL text uses {{schema}}.ShopOrders.",
    "Java Integer identifiers and columns declared nullable=false are mapped to int; columns without nullable=false are mapped to int? or string?. Java boolean and int map to bool and int; BigDecimal maps to decimal; LocalDateTime maps to DateTime.",
    "Non-nullable string properties are initialised to string.Empty so that the classes compile without warnings about uninitialised non-nullable properties.",
    "The nested IdClass key classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are kept as public nested classes inside their entity classes, with equality members matching the Java equals/hashCode; Dapper does not use them.",
    "The Java package Shop is the namespace Shop for all files.",
    "The JPQL function timestampadd(day, 30, x) is translated to DATEADD(day, 30, x), which is how Hibernate renders it on SQL Server.",
    "The JPQL function timestampdiff(unit, from, to) is translated to DATEDIFF(unit, from, to), so that the result is to minus from in units, with the same boundary-counting semantics that Hibernate's SQL Server rendering has.",
    "The JDBC escape literals {ts '...'} are translated to CAST('...T...' AS datetime2(7)), using the unambiguous ISO 8601 form of the same value.",
    "The JPQL alias o of ShopOrder is the table alias of ShopOrders; the select list uses the aliases given in the JPQL (CompanyId, OrderId, DueAt, HoursFromNewYear).",
    "The query method is named FindDateArithmetic as required; because a C# member cannot carry the name of its enclosing type, the enclosing static class is named FindDateArithmeticQuery.",
    "The query has no parameters, so the method takes only the connection, and Dapper is called without a parameter object.",
    "The method returns List<dynamic> built by ToList() over Dapper's Query<dynamic>, which relies on the implicit System.Linq using supplied by the caller.",
    "No ORDER BY is added, since the order of the rows is not compared.",
    "The connection is used as given; it is not opened or closed by the translated code."
  ]
}
```