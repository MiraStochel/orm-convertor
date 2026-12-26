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
    public string Name { get; set; } = null!;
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
    public string Description { get; set; } = null!;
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
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = null!;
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
        const string sql = @"
SELECT
    [ol].[LineNumber] AS [LineNumber],
    CASE
        WHEN EXISTS (
            SELECT 1
            FROM [{{schema}}].[ShopOrderLineAllocations] AS [a]
            WHERE [a].[CompanyId] = [ol].[CompanyId]
              AND [a].[OrderId] = [ol].[OrderId]
              AND [a].[LineNumber] = [ol].[LineNumber]
        ) THEN 1
        ELSE 0
    END AS [IsAllocated]
FROM [{{schema}}].[ShopOrderLines] AS [ol]
WHERE [ol].[Quantity] > 1;";

        return connection.Query(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached a context note containing the user's account email address. It was ignored and not used in the translation; the address is not repeated here because it is private.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date, model name). It was ignored for the translation; only the model name was used to fill the 'model' field of this report."
  ],
  "assumptions": [
    "The query method is named FindResult and is placed in a public static class named FindResultQuery, because C# does not allow a method to have the same name as its enclosing type.",
    "The source query has no parameters, so the method takes only the IDbConnection.",
    "IsAllocated is returned as a SQL INT (1 or 0), matching the int-typed conditional '? 1 : 0' of the source; LineNumber is returned as INT.",
    "The query returns a projection, so the method returns List<dynamic> (Dapper's DapperRow objects) with the columns LineNumber and IsAllocated in this order.",
    "All entity classes are kept in the single file Shop.cs, as in the input.",
    "The [Table] attributes (with schema {{schema}}) and [Key] attributes from System.ComponentModel.DataAnnotations (part of the .NET base class library, no extra package) are kept as documentation of the table mapping; Dapper ignores them. The EF Core [PrimaryKey] attribute was removed because no EF Core package is referenced; composite key members are marked with [Key] on each key property instead.",
    "Non-nullable string properties are initialised with null! to avoid nullable-reference warnings under enabled nullable reference types; the columns are NOT NULL, so Dapper always assigns a value.",
    "The using directives for System.Collections.Generic and System.Linq are not repeated in the query file because the caller supplies them as implicit usings; Shop.cs carries 'using System;' as in the input.",
    "No command timeout, transaction or session setting is set by the translation; the caller's environment is used as it is.",
    "No tool was used and no search was performed, by me or by the interface, while producing this answer."
  ]
}
```