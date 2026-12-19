FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    public int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    public string Name { get; set; } = string.Empty;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    public int LinkId { get; set; }

    public int FromProductId { get; set; }

    public int ToProductId { get; set; }
}
```

FILE: FindPaginationWithBoundCounts.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaginationWithBoundCountsQuery
{
    private const string sql = """
        SELECT [ol].[CompanyId], [ol].[OrderId], [ol].[LineNumber], [ol].[ProductId],
               [ol].[Description], [ol].[Quantity], [ol].[UnitPrice]
        FROM [{{schema}}].[ShopOrderLines] AS [ol]
        ORDER BY [ol].[LineNumber] ASC, [ol].[CompanyId] ASC, [ol].[OrderId] ASC
        OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY
        """;

    public static List<ShopOrderLine> FindPaginationWithBoundCounts(IDbConnection connection, int skip, int take)
    {
        return connection.Query<ShopOrderLine>(sql, new { skip, take }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, a model by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The JPQL 'limit :take offset :skip' is translated to T-SQL 'OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY': skip is the number of rows to skip and take the maximum number of rows returned, as in Hibernate's limit/offset.",
    "The source ORDER BY uses only LineNumber, which leaves the order among equal LineNumber values undefined. The translation adds CompanyId and OrderId as tie-breakers (ORDER BY LineNumber, CompanyId, OrderId). Together with LineNumber in the primary key, this makes the order total and deterministic, so the row order can be compared.",
    "The query class is named FindPaginationWithBoundCountsQuery because a C# member cannot have the same name as its enclosing type; the public method keeps the name FindPaginationWithBoundCounts. The file name is FindPaginationWithBoundCounts.cs.",
    "The query selects the explicit column list of ShopOrderLines in the order given by the caller's field list, and Dapper maps the columns to the entity properties by name.",
    "Column-to-type mapping: NOT NULL INT is int; nullable INT is int?; NVARCHAR and VARCHAR are string, with non-nullable strings initialized to string.Empty and nullable ones as string?; DECIMAL(18,4) is decimal; BIT is bool; DATETIME2(3) is DateTime. Java Integer is mapped to int because the columns are NOT NULL, and Java boolean is mapped to bool.",
    "Each entity class carries a System.ComponentModel.DataAnnotations.Schema.TableAttribute with the schema '{{schema}}' as the schema annotation. Dapper ignores this attribute; it only records the mapping.",
    "The Java IdClass nested classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are translated as public nested classes with Equals and GetHashCode overrides. No query uses them, because Dapper does not need composite key classes.",
    "The JPA model has no associations, so no navigation properties or foreign-key relations are translated; the foreign keys in the database are not used by the queries.",
    "The method returns the rows as List<ShopOrderLine> via Dapper's Query<ShopOrderLine> and ToList(), with no paging applied in C#; paging is done in SQL.",
    "No DISTINCT, no filtering and no extra columns are added, so the query returns every row of ShopOrderLines in the requested page, just as the source entity query does."
  ]
}
```