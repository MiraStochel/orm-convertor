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
FILE: FindCaseOverExistsInAProjection.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCaseOverExistsInAProjectionQuery
{
    public static List<dynamic> FindCaseOverExistsInAProjection(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.[LineNumber] AS [LineNumber],
                   CASE WHEN EXISTS (
                       SELECT 1
                       FROM [{{schema}}].[ShopOrderLineAllocations] a
                       WHERE a.[CompanyId] = ol.[CompanyId]
                         AND a.[OrderId] = ol.[OrderId]
                         AND a.[LineNumber] = ol.[LineNumber]
                   ) THEN 1 ELSE 0 END AS [IsAllocated]
            FROM [{{schema}}].[ShopOrderLines] ol
            WHERE ol.[Quantity] > 1
            """;

        return connection.Query(sql).ToList();
    }
}
```
REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact model version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query class is named FindCaseOverExistsInAProjectionQuery because C# does not allow a member to have the same name as its enclosing type; the public static method keeps the name FindCaseOverExistsInAProjection.",
    "The query file keeps the input file name FindCaseOverExistsInAProjection.query.cs, which ends in .cs as required for role CSharpQuery.",
    "All entity classes are in one file, Shop.cs, in the file-scoped namespace Shop.",
    "The EF Core-only [PrimaryKey] attributes are dropped because they need the Microsoft.EntityFrameworkCore package, which is not available; Dapper does not need key declarations for composite keys. The [Table] attributes with Schema = \"{{schema}}\" and the System.ComponentModel.DataAnnotations [Key] attributes are kept.",
    "The Microsoft.EntityFrameworkCore using directive is removed; the remaining usings (System, System.ComponentModel.DataAnnotations, System.ComponentModel.DataAnnotations.Schema) are kept.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference-type warnings; nullable string properties (Notes, Notes of ShopOrderLineAllocation) are declared as string?.",
    "Column types map as: INT to int, int? for the nullable ParentDepartmentId, NVARCHAR/VARCHAR to string, DECIMAL(18,4) to decimal, BIT to bool, DATETIME2(3) to DateTime.",
    "The EF Any(...) predicate in the projection is translated to a correlated EXISTS subquery inside a CASE expression, which returns the int values 1 and 0 as the source's conditional does.",
    "The query has no ORDER BY, as the source has none; the caller does not compare row order.",
    "The method does not open or close the connection; the caller passes an open IDbConnection.",
    "Dapper's Query(sql) returns dynamic rows whose column names are LineNumber and IsAllocated, which is the projection the caller reads.",
    "The SQL is written as a C# raw string literal (C# 11 and later, valid for C# 14 on .NET 10), and the {{schema}} placeholder is written literally in the SQL text, as the rules require."
  ]
}
```