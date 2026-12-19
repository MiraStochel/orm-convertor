FILE: Shop.cs | CSharpEntity
```csharp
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
    public string Description { get; set; }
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

FILE: FindCaseOverExistsInAProjection.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCaseOverExistsInAProjectionQuery
{
    public static List<dynamic> FindCaseOverExistsInAProjection(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.LineNumber,
                   CASE WHEN EXISTS (
                            SELECT 1
                            FROM {{schema}}.ShopOrderLineAllocations AS a
                            WHERE a.CompanyId = ol.CompanyId
                              AND a.OrderId = ol.OrderId
                              AND a.LineNumber = ol.LineNumber)
                        THEN 1 ELSE 0 END AS IsAllocated
            FROM {{schema}}.ShopOrderLines AS ol
            WHERE ol.Quantity > 1;
            """;

        return connection.Query(sql).ToList();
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
    "The EF Core PrimaryKey attributes on ShopOrder, ShopOrderLine and ShopOrderLineAllocation were dropped, because they belong to Microsoft.EntityFrameworkCore and no EF package is allowed. Dapper maps by column name, so the composite keys are not needed for the query.",
    "The Table and Key attributes from System.ComponentModel.DataAnnotations(.Schema) were kept, since they are part of the base framework. Every Table annotation uses the schema placeholder {{schema}}.",
    "All entity classes stay in one file, Shop.cs, in the file-scoped namespace Shop. The System namespace is not repeated because the caller supplies it as an implicit using.",
    "Entity property types and nullability were kept as in the input. Non-nullable string properties without initializers may produce nullable warnings, but no errors.",
    "The query FindCaseOverExistsInAProjection returns List<dynamic>. The EF Any(...) correlated subquery became a correlated EXISTS, and the conditional 1 : 0 became CASE WHEN EXISTS THEN 1 ELSE 0 END AS IsAllocated, which yields an int column.",
    "The SQL uses the table names exactly as in the input, qualified by {{schema}}, with no brackets. The filter Quantity > 1 is applied to ShopOrderLines, as in the source query.",
    "The query has no parameters, so connection.Query(sql) is called without an anonymous parameter object. The result is materialized with ToList().",
    "No ORDER BY was added, because the row order is not compared."
  ]
}
```