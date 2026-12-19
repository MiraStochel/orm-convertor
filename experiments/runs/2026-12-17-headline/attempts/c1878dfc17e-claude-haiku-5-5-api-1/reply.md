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
// Composite primary key: CompanyId, OrderId
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
// Composite primary key: CompanyId, OrderId, LineNumber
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
// Composite primary key: CompanyId, OrderId, LineNumber, AllocationId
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
            SELECT [ol].[ProductId] AS [ProductId],
                   COUNT(DISTINCT [ol].[OrderId]) AS [Orders]
            FROM [{{schema}}].[ShopOrderLines] AS [ol]
            GROUP BY [ol].[ProductId]
            """;

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact version not available to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The schema placeholder {{schema}} is written literally in every [Table] attribute and in the SQL text, with the SQL table name bracket-quoted as [{{schema}}].[ShopOrderLines].",
    "The entity classes are kept in one file, Shop.cs, in file-scoped namespace Shop, with the System.ComponentModel.DataAnnotations and System.ComponentModel.DataAnnotations.Schema attributes (Table, Key), which are part of the .NET 10 base class library and need no package.",
    "The EF Core [PrimaryKey] attributes are dropped because they belong to Microsoft.EntityFrameworkCore, which the build does not reference; the composite keys are recorded in comments instead. Dapper does not use key attributes for queries.",
    "Non-nullable string properties are initialized to string.Empty to avoid nullable warnings under nullable reference types; the property types and names are otherwise unchanged.",
    "The implicit usings System, System.Collections.Generic and System.Linq are supplied by the caller and are not repeated in the files; the query file therefore uses only Dapper and System.Data directives.",
    "The EF query groups ShopOrderLines by ProductId and counts distinct OrderId values per group. It is translated as SELECT ProductId, COUNT(DISTINCT OrderId) AS Orders GROUP BY ProductId over all rows, with no company filter, matching the source, which does not filter by CompanyId even though OrderId is unique only within a company.",
    "The projection columns are named ProductId and Orders, as the source anonymous type names them and as the caller expects; the method returns List<dynamic> from connection.Query(sql).ToList(), with no parameters.",
    "The query class is named FindCountOverDistinctValuesQuery, because the required public static method FindCountOverDistinctValues cannot share its name with the enclosing class in a simple way that the caller needs; the method name is kept exactly as specified.",
    "The source method Query() on the ctx object is translated into a static method of the query class; no DbContext or repository is created, as the task requires only the query method.",
    "The SQL is written as a C# raw string literal so that it compiles under C# 14 without escaping; it contains no parameters and no trailing semicolon.",
    "The EF translation of COUNT(DISTINCT ...) ignores NULLs; OrderId is a non-nullable int, so the SQL result is identical."
  ]
}
```