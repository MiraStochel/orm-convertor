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
using System;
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
    private const string Sql = """
        SELECT ol.[Description] AS [Text], o.[CustomerId] AS [CustomerId]
        FROM [{{schema}}].[ShopOrderLines] AS ol, [{{schema}}].[ShopOrders] AS o
        WHERE o.[CompanyId] = ol.[CompanyId] AND o.[OrderId] = ol.[OrderId] AND o.[CustomerId] > 0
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
  "model": "Claude (Anthropic); exact model version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "One entity file per input class; the entities are named, typed and spelled as in the input.",
    "The Table attribute (System.ComponentModel.DataAnnotations.Schema, part of the .NET 10 shared framework) names each table with schema {{schema}}; Dapper does not read it, so mapping is by property name to column name.",
    "The 'virtual' modifiers were dropped because Dapper does not need NHibernate proxies.",
    "Non-nullable string properties are initialised to string.Empty so that the file compiles without CS8618 warnings under nullable reference types; Dapper overwrites them from the result row.",
    "Composite keys are not expressed as attributes; Dapper needs no key declaration for reads.",
    "The HQL implicit join (from two entities with equality conditions on CompanyId and OrderId in the where clause) is an inner join; it is written as a comma-separated FROM with the same WHERE conditions, so the row set is the same.",
    "Table and column names are bracketed in the SQL, so the alias 'Text' and the identifier 'Description' are accepted by T-SQL.",
    "The query has no parameters, so no parameter object is passed to Dapper.",
    "Query<dynamic> yields Dapper's dynamic rows whose column names are Text and CustomerId; the rows are materialised with ToList() into List<dynamic>.",
    "The query class is named FindResultQuery, since the method name FindResult is already used for the method itself.",
    "Column types (string for Sku and other text columns, decimal for UnitPrice, DateTime for PlacedAt, int? for ParentDepartmentId, string? for nullable Notes) are taken from the NHibernate mapping types and assumed to match the database columns under the default Dapper type handling.",
    "The SQL text uses the placeholder {{schema}} inside brackets, so that the replaced schema name is quoted correctly."
  ]
}
```