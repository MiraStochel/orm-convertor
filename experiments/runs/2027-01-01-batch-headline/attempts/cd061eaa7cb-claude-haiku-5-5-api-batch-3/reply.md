FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    public int CustomerId { get; set; }
    public string Name { get; set; }
    public string? Notes { get; set; }
}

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

// Composite primary key: CompanyId, OrderId, LineNumber
[Table("ShopOrderLines", Schema = "{{schema}}")]
public class ShopOrderLine
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public string Description { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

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

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public string Sku { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; }
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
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
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.LineNumber AS LineNumber,
                   CASE WHEN EXISTS (
                       SELECT 1
                       FROM {{schema}}.ShopOrderLineAllocations AS a
                       WHERE a.CompanyId = ol.CompanyId
                         AND a.OrderId = ol.OrderId
                         AND a.LineNumber = ol.LineNumber
                   ) THEN 1 ELSE 0 END AS IsAllocated
            FROM {{schema}}.ShopOrderLines AS ol
            WHERE ol.Quantity > 1
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic model; exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All entity classes from Shop.cs are kept in one entity file named Shop.cs, with the namespace Shop and the [Table] annotations written with the {{schema}} placeholder.",
    "The EF Core [PrimaryKey] attributes are dropped because Dapper and the build do not reference Microsoft.EntityFrameworkCore; the composite keys are recorded as comments. The [Key] attributes and the System.ComponentModel.DataAnnotations usings are kept.",
    "Non-nullable string properties are kept as in the input; with nullable reference types enabled they produce CS8618 warnings only, not errors.",
    "The query class is named FindResultQuery because a class named FindResult cannot hold a method named FindResult; the method name FindResult is kept as the query name.",
    "FindResult returns List<dynamic> from connection.Query<dynamic>(sql), with the column aliases LineNumber and IsAllocated as the caller reads them.",
    "The EF Any(...) subquery is translated to CASE WHEN EXISTS (...) THEN 1 ELSE 0 END, giving an int column IsAllocated with values 1 or 0, as the source ternary does.",
    "The filter ol.Quantity > 1 is applied in the WHERE clause exactly as in the source query; no ordering is added because the caller does not compare row order.",
    "The {{schema}} placeholder is written without square brackets in the SQL text, as a plain schema prefix before each table name.",
    "No transaction, connection handling, or parameters are added; the query takes only the connection, as the caller specifies.",
    "Entity classes are not used by the query method; the projection is read as dynamic rows, as the caller specifies."
  ]
}
```