FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

// Composite primary key: CompanyId, OrderId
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

// Composite primary key: CompanyId, OrderId, LineNumber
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

// Composite primary key: CompanyId, OrderId, LineNumber, AllocationId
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
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindFiltering.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindFilteringQueries
{
    public static List<ShopOrderLine> FindFiltering(IDbConnection connection)
    {
        const string sql = """
            SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Description], [Quantity], [UnitPrice]
            FROM [{{schema}}].[ShopOrderLines]
            WHERE ([Quantity] > 5 OR [UnitPrice] >= 100.5)
              AND [Description] IS NOT NULL
              AND NOT ([ProductId] = 3)
            """;

        return connection.Query<ShopOrderLine>(sql).ToList();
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
    "The {{schema}} placeholder is written as [{{schema}}] in the SQL and as Schema = \"{{schema}}\" in the Table attributes; after replacement the schema is the real schema name.",
    "Column names equal the property names of the entity classes, so Dapper maps the columns by name.",
    "The table annotations are kept as [Table] attributes for documentation; Dapper does not read them.",
    "The EF-only [PrimaryKey] attributes are dropped and the composite keys are recorded in comments, because Dapper does not use keys and the attribute belongs to Entity Framework Core.",
    "[Key] is kept on the single-key entities; it comes from System.ComponentModel.DataAnnotations and is not read by Dapper.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings; Dapper overwrites them when rows are read.",
    "The EF translation of ol.Description != null is assumed to be Description IS NOT NULL, and of !(ol.ProductId == 3) to NOT ([ProductId] = 3).",
    "The decimal literal 100.5m is written as the SQL literal 100.5; the query has no parameters, so connection.Query is called without an argument object.",
    "The non-nullable columns are assumed to be NOT NULL in the database, so the comparisons carry no NULL semantics that differ from EF Core.",
    "The query method returns the rows as a list (ToList on the buffered Dapper result); no ORDER BY is added, since the order of rows is not compared.",
    "The query class is named FindFilteringQueries because a class cannot have a member of the same name (CS0542).",
    "The query file keeps the input name FindFiltering.query.cs, which ends in .cs as the role requires.",
    "System, System.Collections.Generic and System.Linq are not repeated as using directives, because the caller supplies them as implicit usings."
  ]
}
```