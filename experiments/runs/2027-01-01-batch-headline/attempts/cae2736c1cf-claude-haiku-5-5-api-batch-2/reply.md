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

    public class OrderLineId
    {
        public int CompanyId { get; set; }
        public int OrderId { get; set; }
        public int LineNumber { get; set; }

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

    public class OrderLineAllocationId
    {
        public int CompanyId { get; set; }
        public int OrderId { get; set; }
        public int LineNumber { get; set; }
        public int AllocationId { get; set; }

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
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            select o.CompanyId as CompanyId, o.OrderId as OrderId,
                   DATEADD(day, 30, o.PlacedAt) as DueAt,
                   DATEDIFF(hour, CAST('2025-01-01T00:00:00' AS datetime2(7)), o.PlacedAt) as HoursFromNewYear
            from {{schema}}.ShopOrders o
            where DATEDIFF(day, o.PlacedAt, CAST('2025-03-01T00:00:00' AS datetime2(7))) > 0
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The schema placeholder {{schema}} is written verbatim as the schema prefix of every table in the SQL text; no entity carries a table annotation because the entities are plain classes and the table is named only in the SQL.",
    "Column types are not given in the input; PlacedAt is assumed to be datetime2(7) in SQL Server, and the DATEDIFF/DATEADD expressions are written so that they also work for datetime.",
    "The Hibernate timestampdiff/timestampadd functions are translated to DATEDIFF/DATEADD, which is what Hibernate's SQL Server dialect emits; DATEDIFF counts boundaries crossed, and the argument order (start, end) is kept as in the JPQL.",
    "The JDBC timestamp literals {ts '...'} are translated to CAST('...T...' AS datetime2(7)) using the unambiguous ISO 8601 form, so the result does not depend on DATEFORMAT or language.",
    "FindResult returns List<dynamic> via connection.Query<dynamic>(sql).ToList(), with no parameters, so the method takes only the connection; the query class is named FindResultQuery because a class named FindResult would clash with the method name, and the file is named FindResult.cs.",
    "Nullable mapping of entity properties: primary keys and NOT NULL Integer columns are int; the nullable Integer column ParentDepartmentId is int?; nullable String Notes is string?; NOT NULL strings are string initialised to string.Empty; LocalDateTime is DateTime; BigDecimal is decimal; boolean is bool; int is int.",
    "The nested key classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are kept as public nested classes with Equals and GetHashCode overrides mirroring the Java equals/hashCode; Dapper does not use them.",
    "The IDENTITY generation of CustomerId is not expressed in C#, since the code performs no inserts and no generation is mapped by Dapper.",
    "The translated code does not use Hibernate's column nullability or unique constraints; these are assumed to be present in the existing tables as they are.",
    "The Dapper default of no column-name mapping is relied on only for the projection, whose aliases match the names required by the caller."
  ]
}
```