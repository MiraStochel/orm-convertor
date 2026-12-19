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

public static class FindPaginationWithBoundCountsQuery
{
    private const string Sql = @"
SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice
FROM {{schema}}.ShopOrderLines AS ol
ORDER BY ol.LineNumber ASC
OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY";

    public static List<ShopOrderLine> FindPaginationWithBoundCounts(IDbConnection connection, int skip, int take)
    {
        return connection.Query<ShopOrderLine>(Sql, new { skip, take }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each Java entity maps to one C# class with the same name, in namespace Shop, with one property per mapped column; the table is named by a TableAttribute with Schema = \"{{schema}}\" (System.ComponentModel.DataAnnotations.Schema), since Dapper itself does not read mapping attributes.",
    "Column names equal property names, so Dapper's default case-insensitive mapping fills the entity properties without extra configuration.",
    "Java Integer identifiers and non-nullable Integer/int columns are mapped to int; Java Integer columns without nullable = false (ShopDepartment.ParentDepartmentId) are mapped to int?; nullable String columns (Notes) are mapped to string?; non-nullable String columns are mapped to string initialised to string.Empty to keep nullable reference types warning-free.",
    "Java boolean becomes bool, LocalDateTime becomes DateTime, BigDecimal becomes decimal.",
    "The IdClass key classes nested in the Java entities are translated as plain nested public classes with int properties; Dapper does not need them for these queries, and they carry no equality logic.",
    "The JPQL 'select ol from ShopOrderLine ol order by ol.LineNumber asc limit :take offset :skip' is translated to T-SQL with OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY, because SQL Server requires an ORDER BY for OFFSET/FETCH and does not accept LIMIT.",
    "skip is the number of rows to skip and take is the maximum number of rows returned, matching the JPQL offset and limit semantics.",
    "The ORDER BY uses LineNumber only, as the source does; rows sharing a LineNumber across different orders have no defined relative order in either the source or the translation, so the order of such ties may differ.",
    "The query method is named FindPaginationWithBoundCounts as required; its enclosing static class is named FindPaginationWithBoundCountsQuery because a C# member cannot share the name of its enclosing type.",
    "The query file adds only the using directives Dapper and System.Data; the implicit usings System, System.Collections.Generic and System.Linq are relied on for List<T> and ToList().",
    "The query returns the entity type ShopOrderLine, so each row is read by property name into the entity, as the task requires for whole-entity results.",
    "The {{schema}} placeholder is written literally in the table annotations and in the SQL text, and is not replaced by the translation itself."
  ]
}
```