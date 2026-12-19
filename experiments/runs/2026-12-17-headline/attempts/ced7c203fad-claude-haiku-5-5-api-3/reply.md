FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int? CustomerId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrder
{
    public int? CompanyId { get; set; }

    public int? OrderId { get; set; }

    public int? CustomerId { get; set; }

    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }

    public class CustomerOrderId
    {
        public int? CompanyId { get; set; }

        public int? OrderId { get; set; }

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
    public int? CompanyId { get; set; }

    public int? OrderId { get; set; }

    public int? LineNumber { get; set; }

    public int? ProductId { get; set; }

    public string Description { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public class OrderLineId
    {
        public int? CompanyId { get; set; }

        public int? OrderId { get; set; }

        public int? LineNumber { get; set; }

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
    public int? CompanyId { get; set; }

    public int? OrderId { get; set; }

    public int? LineNumber { get; set; }

    public int? AllocationId { get; set; }

    public int AllocatedQuantity { get; set; }

    public string? Notes { get; set; }

    public class OrderLineAllocationId
    {
        public int? CompanyId { get; set; }

        public int? OrderId { get; set; }

        public int? LineNumber { get; set; }

        public int? AllocationId { get; set; }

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
    public int? ProductId { get; set; }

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
    public int? DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    public string Name { get; set; } = string.Empty;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProductLink
{
    public int? LinkId { get; set; }

    public int? FromProductId { get; set; }

    public int? ToProductId { get; set; }
}
```

FILE: FindPaginationWithBoundCounts.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindPaginationWithBoundCountsQueries
{
    public static List<ShopOrderLine> FindPaginationWithBoundCounts(IDbConnection connection, int skip, int take)
    {
        string sql = "SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Description], [Quantity], [UnitPrice] "
            + "FROM [{{schema}}].[ShopOrderLines] "
            + "ORDER BY [LineNumber] ASC "
            + "OFFSET @skip ROWS";

        if (take > 0)
        {
            sql += " FETCH NEXT @take ROWS ONLY";
        }

        return connection.Query<ShopOrderLine>(sql, new { skip = Math.Max(skip, 0), take }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Java Integer columns are mapped to C# int? (the Java types are nullable boxed integers); Java primitive int to int; boolean to bool; BigDecimal to decimal; LocalDateTime to DateTime.",
    "Java String with nullable=false is mapped to string initialised to string.Empty; a nullable String is mapped to string?.",
    "The nested IdClass types (CustomerOrderId, OrderLineId, OrderLineAllocationId) are translated as public nested classes inside their entity files with Equals and GetHashCode overrides. They are not used by Dapper, which has no key concept, and are not Serializable.",
    "The entity classes carry no table or column attributes. The {{schema}} placeholder is written only in the SQL text, where the query reads the ShopOrderLines table.",
    "The JPQL query 'select ol from ShopOrderLine ol order by ol.LineNumber asc limit :take offset :skip' is translated to T-SQL: SELECT of the seven columns FROM [{{schema}}].[ShopOrderLines] ORDER BY [LineNumber] ASC OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY. OFFSET/FETCH is the SQL Server 2012+ form and requires the ORDER BY, which is present.",
    "The query class is named FindPaginationWithBoundCountsQueries, not FindPaginationWithBoundCounts, because a C# method may not share the name of its enclosing class (CS0542). The method keeps the name and signature FindPaginationWithBoundCounts(IDbConnection connection, int skip, int take).",
    "Hibernate treats a maximum-results value of 0 or less as no limit, so when take is not greater than 0 the FETCH clause is omitted. A negative skip is clamped to 0, since Hibernate ignores a first-result offset that is not positive.",
    "The ORDER BY uses LineNumber only, as the JPQL does. Rows with equal LineNumber (across different orders and companies) have no defined relative order, so the order among them is unspecified in both the source and the translation.",
    "Dapper maps result columns to properties by name, case-insensitively; the SELECT list uses the column names directly, so no aliases are needed.",
    "The query file has no using for System.Collections.Generic or System.Linq, since those are implicit usings of the caller; Math and List are resolved from them.",
    "No database driver, connection string or repository class is included, as the task requires."
  ]
}
```