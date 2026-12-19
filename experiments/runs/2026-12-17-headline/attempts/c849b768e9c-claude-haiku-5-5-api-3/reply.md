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

FILE: FindScalarSubqueryMapper.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindScalarSubqueryMapper
{
    private const string Sql = """
        SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId], ol.[Description], ol.[Quantity], ol.[UnitPrice]
        FROM [{{schema}}].[ShopOrderLines] AS ol
        WHERE ol.[UnitPrice] > (SELECT AVG(p.[UnitPrice]) FROM [{{schema}}].[ShopProducts] AS p WHERE p.[UnitPrice] > 1)
        """;

    public static List<ShopOrderLine> FindScalarSubquery(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not supplied to me by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopMapper.xml contains only resultMap definitions and no statements, so it produces no query file; its mappings are carried by the entity classes, whose property names match the column names, which Dapper maps case-insensitively.",
    "Every Java class in the input is translated to a C# entity class in namespace Shop; the entity classes follow the table columns, so the Java field types were replaced by the SQL column types (INT to int, NVARCHAR NULL to string?, DATETIME2 to DateTime, DECIMAL to decimal, BIT to bool).",
    "The query file is named FindScalarSubqueryMapper.cs, after the mapper namespace Shop.FindScalarSubqueryMapper, and its static class has the same name; the query method is FindScalarSubquery(IDbConnection connection) and takes no other argument, since the source query has no parameters.",
    "The source SELECT * was replaced by an explicit column list in the table's column order (CompanyId, OrderId, LineNumber, ProductId, Description, Quantity, UnitPrice), which is the order the caller reads; the rows and the filter are the same as the source.",
    "Non-nullable string properties are initialised to string.Empty to keep nullable reference types warning-free; nullable columns (Notes, ParentDepartmentId) are declared nullable.",
    "The SQL text is a C# raw string literal; the {{schema}} placeholder is written in square brackets in every table reference, and no parameters are passed, so Query is called without an anonymous parameter object.",
    "The result is converted with ToList(), which comes from the implicit System.Linq using of the caller's project.",
    "No connection, transaction, or command timeout handling is added; the caller supplies the open connection."
  ]
}
```