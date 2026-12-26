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

FILE: FindResult.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = @"SELECT [s].[LineNumber], CAST([s].[Quantity] AS decimal(18,4)) * [s].[UnitPrice] AS [Total]
FROM [{{schema}}].[ShopOrderLines] AS [s]";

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
    "The interface attached a system reminder with the user's account e-mail address; it was ignored and is not repeated here.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date, model name); it was used only to name the model in this report."
  ],
  "assumptions": [
    "The source query is named FindResult after its file FindResult.query.cs; the translated method is therefore FindResult(IDbConnection connection) in the static class FindResultQuery, because a C# member cannot carry the name of its enclosing type.",
    "EF Core translates ol.Quantity * ol.UnitPrice (int * decimal) to CAST([Quantity] AS decimal(18,4)) * [UnitPrice], taking the type mapping of the cast from the UnitPrice column; the SQL repeats that cast so that Total has the same value and the same scale (decimal(37,8)) as the source.",
    "All entity classes stay in one file, Shop.cs, as in the input, as plain classes without mapping attributes: Dapper needs none, and the EF Core [PrimaryKey] attribute is not available. The table of each class is named in a comment and the schema {{schema}} is written in the SQL text.",
    "Non-nullable string properties are initialised with string.Empty to avoid nullable warnings under enabled nullable reference types; this does not change what Dapper reads.",
    "The query returns List<dynamic> whose rows are Dapper rows with the columns LineNumber (int) and Total (decimal); no ORDER BY is added because the source has none and the order of rows is not compared."
  ]
}
```