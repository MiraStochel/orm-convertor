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
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultMapper
{
    private const string Sql = """
        SELECT p.ProductId AS ProductId, p.ProductName AS ProductName, (SELECT STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC) FROM [{{schema}}].[ShopOrderLines] AS ol WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions
        FROM [{{schema}}].[ShopProducts] AS p
        WHERE p.UnitPrice > 20
        """;

    public static List<dynamic> FindResult(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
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
    "An automatically attached system reminder carrying the user's account email address; ignored and not used in the translation.",
    "An environment description supplied by the interface (working directory, platform, shell, OS version, current date, model name and knowledge cutoff); ignored, except that the model name is the one stated in this report."
  ],
  "assumptions": [
    "The query method is named FindResult (the source id findResult in C# casing, as the caller names it) and sits in a public static class named FindResultMapper after the source mapper, because a C# class cannot have a member with its own name.",
    "The source declares resultType ShopProduct, but the select list is a projection (ProductId, ProductName, Descriptions) and ShopProduct has no Descriptions property; the method therefore returns List<dynamic> with exactly these three column names, as the caller describes.",
    "Descriptions is NULL for a product with no order line of Quantity > 2, exactly as the source SQL yields it; no COALESCE was added.",
    "The STRING_AGG ordering (ORDER BY ol.LineNumber ASC only) is kept as in the source and no tie-breaker is added, so that the SQL text and its behaviour stay identical to the source query.",
    "The XML entity &gt; is written as > in the SQL text; the SQL is otherwise unchanged apart from bracket-quoting the schema placeholder and table names as [{{schema}}].[Table], as the DDL writes them.",
    "ShopMapper.xml contains only result maps whose column names equal the property names; Dapper maps columns to properties by name, so this file is translated by the entity classes and has no separate output file (no configuration or repository class is allowed).",
    "Entity property types follow the table columns: NOT NULL INT columns are int (Java Integer), the nullable ParentDepartmentId is int?, nullable NVARCHAR columns are string?, NOT NULL strings are string initialised to string.Empty, DECIMAL(18,4) is decimal, BIT is bool, DATETIME2(3) is DateTime.",
    "The private Java fields become public properties with getter and setter under the same names.",
    "No command timeout is passed to Dapper; the timeout of 120 seconds is taken to be supplied by the caller's environment.",
    "The files rely on the implicit usings System, System.Collections.Generic and System.Linq named by the caller; every other using directive (System.Data, Dapper) stands in the file."
  ]
}
```