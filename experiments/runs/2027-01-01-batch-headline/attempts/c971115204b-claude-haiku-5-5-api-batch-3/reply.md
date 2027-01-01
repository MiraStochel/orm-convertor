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
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = @"
SELECT p.ProductId AS ProductId,
       ROUND(p.UnitPrice, 0) AS RoundedPrice,
       SQRT(p.UnitPrice) AS PriceRoot
FROM {{schema}}.ShopProducts AS p
WHERE ROUND(p.UnitPrice, 0) > 50";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not certain)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The HQL round(p.UnitPrice, 0) maps to T-SQL ROUND(p.UnitPrice, 0), which rounds half away from zero, as NHibernate's round does on SQL Server.",
    "The HQL sqrt maps to T-SQL SQRT, which takes float; the decimal argument is implicitly converted and the result is a float, read by Dapper as double, as NHibernate types sqrt as Double.",
    "The HQL filter round(p.UnitPrice, 0) > 50 is kept as ROUND(p.UnitPrice, 0) > 50 in the WHERE clause; the SQRT projection is only evaluated on rows that pass the filter, so it never sees a negative price.",
    "The table ShopProducts is written as {{schema}}.ShopProducts, and its column names equal the property names, so no column aliasing beyond the three projected names is needed.",
    "FindResult takes only the IDbConnection, since the HQL has no parameters.",
    "The query method lives in a public static class named FindResultQuery, because the input names only the query and not the class; the method is FindResult, returning List<dynamic>.",
    "Query<dynamic> returns dynamic rows whose column names are the aliases ProductId, RoundedPrice and PriceRoot; the rows are materialized with ToList, which uses the implicit System.Linq import.",
    "Each entity class is in its own file, with the same name as the class, in the file-scoped namespace Shop.",
    "The virtual modifiers are dropped, since Dapper does not need proxies; the entities are plain classes.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; nullable columns (Notes, ParentDepartmentId) keep nullable types.",
    "Each entity carries a Table attribute from System.ComponentModel.DataAnnotations.Schema naming the table and the {{schema}} placeholder; Dapper does not read it. Composite and single keys are not annotated, as Dapper does not need them.",
    "The ShopOrder file keeps 'using System;' for DateTime; this duplicates the caller's implicit using and is harmless.",
    "Sku, mapped as AnsiString in the input, is typed as string, which Dapper maps from varchar without a type handler."
  ]
}
```