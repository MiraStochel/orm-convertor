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

public static class FindResultQueries
{
    private const string Sql = @"SELECT p.ProductName, p.UnitPrice
FROM {{schema}}.ShopProducts AS p
WHERE p.ProductId IN (
    SELECT ol.ProductId FROM {{schema}}.ShopOrderLines AS ol WHERE ol.Quantity > 5
    UNION
    SELECT l.ToProductId FROM {{schema}}.ShopProductLinks AS l WHERE l.FromProductId = 4)";

    public static List<dynamic> FindResult(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, an Anthropic model (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The {{schema}} placeholder is written as the schema of every table: in the Table attribute of each entity class and in the SQL text of the query, as {{schema}}.TableName without brackets.",
    "Table attributes use System.ComponentModel.DataAnnotations.Schema.TableAttribute. Dapper does not read them; they only carry the schema and table names of the input.",
    "Dapper maps columns to properties by name with default settings, so the entity properties are named exactly after the columns and need no column attributes.",
    "The JPA composite-key classes (IdClass) are not translated. Dapper needs no key declaration, and the entities carry the same columns as the source, so the composite keys are represented only by their columns.",
    "Java Integer primary-key fields become int; Java Integer fields without nullable=false become int? (ParentDepartmentId) or are string? (Notes); String fields with nullable=false become string with an empty default.",
    "BigDecimal maps to decimal, LocalDateTime to DateTime, and primitive int and boolean to int and bool. The SQL Server column types are assumed to be compatible with these .NET types (for example datetime2 for PlacedAt and decimal for UnitPrice).",
    "The primary-key columns are assumed NOT NULL in the database, so they are typed as non-nullable int.",
    "The JPQL query is translated to T-SQL with IN over a subquery that is a UNION of two SELECTs; the join-free form keeps the source semantics. UNION removes duplicates, which does not change the IN result. ProductId and ToProductId are non-nullable in the Java mapping, so no NULL handling is needed.",
    "The FindResult query takes no parameters, so no anonymous parameter object is passed to Dapper. The method returns List<dynamic> with the columns ProductName and UnitPrice, as required for a projection.",
    "The class holding the query method is named FindResultQueries, because a member cannot have the same name as its enclosing type.",
    "The output file names end in .cs, as required for both roles."
  ]
}
```