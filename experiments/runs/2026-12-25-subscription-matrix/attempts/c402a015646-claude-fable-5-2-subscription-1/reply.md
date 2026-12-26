FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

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

public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class ShopProductLink
{
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindResult.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = @"
SELECT p.[ProductId] AS [ProductId],
       ROUND(p.[UnitPrice], 0) AS [RoundedPrice],
       SQRT(p.[UnitPrice]) AS [PriceRoot]
FROM [{{schema}}].[ShopProducts] AS p
WHERE ROUND(p.[UnitPrice], 0) > 50";

    public static List<dynamic> FindResult(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder containing the user's email address; it was ignored and not used in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date); it was ignored and not used in the translation.",
    "The interface's system prompt names the model; it was used only to fill the \"model\" field of this report."
  ],
  "assumptions": [
    "The mapping file Shop.hbm.xml has no Dapper counterpart file: its table, schema and column information is carried by the entity classes in Shop.cs (property names equal column names) and by the SQL text of the query, where the table is written as [{{schema}}].[ShopProducts].",
    "The 'virtual' modifiers were removed from the entity properties, since Dapper needs no proxies; non-nullable string properties are initialised to string.Empty only to avoid nullable warnings.",
    "The query method is named FindResult and sits in a static class named FindResultQuery, because a C# member cannot have the name of its enclosing type.",
    "With the SQL Server dialect, NHibernate renders HQL round(p.UnitPrice, 0) as T-SQL round(UnitPrice, 0), typed as the decimal argument, and sqrt(p.UnitPrice) as T-SQL sqrt(UnitPrice), typed as Double. The translation uses the same T-SQL expressions, so RoundedPrice comes back as a decimal with scale 4 and PriceRoot as a double.",
    "The HQL literal 50 is inlined as the integer literal 50 in the WHERE clause, as NHibernate does.",
    "No command timeout is passed to Dapper; the timeout is left to the caller's environment, as the task states the translation does not configure it.",
    "The projection is returned as List<dynamic> (Dapper's DapperRow objects) with the column names ProductId, RoundedPrice and PriceRoot.",
    "No tool, web search or file access was used by me or, as far as I can tell, by the interface."
  ]
}
```