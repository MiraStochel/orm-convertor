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

FILE: FindProjection.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindProjectionQuery
{
    public static List<dynamic> FindProjection(IDbConnection connection)
    {
        const string sql = "SELECT [ol].[Description] AS [Text], [ol].[Quantity] AS [Qty] FROM [{{schema}}].[ShopOrderLines] AS [ol]";
        return connection.Query(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic model; exact version not certain)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All entity classes from Shop.cs are kept in one entity file named Shop.cs, in file-scoped namespace Shop.",
    "Table attributes are kept with Schema = \"{{schema}}\" as required; the EF-only [PrimaryKey] attribute is dropped because it is not available without EF.",
    "Composite primary keys are expressed by applying [Key] to each key property (System.ComponentModel.DataAnnotations); no Column Order is set.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; nullable ones stay string?.",
    "Only the using directives the entity file needs are included; System is supplied by the implicit usings and is not repeated.",
    "The query class is named FindProjectionQuery because a class cannot share the name of its method (FindProjection).",
    "The query file has no parameters, so the SQL is run without a parameter object.",
    "The SQL references {{schema}}.ShopOrderLines with bracketed names; the column aliases Text and Qty are bracketed so they are not read as keywords.",
    "The EF query has no filter and no ordering, so the Dapper SQL has neither; row order is not compared.",
    "Dapper's non-generic Query returns dynamic rows, which are materialised with ToList() into List<dynamic>.",
    "EF column names are assumed to equal the property names (Description, Quantity), since the source gives no column mapping."
  ]
}
```