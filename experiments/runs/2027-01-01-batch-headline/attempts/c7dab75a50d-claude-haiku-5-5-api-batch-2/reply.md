FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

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

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}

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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = """
        SELECT [ol].[CompanyId], [ol].[OrderId], [ol].[LineNumber], [ol].[ProductId],
               [ol].[Description], [ol].[Quantity], [ol].[UnitPrice]
        FROM [{{schema}}].[ShopOrderLines] AS [ol]
        WHERE [ol].[ProductId] IN @ids
        """;

    public static List<ShopOrderLine> FindResult(IDbConnection connection, IEnumerable<int> ids)
    {
        return connection.Query<ShopOrderLine>(Sql, new { ids }).ToList();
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
    "Shop.hbm.xml has no Dapper counterpart and the allowed roles are only CSharpEntity and CSharpQuery, so no mapping file is produced. Its information is carried by the entity classes (property types, nullability, Table attributes) and by the SQL text (table and column names, schema).",
    "All entity classes of Shop.cs are kept in one file, Shop.cs, in namespace Shop, with the names and property names of the input.",
    "The virtual modifiers of the NHibernate entities are dropped, since Dapper needs no proxies; the properties keep getters and setters.",
    "Non-nullable string properties are initialized to string.Empty to avoid nullable-reference warnings; nullable ones (Notes, Notes of ShopOrderLineAllocation) are string?.",
    "[Table(name, Schema = \"{{schema}}\")] attributes from System.ComponentModel.DataAnnotations.Schema are informational only; Dapper does not read them. They come from the shared framework and need no package.",
    "The HQL 'from ShopOrderLine ol where ol.ProductId in (:ids)' is translated to an explicit SELECT of the seven columns of [{{schema}}].[ShopOrderLines] with alias ol and a WHERE clause using Dapper list expansion 'IN @ids'.",
    "Dapper's list expansion is relied on for the IN list; an empty ids list makes Dapper emit a never-true condition, so no rows are returned, which matches the semantics of the HQL.",
    "The query class is named FindResultQuery and the method FindResult, because C# does not allow a member with the name of its enclosing type.",
    "The parameter ids is typed IEnumerable<int> (a list of integers passed as List<int> is accepted); the anonymous parameter object is new { ids }.",
    "The method returns List<ShopOrderLine> because the query returns whole entities; columns map to properties by exact (case-insensitive) name, as the column names equal the property names.",
    "The session and database defaults stated in the message are assumed; the decimal columns DECIMAL(18,4) map to decimal with their scale preserved, and DATETIME2(3) maps to DateTime in the entity without needing any special handling in this query.",
    "No tool, search, file access or other context was used by the interface for this answer."
  ]
}
```