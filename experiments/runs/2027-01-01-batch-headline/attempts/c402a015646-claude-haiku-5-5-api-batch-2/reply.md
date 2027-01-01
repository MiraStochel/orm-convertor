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
        SELECT p.[ProductId] AS [ProductId],
               ROUND(p.[UnitPrice], 0) AS [RoundedPrice],
               SQRT(p.[UnitPrice]) AS [PriceRoot]
        FROM [{{schema}}].[ShopProducts] AS p
        WHERE ROUND(p.[UnitPrice], 0) > 50
        """;

    public static List<dynamic> FindResult(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql, new { }).ToList();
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
    "The NHibernate 'virtual' modifiers are dropped; Dapper needs no proxies, so the entity properties are plain public getters and setters.",
    "All seven entity classes from Shop.cs are kept in one entity file named Shop.cs, with their original names and namespace Shop.",
    "Each entity carries a [Table] attribute with the table name and Schema = \"{{schema}}\", taken from the hbm.xml mapping.",
    "Shop.hbm.xml is not turned into a file: its table and column mappings are expressed by the [Table] attributes and by property names that equal the column names, which Dapper maps by default. Composite keys and generators have no Dapper counterpart and are not translated.",
    "Non-nullable string properties are initialised to string.Empty only to avoid nullable-reference warnings; this does not change mapping.",
    "The NHibernate type AnsiString for Sku (VARCHAR(32)) is mapped to a C# string, which Dapper reads from VARCHAR columns.",
    "DECIMAL(18,4) columns map to C# decimal, and DATETIME2(3) maps to DateTime, as in the NHibernate mappings.",
    "The HQL round(x, 0) is translated to T-SQL ROUND(x, 0), which keeps the decimal(18,4) type and rounds half away from zero, as NHibernate's SQL does.",
    "The HQL sqrt(x) is translated to T-SQL SQRT(x); SQL Server converts the decimal argument to float, so PriceRoot arrives as a double. SQRT of a negative price would raise an error in both the source and the translation.",
    "The HQL query has no parameters; the integer literal 50 is kept as it is.",
    "FindResult returns List<dynamic> built by connection.Query<dynamic>(sql, new { }).ToList(); the column aliases ProductId, RoundedPrice and PriceRoot are the names of the dynamic fields.",
    "The query method is named FindResult and sits in the static class FindResultQuery, since the class name must not clash with the method name; the file is FindResult.cs."
  ]
}
```