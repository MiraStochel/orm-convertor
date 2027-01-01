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

FILE: FindResultQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = "SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total FROM [{{schema}}].[ShopOrderLines] AS ol";
        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopMapper.xml contains only resultMap definitions and no queries. Dapper has no resultMap concept, so its translation is the entity classes, which map columns by name. No query file was produced for it.",
    "Each Java entity class became one C# entity class with the same name and the same property names. Property types follow the database columns: INT NOT NULL becomes int, INT NULL becomes int?, NVARCHAR/VARCHAR NULL becomes string?, NOT NULL strings become string initialized to string.Empty, BIT becomes bool, DATETIME2 becomes DateTime, DECIMAL(18,4) becomes decimal.",
    "FindResult is a projection query: the source's resultType ShopOrderLine is not used, because only LineNumber and Total are selected. The method therefore returns List<dynamic>, as the caller's specification requires, and the rows carry the columns LineNumber (int) and Total (decimal, from DECIMAL(18,4) * INT, which SQL Server types as decimal(29,4)).",
    "The SQL text uses the bracketed form [{{schema}}].[ShopOrderLines] in place of the source's unbracketed {{schema}}.ShopOrderLines. The table and the rows are the same.",
    "FindResult has no parameters, so its signature is FindResult(IDbConnection connection). The query is run with connection.Query(sql), which Dapper's default settings map by column name.",
    "The source's Java class ShopCustomer and its entity are kept even though no translated query uses them, because every input file is to be translated.",
    "The file FindResultQuery.cs and its class name FindResultQuery were chosen by me; the source names no C# class for the query."
  ]
}
```