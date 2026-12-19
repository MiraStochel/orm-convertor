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

FILE: FindCorrelatedExistsOverThreeColumns.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCorrelatedExistsOverThreeColumnsQuery
{
    private const string Sql = """
        SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId], ol.[Description], ol.[Quantity], ol.[UnitPrice]
        FROM [{{schema}}].[ShopOrderLines] AS ol
        WHERE EXISTS (
            SELECT a.[AllocationId]
            FROM [{{schema}}].[ShopOrderLineAllocations] AS a
            WHERE a.[CompanyId] = ol.[CompanyId]
              AND a.[OrderId] = ol.[OrderId]
              AND a.[LineNumber] = ol.[LineNumber]
        )
        """;

    public static List<ShopOrderLine> FindCorrelatedExistsOverThreeColumns(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Dapper maps result columns to entity properties by name (case-insensitive), so each entity property is named exactly as its column; no Dapper-specific mapping configuration is needed.",
    "The [Table] attribute from System.ComponentModel.DataAnnotations.Schema is kept on each entity as a table annotation carrying the schema placeholder; Dapper does not read it, and the SQL text itself names the tables.",
    "Java types were mapped as: Integer and int to int (int? for the nullable ParentDepartmentId), String to string (string? for nullable Notes), BigDecimal to decimal, LocalDateTime to DateTime, boolean to bool; non-nullable string properties are initialised to string.Empty.",
    "The Java nested composite-key classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated: Dapper needs no key classes, and the composite keys are only described in the SQL schema.",
    "The JPQL EXISTS subquery selects a.AllocationId; the T-SQL uses the same selection, which does not change the result of EXISTS, and the outer query selects the seven columns of ShopOrderLines as the entity reads them.",
    "The JPQL 'select ol' returns whole ShopOrderLine entities, so the SQL projects exactly the seven columns of ShopOrderLines in the order the caller reads them; the row order is not compared, so no ORDER BY is added.",
    "The query has no parameters, so connection.Query<ShopOrderLine>(sql) is called without an argument object.",
    "The query class is named FindCorrelatedExistsOverThreeColumnsQuery, since the query method must carry the source query name and a class cannot share that name with its method in this layout.",
    "The SQL is held in a C# raw string literal with the schema placeholder written inside the bracketed schema name of every table reference.",
    "The Java entities' table names and column names are taken as given; the database tables are not created, altered or dropped by the translation."
  ]
}
```