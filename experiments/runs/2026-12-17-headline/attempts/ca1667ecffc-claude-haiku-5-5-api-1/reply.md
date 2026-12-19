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

FILE: FindLikeWithAnAnchoredPattern.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindLikeWithAnAnchoredPatternMapper
{
    public static List<ShopProduct> FindLikeWithAnAnchoredPattern(IDbConnection connection)
    {
        const string sql = """
            SELECT * FROM [{{schema}}].[ShopProducts] AS p WHERE p.ProductName LIKE 'W%'
            """;
        return connection.Query<ShopProduct>(sql, new { }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated by the interface; I cannot verify it)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopMapper.xml contains only resultMap definitions and no query. MyBatis resultMaps have no Dapper counterpart; Dapper maps columns to properties by name, and the entity classes carry the same property names. No file is emitted for ShopMapper.xml, and the composite-key information of its id elements is not needed by Dapper for these queries.",
    "Each of the seven Java entity classes becomes a C# class of the same name in namespace Shop, with properties named as in the Java fields and typed after the columns: Integer and int NOT NULL columns map to int, the nullable columns ShopCustomers.Notes, ShopOrderLineAllocations.Notes and ShopDepartments.ParentDepartmentId map to string? and int?, BIT maps to bool, DECIMAL(18,4) maps to decimal, DATETIME2(3) maps to DateTime, and NVARCHAR/VARCHAR map to string.",
    "Non-nullable string properties are initialised to string.Empty so that nullable reference types produce no uninitialised-property warnings. This does not change the mapped values.",
    "The only query is findLikeWithAnAnchoredPattern. Its method is named FindLikeWithAnAnchoredPattern, inside a static class named FindLikeWithAnAnchoredPatternMapper (the name of the source mapper), in namespace Shop, and it returns List<ShopProduct> because the source uses resultType ShopProduct.",
    "The SQL text is kept as written in the source, with the table reference rewritten to [{{schema}}].[ShopProducts] and the SELECT * kept. The column order of SELECT * over ShopProducts is ProductId, ProductName, Sku, UnitPrice, IsDiscontinued, which matches the fields the caller reads. The LIKE pattern 'W%' is kept as a varchar literal; case handling and collation behaviour are the same as in the source, since both run on the same SQL Server database.",
    "The query has no parameters, so it is run with Dapper as connection.Query<ShopProduct>(sql, new { }) and the result is converted with ToList(). System.Linq is implicit, and the file carries using System.Data and using Dapper.",
    "The SQL is embedded in a C# raw string literal so that the placeholder {{schema}} appears in the file and is replaced before compilation.",
    "The mapping of the class names, property names and query names follows the source spelling, since Dapper needs no different spelling for these names."
  ]
}
```