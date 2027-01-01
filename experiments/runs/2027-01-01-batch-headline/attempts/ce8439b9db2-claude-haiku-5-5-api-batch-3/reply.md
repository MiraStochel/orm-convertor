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
using System;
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
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    public static List<ShopOrderLine> FindResult(IDbConnection connection, int extra)
    {
        const string sql = @"
SELECT [ol].[CompanyId], [ol].[OrderId], [ol].[LineNumber], [ol].[ProductId],
       [ol].[Description], [ol].[Quantity], [ol].[UnitPrice]
FROM [{{schema}}].[ShopOrderLines] AS [ol]
WHERE [ol].[ProductId] IN (1, 2, @extra);";

        return connection.Query<ShopOrderLine>(sql, new { extra }).ToList();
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
    "Shop.hbm.xml has no file of its own: Dapper needs no mapping file and the build admits no configuration. Its table and schema mapping is carried by a System.ComponentModel.DataAnnotations.Schema.TableAttribute on each entity class, with Schema set to {{schema}}; its key and column mapping is carried by the property names, which match the column names.",
    "Each entity class is in its own file, named after the class; the entity files use only the BCL attribute namespace System.ComponentModel.DataAnnotations.Schema and System where DateTime is used.",
    "The virtual modifiers of the source entities are dropped, since Dapper and plain classes need no proxies.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings; the NOT NULL columns never return null, so the values Dapper sets are unchanged. Nullable columns map to string? and int? as in the source.",
    "The query class is named FindResultQuery, so that its public static method can be named FindResult as the source query is named; the file is FindResult.cs.",
    "The HQL 'from ShopOrderLine ol where ol.ProductId in (1, 2, :extra)' is translated to a T-SQL SELECT over [{{schema}}].[ShopOrderLines] with an alias, listing the seven columns in the order given by the caller, with the literals 1 and 2 kept and :extra turned into @extra.",
    "The method returns List<ShopOrderLine>, materialised with ToList() from Dapper's lazily enumerated result; the SQL text is a verbatim string literal without interpolation, so {{schema}} is written literally for replacement.",
    "No composite-key or ordering clause is added, since the order of rows is not compared and the source HQL has no order by."
  ]
}
```