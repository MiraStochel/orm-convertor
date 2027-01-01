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

FILE: FindResultQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = """
        SELECT ol.[Description] AS [Text], o.[CustomerId] AS [CustomerId]
        FROM [{{schema}}].[ShopOrderLines] AS ol
        INNER JOIN [{{schema}}].[ShopOrders] AS o
            ON o.[CompanyId] = ol.[CompanyId] AND o.[OrderId] = ol.[OrderId]
        WHERE o.[CustomerId] > 0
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
  "model": "Claude, made by Anthropic (exact model version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each input class becomes its own entity file in namespace Shop; the NHibernate 'virtual' modifiers are dropped because Dapper needs no proxies.",
    "The hbm.xml mapping has no Dapper equivalent, so its table and schema information is carried by [Table(..., Schema = \"{{schema}}\")] attributes from System.ComponentModel.DataAnnotations.Schema (part of the .NET 10 shared framework, no package needed). Dapper itself does not read these attributes; the SQL text names the tables explicitly.",
    "Non-nullable reference properties are initialised to string.Empty to avoid nullable warnings; nullable columns (Notes, ParentDepartmentId) use string? and int?.",
    "Columns map to properties by name; Dapper's default case-insensitive matching is relied on, and the aliases in the SQL match the property names exactly.",
    "The HQL implicit cross join with equality conditions in the WHERE clause is written as an INNER JOIN with the same ON conditions; the result rows are the same.",
    "The HQL aliases Text and CustomerId become column aliases [Text] and [CustomerId], so the dynamic rows expose the names the caller reads.",
    "The query class is named FindResultQuery because a class cannot share the name of its own method; the method is FindResult, taking only IDbConnection, as the caller specifies.",
    "Using directives for System, System.Collections.Generic and System.Linq are left to the caller's implicit usings; the query file adds only Dapper and System.Data.",
    "The query uses no parameters, so no anonymous parameter object is passed to Dapper.",
    "Query<dynamic> followed by ToList() produces a List<dynamic> whose rows are Dapper's dynamic rows with the columns Text and CustomerId.",
    "The .cs file names follow the class or query names; the role is given in the FILE lines as required."
  ]
}
```