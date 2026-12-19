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
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    [Key, Column(Order = 0)]
    public int CompanyId { get; set; }
    [Key, Column(Order = 1)]
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}
```
FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
public class ShopOrderLine
{
    [Key, Column(Order = 0)]
    public int CompanyId { get; set; }
    [Key, Column(Order = 1)]
    public int OrderId { get; set; }
    [Key, Column(Order = 2)]
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
```
FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
public class ShopOrderLineAllocation
{
    [Key, Column(Order = 0)]
    public int CompanyId { get; set; }
    [Key, Column(Order = 1)]
    public int OrderId { get; set; }
    [Key, Column(Order = 2)]
    public int LineNumber { get; set; }
    [Key, Column(Order = 3)]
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
FILE: FindGroupingOverAGroupedResult.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindGroupingOverAGroupedResultQuery
{
    public static List<dynamic> FindGroupingOverAGroupedResult(IDbConnection connection)
    {
        const string sql = @"
SELECT x.Lines AS Lines, COUNT(*) AS Orders
FROM (
    SELECT ol.CompanyId, ol.OrderId, COUNT(*) AS Lines
    FROM [{{schema}}].[ShopOrderLines] AS ol
    GROUP BY ol.CompanyId, ol.OrderId
) AS x
WHERE x.CompanyId > 1
GROUP BY x.Lines;";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```
REPORT:
```json
{
  "model": "Claude (Anthropic); the exact model version is not verifiable from within this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each entity class is written to its own file; the Table attributes keep Schema = \"{{schema}}\" and Column(Order) attributes are kept from the DataAnnotations namespace for composite keys, since Dapper ignores them and they need no EF package.",
    "The EF [PrimaryKey] attribute is dropped because it belongs to Microsoft.EntityFrameworkCore, which is not referenced; composite keys are marked with [Key] and [Column(Order = n)] instead.",
    "Non-nullable string properties are initialized to string.Empty to avoid nullable-reference warnings; the database columns are NOT NULL, so no value changes.",
    "The EF query is translated as an inner derived table: group ShopOrderLines by (CompanyId, OrderId) and count lines, filter CompanyId > 1 on that derived table, then group by the line count and count the orders. The result columns are Lines and Orders, both int from COUNT(*).",
    "The query is a projection, so the method returns List<dynamic> and needs no entity class; the static class is named FindGroupingOverAGroupedResultQuery because a member cannot share its enclosing type's name.",
    "The method takes only the connection, since the source query has no parameters, and Dapper's Query<dynamic> is called without an anonymous parameter object.",
    "The connection is assumed to be open when passed in; the translation does not open or close it.",
    "The translation assumes the ShopOrderLines table is read directly by its own schema-qualified name in the SQL text, with no other tables involved."
  ]
}
```