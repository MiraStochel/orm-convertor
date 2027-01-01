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
    private const string FindResultSql =
        "SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Description], [Quantity], [UnitPrice] " +
        "FROM [{{schema}}].[ShopOrderLines] " +
        "WHERE [ProductId] IN @ids";

    public static List<ShopOrderLine> FindResult(IDbConnection connection, List<int> ids)
    {
        return connection.Query<ShopOrderLine>(FindResultSql, new { ids }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The JPQL query FindResult (select ol from ShopOrderLine ol where ol.ProductId in :ids) is translated to a T-SQL SELECT over [{{schema}}].[ShopOrderLines] with an explicit column list, filtered by [ProductId] IN @ids; no DISTINCT or ordering is added, since the JPQL has none and the order of rows is not compared.",
    "The parameter ids is a List<int>; Dapper expands it into an IN list. An empty list makes Dapper emit a query that returns no rows, which matches the JPQL IN with an empty collection.",
    "The query method cannot share the name of its class (C# forbids a member with the enclosing type's name), so the static class is named FindResultQuery and the method is FindResult, as the method name given by the task requires.",
    "Each entity class is plain, with get/set auto-properties named after the columns, and carries a TableAttribute from System.ComponentModel.DataAnnotations.Schema with the placeholder {{schema}}, so the schema is written in a mapping attribute as the input did. Dapper's core query mapping ignores this attribute.",
    "Java Integer columns that are NOT NULL map to int; nullable columns map to int? (ParentDepartmentId) or string? (Notes). Java primitive int and boolean map to int and bool, Java String to string, Java BigDecimal to decimal, and Java LocalDateTime to DateTime.",
    "Non-nullable string properties are initialised to string.Empty to satisfy nullable reference types; this does not change the values read from the database, since NOT NULL columns always supply a value.",
    "Dapper maps columns to properties by exact case-insensitive name, with MatchNamesWithUnderscores off; all column names equal the property names, so no alias or type-map configuration is needed.",
    "The entity classes carry no key attributes: Dapper does not need them for reading, and the composite keys of the input are not used by any query here.",
    "DATETIME2(3) values are read as DateTime without conversion; the server and process run in UTC, so no time-zone adjustment is applied.",
    "The ShopOrderLine rows returned by the query are unique by their primary key (CompanyId, OrderId, LineNumber), so the row set equals the set of entities Hibernate would return."
  ]
}
```