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
    [Key]
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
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

FILE: FindCaseOverExistsInAProjection.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCaseOverExistsInAProjectionQuery
{
    private const string Sql = """
        SELECT ol.LineNumber AS LineNumber,
               CASE WHEN EXISTS (
                   SELECT 1
                   FROM {{schema}}.ShopOrderLineAllocations AS a
                   WHERE a.CompanyId = ol.CompanyId
                     AND a.OrderId = ol.OrderId
                     AND a.LineNumber = ol.LineNumber)
               THEN 1 ELSE 0 END AS IsAllocated
        FROM {{schema}}.ShopOrderLines AS ol
        WHERE ol.Quantity > 1
        """;

    public static List<dynamic> FindCaseOverExistsInAProjection(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), model version not stated",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The EF query selects rows of ShopOrderLines with Quantity > 1 and, per row, LineNumber and IsAllocated, where IsAllocated is 1 if a ShopOrderLineAllocations row exists with the same CompanyId, OrderId and LineNumber, otherwise 0. It is translated to one T-SQL statement using a correlated EXISTS inside a CASE expression, which yields int values 1 and 0 as the EF query does.",
    "The query has no parameters, so the method takes only the IDbConnection, as the call specification requires.",
    "The query method returns List<dynamic> from connection.Query(sql), since the query returns a projection with the columns LineNumber and IsAllocated.",
    "The query class is named FindCaseOverExistsInAProjectionQuery, because a class cannot share the name of a member it contains; the method keeps the name FindCaseOverExistsInAProjection.",
    "The SQL is held in a raw string literal, so the {{schema}} placeholder is written literally in every table reference and is replaced before compilation.",
    "The [Table] attributes with the {{schema}} placeholder are kept as annotations on the entity classes; they are plain System.ComponentModel.DataAnnotations(.Schema) attributes and need no EF Core package.",
    "The EF Core [PrimaryKey] attributes are dropped, because they belong to Microsoft.EntityFrameworkCore, which is not an allowed package; Dapper does not need them, and the composite keys are not used by the translated query.",
    "The [Key] attributes are kept on single-key entities as plain DataAnnotations; they have no effect on Dapper.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; this does not change the mapped columns.",
    "The entity file Shop.cs keeps all entity classes in one file, as the input does, and the query file is named FindCaseOverExistsInAProjection.query.cs as the input names it.",
    "No ordering is added, because the order of rows is not compared.",
    "The caller supplies and manages the open connection and any transaction; the method does not open, close or dispose the connection."
  ]
}
```