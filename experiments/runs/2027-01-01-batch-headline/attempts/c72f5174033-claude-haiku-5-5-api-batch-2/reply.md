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
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT [Description] AS [Text], [Quantity] AS [Qty]
            FROM [{{schema}}].[ShopOrderLines]
            """;
        return connection.Query<dynamic>(sql).AsList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), exact version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The six entity classes of Shop.cs are kept in one entity file named Shop.cs, in the file-scoped namespace Shop.",
    "The EF Core [PrimaryKey] attributes are dropped, because they belong to the Microsoft.EntityFrameworkCore package, which the build does not reference; the Microsoft.EntityFrameworkCore using is dropped with them. The composite keys are therefore not annotated; Dapper does not need them.",
    "The [Table] attributes from System.ComponentModel.DataAnnotations.Schema and the [Key] attributes from System.ComponentModel.DataAnnotations are kept, with Schema = \"{{schema}}\"; they are BCL attributes and Dapper ignores them.",
    "Non-nullable string properties are initialised to string.Empty so that nullable reference types produce no warnings; nullable properties keep the nullable annotation of the input.",
    "The query FindResult has no parameters. It selects every row of [{{schema}}].[ShopOrderLines] with the columns Description aliased as Text and Quantity aliased as Qty, because the source query has no filter and no ordering is compared.",
    "The query class is named FindResultQuery, in the file FindResult.query.cs, so that the file name keeps the name of the input file and ends in .cs.",
    "The method returns List<dynamic> through Dapper's AsList() over Query<dynamic>, so no System.Linq using is needed; the implicit usings supply System.Collections.Generic.",
    "Dapper maps the result columns Text and Qty to the dynamic row by their names, as the caller expects.",
    "The connection is used as given; the method opens and closes nothing and begins no transaction, as the caller requires."
  ]
}
```