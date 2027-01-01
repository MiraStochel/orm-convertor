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

FILE: FindResult.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT g.Lines, COUNT(*) AS Orders
            FROM (
                SELECT ol.CompanyId, ol.OrderId, COUNT(*) AS Lines
                FROM [{{schema}}].[ShopOrderLines] AS ol
                GROUP BY ol.CompanyId, ol.OrderId
            ) AS g
            WHERE g.CompanyId > 1
            GROUP BY g.Lines
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes of Shop.cs are translated into one file named Shop.cs with all six classes in namespace Shop; the EF Core-only [PrimaryKey] attributes are dropped because Dapper does not use them and they belong to Microsoft.EntityFrameworkCore; the composite keys are therefore not expressed in the entity files.",
    "[Table] and [Key] attributes are kept with Schema = \"{{schema}}\"; they come from System.ComponentModel.DataAnnotations, which is in the base class library and needs no package.",
    "Non-nullable string properties received a = string.Empty initializer to avoid nullable warnings; the types and names are unchanged.",
    "The query FindResult is a projection, so it returns List<dynamic> from a static class named FindResultQuery; it takes only IDbConnection connection, since the source query has no parameters.",
    "The EF query groups ShopOrderLines by (CompanyId, OrderId), counts lines per group, keeps groups with CompanyId > 1, then groups by the line count and counts the groups. The SQL expresses this with a derived table; the filter on CompanyId is applied after the inner GROUP BY, which is equivalent because CompanyId is a grouping key.",
    "The schema placeholder {{schema}} is written inside the bracketed identifier [{{schema}}] of the SQL text and in the Table attributes, and is left for the caller to replace.",
    "Row order is not compared, so the query has no ORDER BY.",
    "Dapper returns the columns Lines and Orders as dynamic members with the names given in the SQL alias list; no column-name mapping setting is needed."
  ]
}
```