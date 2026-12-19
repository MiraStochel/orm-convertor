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
    [Column(Order = 0)]
    public int CompanyId { get; set; }
    [Key]
    [Column(Order = 1)]
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
public class ShopOrderLine
{
    [Key]
    [Column(Order = 0)]
    public int CompanyId { get; set; }
    [Key]
    [Column(Order = 1)]
    public int OrderId { get; set; }
    [Key]
    [Column(Order = 2)]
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
    [Column(Order = 0)]
    public int CompanyId { get; set; }
    [Key]
    [Column(Order = 1)]
    public int OrderId { get; set; }
    [Key]
    [Column(Order = 2)]
    public int LineNumber { get; set; }
    [Key]
    [Column(Order = 3)]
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

FILE: FindArithmeticInAProjection.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindArithmeticInAProjectionQuery
{
    public static List<dynamic> FindArithmeticInAProjection(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.[LineNumber] AS [LineNumber],
                   ol.[Quantity] * ol.[UnitPrice] AS [Total]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            """;

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The EF Core PrimaryKey attribute on the composite-key entities is not available without EF Core, so each key part is marked with the DataAnnotations KeyAttribute and ColumnAttribute(Order = n) instead; the TableAttribute with Schema = \"{{schema}}\" is kept from System.ComponentModel.DataAnnotations.Schema, which is part of the shared framework.",
    "The Microsoft.EntityFrameworkCore using is removed because no EF Core package is referenced; the entity files need only the two DataAnnotations namespaces, since System is supplied by the implicit usings.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; Dapper overwrites them when it maps rows. Nullable columns stay nullable (Notes, ParentDepartmentId).",
    "The entity files are kept as one file named Shop.cs, as in the input, holding all seven entity classes.",
    "The projection query is translated to a single SELECT over [{{schema}}].[ShopOrderLines] with the columns aliased LineNumber and Total; the product Quantity * UnitPrice is computed by SQL Server, which yields a decimal with scale 4, numerically equal to the value EF returns.",
    "The method uses the non-generic connection.Query(sql), which returns dynamic rows, and ToList() gives List<dynamic>; the default buffered behaviour is kept.",
    "The query class is named FindArithmeticInAProjectionQuery because the input has no class name for the query; the method name FindArithmeticInAProjection is kept as the source query name.",
    "The query file keeps the input name FindArithmeticInAProjection.query.cs, which ends in .cs as required for the role.",
    "The query has no ORDER BY, since the caller does not compare the order of rows and the source query has none.",
    "No parameters are needed, so the method takes only the IDbConnection, as the calling contract states."
  ]
}
```