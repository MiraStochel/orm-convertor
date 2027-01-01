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

FILE: FindResult.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = """
        SELECT lc.[Lines] AS [Lines], COUNT_BIG(*) AS [Orders]
        FROM (
            SELECT ol.[CompanyId] AS [CompanyId], ol.[OrderId] AS [OrderId], COUNT_BIG(*) AS [Lines]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            GROUP BY ol.[CompanyId], ol.[OrderId]
        ) AS lc
        WHERE lc.[CompanyId] > 1
        GROUP BY lc.[Lines];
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
  "model": "Claude (Anthropic large language model; exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The JPQL in FindResult.jpql, with its subquery in the from clause, is taken to be accepted by Hibernate ORM 7.4.5.Final and to mean the T-SQL shown in FindResult.cs: the inner query groups ShopOrderLines by CompanyId and OrderId, the outer query keeps groups with CompanyId > 1 and groups them by the line count.",
    "count(ol) counts entity rows; since the primary key columns are NOT NULL, this equals COUNT_BIG(*).",
    "Hibernate returns count results as Long, so COUNT_BIG (BIGINT) is used for both Lines and Orders to keep the value types the same as the source query.",
    "The FindResult query has no parameters, so its method takes only the IDbConnection, and it returns List<dynamic> with the columns Lines and Orders, in the order given.",
    "No ORDER BY is added because the order of rows is not compared.",
    "The table is referenced as [{{schema}}].[ShopOrderLines] with bracketed identifiers; the SQL contains no other table.",
    "Integer and Java Integer columns that are NOT NULL map to int; the nullable ParentDepartmentId maps to int?; the nullable Notes columns map to string?; NOT NULL string columns map to string initialised to string.Empty to avoid nullable warnings; BigDecimal maps to decimal; LocalDateTime maps to DateTime; boolean maps to bool.",
    "Column names equal property names, so Dapper's default mapping is used and no attributes are needed; no DataAnnotations or Table attributes are added, as Dapper does not use them.",
    "The Java IdClass key classes are kept as public nested classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) inside their entity classes, with Equals and GetHashCode overrides; the Java constructors are dropped because C# supplies the default one.",
    "The query class is named FindResultQuery, and its method is named FindResult, so the file name FindResult.cs is kept.",
    "Implicit usings System, System.Collections.Generic and System.Linq are relied upon for List, ToList and dynamic-related types; only Dapper and System.Data are declared in the query file.",
    "No transaction, connection handling or configuration is included, as the task requires."
  ]
}
```