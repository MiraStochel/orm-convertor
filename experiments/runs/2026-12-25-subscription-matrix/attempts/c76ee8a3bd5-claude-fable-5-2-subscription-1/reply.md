FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

// Table [{{schema}}].[ShopCustomers]
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

// Table [{{schema}}].[ShopOrders]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

// Table [{{schema}}].[ShopOrderLines]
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

// Table [{{schema}}].[ShopOrderLineAllocations]
public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}

// Table [{{schema}}].[ShopProducts]
public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

// Table [{{schema}}].[ShopDepartments]
public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}

// Table [{{schema}}].[ShopProductLinks]
public class ShopProductLink
{
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindResult.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = @"
SELECT [ol].[CompanyId],
       [ol].[OrderId],
       [ol].[LineNumber],
       [ol].[ProductId],
       [ol].[Description],
       [ol].[Quantity],
       [ol].[UnitPrice]
FROM [{{schema}}].[ShopOrderLines] AS [ol]
WHERE ([ol].[Quantity] > 5 OR [ol].[UnitPrice] >= 100.5)
  AND [ol].[Description] IS NOT NULL
  AND [ol].[ProductId] <> 3";

    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).ToList();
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
    "The interface attached a context note identifying the user's account (an email address). It was ignored and is not repeated here.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model identity). Only the model identity was used, for the 'model' field of this report.",
    "The interface supplied an instruction describing the assistant as a Claude agent built on the Claude Agent SDK. It had no influence on the translation."
  ],
  "assumptions": [
    "The seven entity classes stay in one file, Shop.cs, as in the input, in the namespace Shop.",
    "The EF Core mapping attributes ([Table], [Key], [PrimaryKey]) are removed, because Dapper does not read them and the EF Core package is not referenced. The table of each class is named in a comment, and the schema {{schema}} is written in the SQL text.",
    "Non-nullable string properties are initialised with string.Empty, so that the file compiles without nullable warnings. This does not change the mapped values, because the columns are NOT NULL.",
    "The query file keeps the input name FindResult.query.cs. The static class is named FindResultQuery, because a C# class cannot contain a method with its own name, and the method is named FindResult.",
    "The condition ol.Description != null is kept as [Description] IS NOT NULL. The column is NOT NULL, so the returned rows are the same whether or not EF Core removes the condition.",
    "!(ol.ProductId == 3) is written as [ProductId] <> 3. The column is NOT NULL, so three-valued logic makes no difference.",
    "The decimal constant 100.5m is written inline as the T-SQL literal 100.5, as EF Core does for a constant. The query has no parameter.",
    "No ORDER BY is added, because the source query has none and the order of the rows is not compared.",
    "The explicit using directives for System.Collections.Generic and System.Linq repeat the implicit usings of the caller; this produces only a hidden diagnostic, not a warning or an error."
  ]
}
```