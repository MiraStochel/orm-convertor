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
using Dapper;
using System.Data;

namespace Shop;

public static class FindCaseOverExistsInAProjectionQuery
{
    public static List<dynamic> FindCaseOverExistsInAProjection(IDbConnection connection)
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
  "model": "Claude (Anthropic), exact version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The placeholder {{schema}} is written as the schema of every table in the [Table] attributes and in the SQL text.",
    "The entity classes are kept in one file, Shop.cs, with the [Table] attributes from System.ComponentModel.DataAnnotations.Schema and the [Key] attributes from System.ComponentModel.DataAnnotations.",
    "The EF Core [PrimaryKey] attributes are dropped because they belong to Microsoft.EntityFrameworkCore, which is not referenced, and Dapper does not use key annotations; the composite keys are therefore not expressed in the entity classes.",
    "The non-nullable string properties get the initializer string.Empty so that the nullable-reference build produces no CS8618 warnings; the database columns are NOT NULL, so no value is changed.",
    "The method is in a class named FindCaseOverExistsInAProjectionQuery, because a C# member cannot have the same name as its enclosing type (CS0542); the method keeps the name FindCaseOverExistsInAProjection.",
    "The method returns List<dynamic>, since the source returns a projection; connection.Query(sql) without a parameter object is used, and the rows are materialised with ToList().",
    "The Any(...) inside the projection is translated as CASE WHEN EXISTS (...) THEN 1 ELSE 0 END, which yields an int column IsAllocated with the values 1 or 0 as in the source ternary; LineNumber is selected from ShopOrderLines, and the filter Quantity > 1 is kept.",
    "The SQL is a C# 11 raw string literal; the schema placeholder is not interpolated and remains {{schema}} for later replacement.",
    "The method does not open, close or dispose the connection; the caller supplies an open IDbConnection.",
    "The file name FindCaseOverExistsInAProjection.query.cs is kept from the input and ends in .cs as the role requires.",
    "Only System.Data and Dapper are imported in the query file; System.Collections.Generic and System.Linq are implicit usings and are relied on for List<T> and ToList()."
  ]
}
```