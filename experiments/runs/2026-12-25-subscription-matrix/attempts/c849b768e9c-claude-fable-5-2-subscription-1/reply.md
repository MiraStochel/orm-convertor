FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
namespace Shop;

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
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProductLink
{
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindResultMapper.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindResultMapper
{
    private const string Sql =
        "SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId], " +
        "ol.[Description], ol.[Quantity], ol.[UnitPrice] " +
        "FROM [{{schema}}].[ShopOrderLines] AS ol " +
        "WHERE ol.[UnitPrice] > (" +
        "SELECT AVG(p.[UnitPrice]) " +
        "FROM [{{schema}}].[ShopProducts] AS p " +
        "WHERE p.[UnitPrice] > 1)";

    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder with the user's email address; it was ignored and not used in the translation.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date, model name); apart from the model name reported above, it was ignored and not used in the translation."
  ],
  "assumptions": [
    "ShopMapper.xml contains only result maps that map each column to a property of the same name and no query. Dapper maps columns to properties by name by default, so this file is covered by the entity classes and has no separate output file; the allowed roles also offer no place for a mapping configuration.",
    "The query class is named FindResultMapper after the source mapper (Shop.FindResultMapper), and the method is named FindResult, as the caller names it, in place of the Java-style id findResult.",
    "Java wrapper types (Integer) over NOT NULL columns are translated to non-nullable C# value types (int); only ShopDepartment.ParentDepartmentId (INT NULL) is int?. Nullable NVARCHAR columns are string?, NOT NULL string columns are string initialised to string.Empty to compile without nullable warnings.",
    "LocalDateTime over DATETIME2(3) is translated to System.DateTime, BigDecimal over DECIMAL(18,4) to decimal, boolean over BIT to bool.",
    "SELECT * is written as the explicit list of all seven columns of ShopOrderLines; it returns the same rows and the same columns.",
    "The schema is written as [{{schema}}] in brackets, as in the DDL, in a plain (non-interpolated) string constant so that the placeholder is replaced textually before compilation.",
    "No command timeout is set in the code: the caller's environment supplies it and the translation does not change it.",
    "The entity classes use the namespace Shop, taken from the Java package Shop."
  ]
}
```