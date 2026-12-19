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
using Dapper;
using System.Data;

namespace Shop;

public static class FindPaginationWithBoundCountsQueries
{
    public static List<ShopOrderLine> FindPaginationWithBoundCounts(IDbConnection connection, int skip, int take)
    {
        const string sql = """
            SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Description], [Quantity], [UnitPrice]
            FROM [{{schema}}].[ShopOrderLines]
            ORDER BY [LineNumber] ASC
            OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY
            """;

        return connection.Query<ShopOrderLine>(sql, new { skip, take }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The JPQL query select ol from ShopOrderLine ol order by ol.LineNumber asc limit :take offset :skip is translated to T-SQL ORDER BY LineNumber ASC with OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY, since limit is the page size and offset is the number of skipped rows.",
    "The ordering keeps only LineNumber, as the source does. Rows with equal LineNumber (in different orders or companies) have no defined order in SQL Server, so their relative order may differ from the Hibernate result; no tie-breaker was added so that the query stays the same as the source.",
    "The query selects the seven columns of ShopOrderLines, which are exactly the mapped columns of the entity, so the whole entity is returned.",
    "Dapper matches the anonymous parameter object new { skip, take } to @skip and @take, and matches result columns to properties by name without regard to case.",
    "take must be at least 1 and skip must not be negative, because SQL Server rejects a FETCH NEXT 0 ROWS clause and a negative OFFSET. The caller is assumed to pass valid values.",
    "Java Integer and int map to C# int, except nullable columns (ParentDepartmentId, Notes) which map to int? or string?. Non-nullable string properties are initialised to string.Empty to satisfy nullable reference types. boolean maps to bool, BigDecimal to decimal, LocalDateTime to DateTime.",
    "The entity properties keep the names of the Java fields, which are the column names.",
    "The Java composite-key classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are translated as nested public classes with plain properties. Their equals and hashCode members are omitted because Dapper does not use them, and the key attributes are omitted because Dapper needs no key metadata.",
    "The [Table] attribute from System.ComponentModel.DataAnnotations.Schema is part of the .NET shared framework, not a package, and carries the {{schema}} placeholder as the table schema. It has no effect on Dapper.",
    "The query class is named FindPaginationWithBoundCountsQueries because a method cannot have the same name as its enclosing class in C#.",
    "The SQL uses bracketed identifiers, and {{schema}} is placed inside the brackets of the schema name.",
    "The connection is neither opened nor closed by the method; this is the caller's responsibility."
  ]
}
```