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

FILE: FindResult.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        const string sql = @"SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice
FROM {{schema}}.ShopOrderLines AS ol
WHERE EXISTS (SELECT 1 FROM {{schema}}.ShopOrderLineAllocations AS a WHERE a.CompanyId = ol.CompanyId AND a.OrderId = ol.OrderId AND a.LineNumber = ol.LineNumber)";

        return connection.Query<ShopOrderLine>(sql).ToList();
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
    "Dapper needs no mapping attributes, so the Table attribute with Schema = \"{{schema}}\" on each entity is informational only; Dapper ignores it and the SQL text carries the schema.",
    "Java Integer and boolean/int columns map to int and bool; Java Integer fields that are not marked nullable (primary keys and nullable=false columns) map to non-nullable int; the only nullable mappings are Notes (string?), ParentDepartmentId (int?) and the reference types that are nullable in the input.",
    "Non-nullable Java String columns (Name, Description, ProductName, Sku) map to string initialised to string.Empty so that nullable reference types produce no warning; Dapper assigns null without checks, so a database NULL would not throw.",
    "LocalDateTime maps to DateTime and BigDecimal maps to decimal; the SQL Server column types are assumed to be datetime2 and decimal, and the values are read as stored (the process runs in UTC).",
    "Dapper matches columns to properties case-insensitively with default settings; the SQL column aliases equal the property names, so no alias or mapping is needed.",
    "The JPQL select of ShopOrderLine with an EXISTS subquery is translated to T-SQL EXISTS with SELECT 1 in the subquery; the subquery's selected AllocationId has no effect on the result, so the rows match.",
    "The query has no parameters, so FindResult takes only the IDbConnection; the rows are returned as ShopOrderLine entities and the column order in the SELECT list follows the order given in the task.",
    "The composite-key nested classes CustomerOrderId, OrderLineId and OrderLineAllocationId have no counterpart in Dapper and are omitted; the composite keys are expressed only by the SQL and are not enforced by the mapping.",
    "Entity classes for ShopCustomer, ShopOrder, ShopProduct, ShopDepartment, ShopProductLink and ShopOrderLineAllocation are translated although only FindResult is run by the caller; the FindResult query file is named FindResult.cs and its class FindResultQuery, with the method named FindResult as required.",
    "No explicit using directives for System.Collections.Generic or System.Linq are written, because the caller supplies them as implicit usings; System.ComponentModel.DataAnnotations.Schema is written in the entity files because the Table attribute needs it.",
    "The query does not use ORDER BY, so the order of rows is unspecified, as in the source; the caller does not compare order."
  ]
}
```