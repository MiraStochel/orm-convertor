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

FILE: FindCountOverDistinctValues.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCountOverDistinctValuesQuery
{
    public static List<dynamic> FindCountOverDistinctValues(IDbConnection connection)
    {
        const string sql = """
            SELECT ProductId, COUNT(DISTINCT OrderId) AS Orders
            FROM {{schema}}.ShopOrderLines
            GROUP BY ProductId
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All six entity classes are kept in one entity file, Shop.cs, in the namespace Shop.",
    "The EF Core-only [PrimaryKey] attribute and the Microsoft.EntityFrameworkCore using are dropped; composite keys are not needed by Dapper. The [Table] and [Key] attributes are kept from System.ComponentModel.DataAnnotations(.Schema), which is part of the base framework, and carry {{schema}} in the table annotations.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings; the types are otherwise unchanged from the input.",
    "The EF query groups ShopOrderLines by ProductId only and counts distinct OrderId values per group, without filtering on CompanyId. The SQL reproduces this: SELECT ProductId, COUNT(DISTINCT OrderId) AS Orders FROM {{schema}}.ShopOrderLines GROUP BY ProductId.",
    "The method takes only the connection and has no parameters, so it passes no parameter object to Dapper.",
    "Query<dynamic> returns Dapper rows whose properties are ProductId and Orders, matching the projection names of the source query.",
    "The query class is named FindCountOverDistinctValuesQuery; the method is named FindCountOverDistinctValues as specified. Its file is named FindCountOverDistinctValues.cs.",
    "Column names are written unquoted, and the default case-insensitive collation of SQL Server is assumed.",
    "No ORDER BY is added, since the row order is not compared.",
    "System.Collections.Generic, System.Linq and System are taken from the implicit usings supplied by the caller; the query file names only Dapper and System.Data explicitly."
  ]
}
```