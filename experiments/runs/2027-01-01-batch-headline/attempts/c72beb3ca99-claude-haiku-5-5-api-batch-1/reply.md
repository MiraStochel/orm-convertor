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
            SELECT [ol].[LineNumber] AS [LineNumber],
                   [ol].[Quantity] * [ol].[UnitPrice] AS [Total]
            FROM [{{schema}}].[ShopOrderLines] AS [ol]
            """;

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All seven entity classes from Shop.cs are kept in one file Shop.cs with the same class and property names; the schema placeholder {{schema}} is written in each [Table] attribute.",
    "The [Table] attributes are kept only for fidelity; Dapper does not read them. The EF Core [PrimaryKey] attributes are dropped because they belong to EF Core and would need a package that is not allowed; Dapper needs no key metadata.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; the NOT NULL columns never return null, so the mapped values are unchanged.",
    "The query class is named FindResultQuery because a class named FindResult cannot hold a method named FindResult; the method name and the returned column names follow the specification.",
    "The source query has no filter and no ordering, so the SQL reads every row of [{{schema}}].[ShopOrderLines] with no WHERE clause and no ORDER BY.",
    "Total is computed in SQL as Quantity * UnitPrice. The int operand is promoted to decimal, which gives decimal(29,4) in SQL Server. For the value ranges the schema allows this equals the C# int * decimal result, and decimal equality ignores scale.",
    "The method returns the list of Dapper dynamic rows (List<dynamic>), because the query is a projection; the rows are not ordered, as the caller does not compare order.",
    "Dapper does not open or close the connection; the caller passes an open SqlConnection and Dapper uses the default command timeout of the connection (the caller sets 120 seconds).",
    "Usings: entity file carries using System, System.ComponentModel.DataAnnotations and System.ComponentModel.DataAnnotations.Schema; the query file carries using System.Data and using Dapper, while System, System.Collections.Generic and System.Linq come from the implicit usings of the caller.",
    "File names follow the input: Shop.cs and FindResult.query.cs, both ending in .cs as required."
  ]
}
```