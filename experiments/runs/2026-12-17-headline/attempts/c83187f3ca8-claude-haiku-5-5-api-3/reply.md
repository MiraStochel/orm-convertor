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

FILE: FindCountOverDistinctValues.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCountOverDistinctValuesQuery
{
    public static List<dynamic> FindCountOverDistinctValues(IDbConnection connection)
    {
        const string sql = """
            SELECT [ProductId], COUNT(DISTINCT [OrderId]) AS [Orders]
            FROM [{{schema}}].[ShopOrderLines]
            GROUP BY [ProductId]
            """;

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (made by Anthropic); exact model version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The EF query groups ShopOrderLines by ProductId only and counts distinct OrderId values across all CompanyId values. The SQL does the same: COUNT(DISTINCT [OrderId]) grouped by [ProductId], without CompanyId.",
    "The non-generic Dapper Query(sql) returns dynamic rows; ToList() gives the List<dynamic> the method returns. Row columns are ProductId (int) and Orders (int from COUNT).",
    "The query method takes only the connection, since the source query has no parameters. Dapper does not open the connection; the caller passes an open one.",
    "The query class is named FindCountOverDistinctValuesQuery because a member cannot share the name of its enclosing class in C#.",
    "The SQL is a raw string literal (C# 11 and later, available in C# 14). The {{schema}} placeholder is written as the schema of the table in the SQL text.",
    "Entity classes keep [Table(..., Schema = \"{{schema}}\")] and [Key] as mapping annotations from System.ComponentModel.DataAnnotations(.Schema), which ship with the .NET 10 shared framework. Dapper ignores them. Each composite-key column carries [Key] in place of EF's [PrimaryKey] attribute, which lives in the EF Core package and is not referenced.",
    "The entity classes are not used by the query; they are translated because every input file must be translated.",
    "Non-nullable string properties are initialized to string.Empty to avoid nullable-reference warnings under NRT. Nullable columns (Notes, ParentDepartmentId) keep their nullable types.",
    "The entity classes stay in the file Shop.cs, which keeps the input file name. The query file keeps the input name FindCountOverDistinctValues.query.cs, which ends in .cs.",
    "The implicit usings System, System.Collections.Generic and System.Linq come from the caller, so the entity file has no using System; and the query file has no using for System.Collections.Generic or System.Linq."
  ]
}
```