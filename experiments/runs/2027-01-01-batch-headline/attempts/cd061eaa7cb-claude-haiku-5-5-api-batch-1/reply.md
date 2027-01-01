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
            SELECT ol.[LineNumber] AS [LineNumber],
                   CASE WHEN EXISTS (
                            SELECT 1
                            FROM [{{schema}}].[ShopOrderLineAllocations] AS a
                            WHERE a.[CompanyId] = ol.[CompanyId]
                              AND a.[OrderId] = ol.[OrderId]
                              AND a.[LineNumber] = ol.[LineNumber])
                        THEN 1 ELSE 0 END AS [IsAllocated]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            WHERE ol.[Quantity] > 1
            """;

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model); exact version not verified",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes keep only System.ComponentModel.DataAnnotations and System.ComponentModel.DataAnnotations.Schema attributes ([Table] with Schema = \"{{schema}}\" and [Key]); the EF Core [PrimaryKey] attribute is dropped because it belongs to Microsoft.EntityFrameworkCore and Dapper does not use key attributes.",
    "The composite keys of ShopOrder, ShopOrderLine and ShopOrderLineAllocation are not declared in code; Dapper needs no key metadata for these reads.",
    "Non-nullable string properties are initialized to string.Empty only to avoid nullable-reference warnings; this does not change mapping, since the columns are assumed to be NOT NULL.",
    "The entity file Shop.cs holds all entity classes in one file; the file name keeps the input's name.",
    "The query is translated as one SELECT over [{{schema}}].[ShopOrderLines] with a correlated EXISTS subquery over [{{schema}}].[ShopOrderLineAllocations] inside a CASE expression, returning 1 or 0 as int, which matches the EF Core ternary translation.",
    "The filter Quantity > 1 is applied to ShopOrderLines, as in the source query; the result has one row per order line, not per allocation, as in the source.",
    "The method takes no parameters beyond the connection, so it calls connection.Query(sql) without an anonymous parameter object and returns List<dynamic> via ToList().",
    "The SQL is a raw string literal and uses bracketed identifiers; with the stated session settings (QUOTED_IDENTIFIER on, collation SQL_Latin1_General_CP1_CI_AS) the column and table names match as written.",
    "The column names LineNumber and IsAllocated in the dynamic rows match the aliases in the SELECT list, as the caller requires."
  ]
}
```