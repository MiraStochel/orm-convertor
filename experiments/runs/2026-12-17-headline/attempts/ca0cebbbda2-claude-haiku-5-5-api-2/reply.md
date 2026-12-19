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
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    [Key]
    public int CompanyId { get; set; }
    [Key]
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
public class ShopOrderLine
{
    [Key]
    public int CompanyId { get; set; }
    [Key]
    public int OrderId { get; set; }
    [Key]
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
public class ShopOrderLineAllocation
{
    [Key]
    public int CompanyId { get; set; }
    [Key]
    public int OrderId { get; set; }
    [Key]
    public int LineNumber { get; set; }
    [Key]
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

FILE: FindCaseInAProjection.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCaseInAProjectionQueries
{
    public static List<dynamic> FindCaseInAProjection(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.LineNumber AS LineNumber,
                   CASE WHEN ol.Quantity > 5 THEN N'bulk' ELSE N'single' END AS Volume
            FROM {{schema}}.ShopOrderLines AS ol
            """;

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All entity classes are written into one file, Shop.cs, in namespace Shop; the query file is FindCaseInAProjection.cs.",
    "Entity files keep the System.ComponentModel.DataAnnotations [Table] attribute with Schema = \"{{schema}}\" and [Key] attributes; Dapper does not need them. The EF Core-only [PrimaryKey] attribute is dropped because the EF Core package is not referenced. Composite keys are marked with [Key] on each key member.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; nullable columns are typed string? and int?.",
    "The query class is named FindCaseInAProjectionQueries because a class and a method cannot share the name FindCaseInAProjection.",
    "The method takes only the IDbConnection parameter, since the source query has no parameters, and returns List<dynamic> via the non-generic Dapper Query call.",
    "The EF conditional ol.Quantity > 5 ? \"bulk\" : \"single\" is translated to a T-SQL CASE expression with N'' string literals; the result column names are LineNumber and Volume.",
    "The query is a plain SELECT with no filter, ordering or DISTINCT, matching the source LINQ query, which has no Where or OrderBy.",
    "The schema placeholder {{schema}} is written unquoted as the schema prefix of each table, assuming the real schema name needs no quoting.",
    "The connection is assumed to be open when passed in; the method does not open or dispose it.",
    "Entity classes not used by the single query are translated as well, since the input has them."
  ]
}
```